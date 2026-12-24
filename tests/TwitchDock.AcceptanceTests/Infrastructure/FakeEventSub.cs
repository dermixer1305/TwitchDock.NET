using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;
using Microsoft.AspNetCore.Http;
using TwitchDock.Core;
using TwitchDock.Helix;

namespace TwitchDock.AcceptanceTests.Infrastructure;

/// <summary>A connected EventSub WebSocket session, seen from Twitch's side.</summary>
internal sealed class FakeEventSubSession(string id, string query, WebSocket socket)
{
    public string Id => id;
    /// <summary>The query of the connection URL, which tells a followed reconnect URL from a new connection.</summary>
    public string Query => query;
    public TaskCompletionSource Closed { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task WelcomeAsync(int keepaliveSeconds = 30) => SendAsync("session_welcome",
        new JsonObject { ["session"] = Session("connected", keepaliveSeconds, null) });

    public Task KeepaliveAsync() => SendAsync("session_keepalive", new JsonObject());

    public Task RequestReconnectAsync(Uri url) => SendAsync("session_reconnect", new JsonObject { ["session"] = Session("reconnecting", null, url.ToString()) });

    public Task NotifyAsync(JsonObject subscription, string eventJson, string? messageId = null)
        => SendAsync("notification", FakeEventSub.Payload(subscription, eventJson), subscription, messageId);

    public Task RevokeAsync(JsonObject subscription, string status)
    {
        var revoked = (JsonObject)subscription.DeepClone();
        revoked["status"] = status;
        return SendAsync("revocation", new JsonObject { ["subscription"] = revoked }, subscription);
    }

    /// <summary>Drops the TCP connection without a WebSocket close handshake.</summary>
    public void Abort() => socket.Abort();

    public Task CloseAsync(int code) => socket.CloseOutputAsync((WebSocketCloseStatus)code, "closed by the test", CancellationToken.None);

    private JsonObject Session(string status, int? keepaliveSeconds, string? url) => new()
    {
        ["id"] = id, ["status"] = status, ["connected_at"] = "2026-12-24T12:00:00.123456789Z", ["keepalive_timeout_seconds"] = keepaliveSeconds, ["reconnect_url"] = url,
    };

    private Task SendAsync(string type, JsonObject payload, JsonObject? subscription = null, string? messageId = null)
    {
        var metadata = new JsonObject
        {
            ["message_id"] = messageId ?? Guid.NewGuid().ToString(), ["message_type"] = type, ["message_timestamp"] = FakeEventSub.Timestamp(),
        };
        if (subscription is not null)
        {
            metadata["subscription_type"] = subscription["type"]!.DeepClone();
            metadata["subscription_version"] = subscription["version"]!.DeepClone();
        }
        var bytes = Encoding.UTF8.GetBytes(new JsonObject { ["metadata"] = metadata, ["payload"] = payload }.ToJsonString());
        return socket.SendAsync(bytes, WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None);
    }
}

/// <summary>Twitch's EventSub WebSocket server and the subscription endpoint on one local port.</summary>
internal sealed class FakeEventSub : IAsyncDisposable
{
    private readonly Channel<FakeEventSubSession> _sessions = Channel.CreateUnbounded<FakeEventSubSession>();
    private LocalServer _server = null!;

    public ConcurrentQueue<JsonObject> Subscriptions { get; } = new();
    public Uri WebSocketAddress => new UriBuilder(_server.Address) { Scheme = "ws", Path = "/ws" }.Uri;

    public static async Task<FakeEventSub> StartAsync()
    {
        var fake = new FakeEventSub();
        fake._server = await LocalServer.StartAsync(fake.HandleAsync);
        return fake;
    }

    public HelixClient CreateHelix(HttpClient http, AccessToken? token = null) => new(new TwitchHttpClient(http,
        new StaticAccessTokenProvider(token ?? new AccessToken("acceptance-token")),
        new TwitchHttpOptions { ClientId = HelixContractServer.ClientId, BaseAddress = new Uri(_server.Address, "helix/") }));

    public async Task<FakeEventSubSession> NextSessionAsync() => await _sessions.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(30));

    private async Task HandleAsync(HttpContext context)
    {
        if (context.WebSockets.IsWebSocketRequest)
        {
            using var socket = await context.WebSockets.AcceptWebSocketAsync();
            var session = new FakeEventSubSession(Guid.NewGuid().ToString("N"), context.Request.QueryString.Value ?? "", socket);
            _sessions.Writer.TryWrite(session);
            // Clients may not send anything; a completed read means that the connection ended.
            try { await socket.ReceiveAsync(new byte[128], context.RequestAborted); }
            catch (Exception ex) when (ex is WebSocketException or OperationCanceledException) { }
            session.Closed.TrySetResult();
            return;
        }
        using var body = await JsonDocument.ParseAsync(context.Request.Body);
        var subscription = JsonObject.Create(body.RootElement.Clone())!;
        subscription["id"] = Guid.NewGuid().ToString();
        subscription["status"] = "enabled";
        subscription["cost"] = 0;
        subscription["created_at"] = Timestamp();
        Subscriptions.Enqueue(subscription);
        context.Response.StatusCode = 202;
        await context.Response.WriteAsJsonAsync(new JsonObject
        {
            ["data"] = new JsonArray(subscription.DeepClone()), ["total"] = Subscriptions.Count, ["total_cost"] = 0, ["max_total_cost"] = 10,
        });
    }

    public static string Timestamp() => DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff'00Z'", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>The payload of a notification; batched types such as drop.entitlement.grant carry a list of events.</summary>
    public static JsonObject Payload(JsonObject subscription, string eventJson)
    {
        var evt = JsonNode.Parse(eventJson);
        return new() { ["subscription"] = subscription.DeepClone(), [evt is JsonArray ? "events" : "event"] = evt };
    }

    public ValueTask DisposeAsync() => _server.DisposeAsync();
}
