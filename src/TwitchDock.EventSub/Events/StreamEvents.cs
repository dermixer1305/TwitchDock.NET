namespace TwitchDock.EventSub.Events;

/// <summary>stream.online v1.</summary>
public sealed class StreamOnlineEvent
{
    /// <summary>The stream's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>live, playlist, watch_party, premiere or rerun; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>When the stream began.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>stream.offline v1.</summary>
public sealed class StreamOfflineEvent
{
    /// <summary>Documented by Twitch, but historically absent from delivered payloads; null when omitted.</summary>
    public string? Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
}
