namespace TwitchDock.Helix.Models;

/// <summary>A channel's current Hype Train and its records.</summary>
public sealed class HypeTrainStatus
{
    /// <summary>The active Hype Train; null when none is running.</summary>
    public CurrentHypeTrain? Current { get; init; }
    /// <summary>The channel's Hype Train record; null when there has been no Hype Train.</summary>
    public HypeTrainRecord? AllTimeHigh { get; init; }
    /// <summary>The channel's record for shared Hype Trains; null when it never took part in one.</summary>
    public HypeTrainRecord? SharedAllTimeHigh { get; init; }
}

/// <summary>An active Hype Train.</summary>
public sealed class CurrentHypeTrain
{
    /// <summary>The Hype Train's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The current level.</summary>
    public int Level { get; init; }
    /// <summary>All points contributed to the Hype Train.</summary>
    public long Total { get; init; }
    /// <summary>The points contributed at the current level.</summary>
    public long Progress { get; init; }
    /// <summary>The points needed to reach the next level.</summary>
    public long Goal { get; init; }
    /// <summary>The contributors with the most points.</summary>
    public IReadOnlyList<HypeTrainContribution> TopContributions { get; init => field = value ?? []; } = [];
    /// <summary>The channels sharing the Hype Train; null when it is not shared.</summary>
    public IReadOnlyList<HypeTrainParticipant>? SharedTrainParticipants { get; init; }
    /// <summary>When the Hype Train started.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the Hype Train expires. Reaching a new level extends it.</summary>
    public DateTimeOffset ExpiresAt { get; init; }
    /// <summary>The kind of Hype Train: <c>regular</c>, <c>golden_kappa</c> or <c>treasure</c>.</summary>
    public required string Type { get; init; }
    /// <summary>Whether several channels share the Hype Train.</summary>
    public bool IsSharedTrain { get; init; }
}

/// <summary>A user's contribution to a Hype Train.</summary>
public sealed class HypeTrainContribution
{
    /// <summary>The contributor's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The contributor's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The contributor's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>How the user contributed: <c>bits</c>, <c>subscription</c> or <c>other</c>.</summary>
    public required string Type { get; init; }
    /// <summary>The points contributed with this <see cref="Type"/>.</summary>
    public long Total { get; init; }
}

/// <summary>A channel that takes part in a shared Hype Train.</summary>
public sealed class HypeTrainParticipant
{
    /// <summary>The participating broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The participating broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The participating broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
}

/// <summary>A channel's Hype Train record.</summary>
public sealed class HypeTrainRecord
{
    /// <summary>The highest level reached.</summary>
    public int Level { get; init; }
    /// <summary>All points contributed to the record Hype Train.</summary>
    public long Total { get; init; }
    /// <summary>When the record was achieved.</summary>
    public DateTimeOffset AchievedAt { get; init; }
}
