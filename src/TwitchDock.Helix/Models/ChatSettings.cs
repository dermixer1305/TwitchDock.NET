namespace TwitchDock.Helix.Models;

/// <summary>A broadcaster's chat settings. Durations are null while their mode is off.</summary>
public sealed class ChatSettings
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Whether messages may contain only emotes.</summary>
    public bool EmoteMode { get; init; }
    /// <summary>Whether only followers may chat.</summary>
    public bool FollowerMode { get; init; }
    /// <summary>Minutes a user must follow before chatting.</summary>
    public int? FollowerModeDuration { get; init; }
    /// <summary>Returned only for user tokens with moderator:read:chat_settings.</summary>
    public string? ModeratorId { get; init; }
    /// <summary>Get Chat Settings returns this only when a moderator ID of a moderator was supplied with moderator:read:chat_settings.</summary>
    public bool? NonModeratorChatDelay { get; init; }
    /// <summary>Delay in seconds; returned under the same conditions as <see cref="NonModeratorChatDelay"/>.</summary>
    public int? NonModeratorChatDelayDuration { get; init; }
    /// <summary>Whether users must wait between two messages.</summary>
    public bool SlowMode { get; init; }
    /// <summary>Seconds a user must wait between messages.</summary>
    public int? SlowModeWaitTime { get; init; }
    /// <summary>Whether only subscribers may chat.</summary>
    public bool SubscriberMode { get; init; }
    /// <summary>Whether users may post only unique messages.</summary>
    public bool UniqueChatMode { get; init; }
}

/// <summary>Chat settings to change. Null omits a field; false and zero are serialized explicitly.</summary>
public sealed class UpdateChatSettingsRequest
{
    /// <summary>Whether messages may contain only emotes.</summary>
    public bool? EmoteMode { get; init; }
    /// <summary>Whether only followers may chat.</summary>
    public bool? FollowerMode { get; init; }
    /// <summary>0 (no restriction) through 129600 minutes. Requires <see cref="FollowerMode"/> = true; omit it to use the default 0.</summary>
    public int? FollowerModeDuration { get; init; }
    /// <summary>Whether to delay messages briefly so that moderators and bots can remove them before viewers see them.</summary>
    public bool? NonModeratorChatDelay { get; init; }
    /// <summary>2, 4 or 6 seconds. Required when <see cref="NonModeratorChatDelay"/> is true.</summary>
    public int? NonModeratorChatDelayDuration { get; init; }
    /// <summary>Whether users must wait between two messages.</summary>
    public bool? SlowMode { get; init; }
    /// <summary>3 through 120 seconds. Requires <see cref="SlowMode"/> = true; omit it to use the default 30.</summary>
    public int? SlowModeWaitTime { get; init; }
    /// <summary>Whether only subscribers may chat.</summary>
    public bool? SubscriberMode { get; init; }
    /// <summary>Whether users may post only unique messages.</summary>
    public bool? UniqueChatMode { get; init; }
}

/// <summary>Body of Send Chat Announcement.</summary>
public sealed class SendChatAnnouncementRequest
{
    /// <summary>1 to 500 Unicode code points.</summary>
    public required string Message { get; init; }
    /// <summary>Case-sensitive: blue, green, orange, purple or primary (default, the channel accent color).</summary>
    public string? Color { get; init; }
    /// <summary>App tokens only. Twitch defaults to true (source channel only) during shared chat.</summary>
    public bool? ForSourceOnly { get; init; }
}

/// <summary>The message currently pinned in a chat.</summary>
public sealed class PinnedChatMessage
{
    /// <summary>The ID of the pinned message.</summary>
    public required string MessageId { get; init; }
    /// <summary>The channel in which the message is pinned.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The user ID of the user who sent the pinned message.</summary>
    public required string SenderUserId { get; init; }
    /// <summary>The login name of the user who sent the pinned message.</summary>
    public required string SenderUserLogin { get; init; }
    /// <summary>The display name of the user who sent the pinned message.</summary>
    public required string SenderUserName { get; init; }
    /// <summary>The user ID of the user who pinned the message.</summary>
    public required string PinnedByUserId { get; init; }
    /// <summary>The login name of the user who pinned the message.</summary>
    public required string PinnedByUserLogin { get; init; }
    /// <summary>The display name of the user who pinned the message.</summary>
    public required string PinnedByUserName { get; init; }
    /// <summary>The content of the pinned message; null when it is not available.</summary>
    public PinnedChatMessageContent? Message { get; init; }
    /// <summary>When the message was pinned.</summary>
    public DateTimeOffset StartsAt { get; init; }
    /// <summary>Null when the message stays pinned until the stream ends.</summary>
    public DateTimeOffset? EndsAt { get; init; }
    /// <summary>When the pin was last updated.</summary>
    public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>The content of a pinned message.</summary>
public sealed class PinnedChatMessageContent
{
    /// <summary>The whole message as plain text.</summary>
    public required string Text { get; init; }
    /// <summary>The message split into text, emotes, Cheermotes and mentions, in order.</summary>
    public IReadOnlyList<PinnedChatFragment> Fragments { get; init => field = value ?? []; } = [];
}

/// <summary>One part of a pinned message.</summary>
public sealed class PinnedChatFragment
{
    /// <summary>text, emote, cheermote or mention.</summary>
    public required string Type { get; init; }
    /// <summary>The fragment's text.</summary>
    public required string Text { get; init; }
    /// <summary>Details of a Cheermote fragment; otherwise null.</summary>
    public PinnedChatCheermote? Cheermote { get; init; }
    /// <summary>Details of an emote fragment; otherwise null.</summary>
    public PinnedChatEmoticon? Emote { get; init; }
    /// <summary>Details of a mention fragment; otherwise null.</summary>
    public PinnedChatMention? Mention { get; init; }
}

/// <summary>Cheermote metadata of a Cheermote fragment.</summary>
public sealed class PinnedChatCheermote
{
    /// <summary>The name part of the Cheermote.</summary>
    public required string Prefix { get; init; }
    /// <summary>The number of Bits cheered.</summary>
    public int Bits { get; init; }
    /// <summary>The Cheermote's tier level.</summary>
    public int Tier { get; init; }
}

/// <summary>Emote metadata of an emote fragment.</summary>
public sealed class PinnedChatEmoticon
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote set the emote belongs to.</summary>
    public required string EmoteSetId { get; init; }
    /// <summary>The user ID of the emote's owner.</summary>
    public required string OwnerId { get; init; }
    /// <summary><c>animated</c> when the emote is animated; otherwise <c>static</c>.</summary>
    public IReadOnlyList<string> Format { get; init => field = value ?? []; } = [];
}

/// <summary>The user mentioned in a mention fragment.</summary>
public sealed class PinnedChatMention
{
    /// <summary>The mentioned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The mentioned user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The mentioned user's display name.</summary>
    public required string UserName { get; init; }
}

/// <summary>The name color a user chose for chat.</summary>
public sealed class UserChatColor
{
    /// <summary>The user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>Hex color code such as #9146FF; empty when the user has not chosen a color.</summary>
    public string Color { get; init => field = value ?? ""; } = "";
}

/// <summary>An active shared chat session in which several channels share one chat.</summary>
public sealed class SharedChatSession
{
    /// <summary>The shared chat session's ID.</summary>
    public required string SessionId { get; init; }
    /// <summary>The user ID of the channel hosting the session.</summary>
    public required string HostBroadcasterId { get; init; }
    /// <summary>The channels that take part. Channels that were only invited or that left are not included.</summary>
    public IReadOnlyList<SharedChatParticipant> Participants { get; init => field = value ?? []; } = [];
    /// <summary>When the session was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
    /// <summary>When the session was last updated.</summary>
    public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>A channel that takes part in a shared chat session.</summary>
public sealed class SharedChatParticipant
{
    /// <summary>The user ID of the participating channel.</summary>
    public required string BroadcasterId { get; init; }
}
