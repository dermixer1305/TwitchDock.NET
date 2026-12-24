using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using TwitchDock.EventSub;

namespace TwitchDock.AcceptanceTests.Infrastructure;

/// <summary>An example event of one subscription type, taken from the fixtures of the unit tests (Twitch's own examples and field tables).</summary>
internal sealed record EventExample(string Name, IEventSubEventDefinition Definition, string Json);

internal static class EventSubFixtures
{
    public static IReadOnlyList<EventExample> Examples { get; } = Load();

    /// <summary>Every factory method of <see cref="EventSubSubscriptions"/> with sample IDs; mutually exclusive conditions are left out.</summary>
    public static IReadOnlyList<(string Factory, EventSubSubscriptionSpec Subscription)> Subscriptions { get; } = CreateSubscriptions();

    private static List<EventExample> Load()
    {
        var examples = new List<EventExample>();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory, "Fixtures"), "eventsub-*.json").Order(StringComparer.Ordinal))
        {
            using var document = JsonDocument.Parse(File.ReadAllText(file));
            foreach (var example in document.RootElement.EnumerateObject())
            {
                // Keys are "type@version", optionally followed by the name of a variant.
                var id = example.Name.Split(' ', '#')[0].Split('@');
                if (!EventSubEvents.TryGetDefinition(id[0], id[1], out var definition)) throw new InvalidOperationException($"No definition for {example.Name}.");
                examples.Add(new(example.Name, definition, example.Value.GetRawText()));
            }
        }
        return examples;
    }

    private static List<(string, EventSubSubscriptionSpec)> CreateSubscriptions()
    {
        var result = new List<(string, EventSubSubscriptionSpec)>();
        foreach (var factory in typeof(EventSubSubscriptions).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        {
            var parameters = factory.GetParameters();
            // Prefer all arguments; a type such as channel.raid accepts only one of its optional ones.
            object?[][] attempts =
            [
                parameters.Select(object? (p) => Sample(p)).ToArray(),
                parameters.Select(p => p.IsOptional && p.Position > 0 ? null : Sample(p)).ToArray(),
            ];
            foreach (var arguments in attempts)
            {
                try
                {
                    result.Add((factory.Name, (EventSubSubscriptionSpec)factory.Invoke(null, BindingFlags.DoNotWrapExceptions, null, arguments, null)!));
                    break;
                }
                catch (ArgumentException) when (arguments != attempts[^1]) { }
            }
        }
        return result;

        static object Sample(ParameterInfo parameter) => parameter.ParameterType == typeof(string) ? $"{parameter.Name}-1"
            : throw new InvalidOperationException($"Unexpected parameter type {parameter.ParameterType} of {parameter.Member.Name}.");
    }

    /// <summary>Registers the same handler for every definition of the registry.</summary>
    public static EventSubEventRouter OnEveryEvent(this EventSubEventRouter router, Func<IEventSubEventDefinition, object, TwitchDock.Helix.Models.EventSubSubscription, Task> handler)
    {
        var register = typeof(EventSubFixtures).GetMethod(nameof(Register), BindingFlags.NonPublic | BindingFlags.Static)!;
        foreach (var definition in EventSubEvents.All) register.MakeGenericMethod(definition.EventType).Invoke(null, [router, definition, handler]);
        return router;
    }

    private static void Register<TEvent>(EventSubEventRouter router, EventSubEventDefinition<TEvent> definition,
        Func<IEventSubEventDefinition, object, TwitchDock.Helix.Models.EventSubSubscription, Task> handler) where TEvent : class
        => router.On(definition, (evt, subscription, _) => handler(definition, evt, subscription));

    /// <summary>Compares a received event with the example it was sent from.</summary>
    public static void Compare(EventExample example, object evt, List<string> problems)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never,
        };
        var sent = JsonNode.Parse(example.Json)!;
        if (example.Name == "automod.message.hold@1 official")
        {
            // This example of Twitch contradicts Twitch's own field table: the text is a bare string and the fragments are outside of the message.
            // The SDK follows the table and keeps the text of the example.
            sent["message"] = new JsonObject { ["text"] = sent["message"]!.DeepClone() };
            sent.AsObject().Remove("fragments");
        }
        using var expected = JsonDocument.Parse(sent.ToJsonString());
        using var actual = JsonDocument.Parse(JsonSerializer.Serialize(evt, new EventSubEventsJsonContext(options).GetTypeInfo(example.Definition.EventType)!));
        JsonComparison.Subset(expected.RootElement, actual.RootElement, example.Name, problems);
        ModelInspection.FindBrokenPromises(evt, example.Name, problems);
    }
}
