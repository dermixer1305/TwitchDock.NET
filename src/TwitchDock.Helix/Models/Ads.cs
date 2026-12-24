using System.Text.Json.Serialization;

namespace TwitchDock.Helix.Models;

/// <summary>Body of Start Commercial. The broadcaster must be a partner or affiliate and must be live.</summary>
public sealed class StartCommercialRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>
    /// The requested length in seconds. Twitch caps it at the channel's maximum ad break length, which is 180 for most channels, and may serve a
    /// slightly shorter or longer commercial.
    /// </summary>
    public required int Length { get; init; }
}

/// <summary>The outcome of a Start Commercial request.</summary>
public sealed class CommercialResult
{
    /// <summary>The length of the commercial in seconds; the channel's maximum ad break length when more was requested.</summary>
    public int Length { get; init; }
    /// <summary>Twitch's explanation of whether an ad could be served.</summary>
    public string Message { get; init => field = value ?? ""; } = "";
    /// <summary>Seconds to wait before running another commercial.</summary>
    public int RetryAfter { get; init; }
}

/// <summary>The broadcaster's ad schedule and available snoozes.</summary>
public sealed class AdSchedule
{
    /// <summary>How many snoozes the broadcaster has available.</summary>
    public int SnoozeCount { get; init; }
    /// <summary>When the broadcaster gains another snooze; null when they already have the maximum. Twitch sends Unix seconds (0 for none).</summary>
    [JsonConverter(typeof(UnixSecondsDateTimeOffsetConverter))]
    public DateTimeOffset? SnoozeRefreshAt { get; init; }
    /// <summary>The next scheduled ad; null when no ad is scheduled or the channel is not live. Twitch sends Unix seconds (0 for none).</summary>
    [JsonConverter(typeof(UnixSecondsDateTimeOffsetConverter))]
    public DateTimeOffset? NextAdAt { get; init; }
    /// <summary>The length of the scheduled upcoming ad break in seconds.</summary>
    public int Duration { get; init; }
    /// <summary>The last ad break; null when no ad has run or the channel is not live. Twitch sends Unix seconds (0 for none).</summary>
    [JsonConverter(typeof(UnixSecondsDateTimeOffsetConverter))]
    public DateTimeOffset? LastAdAt { get; init; }
    /// <summary>The remaining pre-roll free time in seconds; 0 when the channel is currently not pre-roll free.</summary>
    public int PrerollFreeTime { get; init; }
}

/// <summary>The ad schedule after the next ad was snoozed.</summary>
public sealed class AdSnoozeResult
{
    /// <summary>How many snoozes the broadcaster has left.</summary>
    public int SnoozeCount { get; init; }
    /// <summary>When the broadcaster gains another snooze; null when they already have the maximum. Twitch sends Unix seconds (0 for none).</summary>
    [JsonConverter(typeof(UnixSecondsDateTimeOffsetConverter))]
    public DateTimeOffset? SnoozeRefreshAt { get; init; }
    /// <summary>The next scheduled ad after the snooze. Twitch sends Unix seconds (0 for none).</summary>
    [JsonConverter(typeof(UnixSecondsDateTimeOffsetConverter))]
    public DateTimeOffset? NextAdAt { get; init; }
}
