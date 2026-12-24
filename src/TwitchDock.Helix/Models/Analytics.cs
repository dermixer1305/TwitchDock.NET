using System.Text.Json.Serialization;

namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Extension Analytics.</summary>
public sealed record GetExtensionAnalyticsRequest
{
    /// <summary>The extension's client ID; null returns a report for each extension the token's user owns.</summary>
    public string? ExtensionId { get; init; }
    /// <summary>The report type to get, currently <c>overview_v2</c>.</summary>
    public string? Type { get; init; }
    /// <summary>The first day of the reporting window, on or after January 31, 2018. Requires <see cref="EndedAt"/>.</summary>
    public DateOnly? StartedAt { get; init; }
    /// <summary>The last day of the reporting window (inclusive). Requires <see cref="StartedAt"/>.</summary>
    public DateOnly? EndedAt { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>Filters for Get Game Analytics.</summary>
public sealed record GetGameAnalyticsRequest
{
    /// <summary>The numeric game ID; null returns a report for each game the token's user owns.</summary>
    public string? GameId { get; init; }
    /// <summary>The report type to get, currently <c>overview_v2</c>.</summary>
    public string? Type { get; init; }
    /// <summary>The first day of the reporting window. Requires <see cref="EndedAt"/>.</summary>
    public DateOnly? StartedAt { get; init; }
    /// <summary>The last day of the reporting window (inclusive). Requires <see cref="StartedAt"/>.</summary>
    public DateOnly? EndedAt { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>The dates a report contains data for. They can differ from the requested reporting window.</summary>
public sealed class AnalyticsDateRange
{
    /// <summary>The earliest date the report contains data for.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>The latest date the report contains data for.</summary>
    public DateTimeOffset EndedAt { get; init; }
}

/// <summary>A downloadable analytics report for one extension.</summary>
public sealed class ExtensionAnalyticsReport
{
    /// <summary>The extension the report was generated for.</summary>
    public required string ExtensionId { get; init; }
    /// <summary>The CSV download URL. It is valid for 5 minutes; request a new report when it expired.</summary>
    [JsonPropertyName("URL")] public required string Url { get; init; }
    /// <summary>The report type, for example <c>overview_v2</c>.</summary>
    public required string Type { get; init; }
    /// <summary>The dates the report contains data for.</summary>
    public required AnalyticsDateRange DateRange { get; init; }
}

/// <summary>A downloadable analytics report for one game.</summary>
public sealed class GameAnalyticsReport
{
    /// <summary>The game the report was generated for.</summary>
    public required string GameId { get; init; }
    /// <summary>The CSV download URL. It is valid for 5 minutes; request a new report when it expired.</summary>
    [JsonPropertyName("URL")] public required string Url { get; init; }
    /// <summary>The report type, for example <c>overview_v2</c>.</summary>
    public required string Type { get; init; }
    /// <summary>The dates the report contains data for.</summary>
    public required AnalyticsDateRange DateRange { get; init; }
}
