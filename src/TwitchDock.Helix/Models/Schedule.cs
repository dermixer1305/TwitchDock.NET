using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Channel Stream Schedule.</summary>
public sealed record GetChannelStreamScheduleRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 100 segment IDs to filter by.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>Returns segments that end after this time; null means now.</summary>
    public DateTimeOffset? StartTime { get; init; }
    /// <summary>The page size: 1 to 25. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>One page of a channel's streaming schedule.</summary>
public sealed class ChannelStreamScheduleResponse
{
    /// <summary>The schedule with the segments of this page.</summary>
    public required ChannelStreamSchedule Data { get; init; }
    /// <summary>The cursor of the next page; null or without a cursor on the last page.</summary>
    public Pagination? Pagination { get; init; }
}

/// <summary>A channel's streaming schedule.</summary>
public sealed class ChannelStreamSchedule
{
    /// <summary>The scheduled broadcasts.</summary>
    public IReadOnlyList<ScheduleSegment> Segments { get; init => field = value ?? []; } = [];
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's vacation; null when vacation mode is off.</summary>
    public ScheduleVacation? Vacation { get; init; }
}

/// <summary>A scheduled broadcast.</summary>
public sealed class ScheduleSegment
{
    /// <summary>The segment's ID.</summary>
    public required string Id { get; init; }
    /// <summary>When the broadcast starts.</summary>
    public DateTimeOffset StartTime { get; init; }
    /// <summary>Null when the segment has no duration.</summary>
    public DateTimeOffset? EndTime { get; init; }
    /// <summary>The broadcast's title.</summary>
    public string Title { get; init => field = value ?? ""; } = "";
    /// <summary>Equal to <see cref="EndTime"/> when the broadcaster canceled this occurrence; otherwise null.</summary>
    public DateTimeOffset? CanceledUntil { get; init; }
    /// <summary>The planned category; null when none was specified.</summary>
    public ScheduleCategory? Category { get; init; }
    /// <summary>Whether the broadcast repeats weekly.</summary>
    public bool IsRecurring { get; init; }
}

/// <summary>The category of a scheduled broadcast.</summary>
public sealed class ScheduleCategory
{
    /// <summary>The category's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The category's name.</summary>
    public required string Name { get; init; }
}

/// <summary>The period in which the broadcaster is on vacation.</summary>
public sealed class ScheduleVacation
{
    // Some producers (such as the Twitch CLI mock) send an empty vacation object instead of null.
    /// <summary>When the vacation starts.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? StartTime { get; init; }
    /// <summary>When the vacation ends.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? EndTime { get; init; }
}

/// <summary>Parameters of Update Channel Stream Schedule, which switches vacation mode on or off.</summary>
public sealed class UpdateChannelStreamScheduleRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>True schedules a vacation, which requires the dates and time zone; false cancels it.</summary>
    public bool? IsVacationEnabled { get; init; }
    /// <summary>When the vacation starts.</summary>
    public DateTimeOffset? VacationStartTime { get; init; }
    /// <summary>When the vacation ends; must be later than the start.</summary>
    public DateTimeOffset? VacationEndTime { get; init; }
    /// <summary>The broadcaster's IANA time zone, for example <c>Europe/Berlin</c>.</summary>
    public string? Timezone { get; init; }
}

/// <summary>Body of Create Channel Stream Schedule Segment.</summary>
public sealed class CreateScheduleSegmentRequest
{
    /// <summary>When the broadcast starts.</summary>
    public required DateTimeOffset StartTime { get; init; }
    /// <summary>The broadcast's IANA time zone, for example <c>Europe/Berlin</c>.</summary>
    public required string Timezone { get; init; }
    /// <summary>Minutes (30–1380), sent as a JSON number.</summary>
    public required int Duration { get; init; }
    /// <summary>Whether the broadcast repeats weekly. Twitch defaults to false; only partners and affiliates can add one-time broadcasts.</summary>
    public bool? IsRecurring { get; init; }
    /// <summary>The planned category; null sets none.</summary>
    public string? CategoryId { get; init; }
    /// <summary>The broadcast's title, at most 140 characters.</summary>
    public string? Title { get; init; }
}

/// <summary>Body of Update Channel Stream Schedule Segment. Null omits a field and keeps its current value.</summary>
public sealed class UpdateScheduleSegmentRequest
{
    /// <summary>When the broadcast starts. Only partners and affiliates can change it for one-time broadcasts.</summary>
    public DateTimeOffset? StartTime { get; init; }
    /// <summary>Minutes (30–1380), sent as a JSON number.</summary>
    public int? Duration { get; init; }
    /// <summary>An empty string removes the segment's category.</summary>
    public string? CategoryId { get; init; }
    /// <summary>The broadcast's title, at most 140 characters.</summary>
    public string? Title { get; init; }
    /// <summary>True cancels the broadcast; for a recurring broadcast, only its next occurrence.</summary>
    public bool? IsCanceled { get; init; }
    /// <summary>The broadcast's IANA time zone, for example <c>Europe/Berlin</c>.</summary>
    public string? Timezone { get; init; }
}
