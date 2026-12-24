using System.Text.Json;
using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.EventSub.Events;

/// <summary>channel.update v2: the broadcaster changed the title, category, language or content classification labels.</summary>
public sealed class ChannelUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The channel's stream title.</summary>
    public required string Title { get; init; }
    /// <summary>The channel's language code, for example <c>en</c>.</summary>
    public required string Language { get; init; }
    /// <summary>The channel's category ID.</summary>
    public required string CategoryId { get; init; }
    /// <summary>The channel's category name.</summary>
    public required string CategoryName { get; init; }
    /// <summary>IDs of the content classification labels currently applied to the channel.</summary>
    public IReadOnlyList<string> ContentClassificationLabels { get; init => field = value ?? []; } = [];
}

/// <summary>channel.follow v2: a user followed the channel.</summary>
public sealed class ChannelFollowEvent
{
    /// <summary>The new follower's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The new follower's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The new follower's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>When the user followed the channel.</summary>
    public DateTimeOffset FollowedAt { get; init; }
}

/// <summary>channel.ad_break.begin v1: a midroll ad break started, manually or through Ads Manager.</summary>
public sealed class ChannelAdBreakBeginEvent
{
    /// <summary>Length of the ad break in seconds. Also accepts the quoted form shown in the official notification example.</summary>
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int DurationSeconds { get; init; }
    /// <summary>When the ad break began; viewers may see the ads with some delay.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>True when Ads Manager scheduled the ad. Also accepts the quoted form shown in the official notification example.</summary>
    [JsonConverter(typeof(BooleanOrStringConverter))]
    public bool IsAutomatic { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user that requested the ad; the broadcaster for automatic ads.</summary>
    public required string RequesterUserId { get; init; }
    /// <summary>The login name of the user who requested the ad.</summary>
    public required string RequesterUserLogin { get; init; }
    /// <summary>The display name of the user who requested the ad.</summary>
    public required string RequesterUserName { get; init; }

    /// <summary>Reads JSON booleans and the strings "true"/"false"; writes JSON booleans.</summary>
    internal sealed class BooleanOrStringConverter : JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.String when bool.TryParse(reader.GetString(), out var value) => value,
            _ => throw new JsonException("Expected a boolean."),
        };

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(writer);
            writer.WriteBooleanValue(value);
        }
    }
}

/// <summary>channel.raid v1: a broadcaster raided another channel.</summary>
public sealed class ChannelRaidEvent
{
    /// <summary>The raiding broadcaster's user ID.</summary>
    public required string FromBroadcasterUserId { get; init; }
    /// <summary>The raiding broadcaster's login name.</summary>
    public required string FromBroadcasterUserLogin { get; init; }
    /// <summary>The raiding broadcaster's display name.</summary>
    public required string FromBroadcasterUserName { get; init; }
    /// <summary>The raided broadcaster's user ID.</summary>
    public required string ToBroadcasterUserId { get; init; }
    /// <summary>The raided broadcaster's login name.</summary>
    public required string ToBroadcasterUserLogin { get; init; }
    /// <summary>The raided broadcaster's display name.</summary>
    public required string ToBroadcasterUserName { get; init; }
    /// <summary>The number of viewers in the raid.</summary>
    public int Viewers { get; init; }
}

/// <summary>channel.ban v1: a user was banned or timed out.</summary>
public sealed class ChannelBanEvent
{
    /// <summary>The banned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The banned user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The banned user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the moderator who banned the user.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who banned the user.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who banned the user.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>The reason for the ban; may be empty.</summary>
    public required string Reason { get; init; }
    /// <summary>When the user was banned or timed out.</summary>
    public DateTimeOffset BannedAt { get; init; }
    /// <summary>When the timeout ends; null (or an empty string on the wire) for permanent bans.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? EndsAt { get; init; }
    /// <summary>True for a permanent ban, false for a timeout.</summary>
    public bool IsPermanent { get; init; }
}

/// <summary>channel.unban v1: a user was unbanned.</summary>
public sealed class ChannelUnbanEvent
{
    /// <summary>The unbanned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The unbanned user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The unbanned user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the moderator who unbanned the user.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who unbanned the user.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who unbanned the user.</summary>
    public required string ModeratorUserName { get; init; }
}

/// <summary>channel.unban_request.create v1: a banned user created an unban request.</summary>
public sealed class ChannelUnbanRequestCreateEvent
{
    /// <summary>The unban request ID. Documented by Twitch but absent from some payloads (for example the Twitch CLI); null then.</summary>
    public string? Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who asks to be unbanned.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who asks to be unbanned.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who asks to be unbanned.</summary>
    public required string UserName { get; init; }
    /// <summary>The message sent with the unban request.</summary>
    public required string Text { get; init; }
    /// <summary>When the request was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
}

/// <summary>
/// channel.unban_request.resolve v1: an unban request was approved, denied or canceled.
/// The field table documents moderator_id/moderator_login/moderator_name while the official notification example sends
/// moderator_user_id/moderator_user_login/moderator_user_name; both spellings are read.
/// </summary>
public sealed class ChannelUnbanRequestResolveEvent
{
    /// <summary>The unban request ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The moderator who resolved the request, as named in the field table (optional).</summary>
    public string? ModeratorId { get; init; }
    /// <summary>The login name of the resolving moderator, as named in the field table (optional).</summary>
    public string? ModeratorLogin { get; init; }
    /// <summary>The display name of the resolving moderator, as named in the field table (optional).</summary>
    public string? ModeratorName { get; init; }
    /// <summary>The moderator who resolved the request, as named in the notification example (optional).</summary>
    public string? ModeratorUserId { get; init; }
    /// <summary>The login name of the resolving moderator, as named in the notification example (optional).</summary>
    public string? ModeratorUserLogin { get; init; }
    /// <summary>The display name of the resolving moderator, as named in the notification example (optional).</summary>
    public string? ModeratorUserName { get; init; }
    /// <summary>The user ID of the user who asks to be unbanned.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who asks to be unbanned.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who asks to be unbanned.</summary>
    public required string UserName { get; init; }
    /// <summary>Optional text supplied by the moderator or broadcaster.</summary>
    public string? ResolutionText { get; init; }
    /// <summary>approved, canceled or denied; kept as a string to tolerate new values.</summary>
    public required string Status { get; init; }
}

/// <summary>Fields shared by channel.moderate v1 and v2. Exactly the object that matches <see cref="Action"/> is non-null.</summary>
public abstract class ChannelModerateEventBase
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The channel where the action happened; null or equal to the broadcaster outside shared chat.</summary>
    public string? SourceBroadcasterUserId { get; init; }
    /// <summary>The login name of the channel where the action happened (may be null outside shared chat).</summary>
    public string? SourceBroadcasterUserLogin { get; init; }
    /// <summary>The display name of the channel where the action happened (may be null outside shared chat).</summary>
    public string? SourceBroadcasterUserName { get; init; }
    /// <summary>The user ID of the moderator who performed the action.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who performed the action.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who performed the action.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>
    /// ban, timeout, unban, untimeout, clear, emoteonly, emoteonlyoff, followers, followersoff, uniquechat, uniquechatoff, slow, slowoff,
    /// subscribers, subscribersoff, unraid, delete, unvip, vip, raid, add_blocked_term, add_permitted_term, remove_blocked_term,
    /// remove_permitted_term, mod, unmod, approve_unban_request, deny_unban_request, warn (v2), shared_chat_ban, shared_chat_timeout,
    /// shared_chat_untimeout, shared_chat_unban or shared_chat_delete; kept as a string to tolerate new values.
    /// </summary>
    public required string Action { get; init; }
    /// <summary>Set for followers.</summary>
    public ChannelModerateFollowers? Followers { get; init; }
    /// <summary>Set for slow.</summary>
    public ChannelModerateSlow? Slow { get; init; }
    /// <summary>Set for vip.</summary>
    public ChannelModerateUser? Vip { get; init; }
    /// <summary>Set for unvip.</summary>
    public ChannelModerateUser? Unvip { get; init; }
    /// <summary>Set for mod.</summary>
    public ChannelModerateUser? Mod { get; init; }
    /// <summary>Set for unmod.</summary>
    public ChannelModerateUser? Unmod { get; init; }
    /// <summary>Set for ban.</summary>
    public ChannelModerateBan? Ban { get; init; }
    /// <summary>Set for unban.</summary>
    public ChannelModerateUser? Unban { get; init; }
    /// <summary>Set for timeout.</summary>
    public ChannelModerateTimeout? Timeout { get; init; }
    /// <summary>Set for untimeout.</summary>
    public ChannelModerateUser? Untimeout { get; init; }
    /// <summary>Set for raid.</summary>
    public ChannelModerateRaid? Raid { get; init; }
    /// <summary>Set for unraid.</summary>
    public ChannelModerateUser? Unraid { get; init; }
    /// <summary>Set for delete.</summary>
    public ChannelModerateDelete? Delete { get; init; }
    /// <summary>Set for add_blocked_term, add_permitted_term, remove_blocked_term and remove_permitted_term.</summary>
    public ChannelModerateAutomodTerms? AutomodTerms { get; init; }
    /// <summary>Set for approve_unban_request and deny_unban_request.</summary>
    public ChannelModerateUnbanRequest? UnbanRequest { get; init; }
    /// <summary>Like <see cref="Ban"/>, for a channel in the shared chat session other than the subscribed broadcaster.</summary>
    public ChannelModerateBan? SharedChatBan { get; init; }
    /// <summary>Like <see cref="Unban"/>, for a channel in the shared chat session other than the subscribed broadcaster.</summary>
    public ChannelModerateUser? SharedChatUnban { get; init; }
    /// <summary>Like <see cref="Timeout"/>, for a channel in the shared chat session other than the subscribed broadcaster.</summary>
    public ChannelModerateTimeout? SharedChatTimeout { get; init; }
    /// <summary>Like <see cref="Untimeout"/>, for a channel in the shared chat session other than the subscribed broadcaster.</summary>
    public ChannelModerateUser? SharedChatUntimeout { get; init; }
    /// <summary>Like <see cref="Delete"/>, for a channel in the shared chat session other than the subscribed broadcaster.</summary>
    public ChannelModerateDelete? SharedChatDelete { get; init; }
}

/// <summary>channel.moderate v1: a moderator performed a moderation action.</summary>
public sealed class ChannelModerateEvent : ChannelModerateEventBase;

/// <summary>channel.moderate v2: a moderator performed a moderation action, including warnings.</summary>
public sealed class ChannelModerateEventV2 : ChannelModerateEventBase
{
    /// <summary>Set for warn.</summary>
    public ChannelModerateWarn? Warn { get; init; }
}

/// <summary>The followers-only setting of a channel.moderate followers action.</summary>
public sealed class ChannelModerateFollowers
{
    /// <summary>How long, in minutes, users must have followed to chat.</summary>
    public int FollowDurationMinutes { get; init; }
}

/// <summary>The slow mode setting of a channel.moderate slow action.</summary>
public sealed class ChannelModerateSlow
{
    /// <summary>Seconds users must wait between messages.</summary>
    public int WaitTimeSeconds { get; init; }
}

/// <summary>The target user of a channel.moderate vip, unvip, mod, unmod, unban, untimeout or unraid action.</summary>
public sealed class ChannelModerateUser
{
    /// <summary>The target user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The target user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The target user's display name.</summary>
    public required string UserName { get; init; }
}

/// <summary>The target of a channel.moderate ban action.</summary>
public sealed class ChannelModerateBan
{
    /// <summary>The banned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The banned user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The banned user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The reason for the ban; null when none was given.</summary>
    public string? Reason { get; init; }
}

/// <summary>The target of a channel.moderate timeout action.</summary>
public sealed class ChannelModerateTimeout
{
    /// <summary>The timed-out user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The timed-out user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The timed-out user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The reason for the timeout; null when none was given.</summary>
    public string? Reason { get; init; }
    /// <summary>When the timeout ends.</summary>
    public DateTimeOffset ExpiresAt { get; init; }
}

/// <summary>The target of a channel.moderate raid action.</summary>
public sealed class ChannelModerateRaid
{
    /// <summary>The raided broadcaster's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The raided broadcaster's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The raided broadcaster's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The number of viewers in the raid.</summary>
    public int ViewerCount { get; init; }
}

/// <summary>The deleted message of a channel.moderate delete action.</summary>
public sealed class ChannelModerateDelete
{
    /// <summary>The user ID of the user whose message was deleted.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user whose message was deleted.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user whose message was deleted.</summary>
    public required string UserName { get; init; }
    /// <summary>The message's ID.</summary>
    public required string MessageId { get; init; }
    /// <summary>The text of the deleted message.</summary>
    public required string MessageBody { get; init; }
}

/// <summary>The AutoMod term change of a channel.moderate add/remove blocked/permitted term action.</summary>
public sealed class ChannelModerateAutomodTerms
{
    /// <summary>add or remove.</summary>
    public required string Action { get; init; }
    /// <summary>blocked or permitted.</summary>
    public required string List { get; init; }
    /// <summary>The terms that were added or removed.</summary>
    public IReadOnlyList<string> Terms { get; init => field = value ?? []; } = [];
    /// <summary>True when the terms changed because of an AutoMod message approve or deny action.</summary>
    public bool FromAutomod { get; init; }
}

/// <summary>The resolution of a channel.moderate approve_unban_request or deny_unban_request action.</summary>
public sealed class ChannelModerateUnbanRequest
{
    /// <summary>Whether the unban request was approved.</summary>
    public bool IsApproved { get; init; }
    /// <summary>The user ID of the user who asked to be unbanned.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who asked to be unbanned.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who asked to be unbanned.</summary>
    public required string UserName { get; init; }
    /// <summary>The moderator's message to the user; null when there is none.</summary>
    public string? ModeratorMessage { get; init; }
}

/// <summary>The target of a channel.moderate v2 warn action.</summary>
public sealed class ChannelModerateWarn
{
    /// <summary>The warned user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The warned user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The warned user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The reason for the warning; null when none was given.</summary>
    public string? Reason { get; init; }
    /// <summary>Chat rules cited for the warning; null when none were cited.</summary>
    public IReadOnlyList<string>? ChatRulesCited { get; init; }
}

/// <summary>channel.moderator.add v1: a user became a moderator.</summary>
public sealed class ChannelModeratorAddEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The new moderator's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The new moderator's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The new moderator's display name.</summary>
    public required string UserName { get; init; }
}

/// <summary>channel.moderator.remove v1: a user lost moderator status.</summary>
public sealed class ChannelModeratorRemoveEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The former moderator's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The former moderator's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The former moderator's display name.</summary>
    public required string UserName { get; init; }
}

/// <summary>channel.vip.add v1: a user became a VIP.</summary>
public sealed class ChannelVipAddEvent
{
    /// <summary>The new VIP's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The new VIP's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The new VIP's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
}

/// <summary>channel.vip.remove v1: a user lost VIP status.</summary>
public sealed class ChannelVipRemoveEvent
{
    /// <summary>The former VIP's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The former VIP's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The former VIP's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
}

/// <summary>channel.shield_mode.begin v1: Shield Mode was activated.</summary>
public sealed class ChannelShieldModeBeginEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The moderator who activated Shield Mode; equals the broadcaster when they did it themselves.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who activated Shield Mode.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who activated Shield Mode.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>When Shield Mode was activated.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>channel.shield_mode.end v1: Shield Mode was deactivated.</summary>
public sealed class ChannelShieldModeEndEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The moderator who deactivated Shield Mode; equals the broadcaster when they did it themselves.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who deactivated Shield Mode.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who deactivated Shield Mode.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>When Shield Mode was deactivated.</summary>
    public DateTimeOffset EndedAt { get; init; }
}

/// <summary>channel.shoutout.create v1: the broadcaster sent a Shoutout.</summary>
public sealed class ChannelShoutoutCreateEvent
{
    /// <summary>The user ID of the broadcaster who sent the Shoutout.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The login name of the broadcaster who sent the Shoutout.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The display name of the broadcaster who sent the Shoutout.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the broadcaster who received the Shoutout.</summary>
    public required string ToBroadcasterUserId { get; init; }
    /// <summary>The login name of the broadcaster who received the Shoutout.</summary>
    public required string ToBroadcasterUserLogin { get; init; }
    /// <summary>The display name of the broadcaster who received the Shoutout.</summary>
    public required string ToBroadcasterUserName { get; init; }
    /// <summary>The moderator who sent the Shoutout; equals the broadcaster when they did it themselves.</summary>
    public required string ModeratorUserId { get; init; }
    /// <summary>The login name of the moderator who sent the Shoutout.</summary>
    public required string ModeratorUserLogin { get; init; }
    /// <summary>The display name of the moderator who sent the Shoutout.</summary>
    public required string ModeratorUserName { get; init; }
    /// <summary>Viewers of the broadcaster's stream at the time of the Shoutout.</summary>
    public int ViewerCount { get; init; }
    /// <summary>When the Shoutout was sent.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the broadcaster may send a Shoutout to a different broadcaster.</summary>
    public DateTimeOffset CooldownEndsAt { get; init; }
    /// <summary>When the broadcaster may shout out the same broadcaster again.</summary>
    public DateTimeOffset TargetCooldownEndsAt { get; init; }
}

/// <summary>channel.shoutout.receive v1: the broadcaster received a Shoutout (only when Twitch posts it to the activity feed).</summary>
public sealed class ChannelShoutoutReceiveEvent
{
    /// <summary>The user ID of the broadcaster who received the Shoutout.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The login name of the broadcaster who received the Shoutout.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The display name of the broadcaster who received the Shoutout.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the broadcaster who sent the Shoutout.</summary>
    public required string FromBroadcasterUserId { get; init; }
    /// <summary>The login name of the broadcaster who sent the Shoutout.</summary>
    public required string FromBroadcasterUserLogin { get; init; }
    /// <summary>The display name of the broadcaster who sent the Shoutout.</summary>
    public required string FromBroadcasterUserName { get; init; }
    /// <summary>Viewers of the sending broadcaster's stream at the time of the Shoutout.</summary>
    public int ViewerCount { get; init; }
    /// <summary>When the Shoutout was sent.</summary>
    public DateTimeOffset StartedAt { get; init; }
}
