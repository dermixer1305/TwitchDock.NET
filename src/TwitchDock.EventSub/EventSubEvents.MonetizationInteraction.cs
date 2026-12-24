using TwitchDock.EventSub.Events;

namespace TwitchDock.EventSub;

// Bits, subscriptions, Channel Points, custom Power-ups, polls and predictions. Names match the EventSubSubscriptions factories.
public static partial class EventSubEvents
{
    /// <summary><c>channel.bits.use</c> version 1, delivered as <see cref="ChannelBitsUseEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelBitsUseEvent> ChannelBitsUseV1 { get; } =
        new("channel.bits.use", "1", EventSubEventsJsonContext.Default.ChannelBitsUseEvent);
    /// <summary><c>channel.subscribe</c> version 1, delivered as <see cref="ChannelSubscribeEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSubscribeEvent> ChannelSubscribeV1 { get; } =
        new("channel.subscribe", "1", EventSubEventsJsonContext.Default.ChannelSubscribeEvent);
    /// <summary><c>channel.subscription.end</c> version 1, delivered as <see cref="ChannelSubscriptionEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSubscriptionEndEvent> ChannelSubscriptionEndV1 { get; } =
        new("channel.subscription.end", "1", EventSubEventsJsonContext.Default.ChannelSubscriptionEndEvent);
    /// <summary><c>channel.subscription.gift</c> version 1, delivered as <see cref="ChannelSubscriptionGiftEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSubscriptionGiftEvent> ChannelSubscriptionGiftV1 { get; } =
        new("channel.subscription.gift", "1", EventSubEventsJsonContext.Default.ChannelSubscriptionGiftEvent);
    /// <summary><c>channel.subscription.message</c> version 1, delivered as <see cref="ChannelSubscriptionMessageEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSubscriptionMessageEvent> ChannelSubscriptionMessageV1 { get; } =
        new("channel.subscription.message", "1", EventSubEventsJsonContext.Default.ChannelSubscriptionMessageEvent);
    /// <summary><c>channel.cheer</c> version 1, delivered as <see cref="ChannelCheerEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelCheerEvent> ChannelCheerV1 { get; } =
        new("channel.cheer", "1", EventSubEventsJsonContext.Default.ChannelCheerEvent);

    /// <summary>
    /// <c>channel.channel_points_automatic_reward_redemption.add</c> version 1, delivered as <see
    /// cref="ChannelPointsAutomaticRewardRedemptionAddEvent"/>.
    /// </summary>
    public static EventSubEventDefinition<ChannelPointsAutomaticRewardRedemptionAddEvent> ChannelPointsAutomaticRewardRedemptionAddV1 { get; } =
        new("channel.channel_points_automatic_reward_redemption.add", "1", EventSubEventsJsonContext.Default.ChannelPointsAutomaticRewardRedemptionAddEvent);
    /// <summary>
    /// <c>channel.channel_points_automatic_reward_redemption.add</c> version 2, delivered as <see
    /// cref="ChannelPointsAutomaticRewardRedemptionAddEventV2"/>.
    /// </summary>
    public static EventSubEventDefinition<ChannelPointsAutomaticRewardRedemptionAddEventV2> ChannelPointsAutomaticRewardRedemptionAddV2 { get; } =
        new("channel.channel_points_automatic_reward_redemption.add", "2", EventSubEventsJsonContext.Default.ChannelPointsAutomaticRewardRedemptionAddEventV2);
    /// <summary><c>channel.channel_points_custom_reward.add</c> version 1, delivered as <see cref="ChannelPointsCustomRewardAddEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPointsCustomRewardAddEvent> ChannelPointsCustomRewardAddV1 { get; } =
        new("channel.channel_points_custom_reward.add", "1", EventSubEventsJsonContext.Default.ChannelPointsCustomRewardAddEvent);
    /// <summary>
    /// <c>channel.channel_points_custom_reward.update</c> version 1, delivered as <see cref="ChannelPointsCustomRewardUpdateEvent"/>.
    /// </summary>
    public static EventSubEventDefinition<ChannelPointsCustomRewardUpdateEvent> ChannelPointsCustomRewardUpdateV1 { get; } =
        new("channel.channel_points_custom_reward.update", "1", EventSubEventsJsonContext.Default.ChannelPointsCustomRewardUpdateEvent);
    /// <summary>
    /// <c>channel.channel_points_custom_reward.remove</c> version 1, delivered as <see cref="ChannelPointsCustomRewardRemoveEvent"/>.
    /// </summary>
    public static EventSubEventDefinition<ChannelPointsCustomRewardRemoveEvent> ChannelPointsCustomRewardRemoveV1 { get; } =
        new("channel.channel_points_custom_reward.remove", "1", EventSubEventsJsonContext.Default.ChannelPointsCustomRewardRemoveEvent);
    /// <summary>
    /// <c>channel.channel_points_custom_reward_redemption.add</c> version 1, delivered as <see cref="ChannelPointsCustomRewardRedemptionAddEvent"/>.
    /// </summary>
    public static EventSubEventDefinition<ChannelPointsCustomRewardRedemptionAddEvent> ChannelPointsCustomRewardRedemptionAddV1 { get; } =
        new("channel.channel_points_custom_reward_redemption.add", "1", EventSubEventsJsonContext.Default.ChannelPointsCustomRewardRedemptionAddEvent);
    /// <summary>
    /// <c>channel.channel_points_custom_reward_redemption.update</c> version 1, delivered as <see
    /// cref="ChannelPointsCustomRewardRedemptionUpdateEvent"/>.
    /// </summary>
    public static EventSubEventDefinition<ChannelPointsCustomRewardRedemptionUpdateEvent> ChannelPointsCustomRewardRedemptionUpdateV1 { get; } =
        new("channel.channel_points_custom_reward_redemption.update", "1", EventSubEventsJsonContext.Default.ChannelPointsCustomRewardRedemptionUpdateEvent);
    /// <summary><c>channel.custom_power_up_redemption.add</c> version 1, delivered as <see cref="ChannelCustomPowerUpRedemptionAddEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelCustomPowerUpRedemptionAddEvent> ChannelCustomPowerUpRedemptionAddV1 { get; } =
        new("channel.custom_power_up_redemption.add", "1", EventSubEventsJsonContext.Default.ChannelCustomPowerUpRedemptionAddEvent);

    /// <summary><c>channel.poll.begin</c> version 1, delivered as <see cref="ChannelPollBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPollBeginEvent> ChannelPollBeginV1 { get; } =
        new("channel.poll.begin", "1", EventSubEventsJsonContext.Default.ChannelPollBeginEvent);
    /// <summary><c>channel.poll.progress</c> version 1, delivered as <see cref="ChannelPollProgressEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPollProgressEvent> ChannelPollProgressV1 { get; } =
        new("channel.poll.progress", "1", EventSubEventsJsonContext.Default.ChannelPollProgressEvent);
    /// <summary><c>channel.poll.end</c> version 1, delivered as <see cref="ChannelPollEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPollEndEvent> ChannelPollEndV1 { get; } =
        new("channel.poll.end", "1", EventSubEventsJsonContext.Default.ChannelPollEndEvent);
    /// <summary><c>channel.prediction.begin</c> version 1, delivered as <see cref="ChannelPredictionBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPredictionBeginEvent> ChannelPredictionBeginV1 { get; } =
        new("channel.prediction.begin", "1", EventSubEventsJsonContext.Default.ChannelPredictionBeginEvent);
    /// <summary><c>channel.prediction.progress</c> version 1, delivered as <see cref="ChannelPredictionProgressEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPredictionProgressEvent> ChannelPredictionProgressV1 { get; } =
        new("channel.prediction.progress", "1", EventSubEventsJsonContext.Default.ChannelPredictionProgressEvent);
    /// <summary><c>channel.prediction.lock</c> version 1, delivered as <see cref="ChannelPredictionLockEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPredictionLockEvent> ChannelPredictionLockV1 { get; } =
        new("channel.prediction.lock", "1", EventSubEventsJsonContext.Default.ChannelPredictionLockEvent);
    /// <summary><c>channel.prediction.end</c> version 1, delivered as <see cref="ChannelPredictionEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelPredictionEndEvent> ChannelPredictionEndV1 { get; } =
        new("channel.prediction.end", "1", EventSubEventsJsonContext.Default.ChannelPredictionEndEvent);
}
