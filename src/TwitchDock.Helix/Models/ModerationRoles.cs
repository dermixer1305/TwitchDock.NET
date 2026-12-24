using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Moderated Channels.</summary>
public sealed record GetModeratedChannelsRequest
{
    /// <summary>Must match the user in the token (or the user an app token was authorized for).</summary>
    public required string UserId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A channel the user moderates.</summary>
public sealed class ModeratedChannel
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
}

/// <summary>Filters for Get Moderators.</summary>
public sealed record GetModeratorsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 100 user IDs. Only users who are moderators are returned, in the requested order.</summary>
    public IReadOnlyList<string> UserIds { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A moderator of a channel.</summary>
public sealed class ChannelModerator
{
    /// <summary>The moderator's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The moderator's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The moderator's display name.</summary>
    public required string UserName { get; init; }
}

/// <summary>Filters for Get VIPs.</summary>
public sealed record GetVipsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 100 user IDs. Users that are not VIPs are ignored.</summary>
    public IReadOnlyList<string> UserIds { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A VIP of a channel.</summary>
public sealed class ChannelVip
{
    /// <summary>The VIP's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The VIP's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The VIP's login name.</summary>
    public required string UserLogin { get; init; }
}

/// <summary>Body of Update Shield Mode Status.</summary>
public sealed class UpdateShieldModeStatusRequest
{
    /// <summary>True activates Shield Mode, false deactivates it.</summary>
    public required bool IsActive { get; init; }
}

/// <summary>A channel's Shield Mode status.</summary>
public sealed class ShieldModeStatus
{
    /// <summary>Whether Shield Mode is active.</summary>
    public bool IsActive { get; init; }
    /// <summary>The moderator that last activated Shield Mode; empty if it was never activated.</summary>
    public string ModeratorId { get; init => field = value ?? ""; } = "";
    /// <summary>The login name of the moderator who last activated Shield Mode; may be empty.</summary>
    public string ModeratorLogin { get; init => field = value ?? ""; } = "";
    /// <summary>The display name of the moderator who last activated Shield Mode; may be empty.</summary>
    public string ModeratorName { get; init => field = value ?? ""; } = "";
    /// <summary>Null when Twitch sends an empty string because Shield Mode was never activated.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? LastActivatedAt { get; init; }
}

/// <summary>A warning for a chat user. The user can't chat until they acknowledge it.</summary>
public sealed class WarnChatUserRequest
{
    /// <summary>The user to warn.</summary>
    public required string UserId { get; init; }
    /// <summary>Required; at most 500 characters.</summary>
    public required string Reason { get; init; }
}

/// <summary>Wire envelope: Twitch expects the warning as a single object under <c>data</c>.</summary>
public sealed class WarnChatUserBody
{
    /// <summary>The warning to send.</summary>
    public required WarnChatUserRequest Data { get; init; }
}

/// <summary>A warning that was sent.</summary>
public sealed class ChatUserWarning
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The warned user's ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The moderator who sent the warning.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>The reason shown to the user.</summary>
    public required string Reason { get; init; }
}

/// <summary>Body of Add Suspicious Status to Chat User.</summary>
public sealed class AddSuspiciousStatusRequest
{
    /// <summary>The user who gets the status.</summary>
    public required string UserId { get; init; }
    /// <summary>ACTIVE_MONITORING or RESTRICTED.</summary>
    public required string Status { get; init; }
}

/// <summary>A chat user's suspicious user status.</summary>
public sealed class SuspiciousChatUserStatus
{
    /// <summary>The user the status applies to.</summary>
    public required string UserId { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The moderator who last changed the status.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>When the status was last changed.</summary>
    public DateTimeOffset UpdatedAt { get; init; }
    /// <summary>ACTIVE_MONITORING or RESTRICTED after adding; NO_TREATMENT after removal. Kept as a string for new values.</summary>
    public required string Status { get; init; }
    /// <summary>For example MANUALLY_ADDED, DETECTED_BAN_EVADER, DETECTED_SUS_CHATTER or BANNED_IN_SHARED_CHANNEL.</summary>
    public IReadOnlyList<string> Types { get; init => field = value ?? []; } = [];
}
