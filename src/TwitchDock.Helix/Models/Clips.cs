namespace TwitchDock.Helix.Models;

/// <summary>Parameters of Create Clip. The broadcaster must be live.</summary>
public sealed class CreateClipRequest
{
    /// <summary>The channel whose stream to clip.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The clip's title.</summary>
    public string? Title { get; init; }
    /// <summary>The clip's length in seconds: 5 to 60 in steps of 0.1. Twitch uses 30 when null.</summary>
    public decimal? Duration { get; init; }
}

/// <summary>Parameters of Create Clip From VOD.</summary>
public sealed class CreateClipFromVodRequest
{
    /// <summary>An editor of the channel, or the broadcaster; must match the token's user.</summary>
    public required string EditorId { get; init; }
    /// <summary>The channel the VOD belongs to.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The VOD to clip.</summary>
    public required string VodId { get; init; }
    /// <summary>Offset where the new clip ends, unlike TwitchClip.VodOffset, which indicates where a clip starts.</summary>
    public required int VodOffset { get; init; }
    /// <summary>The clip's length in seconds: 5 to 60 in steps of 0.1. Twitch uses 30 when null.</summary>
    public decimal? Duration { get; init; }
    /// <summary>The clip's title.</summary>
    public required string Title { get; init; }
}

/// <summary>A clip that Twitch started to create. Creation is asynchronous: call Get Clips to find out whether it succeeded.</summary>
public sealed class CreatedClip
{
    /// <summary>The new clip's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The URL where the title and the published part can be edited; valid for up to 24 hours or until the clip is published.</summary>
    public required string EditUrl { get; init; }
}

/// <summary>Filters for Get Clips. Specify exactly one of <see cref="BroadcasterId"/>, <see cref="GameId"/> and <see cref="Ids"/>.</summary>
public sealed record GetClipsRequest
{
    /// <summary>Returns clips from this broadcaster's streams.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>Returns clips from streams of this category.</summary>
    public string? GameId { get; init; }
    /// <summary>Up to 100 clip IDs. Twitch ignores duplicates, unknown IDs and all other filters.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>Returns only clips created after this time, truncated to the minute.</summary>
    public DateTimeOffset? StartedAt { get; init; }
    /// <summary>Returns only clips created before this time; requires <see cref="StartedAt"/>. Null means one week after the start.</summary>
    public DateTimeOffset? EndedAt { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor for going back to the previous page. Twitch no longer documents it.</summary>
    [Obsolete("Twitch no longer documents the before cursor for Get Clips (removed from the reference in November 2026). Page forward with After. The SDK still forwards a value.")]
    public string? Before { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>True returns only featured clips, false only clips that aren't featured, null all clips.</summary>
    public bool? IsFeatured { get; init; }
}

/// <summary>A clip captured from a stream.</summary>
public sealed class TwitchClip
{
    /// <summary>The clip's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The clip's URL.</summary>
    public required string Url { get; init; }
    /// <summary>The URL for embedding the clip in an iframe.</summary>
    public required string EmbedUrl { get; init; }
    /// <summary>The user ID of the broadcaster from whose stream the clip was captured.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The display name of the broadcaster from whose stream the clip was captured.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The user ID of the clip's creator.</summary>
    public required string CreatorId { get; init; }
    /// <summary>The display name of the clip's creator.</summary>
    public required string CreatorName { get; init; }
    /// <summary>The video the clip came from; empty when the video is not available.</summary>
    public required string VideoId { get; init; }
    /// <summary>The category that was streamed when the clip was created.</summary>
    public required string GameId { get; init; }
    /// <summary>The ISO 639-1 two-letter code of the broadcast language, or <c>other</c>.</summary>
    public required string Language { get; init; }
    /// <summary>The clip's title.</summary>
    public required string Title { get; init; }
    /// <summary>How often the clip was viewed.</summary>
    public long ViewCount { get; init; }
    /// <summary>When the clip was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>The URL of the clip's thumbnail image.</summary>
    public required string ThumbnailUrl { get; init; }
    /// <summary>The clip's length in seconds, with a precision of 0.1.</summary>
    public decimal Duration { get; init; }
    /// <summary>The offset in seconds at which the clip starts in the video; null when the video is not or not yet available.</summary>
    public int? VodOffset { get; init; }
    /// <summary>Whether the clip is featured.</summary>
    public bool IsFeatured { get; init; }
}

/// <summary>Parameters of Get Clips Download.</summary>
public sealed class GetClipsDownloadRequest
{
    /// <summary>An editor of the channel, or the broadcaster; must match the token's user.</summary>
    public required string EditorId { get; init; }
    /// <summary>The channel the clips belong to.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The 1 to 10 clips to download.</summary>
    public required IReadOnlyList<string> ClipIds { get; init; }
}

/// <summary>The download URLs of a clip.</summary>
public sealed class ClipDownload
{
    /// <summary>The clip's ID.</summary>
    public required string ClipId { get; init; }
    /// <summary>The URL of the landscape version; null when it is not available.</summary>
    public string? LandscapeDownloadUrl { get; init; }
    /// <summary>The URL of the portrait version; null when it is not available.</summary>
    public string? PortraitDownloadUrl { get; init; }
}
