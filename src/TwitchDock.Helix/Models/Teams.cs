namespace TwitchDock.Helix.Models;

/// <summary>The team to get. Specify exactly one of <see cref="Name"/> and <see cref="Id"/>.</summary>
public sealed class GetTeamsRequest
{
    /// <summary>The team's name.</summary>
    public string? Name { get; init; }
    /// <summary>The team's ID.</summary>
    public string? Id { get; init; }
}

/// <summary>A team the broadcaster belongs to.</summary>
public sealed class ChannelTeam
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The URL of the team's background image; null when none is set.</summary>
    public string? BackgroundImageUrl { get; init; }
    /// <summary>The URL of the team's banner; null when none is set.</summary>
    public string? Banner { get; init; }
    /// <summary>When the team was created; null when Twitch does not report it.</summary>
    public DateTimeOffset? CreatedAt { get; init; }
    /// <summary>When the team was last updated; null when Twitch does not report it.</summary>
    public DateTimeOffset? UpdatedAt { get; init; }
    /// <summary>The team's description. It may contain Markdown, HTML and line breaks.</summary>
    public required string Info { get; init; }
    /// <summary>The URL of the team logo's thumbnail; null when no logo is set.</summary>
    public string? ThumbnailUrl { get; init; }
    /// <summary>The team's name.</summary>
    public required string TeamName { get; init; }
    /// <summary>The team's display name.</summary>
    public required string TeamDisplayName { get; init; }
    /// <summary>The team's ID.</summary>
    public required string Id { get; init; }
}

/// <summary>A Twitch team with its members.</summary>
public sealed class TwitchTeam
{
    /// <summary>The team's members.</summary>
    public IReadOnlyList<TeamMember> Users { get; init => field = value ?? []; } = [];
    /// <summary>The URL of the team's background image; null when none is set.</summary>
    public string? BackgroundImageUrl { get; init; }
    /// <summary>The URL of the team's banner; null when none is set.</summary>
    public string? Banner { get; init; }
    /// <summary>When the team was created; null when Twitch does not report it.</summary>
    public DateTimeOffset? CreatedAt { get; init; }
    /// <summary>When the team was last updated; null when Twitch does not report it.</summary>
    public DateTimeOffset? UpdatedAt { get; init; }
    /// <summary>The team's description. It may contain Markdown, HTML and line breaks.</summary>
    public required string Info { get; init; }
    /// <summary>The URL of the team logo's thumbnail; null when no logo is set.</summary>
    public string? ThumbnailUrl { get; init; }
    /// <summary>The team's name.</summary>
    public required string TeamName { get; init; }
    /// <summary>The team's display name.</summary>
    public required string TeamDisplayName { get; init; }
    /// <summary>The team's ID.</summary>
    public required string Id { get; init; }
}

/// <summary>A member of a team.</summary>
public sealed class TeamMember
{
    /// <summary>The team member's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The team member's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The team member's display name.</summary>
    public required string UserName { get; init; }
}
