namespace TwitchDock.Helix.Models;

/// <summary>The search text and paging options for Search Categories.</summary>
public sealed record SearchCategoriesRequest
{
    /// <summary>Unencoded search text; the SDK handles URI encoding.</summary>
    public required string Query { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>The search text and paging options for Search Channels.</summary>
public sealed record SearchChannelsRequest
{
    /// <summary>Unencoded search text; the SDK handles URI encoding.</summary>
    public required string Query { get; init; }
    /// <summary>True returns only live channels and also searches their category names. Twitch defaults to false.</summary>
    public bool? LiveOnly { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A category that matches the search.</summary>
public sealed class CategorySearchResult
{
    /// <summary>The category's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The category's name.</summary>
    public required string Name { get; init; }
    /// <summary>The URL of the category's box art.</summary>
    public required string BoxArtUrl { get; init; }
}

/// <summary>A channel that matches the search.</summary>
public sealed class ChannelSearchResult
{
    /// <summary>The ISO 639-1 two-letter code of the broadcaster's language, or <c>other</c>.</summary>
    public required string BroadcasterLanguage { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string DisplayName { get; init; }
    /// <summary>The category the broadcaster is playing or last played.</summary>
    public required string GameId { get; init; }
    /// <summary>The name of the category.</summary>
    public required string GameName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string Id { get; init; }
    /// <summary>Whether the broadcaster is live.</summary>
    public bool IsLive { get; init; }
    /// <summary>Deprecated by Twitch; use Tags.</summary>
    public IReadOnlyList<string> TagIds { get; init => field = value ?? []; } = [];
    /// <summary>The tags applied to the channel.</summary>
    public IReadOnlyList<string> Tags { get; init => field = value ?? []; } = [];
    /// <summary>The URL of the broadcaster's profile image thumbnail.</summary>
    public required string ThumbnailUrl { get; init; }
    /// <summary>The stream title; empty when none is set.</summary>
    public required string Title { get; init; }
    /// <summary>RFC3339 timestamp or an empty string when the channel is offline.</summary>
    public required string StartedAt { get; init; }
}
