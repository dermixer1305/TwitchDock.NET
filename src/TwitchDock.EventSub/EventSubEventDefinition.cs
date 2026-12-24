using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace TwitchDock.EventSub;

/// <summary>Untyped view of an event definition, used for registry lookups.</summary>
public interface IEventSubEventDefinition
{
    /// <summary>The subscription type, for example <c>channel.follow</c>.</summary>
    string Type { get; }
    /// <summary>The subscription version, for example <c>2</c>.</summary>
    string Version { get; }
    /// <summary>The model type of the event payload.</summary>
    Type EventType { get; }
    /// <summary>Reads an event payload into an instance of <see cref="EventType"/>.</summary>
    object Deserialize(JsonElement element);
}

/// <summary>Binds a subscription type and version to its typed event payload. Instances live on <see cref="EventSubEvents"/>.</summary>
public sealed class EventSubEventDefinition<TEvent> : IEventSubEventDefinition where TEvent : class
{
    /// <summary>Defines a subscription type that this SDK version does not contain yet.</summary>
    /// <param name="type">The subscription type.</param>
    /// <param name="version">The subscription version.</param>
    /// <param name="typeInfo">The source-generated metadata of the event model.</param>
    public EventSubEventDefinition(string type, string version, JsonTypeInfo<TEvent> typeInfo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        Type = type;
        Version = version;
        TypeInfo = typeInfo ?? throw new ArgumentNullException(nameof(typeInfo));
    }

    /// <summary>The subscription type, for example <c>channel.follow</c>.</summary>
    public string Type { get; }
    /// <summary>The subscription version, for example <c>2</c>.</summary>
    public string Version { get; }
    /// <summary>The source-generated metadata of the event model.</summary>
    public JsonTypeInfo<TEvent> TypeInfo { get; }
    Type IEventSubEventDefinition.EventType => typeof(TEvent);

    /// <summary>Whether the type and version are the ones of this definition.</summary>
    public bool Matches(string? type, string? version) => string.Equals(type, Type, StringComparison.Ordinal) && string.Equals(version, Version, StringComparison.Ordinal);

    /// <summary>Reads an event payload.</summary>
    /// <param name="element">The <c>event</c> object, or the <c>events</c> array of batched types.</param>
    /// <exception cref="JsonException">The payload does not match the model.</exception>
    public TEvent Deserialize(JsonElement element)
    {
        // Most events are objects; batched types such as drop.entitlement.grant deliver an array.
        if (element.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array)) throw new JsonException($"The {this} event must be a JSON object or array.");
        return element.Deserialize(TypeInfo) ?? throw new JsonException($"Empty {this} event.");
    }

    object IEventSubEventDefinition.Deserialize(JsonElement element) => Deserialize(element);

    /// <summary>Returns the type and version, for example <c>channel.follow@2</c>.</summary>
    public override string ToString() => $"{Type}@{Version}";
}
