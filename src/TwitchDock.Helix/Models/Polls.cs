namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Polls. Twitch returns polls of the last 90 days.</summary>
public sealed record GetPollsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 20 poll IDs to filter by.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 20. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>Body of Create Poll.</summary>
public sealed class CreatePollRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The question, at most 60 characters.</summary>
    public required string Title { get; init; }
    /// <summary>The 2 to 5 choices.</summary>
    public required IReadOnlyList<PollChoiceRequest> Choices { get; init; }
    /// <summary>How long the poll runs, in seconds: 15 to 1800.</summary>
    public required int Duration { get; init; }
    /// <summary>Whether viewers may cast additional votes with Channel Points. Twitch defaults to false.</summary>
    public bool? ChannelPointsVotingEnabled { get; init; }
    /// <summary>
    /// The Channel Points an additional vote costs: 1 to 1,000,000. Used only when <see cref="ChannelPointsVotingEnabled"/> is true.
    /// </summary>
    public int? ChannelPointsPerVote { get; init; }
}

/// <summary>A choice of a new poll.</summary>
public sealed class PollChoiceRequest
{
    /// <summary>The choice's text, at most 25 characters.</summary>
    public required string Title { get; init; }
}

/// <summary>Body of End Poll.</summary>
public sealed class EndPollRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The poll to end.</summary>
    public required string Id { get; init; }
    /// <summary><c>TERMINATED</c> ends the poll and keeps it visible; <c>ARCHIVED</c> ends it and hides it.</summary>
    public required string Status { get; init; }
}

/// <summary>A channel poll.</summary>
public sealed class TwitchPoll
{
    /// <summary>The poll's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The question viewers vote on.</summary>
    public required string Title { get; init; }
    /// <summary>The choices with their votes.</summary>
    public IReadOnlyList<PollChoice> Choices { get; init => field = value ?? []; } = [];
    /// <summary>Unused by Twitch; always false.</summary>
    [Obsolete("Twitch removed bits_voting_enabled from the poll reference (November 2026); it was always false.")]
    public bool BitsVotingEnabled { get; init; }
    /// <summary>Unused by Twitch; always zero.</summary>
    [Obsolete("Twitch removed bits_per_vote from the poll reference (November 2026); it was always zero.")]
    public int BitsPerVote { get; init; }
    /// <summary>Whether viewers may cast additional votes with Channel Points.</summary>
    public bool ChannelPointsVotingEnabled { get; init; }
    /// <summary>The Channel Points an additional vote costs.</summary>
    public int ChannelPointsPerVote { get; init; }
    /// <summary><c>ACTIVE</c>, <c>COMPLETED</c>, <c>TERMINATED</c>, <c>ARCHIVED</c>, <c>MODERATED</c> or <c>INVALID</c>.</summary>
    public required string Status { get; init; }
    /// <summary>How long the poll runs, in seconds.</summary>
    public int Duration { get; init; }
    /// <summary>When the poll began.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the poll ended; null while it is active.</summary>
    public DateTimeOffset? EndedAt { get; init; }
}

/// <summary>A choice of a poll with its votes.</summary>
public sealed class PollChoice
{
    /// <summary>The choice's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The choice's text.</summary>
    public required string Title { get; init; }
    /// <summary>All votes for this choice.</summary>
    public long Votes { get; init; }
    /// <summary>The votes cast with Channel Points.</summary>
    public long ChannelPointsVotes { get; init; }
    /// <summary>Unused by Twitch; always zero.</summary>
    [Obsolete("Twitch removed bits_votes from the poll reference (November 2026); it was always zero.")]
    public long BitsVotes { get; init; }
}
