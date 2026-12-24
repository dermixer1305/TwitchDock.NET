namespace TwitchDock.Helix.Models;

/// <summary>Body of Send Chat Message.</summary>
public sealed class SendChatMessageRequest
{
    /// <summary>The channel to send the message to.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The user sending the message; must match the token's user when a user token is used.</summary>
    public required string SenderId { get; init; }
    /// <summary>The message, at most 500 characters. Emotes are written by name.</summary>
    public required string Message { get; init; }
    /// <summary>The ID of the message to reply to; null sends a normal message.</summary>
    public string? ReplyParentMessageId { get; init; }
    /// <summary>App tokens only: whether the message appears only in the source channel during a shared chat session.</summary>
    public bool? ForSourceOnly { get; init; }
    /// <summary>
    /// True pins the message right after it was sent. Can't be combined with <see cref="ReplyParentMessageId"/> or <see cref="ForSourceOnly"/>.
    /// </summary>
    public bool? Pin { get; init; }
}

/// <summary>The outcome of Send Chat Message. HTTP 200 does not mean that the message was sent; check <see cref="IsSent"/>.</summary>
public sealed class SendChatMessageResult
{
    /// <summary>The ID of the sent message.</summary>
    public required string MessageId { get; init; }
    /// <summary>Whether the message passed all checks and was sent.</summary>
    public bool IsSent { get; init; }
    /// <summary>Why Twitch dropped the message; null when it was sent.</summary>
    public ChatDropReason? DropReason { get; init; }
}

/// <summary>Why Twitch did not send a chat message.</summary>
public sealed class ChatDropReason
{
    /// <summary>The machine-readable reason, for example <c>msg_duplicate</c>.</summary>
    public required string Code { get; init; }
    /// <summary>The human-readable reason.</summary>
    public required string Message { get; init; }
}
