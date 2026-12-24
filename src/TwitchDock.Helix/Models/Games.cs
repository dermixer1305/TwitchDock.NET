namespace TwitchDock.Helix.Models;

/// <summary>The categories or games to get, by ID, name or IGDB ID: at most 100 in total and at least one.</summary>
public sealed record GetGamesRequest
{
    /// <summary>Twitch category IDs.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>Category names; they must match exactly.</summary>
    public IReadOnlyList<string> Names { get; init => field = value ?? []; } = [];
    /// <summary>IGDB game IDs.</summary>
    public IReadOnlyList<string> IgdbIds { get; init => field = value ?? []; } = [];
}

/// <summary>Paging options for Get Top Games.</summary>
public sealed record GetTopGamesRequest
{
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>The cursor for going back to the previous page. Twitch no longer documents it.</summary>
    [Obsolete("Twitch no longer documents the before cursor for Get Top Games (removed from the reference in November 2026). Page forward with After. The SDK still forwards a value.")]
    public string? Before { get; init; }
}

/// <summary>A category or game on Twitch.</summary>
public sealed class TwitchGame
{
    /// <summary>The category's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The category's name.</summary>
    public required string Name { get; init; }
    /// <summary>The URL template of the box art. Replace <c>{width}x{height}</c> with the wanted size.</summary>
    public required string BoxArtUrl { get; init; }
    /// <summary>The IGDB ID; empty when Twitch does not know it.</summary>
    public required string IgdbId { get; init; }
}
