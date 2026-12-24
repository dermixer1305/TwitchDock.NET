using System.Text.Json.Serialization.Metadata;
using System.Text.RegularExpressions;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.EventSub;

namespace TwitchDock.AcceptanceTests;

/// <summary>
/// Compares the official EventSub reference with the SDK: every payload field with the typed event models, and every condition, transport
/// and scope with the subscription factories. The reference is not part of the repository; download it with <c>tools/Update-ApiInventory.ps1 -Download</c>, as the daily api-drift workflow does.
/// </summary>
public sealed partial class DocumentedEventSubTests
{
    private static readonly string? ReferenceDirectory = FindReference();

    public static TheoryData<string> Definitions()
    {
        var data = new TheoryData<string>();
        foreach (var definition in EventSubEvents.All.Select(d => d.ToString()!).Order(StringComparer.Ordinal)) data.Add(definition);
        return data;
    }

    [ReferenceTheory]
    [MemberData(nameof(Definitions))]
    public void EveryDocumentedPayloadFieldIsModeled(string subscription)
    {
        var fields = PayloadField().Matches(Reference.Value[subscription]).Select(m => new DocumentedField(m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Success)).Distinct().ToList();
        Assert.NotEmpty(fields);
        var definition = EventSubEvents.All.Single(d => d.ToString() == subscription);
        var root = (JsonTypeInfo)definition.GetType().GetProperty("TypeInfo")!.GetValue(definition)!;
        var problems = fields.Select(field => Check(root, field)).OfType<string>().ToArray();
        Assert.True(problems.Length == 0, $"{subscription}: {string.Join("; ", problems)}");
    }

    [ReferenceTheory]
    [MemberData(nameof(Definitions))]
    public void SubscriptionsMatchTheDocumentedConditionTransportsAndScopes(string subscription)
    {
        var section = Reference.Value[subscription];
        var specs = EventSubFixtures.Subscriptions.Where(s => s.Subscription.ToString() == subscription).Select(s => s.Subscription).ToArray();
        var conditions = Condition().Matches(section).Select(m => (Name: m.Groups[1].Value, IsRequired: m.Groups[2].Success)).ToArray();
        var transports = TransportsLine().Match(section).Groups[1].Value.Split(", ").Select(Enum.Parse<EventSubTransports>).Aggregate((a, b) => a | b);
        Assert.NotEmpty(specs);
        foreach (var spec in specs)
        {
            Assert.Equal(transports, spec.Transports);
            Assert.Empty(spec.Condition.Keys.Except(conditions.Select(c => c.Name)));
            Assert.Empty(conditions.Where(c => c.IsRequired).Select(c => c.Name).Except(spec.Condition.Keys));
        }
        if (!transports.HasFlag(EventSubTransports.WebSocket)) return;

        // The bullet about user access tokens lists scopes that are all needed; "or" separates alternatives.
        var authorization = Regex.Match(section, @"^- A \[user access token\].*?(?=^- |^###)", RegexOptions.Multiline | RegexOptions.Singleline).Value;
        var groups = authorization.Split('\n').Select(line => Scope().Matches(line).Select(m => m.Groups[1].Value).ToArray()).Where(g => g.Length > 0).ToArray();
        IEnumerable<string[]> sufficient = [[]];
        foreach (var alternatives in groups) sufficient = sufficient.SelectMany(scopes => alternatives.Select(scope => (string[])[.. scopes, scope])).ToArray();
        foreach (var spec in specs)
        {
            foreach (var scopes in sufficient) Assert.True(Accepts(spec, scopes), $"A token with {string.Join(", ", scopes)} is rejected.");
            Assert.Equal(groups.Length == 0, Accepts(spec, []));
            if (MatchingUser().Match(authorization) is { Success: true } user) Assert.Equal(spec.Condition[user.Groups[1].Value], spec.AuthorizingUserId);
        }

        static bool Accepts(EventSubSubscriptionSpec spec, string[] scopes)
            => spec.RequiredScopes.All(scopes.Contains) && (spec.AnyOfScopes.Count == 0 || spec.AnyOfScopes.Any(scopes.Contains));
    }

    private static string? Check(JsonTypeInfo type, DocumentedField field)
    {
        JsonPropertyInfo? property = null;
        foreach (var name in field.Path.Split('.'))
        {
            if (type.Kind == JsonTypeInfoKind.Enumerable) type = type.Options.GetTypeInfo(type.ElementType!);
            property = type.Properties.FirstOrDefault(p => p.Name == name);
            if (property is null) return $"{field.Path} is not modeled";
            type = type.Options.GetTypeInfo(property.PropertyType);
        }
        var clr = Nullable.GetUnderlyingType(property!.PropertyType) ?? property.PropertyType;
        var matches = field.Type switch
        {
            "String" => clr == typeof(string) || clr == typeof(DateTimeOffset),
            "Integer" => clr == typeof(int) || clr == typeof(long),
            "Boolean" => clr == typeof(bool),
            "Object" => type.Kind == JsonTypeInfoKind.Object || type.Kind == JsonTypeInfoKind.None,
            _ when field.Type.EndsWith("[]", StringComparison.Ordinal) => type.Kind == JsonTypeInfoKind.Enumerable,
            _ => throw new InvalidOperationException($"Unknown documented type {field.Type}."),
        };
        if (!matches) return $"{field.Path} is documented as {field.Type} but modeled as {clr.Name}";
        // A JSON null must neither fail nor put null into a property that promises a value; lists turn it into an empty list.
        if (field.IsNullable && type.Kind != JsonTypeInfoKind.Enumerable && !property.IsSetNullable) return $"{field.Path} is nullable";
        return null;
    }

    private sealed record DocumentedField(string Path, string Type, bool IsNullable);

    /// <summary>The section of each subscription type, keyed by type@version.</summary>
    private static readonly Lazy<Dictionary<string, string>> Reference = new(() =>
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(ReferenceDirectory!, "*.md"))
        {
            foreach (var section in Regex.Split(File.ReadAllText(file), "^## ", RegexOptions.Multiline).Skip(1))
            {
                var type = TypeLine().Match(section);
                var version = VersionLine().Match(section);
                if (type.Success && version.Success) result.Add($"{type.Groups[1].Value}@{version.Groups[1].Value}", section);
            }
        }
        return result;
    });

    private static string? FindReference()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "docs", "api", "eventsub");
            if (Directory.Exists(candidate) && Directory.EnumerateFiles(candidate, "*.md").Any()) return candidate;
        }
        return null;
    }

    [GeneratedRegex(@"^- Type: `([^`]+)`", RegexOptions.Multiline)]
    private static partial Regex TypeLine();
    [GeneratedRegex(@"^- Version: `([^`]+)`", RegexOptions.Multiline)]
    private static partial Regex VersionLine();
    [GeneratedRegex(@"^\s*- `events?\.([a-z0-9_.]+)` — ([A-Za-z0-9]+(?:\[\])?)(, Nullable)?", RegexOptions.Multiline)]
    private static partial Regex PayloadField();
    [GeneratedRegex(@"^- Transports: (.+?)\s*$", RegexOptions.Multiline)]
    private static partial Regex TransportsLine();
    [GeneratedRegex(@"^\s*- `condition\.([a-z_]+)` — [A-Za-z]+(, \*\*Required\*\*)?", RegexOptions.Multiline)]
    private static partial Regex Condition();
    [GeneratedRegex(@"\*\*([a-z_]+(?::[a-z_]+)+)\*\*")]
    private static partial Regex Scope();
    [GeneratedRegex(@"must match the \*([a-z_]+)\*")]
    private static partial Regex MatchingUser();

    /// <summary>Reports the comparison as skipped while the reference is not downloaded.</summary>
    private sealed class ReferenceTheoryAttribute : TheoryAttribute
    {
        public ReferenceTheoryAttribute()
        {
            if (ReferenceDirectory is null) Skip = "Run tools/Update-ApiInventory.ps1 -Download to compare with the official EventSub reference.";
        }
    }
}
