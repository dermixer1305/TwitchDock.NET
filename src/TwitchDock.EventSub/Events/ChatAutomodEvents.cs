using System.Text.Json.Serialization;

namespace TwitchDock.EventSub.Events;

// Discriminators and status values stay strings so new Twitch values never break deserialization.

/// <summary>automod.message.hold v1: a message was caught by AutoMod for review.</summary>
public sealed class AutomodMessageHoldEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string UserName { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>Also accepts the plain string shown in Twitch's v1 example; fragments are then empty.</summary>
    [JsonConverter(typeof(AutomodHeldMessageV1Converter))]
    public required AutomodHeldMessage Message { get; init; }
    /// <summary>The AutoMod category that caught the message, for example <c>swearing</c>.</summary>
    public required string Category { get; init; }
    /// <summary>Severity level from 1 (most severe) to 4; 0 when the message was held for another reason, such as a blocked term.</summary>
    public int Level { get; init; }
    /// <summary>When the message was held.</summary>
    public DateTimeOffset HeldAt { get; init; }
}

/// <summary>automod.message.hold v2: a message was caught by AutoMod or by a public blocked term or link.</summary>
public sealed class AutomodMessageHoldEventV2
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string UserName { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>The held message.</summary>
    public required AutomodHeldMessage Message { get; init; }
    /// <summary>automod, blocked_term, blocked_link or unknown. Selects which of <see cref="Automod"/> and <see cref="BlockedTerm"/> is populated.</summary>
    public required string Reason { get; init; }
    /// <summary>Populated when <see cref="Reason"/> is automod.</summary>
    public AutomodCaughtReason? Automod { get; init; }
    /// <summary>Populated when <see cref="Reason"/> is blocked_term or blocked_link.</summary>
    public AutomodBlockedTermReason? BlockedTerm { get; init; }
    /// <summary>When the message was held.</summary>
    public DateTimeOffset HeldAt { get; init; }
}

/// <summary>automod.message.update v1: a held message's status changed.</summary>
public sealed class AutomodMessageUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string UserName { get; init; }
    /// <summary>The user ID of the moderator who decided about the message.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who decided about the message.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who decided about the message.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>Also accepts the plain string shown in Twitch's v1 example; fragments are then empty.</summary>
    [JsonConverter(typeof(AutomodHeldMessageV1Converter))]
    public required AutomodHeldMessage Message { get; init; }
    /// <summary>The AutoMod category that caught the message, for example <c>swearing</c>.</summary>
    public required string Category { get; init; }
    /// <summary>Severity level from 1 (most severe) to 4; 0 when the message was held for another reason, such as a blocked term.</summary>
    public int Level { get; init; }
    /// <summary>Approved, Denied or Expired (casing varies in Twitch's documentation; compare case-insensitively).</summary>
    public required string Status { get; init; }
    /// <summary>When the message was held.</summary>
    public DateTimeOffset HeldAt { get; init; }
}

/// <summary>automod.message.update v2: a held message's status changed.</summary>
public sealed class AutomodMessageUpdateEventV2
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string UserName { get; init; }
    /// <summary>The user ID of the moderator who decided about the message.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who decided about the message.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who decided about the message.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>The held message.</summary>
    public required AutomodHeldMessage Message { get; init; }
    /// <summary>Approved, Denied or Expired (casing varies in Twitch's documentation; compare case-insensitively).</summary>
    public required string Status { get; init; }
    /// <summary>When the message was held.</summary>
    public DateTimeOffset HeldAt { get; init; }
    /// <summary>automod, blocked_term, blocked_link or unknown. Selects which of <see cref="Automod"/> and <see cref="BlockedTerm"/> is populated.</summary>
    public required string Reason { get; init; }
    /// <summary>Populated when <see cref="Reason"/> is automod.</summary>
    public AutomodCaughtReason? Automod { get; init; }
    /// <summary>Populated when <see cref="Reason"/> is blocked_term or blocked_link.</summary>
    public AutomodBlockedTermReason? BlockedTerm { get; init; }
}

/// <summary>A message held by AutoMod (automod.message.*, channel.chat.user_message_*).</summary>
public sealed class AutomodHeldMessage
{
    /// <summary>The whole message as plain text.</summary>
    public required string Text { get; init; }
    /// <summary>The message split into text, emotes and Cheermotes, in order.</summary>
    public IReadOnlyList<AutomodHeldMessageFragment> Fragments { get; init => field = value ?? []; } = [];
}

/// <summary>A fragment of a held or suspicious-user message.</summary>
public sealed class AutomodHeldMessageFragment
{
    /// <summary>text, emote or cheermote. Documented for v2 AutoMod and suspicious-user payloads; null when Twitch omits it.</summary>
    public string? Type { get; init; }
    /// <summary>The fragment's text.</summary>
    public required string Text { get; init; }
    /// <summary>Details of an emote fragment; otherwise null.</summary>
    public AutomodHeldMessageEmote? Emote { get; init; }
    /// <summary>Details of a Cheermote fragment; otherwise null.</summary>
    public AutomodHeldMessageCheermote? Cheermote { get; init; }
}

/// <summary>The emote of an emote fragment.</summary>
public sealed class AutomodHeldMessageEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote set the emote belongs to.</summary>
    public required string EmoteSetId { get; init; }
}

/// <summary>A cheermote fragment. Bits and tier are also accepted as numeric strings, which the suspicious-user field table documents.</summary>
public sealed class AutomodHeldMessageCheermote
{
    /// <summary>The lowercase name portion of the cheermote; the full cheermote is prefix plus bits.</summary>
    public required string Prefix { get; init; }
    /// <summary>The number of Bits cheered.</summary>
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int Bits { get; init; }
    /// <summary>The Cheermote's tier level.</summary>
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int Tier { get; init; }
}

/// <summary>Details when AutoMod itself caught the message.</summary>
public sealed class AutomodCaughtReason
{
    /// <summary>The AutoMod category that caught the message, for example <c>swearing</c>.</summary>
    public required string Category { get; init; }
    /// <summary>Severity level from 1 (most severe) to 4; 0 when AutoMod could not determine the category.</summary>
    public int Level { get; init; }
    /// <summary>Where the problematic text is in the message.</summary>
    public IReadOnlyList<AutomodTextBoundary> Boundaries { get; init => field = value ?? []; } = [];
}

/// <summary>Details when a blocked term or blocked link caught the message.</summary>
public sealed class AutomodBlockedTermReason
{
    /// <summary>The blocked terms found in the message.</summary>
    public IReadOnlyList<AutomodFoundTerm> TermsFound { get; init => field = value ?? []; } = [];
}

/// <summary>A blocked term found in a message.</summary>
public sealed class AutomodFoundTerm
{
    /// <summary>The blocked term's ID.</summary>
    public required string TermId { get; init; }
    /// <summary>Where the term is in the message.</summary>
    public required AutomodTextBoundary Boundary { get; init; }
    /// <summary>The user ID of the broadcaster who owns the blocked term.</summary>
    public required string OwnerBroadcasterUserId { get; init; }
    /// <summary>The login name of the broadcaster who owns the blocked term.</summary>
    public required string OwnerBroadcasterUserLogin { get; init; }
    /// <summary>The display name of the broadcaster who owns the blocked term.</summary>
    public required string OwnerBroadcasterUserName { get; init; }
}

/// <summary>Zero-based, inclusive character bounds of the problematic text.</summary>
public sealed class AutomodTextBoundary
{
    /// <summary>The index of the first character.</summary>
    public int StartPos { get; init; }
    /// <summary>The index of the last character.</summary>
    public int EndPos { get; init; }
}

/// <summary>automod.settings.update v1.</summary>
public sealed class AutomodSettingsUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the moderator who changed the settings.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who changed the settings.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who changed the settings.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>The level for hostility involving name calling or insults.</summary>
    public int Bullying { get; init; }
    /// <summary>The default AutoMod level; null when the broadcaster set individual levels.</summary>
    public int? OverallLevel { get; init; }
    /// <summary>The level for discrimination against disability.</summary>
    public int Disability { get; init; }
    /// <summary>The level for racial discrimination.</summary>
    public int RaceEthnicityOrReligion { get; init; }
    /// <summary>The level for discrimination against women.</summary>
    public int Misogyny { get; init; }
    /// <summary>The level for discrimination based on sexuality, sex or gender.</summary>
    public int SexualitySexOrGender { get; init; }
    /// <summary>The level for hostility involving aggression.</summary>
    public int Aggression { get; init; }
    /// <summary>The level for sexual content.</summary>
    public int SexBasedTerms { get; init; }
    /// <summary>The level for profanity.</summary>
    public int Swearing { get; init; }
}

/// <summary>automod.terms.update v1. Changes to private terms are not sent.</summary>
public sealed class AutomodTermsUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the moderator who changed the terms.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who changed the terms.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who changed the terms.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>add_permitted, remove_permitted, add_blocked or remove_blocked.</summary>
    public required string Action { get; init; }
    /// <summary>Whether the term was added by an AutoMod approve or deny action.</summary>
    public bool FromAutomod { get; init; }
    /// <summary>The terms that were added or removed.</summary>
    public IReadOnlyList<string> Terms { get; init => field = value ?? []; } = [];
}

/// <summary>channel.chat.clear v1: all messages were cleared from the chat room.</summary>
public sealed class ChannelChatClearEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
}

/// <summary>channel.chat.clear_user_messages v1: all messages of a banned or timed-out user were cleared.</summary>
public sealed class ChannelChatClearUserMessagesEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the user whose messages were cleared.</summary>
    public required string TargetUserId { get; init; }
    /// <summary>The display name of the user whose messages were cleared.</summary>
    public required string TargetUserName { get; init; }
    /// <summary>The login name of the user whose messages were cleared.</summary>
    public required string TargetUserLogin { get; init; }
}

/// <summary>channel.chat.message_delete v1: a moderator removed a specific message.</summary>
public sealed class ChannelChatMessageDeleteEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the user whose message was deleted.</summary>
    public required string TargetUserId { get; init; }
    /// <summary>The display name of the user whose message was deleted.</summary>
    public required string TargetUserName { get; init; }
    /// <summary>The login name of the user whose message was deleted.</summary>
    public required string TargetUserLogin { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
}

/// <summary>channel.chat_settings.update v1.</summary>
public sealed class ChannelChatSettingsUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>Whether messages may contain only emotes.</summary>
    public bool EmoteMode { get; init; }
    /// <summary>Whether only followers may chat.</summary>
    public bool FollowerMode { get; init; }
    /// <summary>Null when <see cref="FollowerMode"/> is false.</summary>
    public int? FollowerModeDurationMinutes { get; init; }
    /// <summary>Whether users must wait between two messages.</summary>
    public bool SlowMode { get; init; }
    /// <summary>Null when <see cref="SlowMode"/> is false.</summary>
    public int? SlowModeWaitTimeSeconds { get; init; }
    /// <summary>Whether only subscribers may chat.</summary>
    public bool SubscriberMode { get; init; }
    /// <summary>Whether users may post only unique messages.</summary>
    public bool UniqueChatMode { get; init; }
}

/// <summary>channel.chat.user_message_hold v1: the chatting user's own message was caught by AutoMod.</summary>
public sealed class ChannelChatUserMessageHoldEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string UserName { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>The held message.</summary>
    public required AutomodHeldMessage Message { get; init; }
}

/// <summary>channel.chat.user_message_update v1: the AutoMod status of the chatting user's own message changed.</summary>
public sealed class ChannelChatUserMessageUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string UserName { get; init; }
    /// <summary>approved, denied or invalid.</summary>
    public required string Status { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>The held message.</summary>
    public required AutomodHeldMessage Message { get; init; }
}

/// <summary>channel.shared_chat.begin v1: the channel became active in a shared chat session.</summary>
public sealed class ChannelSharedChatBeginEvent
{
    /// <summary>The shared chat session's ID.</summary>
    public required string SessionId { get; init; }
    /// <summary>The user ID of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The display name of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The login name of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserId { get; init; }
    /// <summary>The display name of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserName { get; init; }
    /// <summary>The login name of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserLogin { get; init; }
    /// <summary>The channels that take part in the session.</summary>
    public IReadOnlyList<ChannelSharedChatParticipant> Participants { get; init => field = value ?? []; } = [];
}

/// <summary>channel.shared_chat.update v1: the active shared chat session changed.</summary>
public sealed class ChannelSharedChatUpdateEvent
{
    /// <summary>The shared chat session's ID.</summary>
    public required string SessionId { get; init; }
    /// <summary>The user ID of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The display name of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The login name of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserId { get; init; }
    /// <summary>The display name of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserName { get; init; }
    /// <summary>The login name of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserLogin { get; init; }
    /// <summary>The channels that take part in the session.</summary>
    public IReadOnlyList<ChannelSharedChatParticipant> Participants { get; init => field = value ?? []; } = [];
}

/// <summary>channel.shared_chat.end v1: the channel left the shared chat session or the session ended.</summary>
public sealed class ChannelSharedChatEndEvent
{
    /// <summary>The shared chat session's ID.</summary>
    public required string SessionId { get; init; }
    /// <summary>The user ID of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The display name of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The login name of the subscribed broadcaster, who takes part in the session.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserId { get; init; }
    /// <summary>The display name of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserName { get; init; }
    /// <summary>The login name of the broadcaster hosting the session.</summary>
    public required string HostBroadcasterUserLogin { get; init; }
}

/// <summary>A channel that takes part in a shared chat session.</summary>
public sealed class ChannelSharedChatParticipant
{
    /// <summary>The participating broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The participating broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The participating broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
}

/// <summary>channel.suspicious_user.message v1: a suspicious user sent a chat message.</summary>
public sealed class ChannelSuspiciousUserMessageEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string UserId { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string UserName { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string UserLogin { get; init; }
    /// <summary>active_monitoring or restricted.</summary>
    public required string LowTrustStatus { get; init; }
    /// <summary>
    /// The user IDs of the channels that share ban information with the broadcaster's channel and in which the suspicious user is permanently banned.
    /// </summary>
    public IReadOnlyList<string> SharedBanChannelIds { get; init => field = value ?? []; } = [];
    /// <summary>manually_added, ban_evader or banned_in_shared_channel.</summary>
    public IReadOnlyList<string> Types { get; init => field = value ?? []; } = [];
    /// <summary>unknown, possible or likely.</summary>
    public required string BanEvasionEvaluation { get; init; }
    /// <summary>The message the suspicious user sent.</summary>
    public required SuspiciousUserChatMessage Message { get; init; }
}

/// <summary>The message a suspicious user sent; its fragments have the same shape as AutoMod fragments.</summary>
public sealed class SuspiciousUserChatMessage
{
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>The whole message as plain text.</summary>
    public required string Text { get; init; }
    /// <summary>The message split into text, emotes and Cheermotes, in order.</summary>
    public IReadOnlyList<AutomodHeldMessageFragment> Fragments { get; init => field = value ?? []; } = [];
}

/// <summary>channel.suspicious_user.update v1: a suspicious user's treatment was updated.</summary>
public sealed class ChannelSuspiciousUserUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the moderator who changed the treatment.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The display name of the moderator who changed the treatment.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>The login name of the moderator who changed the treatment.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The suspicious user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The suspicious user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The suspicious user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>active_monitoring, restricted or no_treatment (the status was removed).</summary>
    public required string LowTrustStatus { get; init; }
}

/// <summary>channel.warning.acknowledge v1: a user acknowledged their warning.</summary>
public sealed class ChannelWarningAcknowledgeEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who acknowledged the warning.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who acknowledged the warning.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who acknowledged the warning.</summary>
    public required string UserName { get; init; }
}

/// <summary>channel.warning.send v1: a moderator warned a user.</summary>
public sealed class ChannelWarningSendEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the moderator who sent the warning.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who sent the warning.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who sent the warning.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>The warned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The warned user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The warned user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The reason given for the warning; null when there is none.</summary>
    public string? Reason { get; init; }
    /// <summary>The chat rules cited for the warning; null when none were cited.</summary>
    public IReadOnlyList<string>? ChatRulesCited { get; init; }
}

/// <summary>channel.chat.message v1: a user sent a message to the chat room.</summary>
public sealed class ChannelChatMessageEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the user who sent the message.</summary>
    public required string ChatterUserId { get; init; }
    /// <summary>The display name of the user who sent the message.</summary>
    public required string ChatterUserName { get; init; }
    /// <summary>The login name of the user who sent the message.</summary>
    public required string ChatterUserLogin { get; init; }
    /// <summary>A UUID that identifies the message.</summary>
    public required string MessageId { get; init; }
    /// <summary>The message's text and fragments.</summary>
    public required ChatMessageBody Message { get; init; }
    /// <summary>
    /// text, channel_points_highlighted, channel_points_sub_only, user_intro, power_ups_message_effect or power_ups_gigantified_emote.
    /// </summary>
    public string MessageType { get; init => field = value ?? ""; } = "";
    /// <summary>The chatter's badges in the broadcaster's channel.</summary>
    public IReadOnlyList<ChatMessageBadge> Badges { get; init => field = value ?? []; } = [];
    /// <summary>Set when the message is a cheer.</summary>
    public ChatMessageCheer? Cheer { get; init; }
    /// <summary>The chatter's name color as #RRGGBB; empty when never set.</summary>
    public string Color { get; init => field = value ?? ""; } = "";
    /// <summary>Set when the message is a reply.</summary>
    public ChatMessageReply? Reply { get; init; }
    /// <summary>The ID of a redeemed channel points custom reward.</summary>
    public string? ChannelPointsCustomRewardId { get; init; }
    /// <summary>
    /// The animation selected for an "animate my message" power-up. Not listed in the local Twitch field table snapshot;
    /// null when Twitch omits it.
    /// </summary>
    public string? ChannelPointsAnimationId { get; init; }
    /// <summary>Shared chat: the channel the message was sent from; null when sent in the broadcaster's own channel.</summary>
    public string? SourceBroadcasterUserId { get; init; }
    /// <summary>The display name of the shared chat channel the message was sent from (null outside shared chat).</summary>
    public string? SourceBroadcasterUserName { get; init; }
    /// <summary>The login name of the shared chat channel the message was sent from (null outside shared chat).</summary>
    public string? SourceBroadcasterUserLogin { get; init; }
    /// <summary>Shared chat: the message ID in the source channel.</summary>
    public string? SourceMessageId { get; init; }
    /// <summary>Shared chat: the chatter's badges in the source channel.</summary>
    public IReadOnlyList<ChatMessageBadge>? SourceBadges { get; init; }
    /// <summary>Shared chat: whether the message is only delivered to the source channel.</summary>
    public bool? IsSourceOnly { get; init; }
}

/// <summary>The structured text of a chat message or notification.</summary>
public sealed class ChatMessageBody
{
    /// <summary>The whole message as plain text.</summary>
    public required string Text { get; init; }
    /// <summary>The message split into text, emotes, Cheermotes, mentions and GIFs, in order.</summary>
    public IReadOnlyList<ChatMessageFragment> Fragments { get; init => field = value ?? []; } = [];
}

/// <summary>A chat message fragment; the object matching <see cref="Type"/> is populated.</summary>
public sealed class ChatMessageFragment
{
    /// <summary>text, cheermote, emote, mention or gif.</summary>
    public required string Type { get; init; }
    /// <summary>The fragment's text.</summary>
    public required string Text { get; init; }
    /// <summary>Details of a Cheermote fragment; otherwise null.</summary>
    public ChatMessageCheermote? Cheermote { get; init; }
    /// <summary>Details of an emote fragment; otherwise null.</summary>
    public ChatMessageEmote? Emote { get; init; }
    /// <summary>Details of a mention fragment; otherwise null.</summary>
    public ChatMessageMention? Mention { get; init; }
    /// <summary>Details of a GIF fragment; otherwise null.</summary>
    public ChatMessageGif? Gif { get; init; }
}

/// <summary>The Cheermote of a Cheermote fragment.</summary>
public sealed class ChatMessageCheermote
{
    /// <summary>The lowercase name portion of the cheermote; the full cheermote is prefix plus bits.</summary>
    public required string Prefix { get; init; }
    /// <summary>The number of Bits cheered.</summary>
    public int Bits { get; init; }
    /// <summary>The Cheermote's tier level.</summary>
    public int Tier { get; init; }
}

/// <summary>The emote of an emote fragment.</summary>
public sealed class ChatMessageEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote set the emote belongs to.</summary>
    public required string EmoteSetId { get; init; }
    /// <summary>The ID of the broadcaster who owns the emote.</summary>
    public required string OwnerId { get; init; }
    /// <summary>static and/or animated.</summary>
    public IReadOnlyList<string> Format { get; init => field = value ?? []; } = [];
}

/// <summary>The user mentioned in a mention fragment.</summary>
public sealed class ChatMessageMention
{
    /// <summary>The mentioned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The mentioned user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The mentioned user's login name.</summary>
    public required string UserLogin { get; init; }
}

/// <summary>The GIF of a GIF fragment.</summary>
public sealed class ChatMessageGif
{
    /// <summary>The GIF's ID.</summary>
    public required string Id { get; init; }
    /// <summary>Render this URL unmodified.</summary>
    public required string Url { get; init; }
}

/// <summary>A chat badge shown next to a chatter's name.</summary>
public sealed class ChatMessageBadge
{
    /// <summary>The badge set's ID, for example <c>bits</c> or <c>subscriber</c>.</summary>
    public required string SetId { get; init; }
    /// <summary>The badge's ID within its set. Its meaning depends on the set; for Bits it is the tier.</summary>
    public required string Id { get; init; }
    /// <summary>Subscriber badges carry the number of subscribed months; empty for other badges.</summary>
    public string Info { get; init => field = value ?? ""; } = "";
}

/// <summary>The cheer of a chat message.</summary>
public sealed class ChatMessageCheer
{
    /// <summary>The number of Bits cheered in the message.</summary>
    public int Bits { get; init; }
}

/// <summary>The message and thread a chat message replies to.</summary>
public sealed class ChatMessageReply
{
    /// <summary>The ID of the message being replied to.</summary>
    public required string ParentMessageId { get; init; }
    /// <summary>The text of the message being replied to.</summary>
    public required string ParentMessageBody { get; init; }
    /// <summary>The user ID of the user who sent the parent message.</summary>
    public required string ParentUserId { get; init; }
    /// <summary>The display name of the user who sent the parent message.</summary>
    public required string ParentUserName { get; init; }
    /// <summary>The login name of the user who sent the parent message.</summary>
    public required string ParentUserLogin { get; init; }
    /// <summary>The ID of the message that started the thread.</summary>
    public required string ThreadMessageId { get; init; }
    /// <summary>The user ID of the user who started the thread.</summary>
    public required string ThreadUserId { get; init; }
    /// <summary>The display name of the user who started the thread.</summary>
    public required string ThreadUserName { get; init; }
    /// <summary>The login name of the user who started the thread.</summary>
    public required string ThreadUserLogin { get; init; }
}

/// <summary>
/// channel.chat.notification v1: a chat notice such as a sub, raid or announcement. <see cref="NoticeType"/> selects the populated
/// variant object; shared_chat_* notice types populate the matching SharedChat* property for notices from another shared chat channel.
/// </summary>
public sealed class ChannelChatNotificationEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The user ID of the user the notice is about; null when <see cref="ChatterIsAnonymous"/> is true.</summary>
    public string? ChatterUserId { get; init; }
    /// <summary>The display name of the user the notice is about; null when <see cref="ChatterIsAnonymous"/> is true.</summary>
    public string? ChatterUserName { get; init; }
    /// <summary>The login name of the user the notice is about; null when <see cref="ChatterIsAnonymous"/> is true.</summary>
    public string? ChatterUserLogin { get; init; }
    /// <summary>Whether the chatter is anonymous, for example for an anonymous gift.</summary>
    public bool ChatterIsAnonymous { get; init; }
    /// <summary>The chatter's name color as #RRGGBB; empty when never set.</summary>
    public string Color { get; init => field = value ?? ""; } = "";
    /// <summary>The chatter's badges in the broadcaster's channel.</summary>
    public IReadOnlyList<ChatMessageBadge> Badges { get; init => field = value ?? []; } = [];
    /// <summary>The message Twitch shows in the chat room for this notice.</summary>
    public required string SystemMessage { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>The chatter's message; text and fragments may be empty.</summary>
    public required ChatMessageBody Message { get; init; }
    /// <summary>
    /// sub, resub, sub_gift, community_sub_gift, gift_paid_upgrade, prime_paid_upgrade, raid, unraid, pay_it_forward, announcement,
    /// bits_badge_tier, charity_donation, watch_streak, modiversary, gifted_drops_summary, their shared_chat_* counterparts, or unknown.
    /// </summary>
    public required string NoticeType { get; init; }
    /// <summary>
    /// <see cref="NoticeType"/> as a known kind for <c>switch</c>; shared_chat_* types map to the same kind with <see cref="IsSharedChat"/> set,
    /// and values this SDK version does not know map to <see cref="ChatNotificationKind.Unknown"/>.
    /// </summary>
    [JsonIgnore] public ChatNotificationKind Kind => ChatNotificationKinds.Parse(NoticeType);
    /// <summary>True for shared_chat_* notice types: the details are in the matching SharedChat* property instead of the plain one.</summary>
    [JsonIgnore] public bool IsSharedChat => NoticeType?.StartsWith(ChatNotificationKinds.SharedChatPrefix, StringComparison.Ordinal) == true;
    /// <summary>Set when <see cref="NoticeType"/> is sub.</summary>
    public ChatNotificationSub? Sub { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is resub.</summary>
    public ChatNotificationResub? Resub { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is sub_gift.</summary>
    public ChatNotificationSubGift? SubGift { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is community_sub_gift.</summary>
    public ChatNotificationCommunitySubGift? CommunitySubGift { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is gift_paid_upgrade.</summary>
    public ChatNotificationGiftPaidUpgrade? GiftPaidUpgrade { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is prime_paid_upgrade.</summary>
    public ChatNotificationPrimePaidUpgrade? PrimePaidUpgrade { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is pay_it_forward.</summary>
    public ChatNotificationPayItForward? PayItForward { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is raid.</summary>
    public ChatNotificationRaid? Raid { get; init; }
    /// <summary>An empty object when <see cref="NoticeType"/> is unraid; otherwise null.</summary>
    public ChatNotificationUnraid? Unraid { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is announcement.</summary>
    public ChatNotificationAnnouncement? Announcement { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is bits_badge_tier.</summary>
    public ChatNotificationBitsBadgeTier? BitsBadgeTier { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is charity_donation.</summary>
    public ChatNotificationCharityDonation? CharityDonation { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is watch_streak.</summary>
    public ChatNotificationWatchStreak? WatchStreak { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is modiversary.</summary>
    public ChatNotificationModiversary? Modiversary { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is gifted_drops_summary.</summary>
    public ChatNotificationGiftedDropsSummary? GiftedDropsSummary { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_sub.</summary>
    public ChatNotificationSub? SharedChatSub { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_resub.</summary>
    public ChatNotificationResub? SharedChatResub { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_sub_gift.</summary>
    public ChatNotificationSubGift? SharedChatSubGift { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_community_sub_gift.</summary>
    public ChatNotificationCommunitySubGift? SharedChatCommunitySubGift { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_gift_paid_upgrade.</summary>
    public ChatNotificationGiftPaidUpgrade? SharedChatGiftPaidUpgrade { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_prime_paid_upgrade.</summary>
    public ChatNotificationPrimePaidUpgrade? SharedChatPrimePaidUpgrade { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_pay_it_forward.</summary>
    public ChatNotificationPayItForward? SharedChatPayItForward { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_raid.</summary>
    public ChatNotificationRaid? SharedChatRaid { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_announcement.</summary>
    public ChatNotificationAnnouncement? SharedChatAnnouncement { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_modiversary.</summary>
    public ChatNotificationModiversary? SharedChatModiversary { get; init; }
    /// <summary>Set when <see cref="NoticeType"/> is shared_chat_gifted_drops_summary.</summary>
    public ChatNotificationGiftedDropsSummary? SharedChatGiftedDropsSummary { get; init; }
    /// <summary>Appears only in Twitch's shared chat example payload; no matching notice type is documented.</summary>
    public ChatNotificationUnraid? SharedChatUnraid { get; init; }
    /// <summary>Appears only in Twitch's shared chat example payload; no matching notice type is documented.</summary>
    public ChatNotificationBitsBadgeTier? SharedChatBitsBadgeTier { get; init; }
    /// <summary>Appears only in Twitch's shared chat example payload; no matching notice type is documented.</summary>
    public ChatNotificationCharityDonation? SharedChatCharityDonation { get; init; }
    /// <summary>Shared chat: the channel the notice happened in; null when it happened in the broadcaster's own channel.</summary>
    public string? SourceBroadcasterUserId { get; init; }
    /// <summary>The display name of the shared chat channel the message was sent from (null outside shared chat).</summary>
    public string? SourceBroadcasterUserName { get; init; }
    /// <summary>The login name of the shared chat channel the message was sent from (null outside shared chat).</summary>
    public string? SourceBroadcasterUserLogin { get; init; }
    /// <summary>Shared chat: the message ID in the source channel; null otherwise.</summary>
    public string? SourceMessageId { get; init; }
    /// <summary>Shared chat: the chatter's badges in the source channel; null otherwise.</summary>
    public IReadOnlyList<ChatMessageBadge>? SourceBadges { get; init; }
    /// <summary>Whether the notice is only sent to the source channel; null outside shared chat.</summary>
    public bool? IsSourceOnly { get; init; }
}

/// <summary>A new subscription.</summary>
public sealed class ChatNotificationSub
{
    /// <summary>1000, 2000 or 3000 (Prime subscriptions use 1000).</summary>
    public required string SubTier { get; init; }
    /// <summary>Whether the subscription uses Prime Gaming.</summary>
    public bool IsPrime { get; init; }
    /// <summary>The number of months the subscription is for.</summary>
    public int DurationMonths { get; init; }
    /// <summary>True when the notice is for the start of a free trial.</summary>
    public bool IsFreeTrial { get; init; }
}

/// <summary>A resubscription.</summary>
public sealed class ChatNotificationResub
{
    /// <summary>The total number of months the user has subscribed.</summary>
    public int CumulativeMonths { get; init; }
    /// <summary>The number of months the subscription is for.</summary>
    public int DurationMonths { get; init; }
    /// <summary>Null when the user does not share their streak.</summary>
    public int? StreakMonths { get; init; }
    /// <summary>1000, 2000 or 3000.</summary>
    public required string SubTier { get; init; }
    /// <summary>Whether the subscription uses Prime Gaming; null when Twitch omits it.</summary>
    public bool? IsPrime { get; init; }
    /// <summary>Whether the resubscription was a gift.</summary>
    public bool IsGift { get; init; }
    /// <summary>Whether the gifter is anonymous.</summary>
    public bool? GifterIsAnonymous { get; init; }
    /// <summary>The user ID of the gifter (null when anonymous).</summary>
    public string? GifterUserId { get; init; }
    /// <summary>The display name of the gifter (null when anonymous).</summary>
    public string? GifterUserName { get; init; }
    /// <summary>The login name of the gifter (null when anonymous).</summary>
    public string? GifterUserLogin { get; init; }
    /// <summary>True when the notice is for the start of a free trial by a user who subscribed before through Prime or a gift.</summary>
    public bool IsFreeTrial { get; init; }
}

/// <summary>A subscription gifted to one user.</summary>
public sealed class ChatNotificationSubGift
{
    /// <summary>The number of months the subscription is for.</summary>
    public int DurationMonths { get; init; }
    /// <summary>The gifter's total gifts in this channel; null when anonymous.</summary>
    public int? CumulativeTotal { get; init; }
    /// <summary>The user ID of the user who received the gift.</summary>
    public required string RecipientUserId { get; init; }
    /// <summary>The display name of the user who received the gift.</summary>
    public required string RecipientUserName { get; init; }
    /// <summary>The login name of the user who received the gift.</summary>
    public required string RecipientUserLogin { get; init; }
    /// <summary>1000, 2000 or 3000.</summary>
    public required string SubTier { get; init; }
    /// <summary>The associated community gift; null when not part of one.</summary>
    public string? CommunityGiftId { get; init; }
}

/// <summary>A gift of one or more subscriptions to the community.</summary>
public sealed class ChatNotificationCommunitySubGift
{
    /// <summary>The community gift's ID; the individual gifts carry it as <see cref="ChatNotificationSubGift.CommunityGiftId"/>.</summary>
    public required string Id { get; init; }
    /// <summary>The number of gifted subscriptions.</summary>
    public int Total { get; init; }
    /// <summary>1000, 2000 or 3000.</summary>
    public required string SubTier { get; init; }
    /// <summary>The gifter's total gifts in this channel; null when anonymous.</summary>
    public int? CumulativeTotal { get; init; }
}

/// <summary>A user continues a gifted subscription at their own expense.</summary>
public sealed class ChatNotificationGiftPaidUpgrade
{
    /// <summary>Whether the gifter is anonymous.</summary>
    public bool GifterIsAnonymous { get; init; }
    /// <summary>The user ID of the gifter (null when anonymous).</summary>
    public string? GifterUserId { get; init; }
    /// <summary>The display name of the gifter (null when anonymous).</summary>
    public string? GifterUserName { get; init; }
    /// <summary>Not in the field table (other gifter objects carry it); null when Twitch omits it.</summary>
    public string? GifterUserLogin { get; init; }
}

/// <summary>A user upgrades from a Prime to a paid subscription.</summary>
public sealed class ChatNotificationPrimePaidUpgrade
{
    /// <summary>1000, 2000 or 3000.</summary>
    public required string SubTier { get; init; }
}

/// <summary>The chatter received a gift subscription and gifts one in turn.</summary>
public sealed class ChatNotificationPayItForward
{
    /// <summary>The user ID of the user who received the chatter's gift; null when it went to the community.</summary>
    public string? RecipientUserId { get; init; }
    /// <summary>The display name of the user who received the chatter's gift; null when it went to the community.</summary>
    public string? RecipientUserName { get; init; }
    /// <summary>The login name of the user who received the chatter's gift; null when it went to the community.</summary>
    public string? RecipientUserLogin { get; init; }
    /// <summary>Whether the user who originally gifted the chatter's subscription is anonymous.</summary>
    public bool GifterIsAnonymous { get; init; }
    /// <summary>The user ID of the user who originally gifted the chatter's subscription; null when anonymous.</summary>
    public string? GifterUserId { get; init; }
    /// <summary>The display name of the user who originally gifted the chatter's subscription; null when anonymous.</summary>
    public string? GifterUserName { get; init; }
    /// <summary>The login name of the user who originally gifted the chatter's subscription; null when anonymous.</summary>
    public string? GifterUserLogin { get; init; }
}

/// <summary>An incoming raid.</summary>
public sealed class ChatNotificationRaid
{
    /// <summary>The raiding broadcaster's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The raiding broadcaster's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The raiding broadcaster's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The number of viewers in the raid.</summary>
    public int ViewerCount { get; init; }
    /// <summary>The URL of the raiding broadcaster's profile image.</summary>
    public required string ProfileImageUrl { get; init; }
}

/// <summary>Twitch sends an empty object for unraid notices.</summary>
public sealed class ChatNotificationUnraid;

/// <summary>An announcement in the chat.</summary>
public sealed class ChatNotificationAnnouncement
{
    /// <summary>The color of the announcement; empty when it was sent without one.</summary>
    public required string Color { get; init; }
}

/// <summary>A user earned a new Bits badge tier.</summary>
public sealed class ChatNotificationBitsBadgeTier
{
    /// <summary>The Bits badge tier earned, for example 100, 1000 or 10000.</summary>
    public int Tier { get; init; }
}

/// <summary>A donation to the broadcaster's charity campaign.</summary>
public sealed class ChatNotificationCharityDonation
{
    /// <summary>The charity's name.</summary>
    public required string CharityName { get; init; }
    /// <summary>The donated amount.</summary>
    public required ChatNotificationCharityAmount Amount { get; init; }
}

/// <summary>An amount in the currency's minor unit: value 550 with decimal_places 2 is 5.50.</summary>
public sealed class ChatNotificationCharityAmount
{
    /// <summary>The amount in minor units, for example cents.</summary>
    public int Value { get; init; }
    /// <summary>The number of decimal places of the currency, for example 2 for USD.</summary>
    public int DecimalPlaces { get; init; }
    /// <summary>The same value as <see cref="DecimalPlaces"/>; also reads the old JSON name decimal_place.</summary>
    [Obsolete("Twitch corrected decimal_place to decimal_places (November 2026). Use DecimalPlaces.")]
    // Generated deserialization assigns every init property, so an absent decimal_place (0) must not overwrite DecimalPlaces.
    public int DecimalPlace { get => DecimalPlaces; init { if (value != 0) DecimalPlaces = value; } }
    /// <summary>ISO 4217 currency code.</summary>
    public required string Currency { get; init; }
}

/// <summary>A user shares how many streams in a row they watched.</summary>
public sealed class ChatNotificationWatchStreak
{
    /// <summary>The number of consecutive streams watched.</summary>
    public int StreakCount { get; init; }
    /// <summary>The Channel Points awarded for the streak.</summary>
    public int ChannelPointsAwarded { get; init; }
}

/// <summary>A moderator celebrates the anniversary of becoming a moderator.</summary>
public sealed class ChatNotificationModiversary
{
    /// <summary>The number of months the user has been a moderator.</summary>
    public int Months { get; init; }
}

/// <summary>A summary of gifted Drops.</summary>
public sealed class ChatNotificationGiftedDropsSummary
{
    /// <summary>The number of users who received a gifted Drop.</summary>
    public int RecipientCount { get; init; }
}
