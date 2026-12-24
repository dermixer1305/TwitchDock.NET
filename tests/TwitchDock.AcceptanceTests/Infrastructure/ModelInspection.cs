using System.Collections;
using System.Reflection;

namespace TwitchDock.AcceptanceTests.Infrastructure;

internal static class ModelInspection
{
    /// <summary>Reports every property that is null although its declaration promises a value. JSON null reaches such properties without an error.</summary>
    public static void FindBrokenPromises(object model, string path, List<string> problems)
    {
        if (model is IDictionary map) { foreach (var item in map.Values) if (item is not null) FindBrokenPromises(item, path + "[]", problems); return; }
        if (model is IEnumerable list and not string) { foreach (var item in list) if (item is not null) FindBrokenPromises(item, path + "[]", problems); return; }
        if (model.GetType().Namespace?.StartsWith("TwitchDock", StringComparison.Ordinal) != true || model.GetType().IsEnum) return;
        foreach (var property in model.GetType().GetProperties().Where(p => p.GetIndexParameters().Length == 0 && p.GetCustomAttribute<ObsoleteAttribute>() is null))
        {
            var name = $"{path}.{property.Name}".TrimStart('.');
            if (property.GetValue(model) is { } value) FindBrokenPromises(value, name, problems);
            else if (new NullabilityInfoContext().Create(property).ReadState == NullabilityState.NotNull) problems.Add($"{name} is null but not nullable");
        }
    }
}
