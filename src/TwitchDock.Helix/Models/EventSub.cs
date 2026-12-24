using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Extensible condition map; typed conditions for each subscription are tracked separately in coverage.</summary>
public sealed class CreateEventSubSubscriptionRequest
{
    /// <summary>The subscription type, for example <c>stream.online</c>.</summary>
    public required string Type { get; init; }
    /// <summary>The version of the subscription type, for example <c>1</c>.</summary>
    public required string Version { get; init; }
    /// <summary>The subscription's parameters, for example <c>broadcaster_user_id</c>. The subscription type defines the keys.</summary>
    public required IReadOnlyDictionary<string, string> Condition { get; init; }
    /// <summary>Where Twitch sends the notifications.</summary>
    public required EventSubTransportRequest Transport { get; init; }
    /// <summary>Required (true) for batched subscription types such as drop.entitlement.grant; omitted when null.</summary>
    public bool? IsBatchingEnabled { get; init; }
}

/// <summary>Only the fields belonging to the selected method may be supplied.</summary>
public sealed class EventSubTransportRequest
{
    /// <summary><c>webhook</c>, <c>websocket</c> or <c>conduit</c>.</summary>
    public required string Method { get; init; }
    /// <summary>The HTTPS callback URL on port 443. Webhooks only.</summary>
    public string? Callback { get; init; }
    /// <summary>The secret Twitch signs notifications with: 10 to 100 ASCII characters. Webhooks only.</summary>
    public string? Secret { get; init; }
    /// <summary>The session ID from the WebSocket welcome message. WebSockets only.</summary>
    public string? SessionId { get; init; }
    /// <summary>The conduit that receives the notifications. Conduits only.</summary>
    public string? ConduitId { get; init; }
    /// <summary>Returns a description in which credentials are redacted.</summary>
    public override string ToString() => $"EventSubTransportRequest ({Method}) [secret redacted]";
}

/// <summary>Where Twitch sends a subscription's notifications.</summary>
public sealed class EventSubTransport
{
    /// <summary><c>webhook</c>, <c>websocket</c> or <c>conduit</c>.</summary>
    public required string Method { get; init; }
    /// <summary>The callback URL of a webhook; otherwise null.</summary>
    public string? Callback { get; init; }
    /// <summary>The WebSocket session ID; otherwise null.</summary>
    public string? SessionId { get; init; }
    /// <summary>The conduit's ID; otherwise null.</summary>
    public string? ConduitId { get; init; }
    /// <summary>When the WebSocket connected; otherwise null.</summary>
    public DateTimeOffset? ConnectedAt { get; init; }
    /// <summary>When the WebSocket disconnected; otherwise null.</summary>
    public DateTimeOffset? DisconnectedAt { get; init; }
}

/// <summary>An EventSub subscription of this client ID.</summary>
public sealed class EventSubSubscription
{
    /// <summary>The subscription's ID.</summary>
    public required string Id { get; init; }
    /// <summary>
    /// The subscription's status, for example <c>enabled</c> or <c>webhook_callback_verification_pending</c>. Only enabled subscriptions deliver
    /// events.
    /// </summary>
    public required string Status { get; init; }
    /// <summary>The subscription type, for example <c>stream.online</c>.</summary>
    public required string Type { get; init; }
    /// <summary>The version of the subscription type.</summary>
    public required string Version { get; init; }
    /// <summary>The subscription's parameters.</summary>
    public IReadOnlyDictionary<string, string> Condition { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
    /// <summary>When the subscription was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>Where Twitch sends the notifications.</summary>
    public required EventSubTransport Transport { get; init; }
    /// <summary>How much the subscription counts against the cost limit.</summary>
    public int Cost { get; init; }
    /// <summary>True when notifications are batched (drop.entitlement.grant); Twitch includes the field only when it is true.</summary>
    public bool IsBatchingEnabled { get; init; }
}

/// <summary>A list of EventSub subscriptions with the client's current usage and limits.</summary>
public sealed class EventSubSubscriptionsResponse
{
    /// <summary>The subscriptions on this page.</summary>
    public IReadOnlyList<EventSubSubscription> Data { get; init => field = value ?? []; } = [];
    /// <summary>The number of subscriptions that were created. With a user token, only that user's WebSocket subscriptions count.</summary>
    public int Total { get; init; }
    /// <summary>The sum of the costs of all subscriptions.</summary>
    public int TotalCost { get; init; }
    /// <summary>The highest total cost Twitch allows.</summary>
    public int MaxTotalCost { get; init; }
    /// <summary>The cursor of the next page; null or without a cursor on the last page.</summary>
    public Pagination? Pagination { get; init; }
}

/// <summary>Filters for Get EventSub Subscriptions. Twitch accepts at most one filter per request.</summary>
public sealed record GetEventSubSubscriptionsRequest
{
    /// <summary>Returns subscriptions with this status, for example <c>enabled</c>.</summary>
    public string? Status { get; init; }
    /// <summary>Returns subscriptions of this type, for example <c>stream.online</c>.</summary>
    public string? Type { get; init; }
    /// <summary>Returns subscriptions whose condition contains this user ID.</summary>
    public string? UserId { get; init; }
    /// <summary>Returns the subscription with this ID, or nothing when it does not exist.</summary>
    public string? SubscriptionId { get; init; }
    /// <summary>Returns subscriptions of this conduit.</summary>
    public string? ConduitId { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}
