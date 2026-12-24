using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.EventSub;
using TwitchDock.LiveCheck;

namespace TwitchDock.AcceptanceTests;

/// <summary>Runs the live check of docs/live-verification.md against the local Twitch, so it is known to work before somebody uses it with a real channel.</summary>
public sealed class LiveCheckTests
{
    [Fact]
    public async Task ASmallChannelPassesAndLeavesNothingBehind()
    {
        await using var twitch = await LocalTwitch.StartAsync();
        var results = await twitch.RunAsync();

        Assert.DoesNotContain(results, r => r.Outcome == LiveOutcome.Failed);
        // The local Twitch refuses these like the real one refuses custom rewards to a channel that is no affiliate, which is not a defect.
        Assert.Equal(["Get Custom Rewards", "channel.poll.begin@1", "channel.poll.end@1", "channel.poll.progress@1"],
            results.Where(r => r.Outcome == LiveOutcome.Declined).Select(r => r.Name).Order(StringComparer.Ordinal));
        Assert.Equal(EventSubFixtures.Subscriptions.Where(s => s.Subscription.Transports.HasFlag(EventSubTransports.WebSocket)).Select(s => s.Subscription.ToString()).Distinct().Order(StringComparer.Ordinal),
            results.Where(r => r.Area == "EventSub" && r.Name.Contains('@', StringComparison.Ordinal)).Select(r => r.Name).Order(StringComparer.Ordinal));
        Assert.Equal(6, results.Count(r => r.Area == "Chat"));
        Assert.Contains(results, r => r.Name == "Refresh after HTTP 401" && r.Outcome == LiveOutcome.Passed);
        Assert.Equal(2, twitch.Messages.Count);
        Assert.DoesNotContain(twitch.Tokens, twitch.Identity.IsValid);
        Assert.Empty(twitch.Api.TakeCalls().SelectMany(c => c.Problems.Select(p => $"{c.Endpoint.Id}: {p}")));
        // The output is meant to be shared.
        Assert.DoesNotContain(twitch.Output, l => l.Contains(FakeIdentity.UserId, StringComparison.Ordinal) || l.Contains(FakeIdentity.Login, StringComparison.OrdinalIgnoreCase) || l.Contains("secret", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DefectsAreReportedAsFailures()
    {
        await using var twitch = await LocalTwitch.StartAsync();
        twitch.Refuse = id => id == "get-videos" ? 400 : null;
        twitch.LosesEvents = true;
        var results = await twitch.RunAsync();
        Assert.Equal(["Get Videos", "Receive it through EventSub", "Receive that through EventSub"],
            results.Where(r => r.Outcome == LiveOutcome.Failed).Select(r => r.Name).Order(StringComparer.Ordinal));
        Assert.DoesNotContain(twitch.Tokens, twitch.Identity.IsValid);
    }

    /// <summary>All four services together: a chat message sent through one of them arrives at the others.</summary>
    private sealed class LocalTwitch : IAsyncDisposable
    {
        private readonly CancellationTokenSource _stop = new();
        private FakeEventSub _eventSub = null!;
        private FakeIrcServer _irc = null!;
        private Task<FakeEventSubSession> _session = null!;
        private Task _chat = null!;
        private FakeIrcPeer? _peer;

        public FakeIdentity Identity { get; private set; } = null!;
        public HelixContractServer Api { get; private set; } = null!;
        public ConcurrentQueue<string> Messages { get; } = new();
        public ConcurrentQueue<string> Output { get; } = new();
        public ConcurrentDictionary<string, bool> SeenTokens { get; } = new();
        public IEnumerable<string> Tokens => SeenTokens.Keys;
        public Func<string, int?> Refuse { get; set; } = id => id == "get-custom-reward" ? 403 : null;
        public bool LosesEvents { get; set; }

        public static async Task<LocalTwitch> StartAsync()
        {
            var twitch = new LocalTwitch
            {
                Identity = await FakeIdentity.StartAsync(), Api = await HelixContractServer.StartAsync(), _eventSub = await FakeEventSub.StartAsync(), _irc = await FakeIrcServer.StartAsync("irc"),
            };
            twitch.Api.OnRequest = twitch.OnRequestAsync;
            return twitch;
        }

        public async Task<IReadOnlyList<LiveResult>> RunAsync()
        {
            var redirect = Identity.CreateRedirect();
            redirect.InnerHandler = new SocketsHttpHandler();
            using var http = new HttpClient(redirect);
            var runner = new LiveCheckRunner(http, new()
            {
                ClientId = FakeIdentity.ClientId, HelixAddress = Api.BaseAddress, EventSubEndpoint = _eventSub.WebSocketAddress, IrcEndpoint = _irc.Endpoint, ChatTimeout = TimeSpan.FromSeconds(3),
            }, line =>
            {
                Output.Enqueue(line);
                // The user follows the printed instruction in the browser.
                if (line.Contains("ABCDEFGH", StringComparison.Ordinal)) Identity.ApproveAllDevices();
            });
            _session = WelcomeAsync();
            _chat = ServeChatAsync();
            return await runner.RunAsync(_stop.Token).WaitAsync(TimeSpan.FromMinutes(1));
        }

        private async Task<FakeEventSubSession> WelcomeAsync()
        {
            var session = await _eventSub.NextSessionAsync();
            await session.WelcomeAsync();
            return session;
        }

        private async Task ServeChatAsync()
        {
            _peer = await _irc.NextPeerAsync();
            SeenTokens.TryAdd(await _peer.AcceptLoginAsync(FakeIdentity.Login), true);
            Assert.Equal($"JOIN #{FakeIdentity.Login}", await _peer.ReadAsync());
            await _peer.SendAsync($"@emote-only=0;room-id={FakeIdentity.UserId};slow=0 :tmi.twitch.tv ROOMSTATE #{FakeIdentity.Login}");
            var line = await _peer.ReadAsync();
            Assert.StartsWith($"PRIVMSG #{FakeIdentity.Login} :", line, StringComparison.Ordinal);
            // Twitch does not repeat a message on the IRC connection that sent it.
            await DeliverAsync(line[(line.IndexOf(':', StringComparison.Ordinal) + 1)..]);
        }

        private async Task<int?> OnRequestAsync(DocumentedEndpoint endpoint, string token, string body)
        {
            if (!Identity.IsValid(token)) return 401;
            SeenTokens.TryAdd(token, true);
            if (endpoint.Id == "create-eventsub-subscription" && body.Contains("channel.poll.", StringComparison.Ordinal)) return 403;
            if (Refuse(endpoint.Id) is { } refused) return refused;
            if (endpoint.Id != "send-chat-message") return null;
            var text = JsonDocument.Parse(body).RootElement.GetProperty("message").GetString()!;
            await DeliverAsync(text);
            await _peer!.SendAsync($"@badges=broadcaster/1;display-name={FakeIdentity.Login};id={Guid.NewGuid()};room-id={FakeIdentity.UserId};user-id={FakeIdentity.UserId} "
                + $":{FakeIdentity.Login}!{FakeIdentity.Login}@{FakeIdentity.Login}.tmi.twitch.tv PRIVMSG #{FakeIdentity.Login} :{text}");
            return null;
        }

        private async Task DeliverAsync(string text)
        {
            Messages.Enqueue(text);
            if (LosesEvents) return;
            var evt = JsonNode.Parse(EventSubFixtures.Examples.First(e => e.Definition.Type == "channel.chat.message").Json)!;
            evt["message"]!["text"] = text;
            await (await _session).NotifyAsync(new() { ["id"] = "1", ["type"] = "channel.chat.message", ["version"] = "1", ["status"] = "enabled", ["cost"] = 0, ["condition"] = new JsonObject(),
                ["transport"] = new JsonObject { ["method"] = "websocket" }, ["created_at"] = FakeEventSub.Timestamp() }, evt.ToJsonString());
        }

        public async ValueTask DisposeAsync()
        {
            await _stop.CancelAsync();
            await _chat;
            await _irc.DisposeAsync();
            await _eventSub.DisposeAsync();
            await Api.DisposeAsync();
            await Identity.DisposeAsync();
            _stop.Dispose();
        }
    }
}
