namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Predictions.</summary>
public sealed record GetPredictionsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 25 prediction IDs to filter by.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 25. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>Body of Create Prediction.</summary>
public sealed class CreatePredictionRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The question, at most 45 characters.</summary>
    public required string Title { get; init; }
    /// <summary>The 2 to 10 possible outcomes.</summary>
    public required IReadOnlyList<PredictionOutcomeRequest> Outcomes { get; init; }
    /// <summary>How long viewers can predict, in seconds: 1 to 1800.</summary>
    public required int PredictionWindow { get; init; }
}

/// <summary>A possible outcome of a new prediction.</summary>
public sealed class PredictionOutcomeRequest
{
    /// <summary>The outcome's text, at most 25 characters.</summary>
    public required string Title { get; init; }
}

/// <summary>Body of End Prediction.</summary>
public sealed class EndPredictionRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The prediction to change.</summary>
    public required string Id { get; init; }
    /// <summary><c>RESOLVED</c> pays out the winners, <c>CANCELED</c> refunds everyone and <c>LOCKED</c> stops further predictions.</summary>
    public required string Status { get; init; }
    /// <summary>The winning outcome. Required when <see cref="Status"/> is <c>RESOLVED</c>.</summary>
    public string? WinningOutcomeId { get; init; }
}

/// <summary>A Channel Points prediction.</summary>
public sealed class TwitchPrediction
{
    /// <summary>The prediction's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The question the prediction asks.</summary>
    public required string Title { get; init; }
    /// <summary>The winning outcome's ID; null unless <see cref="Status"/> is <c>RESOLVED</c>.</summary>
    public string? WinningOutcomeId { get; init; }
    /// <summary>The possible outcomes with their predictors.</summary>
    public IReadOnlyList<PredictionOutcome> Outcomes { get; init => field = value ?? []; } = [];
    /// <summary>How long viewers can predict, in seconds.</summary>
    public int PredictionWindow { get; init; }
    /// <summary><c>ACTIVE</c>, <c>CANCELED</c>, <c>LOCKED</c> or <c>RESOLVED</c>.</summary>
    public required string Status { get; init; }
    /// <summary>When the prediction began.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>When the prediction ended; null while it has not ended.</summary>
    public DateTimeOffset? EndedAt { get; init; }
    /// <summary>When the prediction was locked; null while it is not locked.</summary>
    public DateTimeOffset? LockedAt { get; init; }
}

/// <summary>A possible outcome of a prediction with its predictors.</summary>
public sealed class PredictionOutcome
{
    /// <summary>The outcome's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The outcome's text.</summary>
    public required string Title { get; init; }
    /// <summary>How many viewers chose this outcome.</summary>
    public long Users { get; init; }
    /// <summary>The Channel Points spent on this outcome.</summary>
    public long ChannelPoints { get; init; }
    /// <summary>The viewers who spent the most Channel Points; null when there are none.</summary>
    public IReadOnlyList<TopPredictor>? TopPredictors { get; init; }
    /// <summary><c>BLUE</c> or <c>PINK</c>, the color Twitch shows the outcome in.</summary>
    public required string Color { get; init; }
}

/// <summary>A viewer who spent the most Channel Points on an outcome.</summary>
public sealed class TopPredictor
{
    /// <summary>The viewer's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The viewer's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The viewer's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The Channel Points the viewer spent.</summary>
    public long ChannelPointsUsed { get; init; }
    /// <summary>The Channel Points the viewer won; null or 0 before a payout.</summary>
    public long? ChannelPointsWon { get; init; }
}
