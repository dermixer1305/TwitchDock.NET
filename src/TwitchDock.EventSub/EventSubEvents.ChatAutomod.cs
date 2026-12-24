using TwitchDock.EventSub.Events;

namespace TwitchDock.EventSub;

public static partial class EventSubEvents
{
    /// <summary><c>automod.message.hold</c> version 1, delivered as <see cref="AutomodMessageHoldEvent"/>.</summary>
    public static EventSubEventDefinition<AutomodMessageHoldEvent> AutomodMessageHoldV1 { get; } = new("automod.message.hold", "1", EventSubEventsJsonContext.Default.AutomodMessageHoldEvent);
    /// <summary><c>automod.message.hold</c> version 2, delivered as <see cref="AutomodMessageHoldEventV2"/>.</summary>
    public static EventSubEventDefinition<AutomodMessageHoldEventV2> AutomodMessageHoldV2 { get; } = new("automod.message.hold", "2", EventSubEventsJsonContext.Default.AutomodMessageHoldEventV2);
    /// <summary><c>automod.message.update</c> version 1, delivered as <see cref="AutomodMessageUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<AutomodMessageUpdateEvent> AutomodMessageUpdateV1 { get; } = new("automod.message.update", "1", EventSubEventsJsonContext.Default.AutomodMessageUpdateEvent);
    /// <summary><c>automod.message.update</c> version 2, delivered as <see cref="AutomodMessageUpdateEventV2"/>.</summary>
    public static EventSubEventDefinition<AutomodMessageUpdateEventV2> AutomodMessageUpdateV2 { get; } = new("automod.message.update", "2", EventSubEventsJsonContext.Default.AutomodMessageUpdateEventV2);
    /// <summary><c>automod.settings.update</c> version 1, delivered as <see cref="AutomodSettingsUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<AutomodSettingsUpdateEvent> AutomodSettingsUpdateV1 { get; } = new("automod.settings.update", "1", EventSubEventsJsonContext.Default.AutomodSettingsUpdateEvent);
    /// <summary><c>automod.terms.update</c> version 1, delivered as <see cref="AutomodTermsUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<AutomodTermsUpdateEvent> AutomodTermsUpdateV1 { get; } = new("automod.terms.update", "1", EventSubEventsJsonContext.Default.AutomodTermsUpdateEvent);
    /// <summary><c>channel.chat.clear</c> version 1, delivered as <see cref="ChannelChatClearEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatClearEvent> ChannelChatClearV1 { get; } = new("channel.chat.clear", "1", EventSubEventsJsonContext.Default.ChannelChatClearEvent);
    /// <summary><c>channel.chat.clear_user_messages</c> version 1, delivered as <see cref="ChannelChatClearUserMessagesEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatClearUserMessagesEvent> ChannelChatClearUserMessagesV1 { get; } = new("channel.chat.clear_user_messages", "1", EventSubEventsJsonContext.Default.ChannelChatClearUserMessagesEvent);
    /// <summary><c>channel.chat.message</c> version 1, delivered as <see cref="ChannelChatMessageEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatMessageEvent> ChannelChatMessageV1 { get; } = new("channel.chat.message", "1", EventSubEventsJsonContext.Default.ChannelChatMessageEvent);
    /// <summary><c>channel.chat.message_delete</c> version 1, delivered as <see cref="ChannelChatMessageDeleteEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatMessageDeleteEvent> ChannelChatMessageDeleteV1 { get; } = new("channel.chat.message_delete", "1", EventSubEventsJsonContext.Default.ChannelChatMessageDeleteEvent);
    /// <summary><c>channel.chat.notification</c> version 1, delivered as <see cref="ChannelChatNotificationEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatNotificationEvent> ChannelChatNotificationV1 { get; } = new("channel.chat.notification", "1", EventSubEventsJsonContext.Default.ChannelChatNotificationEvent);
    /// <summary><c>channel.chat_settings.update</c> version 1, delivered as <see cref="ChannelChatSettingsUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatSettingsUpdateEvent> ChannelChatSettingsUpdateV1 { get; } = new("channel.chat_settings.update", "1", EventSubEventsJsonContext.Default.ChannelChatSettingsUpdateEvent);
    /// <summary><c>channel.chat.user_message_hold</c> version 1, delivered as <see cref="ChannelChatUserMessageHoldEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatUserMessageHoldEvent> ChannelChatUserMessageHoldV1 { get; } = new("channel.chat.user_message_hold", "1", EventSubEventsJsonContext.Default.ChannelChatUserMessageHoldEvent);
    /// <summary><c>channel.chat.user_message_update</c> version 1, delivered as <see cref="ChannelChatUserMessageUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelChatUserMessageUpdateEvent> ChannelChatUserMessageUpdateV1 { get; } = new("channel.chat.user_message_update", "1", EventSubEventsJsonContext.Default.ChannelChatUserMessageUpdateEvent);
    /// <summary><c>channel.shared_chat.begin</c> version 1, delivered as <see cref="ChannelSharedChatBeginEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSharedChatBeginEvent> ChannelSharedChatBeginV1 { get; } = new("channel.shared_chat.begin", "1", EventSubEventsJsonContext.Default.ChannelSharedChatBeginEvent);
    /// <summary><c>channel.shared_chat.update</c> version 1, delivered as <see cref="ChannelSharedChatUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSharedChatUpdateEvent> ChannelSharedChatUpdateV1 { get; } = new("channel.shared_chat.update", "1", EventSubEventsJsonContext.Default.ChannelSharedChatUpdateEvent);
    /// <summary><c>channel.shared_chat.end</c> version 1, delivered as <see cref="ChannelSharedChatEndEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSharedChatEndEvent> ChannelSharedChatEndV1 { get; } = new("channel.shared_chat.end", "1", EventSubEventsJsonContext.Default.ChannelSharedChatEndEvent);
    /// <summary><c>channel.suspicious_user.message</c> version 1, delivered as <see cref="ChannelSuspiciousUserMessageEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSuspiciousUserMessageEvent> ChannelSuspiciousUserMessageV1 { get; } = new("channel.suspicious_user.message", "1", EventSubEventsJsonContext.Default.ChannelSuspiciousUserMessageEvent);
    /// <summary><c>channel.suspicious_user.update</c> version 1, delivered as <see cref="ChannelSuspiciousUserUpdateEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelSuspiciousUserUpdateEvent> ChannelSuspiciousUserUpdateV1 { get; } = new("channel.suspicious_user.update", "1", EventSubEventsJsonContext.Default.ChannelSuspiciousUserUpdateEvent);
    /// <summary><c>channel.warning.acknowledge</c> version 1, delivered as <see cref="ChannelWarningAcknowledgeEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelWarningAcknowledgeEvent> ChannelWarningAcknowledgeV1 { get; } = new("channel.warning.acknowledge", "1", EventSubEventsJsonContext.Default.ChannelWarningAcknowledgeEvent);
    /// <summary><c>channel.warning.send</c> version 1, delivered as <see cref="ChannelWarningSendEvent"/>.</summary>
    public static EventSubEventDefinition<ChannelWarningSendEvent> ChannelWarningSendV1 { get; } = new("channel.warning.send", "1", EventSubEventsJsonContext.Default.ChannelWarningSendEvent);
}
