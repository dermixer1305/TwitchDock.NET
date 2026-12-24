using System.Text.Json;

namespace TwitchDock.AcceptanceTests.Infrastructure;

internal static class JsonComparison
{
    /// <summary>Reports every value of <paramref name="expected"/> that <paramref name="actual"/> lacks or changes. A null list may come back empty.</summary>
    public static void Subset(JsonElement expected, JsonElement actual, string path, List<string> problems)
    {
        if (expected.ValueKind == JsonValueKind.Null && actual.ValueKind == JsonValueKind.Array && actual.GetArrayLength() == 0) return;
        if (expected.ValueKind != actual.ValueKind) { problems.Add($"{path} is {actual.ValueKind} instead of {expected.ValueKind}"); return; }
        switch (expected.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in expected.EnumerateObject())
                {
                    var name = path.Length == 0 ? property.Name : $"{path}.{property.Name}";
                    if (actual.TryGetProperty(property.Name, out var value)) Subset(property.Value, value, name, problems);
                    else problems.Add($"{name} is lost");
                }
                break;
            case JsonValueKind.Array:
                if (expected.GetArrayLength() != actual.GetArrayLength()) { problems.Add($"{path} has {actual.GetArrayLength()} items instead of {expected.GetArrayLength()}"); return; }
                for (var i = 0; i < expected.GetArrayLength(); i++) Subset(expected[i], actual[i], $"{path}[{i}]", problems);
                break;
            case JsonValueKind.String when expected.TryGetDateTimeOffset(out var date) && actual.TryGetDateTimeOffset(out var other):
                if (date != other) problems.Add($"{path} is {other:O} instead of {date:O}");
                break;
            default:
                if (expected.ToString() != actual.ToString()) problems.Add($"{path} is {actual} instead of {expected}");
                break;
        }
    }
}
