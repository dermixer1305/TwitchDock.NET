using System.Diagnostics.CodeAnalysis;
using TwitchDock.Core;
using TwitchDock.EventSub;
using TwitchDock.EventSub.Events;
using TwitchDock.Helix;
using TwitchDock.Helix.Models;

namespace TwitchDock.Chat;

/// <summary>Sends and receives chat messages through the Twitch API and EventSub, which Twitch recommends over IRC.</summary>
/// <param name="helix">The Helix client whose token sends the messages.</param>
public sealed class TwitchChatClient(HelixClient helix)
{
    private readonly HelixClient _helix = helix ?? throw new ArgumentNullException(nameof(helix));

    /// <summary>Sends a chat message as the authorized user. Requires <c>user:write:chat</c>; app tokens additionally need the bot grants.</summary>
    /// <param name="request">The channel, sender and text.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>Whether Twitch sent the message, or why it dropped it: check <see cref="SendChatMessageResult.IsSent"/>.</returns>
    public Task<HelixPage<SendChatMessageResult>> SendAsync(SendChatMessageRequest request, CancellationToken cancellationToken = default)
        => _helix.SendChatMessageAsync(request, cancellationToken);

    /// <summary>
    /// Subscribes a WebSocket session to channel.chat.message v1 after its welcome message. Requires a user token for <paramref name="userId"/>
    /// with user:read:chat; the scope and user are preflighted before the request is sent.
    /// </summary>
    public Task<EventSubSubscriptionsResponse> SubscribeAsync(string broadcasterId, string userId, string sessionId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(broadcasterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);
        return _helix.SubscribeWebSocketAsync(EventSubSubscriptions.ChannelChatMessageV1(broadcasterId, userId), sessionId, cancellationToken);
    }

    /// <summary>
    /// Reads a channel.chat.message v1 notification. Returns false for other types, versions, and revocations; retain those in the host's
    /// EventSub handler.
    /// </summary>
    public static bool TryReadMessage(EventSubMessage message, [NotNullWhen(true)] out ChannelChatMessageEvent? chatMessage)
    {
        ArgumentNullException.ThrowIfNull(message);
        return message.TryReadEvent(EventSubEvents.ChannelChatMessageV1, out chatMessage);
    }
}
