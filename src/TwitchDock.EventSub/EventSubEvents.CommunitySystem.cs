using TwitchDock.EventSub.Events;

namespace TwitchDock.EventSub;

public static partial class EventSubEvents
{
    /// <summary><c>channel.charity_campaign.donate</c> version 1, delivered as <see cref="ChannelCharityCampaignDonateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelCharityCampaignDonateEvent> ChannelCharityCampaignDonateV1 { get; } =
        new("channel.charity_campaign.donate", "1", EventSubEventsJsonContext.Default.ChannelCharityCampaignDonateEvent);
    /// <summary><c>channel.charity_campaign.start</c> version 1, delivered as <see cref="ChannelCharityCampaignStartEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelCharityCampaignStartEvent> ChannelCharityCampaignStartV1 { get; } =
        new("channel.charity_campaign.start", "1", EventSubEventsJsonContext.Default.ChannelCharityCampaignStartEvent);
    /// <summary><c>channel.charity_campaign.progress</c> version 1, delivered as <see cref="ChannelCharityCampaignProgressEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelCharityCampaignProgressEvent> ChannelCharityCampaignProgressV1 { get; } =
        new("channel.charity_campaign.progress", "1", EventSubEventsJsonContext.Default.ChannelCharityCampaignProgressEvent);
    /// <summary><c>channel.charity_campaign.stop</c> version 1, delivered as <see cref="ChannelCharityCampaignStopEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelCharityCampaignStopEvent> ChannelCharityCampaignStopV1 { get; } =
        new("channel.charity_campaign.stop", "1", EventSubEventsJsonContext.Default.ChannelCharityCampaignStopEvent);

    /// <summary><c>channel.goal.begin</c> version 1, delivered as <see cref="ChannelGoalBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelGoalBeginEvent> ChannelGoalBeginV1 { get; } =
        new("channel.goal.begin", "1", EventSubEventsJsonContext.Default.ChannelGoalBeginEvent);
    /// <summary><c>channel.goal.progress</c> version 1, delivered as <see cref="ChannelGoalProgressEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelGoalProgressEvent> ChannelGoalProgressV1 { get; } =
        new("channel.goal.progress", "1", EventSubEventsJsonContext.Default.ChannelGoalProgressEvent);
    /// <summary><c>channel.goal.end</c> version 1, delivered as <see cref="ChannelGoalEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelGoalEndEvent> ChannelGoalEndV1 { get; } =
        new("channel.goal.end", "1", EventSubEventsJsonContext.Default.ChannelGoalEndEvent);

    /// <summary><c>channel.hype_train.begin</c> version 2, delivered as <see cref="ChannelHypeTrainBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelHypeTrainBeginEvent> ChannelHypeTrainBeginV2 { get; } =
        new("channel.hype_train.begin", "2", EventSubEventsJsonContext.Default.ChannelHypeTrainBeginEvent);
    /// <summary><c>channel.hype_train.progress</c> version 2, delivered as <see cref="ChannelHypeTrainProgressEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelHypeTrainProgressEvent> ChannelHypeTrainProgressV2 { get; } =
        new("channel.hype_train.progress", "2", EventSubEventsJsonContext.Default.ChannelHypeTrainProgressEvent);
    /// <summary><c>channel.hype_train.end</c> version 2, delivered as <see cref="ChannelHypeTrainEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelHypeTrainEndEvent> ChannelHypeTrainEndV2 { get; } =
        new("channel.hype_train.end", "2", EventSubEventsJsonContext.Default.ChannelHypeTrainEndEvent);

    /// <summary><c>user.authorization.grant</c> version 1, delivered as <see cref="UserAuthorizationGrantEvent"/>.</summary>
    public static EventSubEventDefinition<UserAuthorizationGrantEvent> UserAuthorizationGrantV1 { get; } =
        new("user.authorization.grant", "1", EventSubEventsJsonContext.Default.UserAuthorizationGrantEvent);
    /// <summary><c>user.authorization.revoke</c> version 1, delivered as <see cref="UserAuthorizationRevokeEvent"/>.</summary>
    public static EventSubEventDefinition<UserAuthorizationRevokeEvent> UserAuthorizationRevokeV1 { get; } =
        new("user.authorization.revoke", "1", EventSubEventsJsonContext.Default.UserAuthorizationRevokeEvent);
    /// <summary><c>user.update</c> version 1, delivered as <see cref="UserUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<UserUpdateEvent> UserUpdateV1 { get; } =
        new("user.update", "1", EventSubEventsJsonContext.Default.UserUpdateEvent);
    /// <summary><c>user.whisper.message</c> version 1, delivered as <see cref="UserWhisperMessageEvent"/>.</summary>
    public static EventSubEventDefinition<UserWhisperMessageEvent> UserWhisperMessageV1 { get; } =
        new("user.whisper.message", "1", EventSubEventsJsonContext.Default.UserWhisperMessageEvent);

    /// <summary><c>conduit.shard.disabled</c> version 1, delivered as <see cref="ConduitShardDisabledEvent"/>.</summary>
    public static EventSubEventDefinition<ConduitShardDisabledEvent> ConduitShardDisabledV1 { get; } =
        new("conduit.shard.disabled", "1", EventSubEventsJsonContext.Default.ConduitShardDisabledEvent);

    /// <summary>drop.entitlement.grant v1. Notifications are batched: each one carries a JSON array of entitlement events.</summary>
    public static EventSubEventDefinition<IReadOnlyList<DropEntitlementGrantEvent>> DropEntitlementGrantV1 { get; } =
        new("drop.entitlement.grant", "1", EventSubEventsJsonContext.Default.IReadOnlyListDropEntitlementGrantEvent);

    /// <summary><c>extension.bits_transaction.create</c> version 1, delivered as <see cref="ExtensionBitsTransactionCreateEvent"/>.</summary>
    public static EventSubEventDefinition<ExtensionBitsTransactionCreateEvent> ExtensionBitsTransactionCreateV1 { get; } =
        new("extension.bits_transaction.create", "1", EventSubEventsJsonContext.Default.ExtensionBitsTransactionCreateEvent);

    /// <summary><c>channel.guest_star_session.begin</c> version beta, delivered as <see cref="ChannelGuestStarSessionBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelGuestStarSessionBeginEvent> ChannelGuestStarSessionBeginBeta { get; } =
        new("channel.guest_star_session.begin", "beta", EventSubEventsJsonContext.Default.ChannelGuestStarSessionBeginEvent);
    /// <summary><c>channel.guest_star_session.end</c> version beta, delivered as <see cref="ChannelGuestStarSessionEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelGuestStarSessionEndEvent> ChannelGuestStarSessionEndBeta { get; } =
        new("channel.guest_star_session.end", "beta", EventSubEventsJsonContext.Default.ChannelGuestStarSessionEndEvent);
    /// <summary><c>channel.guest_star_guest.update</c> version beta, delivered as <see cref="ChannelGuestStarGuestUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelGuestStarGuestUpdateEvent> ChannelGuestStarGuestUpdateBeta { get; } =
        new("channel.guest_star_guest.update", "beta", EventSubEventsJsonContext.Default.ChannelGuestStarGuestUpdateEvent);
    /// <summary><c>channel.guest_star_settings.update</c> version beta, delivered as <see cref="ChannelGuestStarSettingsUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelGuestStarSettingsUpdateEvent> ChannelGuestStarSettingsUpdateBeta { get; } =
        new("channel.guest_star_settings.update", "beta", EventSubEventsJsonContext.Default.ChannelGuestStarSettingsUpdateEvent);
}
