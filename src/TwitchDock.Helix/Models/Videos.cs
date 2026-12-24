namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Videos. Specify exactly one of <see cref="Ids"/>, <see cref="UserId"/> and <see cref="GameId"/>.</summary>
public sealed record GetVideosRequest
{
    /// <summary>Up to 100 video IDs. Can't be combined with the other filters or paging.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>Returns the videos of this user.</summary>
    public string? UserId { get; init; }
    /// <summary>Returns up to 500 videos of this category.</summary>
    public string? GameId { get; init; }
    /// <summary>One language code, or several separated by commas (for example <c>de,en</c>). Requires GameId or UserId.</summary>
    public string? Language { get; init; }
    /// <summary>When the videos were created: <c>all</c> (default), <c>day</c>, <c>week</c> or <c>month</c>.</summary>
    public string? Period { get; init; }
    /// <summary><c>time</c> (default, newest first), <c>trending</c> or <c>views</c>.</summary>
    public string? Sort { get; init; }
    /// <summary><c>all</c> (default), <c>archive</c>, <c>highlight</c> or <c>upload</c>.</summary>
    public string? Type { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>The cursor for going back to the previous page, taken from <c>Pagination.Cursor</c>.</summary>
    public string? Before { get; init; }
}

/// <summary>A video on demand, highlight or upload.</summary>
public sealed class TwitchVideo
{
    /// <summary>The video's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The stream the video came from; null unless the type is <c>archive</c>.</summary>
    public string? StreamId { get; init; }
    /// <summary>The user ID of the broadcaster who owns the video.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the broadcaster who owns the video.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the broadcaster who owns the video.</summary>
    public required string UserName { get; init; }
    /// <summary>The video's title.</summary>
    public required string Title { get; init; }
    /// <summary>The video's description.</summary>
    public required string Description { get; init; }
    /// <summary>When the video was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>Null when the video was not published.</summary>
    public DateTimeOffset? PublishedAt { get; init; }
    /// <summary>The video's URL.</summary>
    public required string Url { get; init; }
    /// <summary>The URL template of the thumbnail. Replace <c>%{width}</c> and <c>%{height}</c> with the wanted size.</summary>
    public required string ThumbnailUrl { get; init; }
    /// <summary>The visibility, always <c>public</c>.</summary>
    public required string Viewable { get; init; }
    /// <summary>How often the video was watched.</summary>
    public long ViewCount { get; init; }
    /// <summary>The ISO 639-1 two-letter code of the broadcast language, or <c>other</c>.</summary>
    public required string Language { get; init; }
    /// <summary><c>archive</c>, <c>highlight</c> or <c>upload</c>; ID queries can also return <c>past_premiere</c> or <c>premiere_upload</c>.</summary>
    public required string Type { get; init; }
    /// <summary>Twitch duration text in hours, minutes and seconds without leading zero units, for example 3m21s or 1h0m5s.</summary>
    public required string Duration { get; init; }
    /// <summary>Always null with an app access token.</summary>
    public IReadOnlyList<MutedVideoSegment>? MutedSegments { get; init; }
}

/// <summary>A part of a video that Twitch Audio Recognition muted.</summary>
public sealed class MutedVideoSegment
{
    /// <summary>The length of the muted part in seconds.</summary>
    public int Duration { get; init; }
    /// <summary>Where the muted part begins, in seconds from the start of the video.</summary>
    public int Offset { get; init; }
}
