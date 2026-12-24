using System.Reflection;
using System.Xml.Linq;
using TwitchDock.Authentication;
using TwitchDock.Chat;
using TwitchDock.Core;
using TwitchDock.DependencyInjection;
using TwitchDock.EventSub;
using TwitchDock.Helix;

namespace TwitchDock.AcceptanceTests;

/// <summary>Editors show the XML file next to each assembly while hovering, so every public member needs an entry with text in it.</summary>
public sealed class DocumentationTests
{
    public static TheoryData<string> Assemblies() => new(new[] { typeof(TwitchHttpClient), typeof(TwitchOAuthClient), typeof(HelixClient), typeof(EventSubWebSocketClient),
        typeof(TwitchChatClient), typeof(TwitchTokenValidationService) }.Select(t => t.Assembly.GetName().Name!));

    [Theory]
    [MemberData(nameof(Assemblies))]
    public void EveryPublicMemberHasASummary(string assembly)
    {
        var members = XDocument.Load(Path.Combine(AppContext.BaseDirectory, assembly + ".xml")).Descendants("member").ToLookup(m => m.Attribute("name")!.Value.Split('(')[0]);
        // A comment without a summary, for example one with parameters only, satisfies the compiler but shows no description.
        var missing = members.SelectMany(m => m).Where(m => !HasText(m.Element("summary")) && m.Element("inheritdoc") is null).Select(m => m.Attribute("name")!.Value).ToList();
        const BindingFlags declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var type in Assembly.Load(assembly).GetExportedTypes())
        {
            var name = type.FullName!.Replace('+', '.');
            Check("T:" + name, 1);
            if (typeof(Delegate).IsAssignableFrom(type)) continue;
            foreach (var property in type.GetProperties(declared).Where(p => p.Name != "EqualityContract")) Check($"P:{name}.{property.Name}", 1, type);
            foreach (var field in type.GetFields(declared).Where(f => !f.IsSpecialName)) Check($"F:{name}.{field.Name}", 1);
            // Generated record members and overrides inherit their documentation.
            var isRecord = type.GetMethod("<Clone>$") is not null;
            foreach (var methods in type.GetMethods(declared).Where(m => !m.IsSpecialName && m.GetBaseDefinition() == m && !(isRecord && m.Name is "Equals" or "Deconstruct" or "<Clone>$")).GroupBy(m => m.Name))
                Check($"M:{name}.{methods.Key}", methods.Count());
        }
        Assert.True(missing.Count == 0, string.Join(Environment.NewLine, missing));

        void Check(string id, int count, Type? record = null)
        {
            // Generic methods end in ``n. Properties of a positional record are documented by the parameters of the record.
            var documented = members[id].Concat(Enumerable.Range(1, 3).SelectMany(n => members[$"{id}``{n}"])).Count(m => HasText(m.Element("summary")) || m.Element("inheritdoc") is not null);
            if (documented >= count || record is not null && members["T:" + record.FullName].SelectMany(m => m.Elements("param")).Any(p => id.EndsWith("." + p.Attribute("name")!.Value, StringComparison.Ordinal) && HasText(p))) return;
            missing.Add($"{id} ({documented} of {count})");
        }

        static bool HasText(XElement? element) => element is not null && (element.Value.Trim().Length >= 5 || element.HasElements);
    }
}
