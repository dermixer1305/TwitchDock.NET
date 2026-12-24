using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.EventSub.Events;

// Discriminators such as type, tier, status and color stay strings so new Twitch values do not break deserialization.
// Lists coalesce in their init accessor: the source generator passes null for absent init-only properties (for example
// top_predictors in channel.prediction.begin), which would otherwise override the empty-list initializer.

/// <summary>channel.bits.use v1: Bits were used for a cheer, a Power-up or a custom Power-up.</summary>
public sealed class ChannelBitsUseEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who used the Bits.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who used the Bits.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who used the Bits.</summary>
    public required string UserName { get; init; }
    /// <summary>The number of Bits used.</summary>
    public long Bits { get; init; }
    /// <summary>cheer, power_up or custom_power_up.</summary>
    public required string Type { get; init; }
    /// <summary>The chat message with fragments; null when the Bits use carries no message.</summary>
    public ChannelBitsUseMessage? Message { get; init; }
    /// <summary>The built-in Power-up; null unless <see cref="Type"/> is power_up.</summary>
    public ChannelBitsUsePowerUp? PowerUp { get; init; }
    /// <summary>The custom Power-up; null unless <see cref="Type"/> is custom_power_up.</summary>
    public ChannelBitsUseCustomPowerUp? CustomPowerUp { get; init; }
}

/// <summary>The chat message that came with a use of Bits.</summary>
public sealed class ChannelBitsUseMessage
{
    /// <summary>The whole message as plain text.</summary>
    public required string Text { get; init; }
    /// <summary>The message split into text, emotes and Cheermotes, in order.</summary>
    public IReadOnlyList<ChannelBitsUseMessageFragment> Fragments { get => _fragments; init => _fragments = value ?? []; }
    private readonly IReadOnlyList<ChannelBitsUseMessageFragment> _fragments = [];
}

/// <summary>One part of a message that came with a use of Bits.</summary>
public sealed class ChannelBitsUseMessageFragment
{
    /// <summary>The fragment's text.</summary>
    public required string Text { get; init; }
    /// <summary>text, cheermote or emote.</summary>
    public required string Type { get; init; }
    /// <summary>Details of an emote fragment; otherwise null.</summary>
    public ChannelBitsUseEmote? Emote { get; init; }
    /// <summary>Details of a Cheermote fragment; otherwise null.</summary>
    public ChannelBitsUseCheermote? Cheermote { get; init; }
}

/// <summary>The emote of an emote fragment.</summary>
public sealed class ChannelBitsUseEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote set the emote belongs to.</summary>
    public required string EmoteSetId { get; init; }
    /// <summary>The user ID of the broadcaster who owns the emote.</summary>
    public required string OwnerId { get; init; }
    /// <summary>animated and/or static.</summary>
    public IReadOnlyList<string> Format { get => _format; init => _format = value ?? []; }
    private readonly IReadOnlyList<string> _format = [];
}

/// <summary>The Cheermote of a Cheermote fragment.</summary>
public sealed class ChannelBitsUseCheermote
{
    /// <summary>The name part of the Cheermote; the full Cheermote is the prefix plus the Bits.</summary>
    public required string Prefix { get; init; }
    /// <summary>The number of Bits cheered.</summary>
    public long Bits { get; init; }
    /// <summary>The Cheermote's tier level.</summary>
    public int Tier { get; init; }
}

/// <summary>The built-in Power-up the Bits were used for.</summary>
public sealed class ChannelBitsUsePowerUp
{
    /// <summary>message_effect, celebration or gigantify_an_emote.</summary>
    public required string Type { get; init; }
    /// <summary>The emote of the Power-up; null when it has none.</summary>
    public ChannelBitsUsePowerUpEmote? Emote { get; init; }
    /// <summary>The ID of the message effect; null unless <see cref="Type"/> is message_effect.</summary>
    public string? MessageEffectId { get; init; }
}

/// <summary>The emote used with a Power-up.</summary>
public sealed class ChannelBitsUsePowerUpEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote's name: the text viewers type in chat to show it.</summary>
    public required string Name { get; init; }
}

/// <summary>The custom Power-up the Bits were used for.</summary>
public sealed class ChannelBitsUseCustomPowerUp
{
    /// <summary>The custom Power-up's title.</summary>
    public required string Title { get; init; }
    /// <summary>The custom Power-up's ID.</summary>
    public required string RewardId { get; init; }
}

/// <summary>channel.subscribe v1: a new subscription (resubscriptions are not included).</summary>
public sealed class ChannelSubscribeEvent
{
    /// <summary>The subscriber's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The subscriber's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The subscriber's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>1000, 2000 or 3000.</summary>
    public required string Tier { get; init; }
    /// <summary>Whether the subscription was a gift.</summary>
    public bool IsGift { get; init; }
    /// <summary>True when the subscription starts as a free trial; the event is sent before the first payment.</summary>
    public bool IsFreeTrial { get; init; }
}

/// <summary>channel.subscription.end v1: a subscription expired.</summary>
public sealed class ChannelSubscriptionEndEvent
{
    /// <summary>The user ID of the user whose subscription ended.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user whose subscription ended.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user whose subscription ended.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>1000, 2000 or 3000.</summary>
    public required string Tier { get; init; }
    /// <summary>Whether the ended subscription was a gift.</summary>
    public bool IsGift { get; init; }
    /// <summary>True when the ended subscription was a free trial the user never paid for.</summary>
    public bool IsFreeTrial { get; init; }
}

/// <summary>channel.subscription.gift v1: a user gifted one or more subscriptions.</summary>
public sealed class ChannelSubscriptionGiftEvent
{
    /// <summary>The gifter; null for anonymous gifts.</summary>
    public string? UserId { get; init; }
    /// <summary>The gifter's login name; null for anonymous gifts.</summary>
    public string? UserLogin { get; init; }
    /// <summary>The gifter's display name; null for anonymous gifts.</summary>
    public string? UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The number of subscriptions in this gift.</summary>
    public int Total { get; init; }
    /// <summary>1000, 2000 or 3000.</summary>
    public required string Tier { get; init; }
    /// <summary>Subscriptions this user has gifted in the channel; null for anonymous gifts or when the gifter does not share it.</summary>
    public int? CumulativeTotal { get; init; }
    /// <summary>Whether the gifter is anonymous.</summary>
    public bool IsAnonymous { get; init; }
}

/// <summary>channel.subscription.message v1: a user sent a resubscription chat message.</summary>
public sealed class ChannelSubscriptionMessageEvent
{
    /// <summary>The subscriber's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The subscriber's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The subscriber's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>1000, 2000 or 3000.</summary>
    public required string Tier { get; init; }
    /// <summary>The resubscription message with its emotes.</summary>
    public required MessageWithEmoteRanges Message { get; init; }
    /// <summary>The total number of months the user has subscribed.</summary>
    public int CumulativeMonths { get; init; }
    /// <summary>Null when the user does not share their streak.</summary>
    public int? StreakMonths { get; init; }
    /// <summary>The number of months the subscription is for.</summary>
    public int DurationMonths { get; init; }
}

/// <summary>A message with emote positions, as sent by channel.subscription.message and automatic reward redemptions v1.</summary>
public sealed class MessageWithEmoteRanges
{
    /// <summary>The message as plain text.</summary>
    public required string Text { get; init; }
    /// <summary>The emotes in the message with their positions.</summary>
    public IReadOnlyList<MessageEmoteRange> Emotes { get => _emotes; init => _emotes = value ?? []; }
    private readonly IReadOnlyList<MessageEmoteRange> _emotes = [];
}

/// <summary>An emote ID and the inclusive character positions where it appears in the text.</summary>
public sealed class MessageEmoteRange
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The index of the emote's first character.</summary>
    public int Begin { get; init; }
    /// <summary>The index of the emote's last character.</summary>
    public int End { get; init; }
}

/// <summary>channel.cheer v1: a user cheered Bits.</summary>
public sealed class ChannelCheerEvent
{
    /// <summary>Whether the user cheered anonymously.</summary>
    public bool IsAnonymous { get; init; }
    /// <summary>The cheering user; null when <see cref="IsAnonymous"/> is true.</summary>
    public string? UserId { get; init; }
    /// <summary>The login name of the cheering user; null when <see cref="IsAnonymous"/> is true.</summary>
    public string? UserLogin { get; init; }
    /// <summary>The display name of the cheering user; null when <see cref="IsAnonymous"/> is true.</summary>
    public string? UserName { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The message sent with the cheer.</summary>
    public required string Message { get; init; }
    /// <summary>The number of Bits cheered.</summary>
    public long Bits { get; init; }
}

/// <summary>channel.channel_points_automatic_reward_redemption.add v1.</summary>
public sealed class ChannelPointsAutomaticRewardRedemptionAddEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who redeemed the reward.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who redeemed the reward.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who redeemed the reward.</summary>
    public required string UserName { get; init; }
    /// <summary>The redemption's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The automatic reward that was redeemed.</summary>
    public required ChannelPointsAutomaticReward Reward { get; init; }
    /// <summary>The user message; nullable because rewards such as emote unlocks may not carry one.</summary>
    public MessageWithEmoteRanges? Message { get; init; }
    /// <summary>The text the user entered, when the reward requires input.</summary>
    public string? UserInput { get; init; }
    /// <summary>When the reward was redeemed.</summary>
    public DateTimeOffset RedeemedAt { get; init; }
}

/// <summary>The automatic reward in a v1 redemption.</summary>
public sealed class ChannelPointsAutomaticReward
{
    /// <summary>For example send_highlighted_message, single_message_bypass_sub_mode, random_sub_emote_unlock, chosen_sub_emote_unlock, chosen_modified_sub_emote_unlock, message_effect, gigantify_an_emote or celebration.</summary>
    public required string Type { get; init; }
    /// <summary>The reward's price in Channel Points.</summary>
    public long Cost { get; init; }
    /// <summary>The unlocked emote; null when the reward unlocks none.</summary>
    public ChannelPointsRewardEmote? UnlockedEmote { get; init; }
}

/// <summary>channel.channel_points_automatic_reward_redemption.add v2: the reward reports its Channel Points and the message uses fragments.</summary>
public sealed class ChannelPointsAutomaticRewardRedemptionAddEventV2
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who redeemed the reward.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who redeemed the reward.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who redeemed the reward.</summary>
    public required string UserName { get; init; }
    /// <summary>The redemption's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The automatic reward that was redeemed.</summary>
    public required ChannelPointsAutomaticRewardV2 Reward { get; init; }
    /// <summary>The user's message with fragments; null when the reward carries none.</summary>
    public ChannelPointsAutomaticRewardMessageV2? Message { get; init; }
    /// <summary>When the reward was redeemed.</summary>
    public DateTimeOffset RedeemedAt { get; init; }
}

/// <summary>The automatic reward in a v2 redemption.</summary>
public sealed class ChannelPointsAutomaticRewardV2
{
    /// <summary>For example send_highlighted_message, single_message_bypass_sub_mode, random_sub_emote_unlock, chosen_sub_emote_unlock or chosen_modified_sub_emote_unlock.</summary>
    public required string Type { get; init; }
    /// <summary>The Channel Points used.</summary>
    public long ChannelPoints { get; init; }
    /// <summary>The emote of the reward; null when it has none.</summary>
    public ChannelPointsRewardEmote? Emote { get; init; }
}

/// <summary>An emote of an automatic Channel Points reward.</summary>
public sealed class ChannelPointsRewardEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote's name: the text viewers type in chat to show it.</summary>
    public required string Name { get; init; }
}

/// <summary>The message sent with an automatic reward redemption.</summary>
public sealed class ChannelPointsAutomaticRewardMessageV2
{
    /// <summary>The whole message as plain text.</summary>
    public required string Text { get; init; }
    /// <summary>The message split into text and emotes, in order.</summary>
    public IReadOnlyList<ChannelPointsAutomaticRewardMessageFragment> Fragments { get => _fragments; init => _fragments = value ?? []; }
    private readonly IReadOnlyList<ChannelPointsAutomaticRewardMessageFragment> _fragments = [];
}

/// <summary>One part of a message sent with an automatic reward redemption.</summary>
public sealed class ChannelPointsAutomaticRewardMessageFragment
{
    /// <summary>The fragment's text.</summary>
    public required string Text { get; init; }
    /// <summary>text or emote.</summary>
    public required string Type { get; init; }
    /// <summary>Details of an emote fragment; otherwise null.</summary>
    public ChannelPointsFragmentEmote? Emote { get; init; }
}

/// <summary>The emote of an emote fragment.</summary>
public sealed class ChannelPointsFragmentEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
}

/// <summary>Shared payload of the channel.channel_points_custom_reward add, update and remove events.</summary>
public abstract class ChannelPointsCustomRewardEventBase
{
    /// <summary>The reward's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>Whether the reward is enabled. Viewers don't see disabled rewards.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>Whether the reward is paused; viewers can't redeem a paused reward.</summary>
    public bool IsPaused { get; init; }
    /// <summary>Whether the reward is in stock; viewers can't redeem a reward that is out of stock.</summary>
    public bool IsInStock { get; init; }
    /// <summary>The reward's title.</summary>
    public required string Title { get; init; }
    /// <summary>The reward's price in Channel Points.</summary>
    public long Cost { get; init; }
    /// <summary>The reward's description, shown to viewers when they redeem it.</summary>
    public required string Prompt { get; init; }
    /// <summary>Whether the viewer must enter text when redeeming the reward.</summary>
    public bool IsUserInputRequired { get; init; }
    /// <summary>Whether redemptions are fulfilled immediately instead of passing through the request queue.</summary>
    public bool ShouldRedemptionsSkipRequestQueue { get; init; }
    /// <summary>The limit on redemptions per live stream.</summary>
    public required ChannelPointsRewardLimit MaxPerStream { get; init; }
    /// <summary>The limit on redemptions per user and live stream.</summary>
    public required ChannelPointsRewardLimit MaxPerUserPerStream { get; init; }
    /// <summary>Hex color with a # prefix, for example #FA1ED2.</summary>
    public required string BackgroundColor { get; init; }
    /// <summary>Custom images; null when none were uploaded.</summary>
    public ChannelPointsRewardImage? Image { get; init; }
    /// <summary>Twitch's default images for the reward.</summary>
    public required ChannelPointsRewardImage DefaultImage { get; init; }
    /// <summary>The cooldown between redemptions.</summary>
    public required ChannelPointsRewardCooldown GlobalCooldown { get; init; }
    /// <summary>Null when the reward is not on cooldown.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? CooldownExpiresAt { get; init; }
    /// <summary>Null when the stream is offline or max_per_stream is disabled.</summary>
    public long? RedemptionsRedeemedCurrentStream { get; init; }
}

/// <summary>channel.channel_points_custom_reward.add v1.</summary>
public sealed class ChannelPointsCustomRewardAddEvent : ChannelPointsCustomRewardEventBase;

/// <summary>channel.channel_points_custom_reward.update v1.</summary>
public sealed class ChannelPointsCustomRewardUpdateEvent : ChannelPointsCustomRewardEventBase;

/// <summary>channel.channel_points_custom_reward.remove v1.</summary>
public sealed class ChannelPointsCustomRewardRemoveEvent : ChannelPointsCustomRewardEventBase;

/// <summary>max_per_stream or max_per_user_per_stream.</summary>
public sealed class ChannelPointsRewardLimit
{
    /// <summary>Whether the limit applies.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>The maximum number of redemptions.</summary>
    public long Value { get; init; }
}

/// <summary>The cooldown between redemptions of a custom reward.</summary>
public sealed class ChannelPointsRewardCooldown
{
    /// <summary>Whether the cooldown applies.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>The cooldown in seconds.</summary>
    public long Seconds { get; init; }
}

/// <summary>Image URLs of a custom reward in three sizes.</summary>
public sealed class ChannelPointsRewardImage
{
    /// <summary>The URL of the small image.</summary>
    [JsonPropertyName("url_1x")]
    public required string Url1x { get; init; }
    /// <summary>The URL of the medium image.</summary>
    [JsonPropertyName("url_2x")]
    public required string Url2x { get; init; }
    /// <summary>The URL of the large image.</summary>
    [JsonPropertyName("url_4x")]
    public required string Url4x { get; init; }
}

/// <summary>Shared payload of the channel.channel_points_custom_reward_redemption add and update events.</summary>
public abstract class ChannelPointsCustomRewardRedemptionEventBase
{
    /// <summary>The redemption's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who redeemed the reward.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who redeemed the reward.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who redeemed the reward.</summary>
    public required string UserName { get; init; }
    /// <summary>Empty when the user provided no input.</summary>
    public required string UserInput { get; init; }
    /// <summary>unknown, unfulfilled, fulfilled or canceled.</summary>
    public required string Status { get; init; }
    /// <summary>The reward as it was when redeemed.</summary>
    public required ChannelPointsRewardInfo Reward { get; init; }
    /// <summary>When the reward was redeemed.</summary>
    public DateTimeOffset RedeemedAt { get; init; }
}

/// <summary>channel.channel_points_custom_reward_redemption.add v1.</summary>
public sealed class ChannelPointsCustomRewardRedemptionAddEvent : ChannelPointsCustomRewardRedemptionEventBase;

/// <summary>channel.channel_points_custom_reward_redemption.update v1; the status is fulfilled or canceled.</summary>
public sealed class ChannelPointsCustomRewardRedemptionUpdateEvent : ChannelPointsCustomRewardRedemptionEventBase;

/// <summary>The custom reward a redemption belongs to.</summary>
public sealed class ChannelPointsRewardInfo
{
    /// <summary>The reward's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The reward's title.</summary>
    public required string Title { get; init; }
    /// <summary>The reward's price in Channel Points.</summary>
    public long Cost { get; init; }
    /// <summary>The reward's description, shown to viewers when they redeem it.</summary>
    public required string Prompt { get; init; }
}

/// <summary>channel.custom_power_up_redemption.add v1: a viewer redeemed a custom Power-up.</summary>
public sealed class ChannelCustomPowerUpRedemptionAddEvent
{
    /// <summary>The redemption's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who redeemed the Power-up.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who redeemed the Power-up.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who redeemed the Power-up.</summary>
    public required string UserName { get; init; }
    /// <summary>Empty when the user provided no input.</summary>
    public required string UserInput { get; init; }
    /// <summary>unknown, unfulfilled, fulfilled or canceled.</summary>
    public required string Status { get; init; }
    /// <summary>The custom Power-up as it was when redeemed.</summary>
    public required ChannelCustomPowerUpInfo CustomPowerUp { get; init; }
    /// <summary>When the Power-up was redeemed.</summary>
    public DateTimeOffset RedeemedAt { get; init; }
}

/// <summary>The custom Power-up a redemption belongs to.</summary>
public sealed class ChannelCustomPowerUpInfo
{
    /// <summary>The Power-up's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The Power-up's title.</summary>
    public required string Title { get; init; }
    /// <summary>The Power-up's price in Bits.</summary>
    public long Bits { get; init; }
    /// <summary>The Power-up's description, shown to viewers when they redeem it.</summary>
    public required string Prompt { get; init; }
}

/// <summary>Shared payload of the channel.poll begin, progress and end events.</summary>
public abstract class ChannelPollEventBase
{
    /// <summary>The poll's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The question viewers vote on.</summary>
    public required string Title { get; init; }
    /// <summary>Vote counts are zero in channel.poll.begin, which does not send them.</summary>
    public IReadOnlyList<ChannelPollChoice> Choices { get => _choices; init => _choices = value ?? []; }
    private readonly IReadOnlyList<ChannelPollChoice> _choices = [];
    /// <summary>Bits voting is no longer supported; Twitch sends false and 0.</summary>
    public required ChannelPollVoting BitsVoting { get; init; }
    /// <summary>Whether and at what price viewers can cast additional votes with Channel Points.</summary>
    public required ChannelPollVoting ChannelPointsVoting { get; init; }
    /// <summary>When the poll began.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>channel.poll.begin v1.</summary>
public sealed class ChannelPollBeginEvent : ChannelPollEventBase
{
    /// <summary>When the poll will end.</summary>
    public DateTimeOffset EndsAt { get; init; }
}

/// <summary>channel.poll.progress v1.</summary>
public sealed class ChannelPollProgressEvent : ChannelPollEventBase
{
    /// <summary>When the poll will end.</summary>
    public DateTimeOffset EndsAt { get; init; }
}

/// <summary>channel.poll.end v1.</summary>
public sealed class ChannelPollEndEvent : ChannelPollEventBase
{
    /// <summary>completed, archived or terminated.</summary>
    public required string Status { get; init; }
    /// <summary>When the poll ended.</summary>
    public DateTimeOffset EndedAt { get; init; }
}

/// <summary>A choice of a poll with its votes.</summary>
public sealed class ChannelPollChoice
{
    /// <summary>The choice's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The choice's text.</summary>
    public required string Title { get; init; }
    /// <summary>Not used; always 0.</summary>
    public long BitsVotes { get; init; }
    /// <summary>The votes cast with Channel Points.</summary>
    public long ChannelPointsVotes { get; init; }
    /// <summary>All votes for this choice.</summary>
    public long Votes { get; init; }
}

/// <summary>bits_voting or channel_points_voting.</summary>
public sealed class ChannelPollVoting
{
    /// <summary>Whether this kind of voting is enabled.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>The Bits or Channel Points an additional vote costs.</summary>
    public long AmountPerVote { get; init; }
}

/// <summary>Shared payload of the channel.prediction begin, progress, lock and end events.</summary>
public abstract class ChannelPredictionEventBase
{
    /// <summary>The prediction's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The question the prediction asks.</summary>
    public required string Title { get; init; }
    /// <summary>channel.prediction.begin sends only id, title and color for each outcome.</summary>
    public IReadOnlyList<ChannelPredictionOutcome> Outcomes { get => _outcomes; init => _outcomes = value ?? []; }
    private readonly IReadOnlyList<ChannelPredictionOutcome> _outcomes = [];
    /// <summary>When the prediction began.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>channel.prediction.begin v1.</summary>
public sealed class ChannelPredictionBeginEvent : ChannelPredictionEventBase
{
    /// <summary>When the prediction will be locked automatically.</summary>
    public DateTimeOffset LocksAt { get; init; }
}

/// <summary>channel.prediction.progress v1.</summary>
public sealed class ChannelPredictionProgressEvent : ChannelPredictionEventBase
{
    /// <summary>When the prediction will be locked automatically.</summary>
    public DateTimeOffset LocksAt { get; init; }
}

/// <summary>channel.prediction.lock v1.</summary>
public sealed class ChannelPredictionLockEvent : ChannelPredictionEventBase
{
    /// <summary>When the prediction was locked.</summary>
    public DateTimeOffset LockedAt { get; init; }
}

/// <summary>channel.prediction.end v1.</summary>
public sealed class ChannelPredictionEndEvent : ChannelPredictionEventBase
{
    /// <summary>Null when the prediction was canceled.</summary>
    public string? WinningOutcomeId { get; init; }
    /// <summary>resolved or canceled.</summary>
    public required string Status { get; init; }
    /// <summary>When the prediction ended.</summary>
    public DateTimeOffset EndedAt { get; init; }
}

/// <summary>A possible outcome of a prediction with its predictors.</summary>
public sealed class ChannelPredictionOutcome
{
    /// <summary>The outcome's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The outcome's text.</summary>
    public required string Title { get; init; }
    /// <summary>blue or pink.</summary>
    public required string Color { get; init; }
    /// <summary>How many users chose this outcome.</summary>
    public long Users { get; init; }
    /// <summary>The Channel Points used on this outcome.</summary>
    public long ChannelPoints { get; init; }
    /// <summary>Up to 10 users who used the most Channel Points on this outcome.</summary>
    public IReadOnlyList<ChannelPredictionTopPredictor> TopPredictors { get => _topPredictors; init => _topPredictors = value ?? []; }
    private readonly IReadOnlyList<ChannelPredictionTopPredictor> _topPredictors = [];
}

/// <summary>A user who used the most Channel Points on an outcome.</summary>
public sealed class ChannelPredictionTopPredictor
{
    /// <summary>The predictor's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The predictor's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The predictor's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>Always null in progress and lock events. For losing outcomes and refunds Twitch documents 0, while its end example sends null.</summary>
    public long? ChannelPointsWon { get; init; }
    /// <summary>The Channel Points the user used.</summary>
    public long ChannelPointsUsed { get; init; }
}
