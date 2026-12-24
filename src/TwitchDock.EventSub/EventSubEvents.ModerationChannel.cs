using TwitchDock.EventSub.Events;

namespace TwitchDock.EventSub;

public static partial class EventSubEvents
{
    /// <summary><c>channel.update</c> version 2, delivered as <see cref="ChannelUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelUpdateEvent> ChannelUpdateV2 { get; } = new("channel.update", "2", EventSubEventsJsonContext.Default.ChannelUpdateEvent);
    /// <summary><c>channel.follow</c> version 2, delivered as <see cref="ChannelFollowEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelFollowEvent> ChannelFollowV2 { get; } = new("channel.follow", "2", EventSubEventsJsonContext.Default.ChannelFollowEvent);
    /// <summary><c>channel.ad_break.begin</c> version 1, delivered as <see cref="ChannelAdBreakBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelAdBreakBeginEvent> ChannelAdBreakBeginV1 { get; } = new("channel.ad_break.begin", "1", EventSubEventsJsonContext.Default.ChannelAdBreakBeginEvent);
    /// <summary><c>channel.raid</c> version 1, delivered as <see cref="ChannelRaidEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelRaidEvent> ChannelRaidV1 { get; } = new("channel.raid", "1", EventSubEventsJsonContext.Default.ChannelRaidEvent);
    /// <summary><c>channel.ban</c> version 1, delivered as <see cref="ChannelBanEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelBanEvent> ChannelBanV1 { get; } = new("channel.ban", "1", EventSubEventsJsonContext.Default.ChannelBanEvent);
    /// <summary><c>channel.unban</c> version 1, delivered as <see cref="ChannelUnbanEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelUnbanEvent> ChannelUnbanV1 { get; } = new("channel.unban", "1", EventSubEventsJsonContext.Default.ChannelUnbanEvent);
    /// <summary><c>channel.unban_request.create</c> version 1, delivered as <see cref="ChannelUnbanRequestCreateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelUnbanRequestCreateEvent> ChannelUnbanRequestCreateV1 { get; } = new("channel.unban_request.create", "1", EventSubEventsJsonContext.Default.ChannelUnbanRequestCreateEvent);
    /// <summary><c>channel.unban_request.resolve</c> version 1, delivered as <see cref="ChannelUnbanRequestResolveEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelUnbanRequestResolveEvent> ChannelUnbanRequestResolveV1 { get; } = new("channel.unban_request.resolve", "1", EventSubEventsJsonContext.Default.ChannelUnbanRequestResolveEvent);
    /// <summary><c>channel.moderate</c> version 1, delivered as <see cref="ChannelModerateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelModerateEvent> ChannelModerateV1 { get; } = new("channel.moderate", "1", EventSubEventsJsonContext.Default.ChannelModerateEvent);
    /// <summary><c>channel.moderate</c> version 2, delivered as <see cref="ChannelModerateEventV2"/>.</summary>
    public static EventSubEventDefinition<ChannelModerateEventV2> ChannelModerateV2 { get; } = new("channel.moderate", "2", EventSubEventsJsonContext.Default.ChannelModerateEventV2);
    /// <summary><c>channel.moderator.add</c> version 1, delivered as <see cref="ChannelModeratorAddEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelModeratorAddEvent> ChannelModeratorAddV1 { get; } = new("channel.moderator.add", "1", EventSubEventsJsonContext.Default.ChannelModeratorAddEvent);
    /// <summary><c>channel.moderator.remove</c> version 1, delivered as <see cref="ChannelModeratorRemoveEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelModeratorRemoveEvent> ChannelModeratorRemoveV1 { get; } = new("channel.moderator.remove", "1", EventSubEventsJsonContext.Default.ChannelModeratorRemoveEvent);
    /// <summary><c>channel.vip.add</c> version 1, delivered as <see cref="ChannelVipAddEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelVipAddEvent> ChannelVipAddV1 { get; } = new("channel.vip.add", "1", EventSubEventsJsonContext.Default.ChannelVipAddEvent);
    /// <summary><c>channel.vip.remove</c> version 1, delivered as <see cref="ChannelVipRemoveEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelVipRemoveEvent> ChannelVipRemoveV1 { get; } = new("channel.vip.remove", "1", EventSubEventsJsonContext.Default.ChannelVipRemoveEvent);
    /// <summary><c>channel.shield_mode.begin</c> version 1, delivered as <see cref="ChannelShieldModeBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelShieldModeBeginEvent> ChannelShieldModeBeginV1 { get; } = new("channel.shield_mode.begin", "1", EventSubEventsJsonContext.Default.ChannelShieldModeBeginEvent);
    /// <summary><c>channel.shield_mode.end</c> version 1, delivered as <see cref="ChannelShieldModeEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelShieldModeEndEvent> ChannelShieldModeEndV1 { get; } = new("channel.shield_mode.end", "1", EventSubEventsJsonContext.Default.ChannelShieldModeEndEvent);
    /// <summary><c>channel.shoutout.create</c> version 1, delivered as <see cref="ChannelShoutoutCreateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelShoutoutCreateEvent> ChannelShoutoutCreateV1 { get; } = new("channel.shoutout.create", "1", EventSubEventsJsonContext.Default.ChannelShoutoutCreateEvent);
    /// <summary><c>channel.shoutout.receive</c> version 1, delivered as <see cref="ChannelShoutoutReceiveEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelShoutoutReceiveEvent> ChannelShoutoutReceiveV1 { get; } = new("channel.shoutout.receive", "1", EventSubEventsJsonContext.Default.ChannelShoutoutReceiveEvent);
}
