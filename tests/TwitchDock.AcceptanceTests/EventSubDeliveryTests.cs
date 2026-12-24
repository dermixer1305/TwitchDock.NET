using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.Core;
using TwitchDock.EventSub;
using TwitchDock.Helix;

namespace TwitchDock.AcceptanceTests;

/// <summary>Subscribes to and receives every EventSub type over a real WebSocket and over signed HTTP webhooks.</summary>
public sealed class EventSubDeliveryTests
{
    private const string Secret = "acceptance-secret";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    [Fact]
    public void EveryTypeHasAnExampleAndASubscriptionFactory()
    {
        var types = EventSubEvents.All.Select(d => d.ToString()!).ToHashSet();
        Assert.Empty(types.Except(EventSubFixtures.Examples.Select(e => e.Definition.ToString()!)));
        Assert.Equal(types.Order(), EventSubFixtures.Subscriptions.Select(s => s.Subscription.ToString()).Distinct().Order());
    }

    [Fact]
    public async Task EveryTypeIsDeliveredOverWebSocket()
    {
        await using var twitch = await FakeEventSub.StartAsync();
        using var http = new HttpClient();
        var helix = twitch.CreateHelix(http);
        var received = new ConcurrentDictionary<string, object>();
        var router = new EventSubEventRouter().OnEveryEvent((_, evt, subscription) => { received[subscription.Id] = evt; return Task.CompletedTask; });
        var subscriptions = EventSubFixtures.Subscriptions.Where(s => s.Subscription.Transports.HasFlag(EventSubTransports.WebSocket)).Select(s => s.Subscription).ToArray();
        var subscribed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var stop = new CancellationTokenSource();
        var run = new EventSubWebSocketClient(endpoint: twitch.WebSocketAddress).RunAsync(async (session, resubscribe, ct) =>
        {
            Assert.True(resubscribe);
            foreach (var subscription in subscriptions) await helix.SubscribeWebSocketAsync(subscription, session.Id, ct);
            subscribed.SetResult();
        }, (message, ct) => router.DispatchAsync(message, ct), stop.Token);

        var session = await twitch.NextSessionAsync();
        await session.WelcomeAsync();
        await await Task.WhenAny(subscribed.Task, run).WaitAsync(Timeout);
        Assert.All(twitch.Subscriptions, s => Assert.Equal(session.Id, (string?)s["transport"]!["session_id"]));

        // Each example is one notification of its own subscription.
        var sent = new List<(EventExample Example, string Id)>();
        foreach (var example in EventSubFixtures.Examples)
        {
            var subscription = twitch.Subscriptions.FirstOrDefault(s => $"{s["type"]}@{s["version"]}" == example.Definition.ToString());
            if (subscription is null) continue;
            subscription = (JsonObject)subscription.DeepClone();
            subscription["id"] = example.Name;
            await session.NotifyAsync(subscription, example.Json);
            sent.Add((example, example.Name));
        }
        Assert.Equal(subscriptions.Select(s => s.ToString()).Distinct().Order(), sent.Select(s => s.Example.Definition.ToString()!).Distinct().Order());
        await WaitUntilAsync(() => received.Count == sent.Count, run);
        await StopAsync(run, stop);

        var problems = new List<string>();
        foreach (var (example, id) in sent) EventSubFixtures.Compare(example, received[id], problems);
        Assert.Empty(problems);
    }

    [Fact]
    public async Task EveryTypeIsDeliveredOverSignedWebhooks()
    {
        await using var twitch = await FakeEventSub.StartAsync();
        using var http = new HttpClient();
        // Twitch requires an app token for webhooks.
        var helix = twitch.CreateHelix(http, new AccessToken("app-token", kind: TwitchTokenKind.App));
        var received = new ConcurrentDictionary<string, object>();
        await using var host = await WebhookHostAsync(new EventSubEventRouter()
            .OnEveryEvent((_, evt, subscription) => { received[subscription.Id] = evt; return Task.CompletedTask; }));
        var problems = new List<string>();
        foreach (var (_, spec) in EventSubFixtures.Subscriptions.DistinctBy(s => s.Subscription.ToString()))
        {
            var created = await helix.CreateEventSubSubscriptionAsync(spec, new() { Method = "webhook", Callback = "https://example.com/eventsub", Secret = Secret });
            Assert.Equal(spec.Type, created.Data.Single().Type);
            var subscription = twitch.Subscriptions.Last();
            foreach (var example in EventSubFixtures.Examples.Where(e => e.Definition.ToString() == spec.ToString()))
            {
                using var response = await http.SendAsync(Delivery(host, "notification", FakeEventSub.Payload(subscription, example.Json).ToJsonString()));
                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
                EventSubFixtures.Compare(example, received[(string)subscription["id"]!], problems);
            }
        }
        Assert.Empty(problems);
        Assert.Equal(EventSubEvents.All.Count, received.Count);
    }

    [Fact]
    public async Task WebhooksAnswerChallengesAndRejectForgedOrRepeatedDeliveries()
    {
        var handled = 0;
        var revoked = new List<string>();
        await using var host = await WebhookHostAsync(new EventSubEventRouter()
            .On(EventSubEvents.StreamOnlineV1, (_, _, _) => { handled++; return Task.CompletedTask; })
            .OnRevocation((subscription, _) => { revoked.Add(subscription.Status); return Task.CompletedTask; }));
        using var http = new HttpClient();
        var subscription = Subscription("stream.online", "1");
        var example = EventSubFixtures.Examples.Single(e => e.Name == "stream.online@1").Json;
        var notification = FakeEventSub.Payload(subscription, example).ToJsonString();

        using var verification = await http.SendAsync(Delivery(host, "webhook_callback_verification",
            new JsonObject { ["challenge"] = "pogchamp-kappa-360noscope-vohiyo", ["subscription"] = subscription.DeepClone() }.ToJsonString()));
        Assert.Equal(HttpStatusCode.OK, verification.StatusCode);
        Assert.Equal("text/plain", verification.Content.Headers.ContentType!.MediaType);
        Assert.Equal("pogchamp-kappa-360noscope-vohiyo", await verification.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.NoContent, await StatusAsync(Delivery(host, "notification", notification, "message-1")));
        Assert.Equal(HttpStatusCode.NoContent, await StatusAsync(Delivery(host, "notification", notification, "message-1")));
        Assert.Equal(1, handled);

        Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(Delivery(host, "notification", notification, secret: "another-secret")));
        Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(Delivery(host, "notification", notification, sentAt: DateTimeOffset.UtcNow.AddMinutes(-11))));
        var tampered = Delivery(host, "notification", notification);
        tampered.Content = new StringContent(notification.Replace("enabled", "Enabled", StringComparison.Ordinal), Encoding.UTF8, "application/json");
        Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(tampered));
        Assert.Equal(1, handled);

        var withdrawn = Subscription("stream.online", "1");
        withdrawn["status"] = "authorization_revoked";
        Assert.Equal(HttpStatusCode.NoContent, await StatusAsync(Delivery(host, "revocation", new JsonObject { ["subscription"] = withdrawn }.ToJsonString())));
        Assert.Equal(["authorization_revoked"], revoked);

        async Task<HttpStatusCode> StatusAsync(HttpRequestMessage request)
        {
            using (request)
            using (var response = await http.SendAsync(request)) return response.StatusCode;
        }
    }

    [Fact]
    public async Task ReconnectRequestsMoveTheSessionWithoutLosingOrRepeatingEvents()
    {
        await using var twitch = await FakeEventSub.StartAsync();
        var sessions = new ConcurrentQueue<(string Id, bool Resubscribe)>();
        var received = new ConcurrentQueue<string>();
        using var stop = new CancellationTokenSource();
        var run = new EventSubWebSocketClient(endpoint: twitch.WebSocketAddress).RunAsync(
            (session, resubscribe, _) => { sessions.Enqueue((session.Id, resubscribe)); return Task.CompletedTask; },
            (message, _) => { received.Enqueue(message.Metadata.MessageId); return Task.CompletedTask; }, stop.Token);
        var subscription = Subscription("stream.online", "1");
        var example = EventSubFixtures.Examples.Single(e => e.Name == "stream.online@1").Json;

        var first = await twitch.NextSessionAsync();
        await first.WelcomeAsync();
        await first.NotifyAsync(subscription, example, "1");
        await first.RequestReconnectAsync(new Uri(twitch.WebSocketAddress, "?resume=1"));
        var second = await twitch.NextSessionAsync();
        Assert.Equal("?resume=1", second.Query);
        // Twitch keeps sending on the old connection until the new one has been welcomed.
        await first.NotifyAsync(subscription, example, "2");
        await WaitUntilAsync(() => received.Count == 2, run);
        await second.WelcomeAsync();
        await second.NotifyAsync(subscription, example, "2");
        await second.NotifyAsync(subscription, example, "3");
        await WaitUntilAsync(() => received.Count >= 3, run);
        await first.Closed.Task.WaitAsync(Timeout);
        await StopAsync(run, stop);

        Assert.Equal(["1", "2", "3"], received);
        Assert.Equal([(first.Id, true), (second.Id, false)], sessions);
    }

    [Fact]
    public async Task LostConnectionsStartANewSessionThatAsksForSubscriptionsAgain()
    {
        await using var twitch = await FakeEventSub.StartAsync();
        var sessions = new ConcurrentQueue<bool>();
        using var stop = new CancellationTokenSource();
        var revoked = new ConcurrentQueue<string>();
        var router = new EventSubEventRouter().OnRevocation((subscription, _) => { revoked.Enqueue(subscription.Status); return Task.CompletedTask; });
        var run = new EventSubWebSocketClient(endpoint: twitch.WebSocketAddress).RunAsync(
            (_, resubscribe, _) => { sessions.Enqueue(resubscribe); return Task.CompletedTask; }, (message, ct) => router.DispatchAsync(message, ct), stop.Token);

        var dropped = await twitch.NextSessionAsync();
        await dropped.WelcomeAsync();
        await WaitUntilAsync(() => sessions.Count == 1, run);
        dropped.Abort();

        var closed = await twitch.NextSessionAsync();
        await closed.WelcomeAsync();
        await WaitUntilAsync(() => sessions.Count == 2, run);
        await closed.CloseAsync(4000); // Twitch: internal server error

        // This session goes silent: one second of keepalive plus the client's grace period.
        var silent = await twitch.NextSessionAsync();
        await silent.WelcomeAsync(keepaliveSeconds: 1);

        var healthy = await twitch.NextSessionAsync();
        await healthy.WelcomeAsync();
        await healthy.KeepaliveAsync();
        await healthy.RevokeAsync(Subscription("channel.follow", "2"), "user_removed");
        await WaitUntilAsync(() => !revoked.IsEmpty, run);
        await StopAsync(run, stop);
        Assert.Equal([true, true, true, true], sessions);
        Assert.Equal(["user_removed"], revoked);
    }

    private static JsonObject Subscription(string type, string version) => new()
    {
        ["id"] = Guid.NewGuid().ToString(), ["status"] = "enabled", ["type"] = type, ["version"] = version, ["cost"] = 0, ["created_at"] = FakeEventSub.Timestamp(),
        ["condition"] = new JsonObject { ["broadcaster_user_id"] = "1" }, ["transport"] = new JsonObject { ["method"] = "webhook", ["callback"] = "https://example.com/eventsub" },
    };

    /// <summary>The minimal ASP.NET Core receiver from the documentation.</summary>
    private static Task<LocalServer> WebhookHostAsync(EventSubEventRouter router)
    {
        var handler = new EventSubWebhookHandler(new EventSubWebhookVerifier(Secret), router);
        return LocalServer.StartAsync(async context =>
        {
            using var body = new MemoryStream();
            await context.Request.Body.CopyToAsync(body);
            var result = await handler.HandleAsync(EventSubWebhookRequest.FromHeaders(name => context.Request.Headers[name].ToString(), body.ToArray()), context.RequestAborted);
            context.Response.StatusCode = result.StatusCode;
            if (result.ContentType is not null) context.Response.ContentType = result.ContentType;
            if (result.Body is not null) await context.Response.WriteAsync(result.Body);
        });
    }

    /// <summary>Signs a delivery the way Twitch documents it: HMAC-SHA256 over message ID, timestamp and raw body.</summary>
    private static HttpRequestMessage Delivery(LocalServer host, string messageType, string body, string? messageId = null, string secret = Secret, DateTimeOffset? sentAt = null)
    {
        messageId ??= Guid.NewGuid().ToString();
        var timestamp = sentAt?.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture) ?? FakeEventSub.Timestamp();
        var signature = HMACSHA256.HashData(Encoding.ASCII.GetBytes(secret), Encoding.UTF8.GetBytes(messageId + timestamp + body));
        var request = new HttpRequestMessage(HttpMethod.Post, host.Address) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add("Twitch-Eventsub-Message-Id", messageId);
        request.Headers.Add("Twitch-Eventsub-Message-Type", messageType);
        request.Headers.Add("Twitch-Eventsub-Message-Timestamp", timestamp);
        request.Headers.Add("Twitch-Eventsub-Message-Signature", "sha256=" + Convert.ToHexString(signature).ToLowerInvariant());
        return request;
    }

    /// <summary>Waits for a condition, but fails at once when the client under test stops.</summary>
    internal static async Task WaitUntilAsync(Func<bool> condition, Task client)
    {
        var deadline = DateTime.UtcNow + Timeout;
        while (!condition())
        {
            if (client.IsCompleted) await client;
            Assert.True(DateTime.UtcNow < deadline, "The expected messages did not arrive.");
            await Task.Delay(10);
        }
    }

    internal static async Task StopAsync(Task client, CancellationTokenSource stop)
    {
        stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.WaitAsync(Timeout));
    }
}
