using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Body of Check AutoMod Status. The broadcaster ID is sent as a query parameter.</summary>
public sealed class CheckAutoModStatusRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    [JsonIgnore]
    public string BroadcasterId { get; init => field = value ?? ""; } = "";
    /// <summary>1–100 messages to check.</summary>
    public IReadOnlyList<AutoModCheckMessage> Data { get; init => field = value ?? []; } = [];
}

/// <summary>A message to check against the channel's AutoMod settings.</summary>
public sealed class AutoModCheckMessage
{
    /// <summary>Caller-defined ID that correlates the message with its result.</summary>
    public required string MsgId { get; init; }
    /// <summary>The text to check, at most 500 characters.</summary>
    public required string MsgText { get; init; }
}

/// <summary>AutoMod's verdict on one checked message.</summary>
public sealed class AutoModCheckResult
{
    /// <summary>The caller-defined ID from the request.</summary>
    public required string MsgId { get; init; }
    /// <summary>True when Twitch would approve the message; false when it would hold or block it.</summary>
    public bool IsPermitted { get; init; }
}

/// <summary>Body of Manage Held AutoMod Messages.</summary>
public sealed class ManageHeldAutoModMessageRequest
{
    /// <summary>The moderator approving or denying the message; must match the token user.</summary>
    public required string UserId { get; init; }
    /// <summary>The ID of the held message.</summary>
    public required string MsgId { get; init; }
    /// <summary>ALLOW or DENY.</summary>
    public required string Action { get; init; }
}

/// <summary>A channel's AutoMod levels, from 0 (no filtering) to 4 (most aggressive).</summary>
public sealed class AutoModSettings
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The moderator whose ID was sent with the request.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>Null when the broadcaster configured individual levels.</summary>
    public int? OverallLevel { get; init; }
    /// <summary>The level for discrimination against disability.</summary>
    public int Disability { get; init; }
    /// <summary>The level for hostility involving aggression.</summary>
    public int Aggression { get; init; }
    /// <summary>The level for discrimination based on sexuality, sex or gender.</summary>
    public int SexualitySexOrGender { get; init; }
    /// <summary>The level for discrimination against women.</summary>
    public int Misogyny { get; init; }
    /// <summary>The level for hostility involving name calling or insults.</summary>
    public int Bullying { get; init; }
    /// <summary>The level for profanity.</summary>
    public int Swearing { get; init; }
    /// <summary>The level for racial discrimination.</summary>
    public int RaceEthnicityOrReligion { get; init; }
    /// <summary>The level for sexual content.</summary>
    public int SexBasedTerms { get; init; }
}

/// <summary>
/// PUT overwrites the settings: set either <see cref="OverallLevel"/> or the individual levels you want after the update, not both.
/// Null omits a field; zero is serialized. Levels range from 0 (no filtering) to 4 (most aggressive).
/// </summary>
public sealed class UpdateAutoModSettingsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    [JsonIgnore]
    public string BroadcasterId { get; init => field = value ?? ""; } = "";
    /// <summary>The broadcaster or one of their moderators; must match the token's user.</summary>
    [JsonIgnore]
    public string ModeratorId { get; init => field = value ?? ""; } = "";
    /// <summary>The default AutoMod level that sets all individual levels.</summary>
    public int? OverallLevel { get; init; }
    /// <summary>The level for discrimination against disability.</summary>
    public int? Disability { get; init; }
    /// <summary>The level for hostility involving aggression.</summary>
    public int? Aggression { get; init; }
    /// <summary>The level for discrimination based on sexuality, sex or gender.</summary>
    public int? SexualitySexOrGender { get; init; }
    /// <summary>The level for discrimination against women.</summary>
    public int? Misogyny { get; init; }
    /// <summary>The level for hostility involving name calling or insults.</summary>
    public int? Bullying { get; init; }
    /// <summary>The level for profanity.</summary>
    public int? Swearing { get; init; }
    /// <summary>The level for racial discrimination.</summary>
    public int? RaceEthnicityOrReligion { get; init; }
    /// <summary>The level for sexual content.</summary>
    public int? SexBasedTerms { get; init; }
}

/// <summary>Filters for Get Banned Users.</summary>
public sealed record GetBannedUsersRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 100 user IDs; results keep the requested order.</summary>
    public IReadOnlyList<string> UserIds { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>The cursor for going back to the previous page. Twitch no longer documents it.</summary>
    [Obsolete("Twitch no longer documents the before cursor for Get Banned Users (removed from the reference in November 2026). Page forward with After. The SDK still forwards a value.")]
    public string? Before { get; init; }
}

/// <summary>A banned or timed-out user.</summary>
public sealed class BannedUser
{
    /// <summary>The banned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The banned user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The banned user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>Timeout end. Twitch sends an empty string for permanent bans, which maps to null.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? ExpiresAt { get; init; }
    /// <summary>When the user was banned or timed out.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>Empty when the moderator gave no reason.</summary>
    public string Reason { get; init => field = value ?? ""; } = "";
    /// <summary>The user ID of the moderator who banned the user.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>The login name of the moderator who banned the user.</summary>
    public required string ModeratorLogin { get; init; }
    /// <summary>The display name of the moderator who banned the user.</summary>
    public required string ModeratorName { get; init; }
}

/// <summary>Body of Ban User, wrapped in <c>data</c> as documented. Broadcaster and moderator IDs are query parameters.</summary>
public sealed class BanUserRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    [JsonIgnore]
    public string BroadcasterId { get; init => field = value ?? ""; } = "";
    /// <summary>The broadcaster or one of their moderators; must match the token's user.</summary>
    [JsonIgnore]
    public string ModeratorId { get; init => field = value ?? ""; } = "";
    /// <summary>The user to ban or time out.</summary>
    public required BanUserData Data { get; init; }
}

/// <summary>Whom to ban or time out, for how long and why.</summary>
public sealed class BanUserData
{
    /// <summary>The user to ban or time out.</summary>
    public required string UserId { get; init; }
    /// <summary>Timeout in seconds (1–1209600). Null bans permanently; 1 ends an existing timeout.</summary>
    public int? Duration { get; init; }
    /// <summary>Optional reason with at most 500 characters.</summary>
    public string? Reason { get; init; }
}

/// <summary>A ban or timeout that was applied.</summary>
public sealed class BanUserResult
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The moderator who banned the user.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>The banned user's ID.</summary>
    public required string UserId { get; init; }
    /// <summary>When the ban or timeout was applied.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>Null for a permanent ban.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? EndTime { get; init; }
}

/// <summary>Filters for Get Unban Requests.</summary>
public sealed record GetUnbanRequestsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster or one of their moderators; must match the token's user.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>pending, approved, denied, acknowledged or canceled.</summary>
    public required string Status { get; init; }
    /// <summary>Returns only the unban requests of this user.</summary>
    public string? UserId { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
}

/// <summary>Query parameters of Resolve Unban Requests.</summary>
public sealed class UnbanRequestResolution
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster or one of their moderators; must match the token's user.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>The unban request to resolve.</summary>
    public required string UnbanRequestId { get; init; }
    /// <summary>approved or denied.</summary>
    public required string Status { get; init; }
    /// <summary>Optional message with at most 500 characters.</summary>
    public string? ResolutionText { get; init; }
}

/// <summary>A banned user's request to be unbanned.</summary>
public sealed class UnbanRequest
{
    /// <summary>The unban request's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The resolving moderator; null or empty while unresolved.</summary>
    public string? ModeratorId { get; init; }
    /// <summary>The resolving moderator's login name; null or empty while unresolved.</summary>
    public string? ModeratorLogin { get; init; }
    /// <summary>The resolving moderator's display name; null or empty while unresolved.</summary>
    public string? ModeratorName { get; init; }
    /// <summary>The user ID of the user who asks to be unbanned.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who asks to be unbanned.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who asks to be unbanned.</summary>
    public required string UserName { get; init; }
    /// <summary>The user's message.</summary>
    public string Text { get; init => field = value ?? ""; } = "";
    /// <summary><c>pending</c>, <c>approved</c>, <c>denied</c>, <c>acknowledged</c> or <c>canceled</c>.</summary>
    public required string Status { get; init; }
    /// <summary>When the request was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>When the request was resolved; null while unresolved.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? ResolvedAt { get; init; }
    /// <summary>The moderator's message to the user; null when there is none.</summary>
    public string? ResolutionText { get; init; }
}

/// <summary>Filters for Get Blocked Terms.</summary>
public sealed record GetBlockedTermsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster or one of their moderators; must match the token's user.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>Adds a term that AutoMod blocks in the channel's chat. The IDs are sent as query parameters.</summary>
public sealed class AddBlockedTermRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    [JsonIgnore]
    public string BroadcasterId { get; init => field = value ?? ""; } = "";
    /// <summary>The broadcaster or one of their moderators; must match the token's user.</summary>
    [JsonIgnore]
    public string ModeratorId { get; init => field = value ?? ""; } = "";
    /// <summary>2–500 characters. A wildcard (*) may appear only at the beginning or end of a word.</summary>
    public required string Text { get; init; }
}

/// <summary>A word or phrase blocked in a channel's chat.</summary>
public sealed class BlockedTerm
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The moderator who blocked the term.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>The blocked term's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The blocked word or phrase.</summary>
    public required string Text { get; init; }
    /// <summary>When the term was blocked.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>When the term was last updated, for example because AutoMod blocked a message with it.</summary>
    public DateTimeOffset UpdatedAt { get; init; }
    /// <summary>Null for manually added or permanently blocked terms.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? ExpiresAt { get; init; }
}
