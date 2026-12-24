namespace TwitchDock.Helix.Models;

/// <summary>An EventSub conduit: one subscription target whose events Twitch distributes over its shards.</summary>
public sealed class Conduit
{
    /// <summary>The conduit's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The number of shards in the conduit.</summary>
    public int ShardCount { get; init; }
}

/// <summary>Body of Create Conduits.</summary>
public sealed class CreateConduitRequest
{
    /// <summary>The number of shards: 1 to 20,000.</summary>
    public required int ShardCount { get; init; }
}

/// <summary>Body of Update Conduits.</summary>
public sealed class UpdateConduitRequest
{
    /// <summary>The conduit to change.</summary>
    public required string Id { get; init; }
    /// <summary>The new number of shards: 1 to 20,000.</summary>
    public required int ShardCount { get; init; }
}

/// <summary>Filters for Get Conduit Shards.</summary>
public sealed record GetConduitShardsRequest
{
    /// <summary>The conduit whose shards to get.</summary>
    public required string ConduitId { get; init; }
    /// <summary>Returns only shards with this status, for example <c>enabled</c>.</summary>
    public string? Status { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A shard of a conduit: one webhook or WebSocket that receives a part of the conduit's events.</summary>
public sealed class ConduitShard
{
    /// <summary>The shard's ID.</summary>
    public required string Id { get; init; }
    /// <summary>
    /// The shard's status, for example <c>enabled</c> or <c>webhook_callback_verification_pending</c>. Only enabled shards receive events.
    /// </summary>
    public required string Status { get; init; }
    /// <summary>How Twitch delivers events to the shard.</summary>
    public required ConduitShardTransport Transport { get; init; }
}

/// <summary>The transport assigned to a conduit shard.</summary>
public sealed class ConduitShardTransport
{
    /// <summary><c>webhook</c> or <c>websocket</c>.</summary>
    public required string Method { get; init; }
    /// <summary>The callback URL of a webhook shard; otherwise null.</summary>
    public string? Callback { get; init; }
    /// <summary>The WebSocket session ID of a WebSocket shard; otherwise null.</summary>
    public string? SessionId { get; init; }
    /// <summary>When the WebSocket connected; null for webhooks.</summary>
    public DateTimeOffset? ConnectedAt { get; init; }
    /// <summary>When the WebSocket disconnected; null for webhooks and connected sockets.</summary>
    public DateTimeOffset? DisconnectedAt { get; init; }
}

/// <summary>Body of Update Conduit Shards.</summary>
public sealed class UpdateConduitShardsRequest
{
    /// <summary>The conduit whose shards to update.</summary>
    public required string ConduitId { get; init; }
    /// <summary>The shards to update with their new transports.</summary>
    public required IReadOnlyList<ConduitShardUpdate> Shards { get; init; }
}

/// <summary>Assigns a transport to one shard.</summary>
public sealed class ConduitShardUpdate
{
    /// <summary>Zero-based shard identifier. Twitch validates it against the current shard count.</summary>
    public required string Id { get; init; }
    /// <summary>The transport that receives the shard's events.</summary>
    public required ConduitShardTransportRequest Transport { get; init; }
}

/// <summary>The transport to assign to a conduit shard.</summary>
public sealed class ConduitShardTransportRequest
{
    /// <summary>webhook or websocket; optional according to the shard-update contract.</summary>
    public string? Method { get; init; }
    /// <summary>The HTTPS callback URL on port 443. Webhooks only.</summary>
    public string? Callback { get; init; }
    /// <summary>The secret Twitch signs notifications with: 10 to 100 ASCII characters. Webhooks only.</summary>
    public string? Secret { get; init; }
    /// <summary>The session ID from the WebSocket welcome message. WebSockets only.</summary>
    public string? SessionId { get; init; }
    /// <summary>Returns a description in which credentials are redacted.</summary>
    public override string ToString() => $"ConduitShardTransportRequest {{ Method = {Method}, Secret = [REDACTED] }}";
}

/// <summary>HTTP 202 may contain both successful updates and individual shard errors. Always inspect Errors.</summary>
public sealed class UpdateConduitShardsResponse
{
    /// <summary>The shards that were updated.</summary>
    public IReadOnlyList<ConduitShard> Data { get; init => field = value ?? []; } = [];
    /// <summary>The shards that could not be updated.</summary>
    public IReadOnlyList<ConduitShardError> Errors { get; init => field = value ?? []; } = [];
}

/// <summary>Why one shard could not be updated.</summary>
public sealed class ConduitShardError
{
    /// <summary>The shard's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The human-readable error.</summary>
    public required string Message { get; init; }
    /// <summary>The machine-readable error code, for example <c>invalid_parameter</c>.</summary>
    public required string Code { get; init; }
}
