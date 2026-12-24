using System.Text.Json;
using System.Text.Json.Nodes;

namespace TwitchDock.AcceptanceTests.Infrastructure;

/// <summary>A field of the official Helix reference. <see cref="IsRequired"/> applies to requests, <see cref="IsNullable"/> to responses.</summary>
internal sealed record DocumentedField(string Name, string Type, bool IsRequired, bool IsNullable)
{
    public List<DocumentedField> Children { get; } = [];
    public bool IsList => Type.EndsWith("[]", StringComparison.Ordinal);
    public bool IsMap => Type.StartsWith("map[", StringComparison.Ordinal);
}

/// <summary>An endpoint of the official Helix reference, as pinned in docs/api/coverage.json.</summary>
internal sealed record DocumentedEndpoint(string Id, string Method, string Path, IReadOnlyList<string> Scopes,
    IReadOnlyList<DocumentedField> Query, IReadOnlyList<DocumentedField> RequestBody, IReadOnlyList<DocumentedField> ResponseBody)
{
    public bool IsPaged => Query.Any(q => q.Name == "after");
}

/// <summary>Reads the pinned Helix inventory and derives example responses from its field tables.</summary>
internal static class HelixInventory
{
    /// <summary>The cursor of the second and last page of every paged endpoint.</summary>
    public const string SecondPage = "page-2";
    /// <summary>A 64-bit value that does not fit into Int32, for every field documented as Int64.</summary>
    public const long LargeInteger = 3_000_000_000;

    public static IReadOnlyList<DocumentedEndpoint> Endpoints { get; } = Load();

    public static DocumentedEndpoint? Find(string method, string path) => Endpoints.SingleOrDefault(e => e.Method == method && e.Path == path);

    private static List<DocumentedEndpoint> Load()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "coverage.json")));
        return document.RootElement.GetProperty("helix").EnumerateArray().Select(e => new DocumentedEndpoint(
            e.GetProperty("id").GetString()!, e.GetProperty("method").GetString()!, e.GetProperty("path").GetString()!,
            e.GetProperty("scopeCandidates").EnumerateArray().Select(s => s.GetString()!).ToArray(),
            Fields(e.GetProperty("query")), Fields(e.GetProperty("requestBody")), Fields(e.GetProperty("responseBody")))).ToList();
    }

    /// <summary>Rebuilds the field tree from the indentation of the reference's table rows.</summary>
    private static List<DocumentedField> Fields(JsonElement rows)
    {
        var roots = new List<DocumentedField>();
        var parents = new Stack<(int Indent, DocumentedField Field)>();
        foreach (var row in rows.EnumerateArray())
        {
            var indent = row.GetProperty("indent").GetInt32();
            var field = new DocumentedField(row.GetProperty("name").GetString()!, row.GetProperty("type").GetString()!,
                row.TryGetProperty("required", out var required) && required.GetString() == "Yes",
                row.TryGetProperty("nullable", out var nullable) && nullable.ValueKind == JsonValueKind.True);
            while (parents.TryPeek(out var top) && top.Indent >= indent) parents.Pop();
            (parents.TryPeek(out var parent) ? parent.Field.Children : roots).Add(field);
            parents.Push((indent, field));
        }
        return roots;
    }

    /// <summary>Builds the documented response with a value in every field, or null where the reference allows it.</summary>
    public static JsonObject Response(DocumentedEndpoint endpoint, bool nulls, bool isLastPage)
    {
        var response = Object(endpoint.ResponseBody, nulls);
        if (endpoint.ResponseBody.FirstOrDefault(f => f.Name == "pagination") is { } pagination)
        {
            var cursor = endpoint.IsPaged && !isLastPage ? SecondPage : null;
            // Get Extension Live Channels returns the bare cursor instead of an object.
            response["pagination"] = pagination.Type == "String" ? cursor ?? "" : cursor is null ? new JsonObject() : new JsonObject { ["cursor"] = cursor };
        }
        return response;
    }

    private static JsonObject Object(IEnumerable<DocumentedField> fields, bool nulls)
    {
        var result = new JsonObject();
        foreach (var field in fields) result[field.Name] = nulls && field.IsNullable ? null : Value(field, nulls);
        return result;
    }

    private static JsonNode? Value(DocumentedField field, bool nulls)
    {
        if (field.IsMap) return new JsonObject { ["1"] = field.Children.Count > 0 ? Object(field.Children, nulls) : $"{field.Name}-value" };
        if (field.IsList) return new JsonArray(field.Children.Count > 0 ? Object(field.Children, nulls) : Scalar(field.Name, field.Type[..^2]));
        return field.Children.Count > 0 ? Object(field.Children, nulls) : Scalar(field.Name, field.Type);
    }

    private static JsonNode Scalar(string name, string type) => type switch
    {
        "String" => IsTimestamp(name) ? "2026-01-02T03:04:05Z" : $"{name}-value",
        "Integer" => 7,
        "Int64" => LargeInteger,
        "Float" => 1.5,
        "Boolean" => true,
        "Object" => new JsonObject(),
        _ => throw new InvalidOperationException($"Unknown documented type {type}."),
    };

    private static bool IsTimestamp(string name) => name.EndsWith("_at", StringComparison.Ordinal)
        || name is "start_time" or "end_time" or "timestamp" or "last_updated" or "expiration" or "canceled_until" or "last_snooze_at" or "next_ad_at" or "last_ad_at";
}
