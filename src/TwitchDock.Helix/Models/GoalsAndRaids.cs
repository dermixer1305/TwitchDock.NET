namespace TwitchDock.Helix.Models;

/// <summary>An active creator goal of a broadcaster.</summary>
public sealed class CreatorGoal
{
    /// <summary>The goal's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>
    /// The kind of goal, for example <c>follower</c>, <c>subscription</c>, <c>subscription_count</c>, <c>new_subscription</c> or
    /// <c>new_subscription_count</c>.
    /// </summary>
    public required string Type { get; init; }
    /// <summary>The broadcaster's description of the goal; may be empty.</summary>
    public required string Description { get; init; }
    /// <summary>The current value. What it counts depends on <see cref="Type"/>.</summary>
    public long CurrentAmount { get; init; }
    /// <summary>The value to reach.</summary>
    public long TargetAmount { get; init; }
    /// <summary>When the broadcaster created the goal.</summary>
    public DateTimeOffset CreatedAt { get; init; }
}

/// <summary>A raid that was requested.</summary>
public sealed class RaidResult
{
    /// <summary>When the raid was requested.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>Deprecated by Twitch; always false.</summary>
    public bool IsMature { get; init; }
}
