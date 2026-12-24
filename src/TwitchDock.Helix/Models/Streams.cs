using System.Text.Json.Serialization;

namespace TwitchDock.Helix.Models;

/// <summary>A streaming credential; do not log or publish StreamKey.</summary>
public sealed class StreamKeyResult
{
    /// <summary>The channel's stream key. Anyone who has it can stream to the channel.</summary>
    public required string StreamKey { get; init; }
    /// <summary>Returns a description in which credentials are redacted.</summary>
    public override string ToString() => "StreamKeyResult [redacted]";
}

/// <summary>Paging options for Get Followed Streams.</summary>
public sealed record GetFollowedStreamsRequest
{
    /// <summary>The user whose followed live streams to get; must match the token's user.</summary>
    public required string UserId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 100 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>Body of Create Stream Marker.</summary>
public sealed class CreateStreamMarkerRequest
{
    /// <summary>The live broadcaster whose stream to mark.</summary>
    public required string UserId { get; init; }
    /// <summary>A note that explains the marker, at most 140 characters.</summary>
    public string? Description { get; init; }
}

/// <summary>A stream marker that was created.</summary>
public sealed class CreatedStreamMarker
{
    /// <summary>The marker's ID.</summary>
    public required string Id { get; init; }
    /// <summary>When the marker was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>The marker's offset from the beginning of the stream, in seconds.</summary>
    public int PositionSeconds { get; init; }
    /// <summary>The note given to the marker; may be empty.</summary>
    public string Description { get; init => field = value ?? ""; } = "";
}

/// <summary>Filters for Get Stream Markers. Specify exactly one of <see cref="UserId"/> and <see cref="VideoId"/>.</summary>
public sealed record GetStreamMarkersRequest
{
    /// <summary>Returns the markers of this user's most recent video.</summary>
    public string? UserId { get; init; }
    /// <summary>Returns the markers of this video.</summary>
    public string? VideoId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor for going back to the previous page. Twitch no longer documents it.</summary>
    [Obsolete("Twitch no longer documents the before cursor for Get Stream Markers (removed from the reference in November 2026). Page forward with After. The SDK still forwards a value.")]
    public string? Before { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A user's videos with their markers.</summary>
public sealed class StreamMarkerGroup
{
    /// <summary>The user ID of the user who created the markers.</summary>
    public required string UserId { get; init; }
    /// <summary>The display name of the user who created the markers.</summary>
    public required string UserName { get; init; }
    /// <summary>The login name of the user who created the markers.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The videos that contain markers.</summary>
    public IReadOnlyList<VideoMarkers> Videos { get; init => field = value ?? []; } = [];
}

/// <summary>The markers of one video.</summary>
public sealed class VideoMarkers
{
    /// <summary>The video's ID.</summary>
    public required string VideoId { get; init; }
    /// <summary>The markers, ordered by their position in the video.</summary>
    public IReadOnlyList<StreamMarker> Markers { get; init => field = value ?? []; } = [];
}

/// <summary>A marker in a video.</summary>
public sealed class StreamMarker
{
    /// <summary>The marker's ID.</summary>
    public required string Id { get; init; }
    /// <summary>When the marker was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>The note given to the marker; may be empty.</summary>
    public string Description { get; init => field = value ?? ""; } = "";
    /// <summary>The marker's offset from the beginning of the stream, in seconds.</summary>
    public int PositionSeconds { get; init; }
    /// <summary>Opens the video in Twitch Highlighter. Twitch sends this field as <c>URL</c>.</summary>
    [JsonPropertyName("URL")] public required string Url { get; init; }
}

/// <summary>Filters for Get Streams. Without filters, Twitch returns all live streams, sorted by viewers.</summary>
public sealed record GetStreamsRequest
{
    /// <summary>Up to 100 user IDs to filter by.</summary>
    public IReadOnlyList<string> UserIds { get; init => field = value ?? []; } = [];
    /// <summary>Up to 100 login names to filter by.</summary>
    public IReadOnlyList<string> UserLogins { get; init => field = value ?? []; } = [];
    /// <summary>Up to 100 category IDs to filter by.</summary>
    public IReadOnlyList<string> GameIds { get; init => field = value ?? []; } = [];
    /// <summary>Up to 100 ISO 639-1 two-letter language codes to filter by, or <c>other</c>.</summary>
    public IReadOnlyList<string> Languages { get; init => field = value ?? []; } = [];
    /// <summary><c>all</c> (default) or <c>live</c>. Both return only live streams.</summary>
    public string? Type { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor for going back to the previous page, taken from <c>Pagination.Cursor</c>.</summary>
    public string? Before { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A live stream.</summary>
public sealed class TwitchStream
{
    /// <summary>The stream's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The streamed category; empty when none is set.</summary>
    public string GameId { get; init => field = value ?? ""; } = "";
    /// <summary>The name of the streamed category; empty when none is set.</summary>
    public string GameName { get; init => field = value ?? ""; } = "";
    /// <summary><c>live</c>, or an empty string when Twitch reports an error.</summary>
    public string Type { get; init => field = value ?? ""; } = "";
    /// <summary>The stream title; empty when none is set.</summary>
    public string Title { get; init => field = value ?? ""; } = "";
    /// <summary>The tags applied to the stream.</summary>
    public IReadOnlyList<string> Tags { get; init => field = value ?? []; } = [];
    /// <summary>How many users are watching.</summary>
    public long ViewerCount { get; init; }
    /// <summary>When the stream began.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>The ISO 639-1 two-letter code of the stream's language, or <c>other</c>.</summary>
    public string Language { get; init => field = value ?? ""; } = "";
    /// <summary>The URL template of a recent frame. Replace <c>{width}</c> and <c>{height}</c> with the wanted size.</summary>
    public string ThumbnailUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Deprecated by Twitch; use Tags.</summary>
    public IReadOnlyList<string> TagIds { get; init => field = value ?? []; } = [];
    /// <summary>Deprecated by Twitch; always false.</summary>
    public bool IsMature { get; init; }
}
