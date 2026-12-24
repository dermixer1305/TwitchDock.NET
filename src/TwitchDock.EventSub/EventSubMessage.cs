using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using TwitchDock.Helix.Models;

namespace TwitchDock.EventSub;

/// <summary>A message received over an EventSub WebSocket connection.</summary>
public sealed class EventSubMessage
{
    /// <summary>What kind of message it is, and its ID and time.</summary>
    public required EventSubMetadata Metadata { get; init; }
    /// <summary>The content: session, subscription or event, depending on the message type.</summary>
    public required EventSubPayload Payload { get; init; }
    /// <summary>Reads the event payload (<see cref="EventSubPayload.Event"/>, or <see cref="EventSubPayload.Events"/> for batched types).</summary>
    /// <exception cref="JsonException">The message carries no event, or the event does not match <paramref name="type"/>.</exception>
    public T ReadEvent<T>(JsonTypeInfo<T> type)
    {
        ArgumentNullException.ThrowIfNull(type);
        var data = Payload.EventData;
        if (data.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) throw new JsonException("The EventSub message has no event payload.");
        return data.Deserialize(type) ?? throw new JsonException("Empty EventSub event.");
    }

    /// <summary>Reads a typed notification event. Returns false for other message types and other subscription types or versions.</summary>
    public bool TryReadEvent<TEvent>(EventSubEventDefinition<TEvent> definition, [NotNullWhen(true)] out TEvent? evt) where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(definition);
        evt = null;
        return Metadata.MessageType == "notification" && Payload.TryReadEvent(definition, out evt);
    }

    /// <summary>Reads a message from its UTF-8 JSON text.</summary>
    /// <exception cref="JsonException">The text is not an EventSub message.</exception>
    public static EventSubMessage Parse(ReadOnlySpan<byte> utf8)
        => JsonSerializer.Deserialize(utf8, EventSubJsonContext.Default.EventSubMessage) ?? throw new JsonException("Empty EventSub message.");
}

/// <summary>Identifies an EventSub WebSocket message.</summary>
public sealed class EventSubMetadata
{
    /// <summary>The message's unique ID. Twitch may deliver a message twice; the ID then stays the same.</summary>
    public required string MessageId { get; init; }
    /// <summary>
    /// The message type: <c>session_welcome</c>, <c>session_keepalive</c>, <c>notification</c>, <c>session_reconnect</c> or <c>revocation</c>.
    /// </summary>
    public required string MessageType { get; init; }
    // Preserve Twitch's nanosecond timestamps without truncating the signed text.
    /// <summary>When Twitch sent the message, as the unmodified RFC 3339 text with nanoseconds.</summary>
    public required string MessageTimestamp { get; init; }
    /// <summary>The type of the subscription; only set for notifications and revocations.</summary>
    public string? SubscriptionType { get; init; }
    /// <summary>The version of the subscription; only set for notifications and revocations.</summary>
    public string? SubscriptionVersion { get; init; }
}

/// <summary>The content of an EventSub WebSocket message or webhook request.</summary>
public sealed class EventSubPayload
{
    /// <summary>The WebSocket session; only set for welcome and reconnect messages.</summary>
    public EventSubSession? Session { get; init; }
    /// <summary>The subscription the message belongs to; null for session messages.</summary>
    public EventSubSubscription? Subscription { get; init; }
    /// <summary>The event of a notification as raw JSON. Read it with <see cref="TryReadEvent"/>.</summary>
    public JsonElement Event { get; init; }
    /// <summary>Batched subscription types such as drop.entitlement.grant deliver an array here instead of <see cref="Event"/>.</summary>
    public JsonElement Events { get; init; }
    /// <summary>The text to answer a webhook callback verification with; null otherwise.</summary>
    public string? Challenge { get; init; }

    /// <summary>The event payload: <see cref="Event"/>, or <see cref="Events"/> for batched types.</summary>
    internal JsonElement EventData => Event.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null) ? Event : Events;

    /// <summary>True when the payload carries an event object or a batched events array (not absent or JSON null).</summary>
    internal bool HasEventData => EventData.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null);

    /// <summary>Reads a typed event when the payload's subscription matches the definition. Returns false when no event is present.</summary>
    public bool TryReadEvent<TEvent>(EventSubEventDefinition<TEvent> definition, [NotNullWhen(true)] out TEvent? evt) where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(definition);
        evt = null;
        if (Subscription is null || !HasEventData || !definition.Matches(Subscription.Type, Subscription.Version)) return false;
        evt = definition.Deserialize(EventData);
        return true;
    }
}

/// <summary>An EventSub WebSocket session.</summary>
public sealed class EventSubSession
{
    /// <summary>The session ID, needed to create WebSocket subscriptions.</summary>
    public required string Id { get; init; }
    /// <summary>The session status: <c>connected</c> or <c>reconnecting</c>.</summary>
    public required string Status { get; init; }
    /// <summary>After this many seconds without any message the connection counts as lost; null in reconnect messages.</summary>
    public int? KeepaliveTimeoutSeconds { get; init; }
    /// <summary>The URL to reconnect to; only set in reconnect messages.</summary>
    public string? ReconnectUrl { get; init; }
    /// <summary>When the session was connected, as RFC 3339 text.</summary>
    public string? ConnectedAt { get; init; }
}

/// <summary>Source-generated JSON metadata of the EventSub envelope, for reflection-free and AOT-safe serialization.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(EventSubMessage))]
[JsonSerializable(typeof(EventSubPayload))]
public partial class EventSubJsonContext : JsonSerializerContext;
