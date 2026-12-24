using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.Core;
using TwitchDock.Helix;

namespace TwitchDock.AcceptanceTests;

/// <summary>Calls every public Helix method once per parameter combination and keeps what the contract server saw.</summary>
public sealed class HelixContractRun : IAsyncLifetime
{
    internal sealed record Result(string Method, IReadOnlyList<HelixCall> Calls, IReadOnlyList<string> Problems);

    internal IReadOnlyList<Result> Results { get; private set; } = [];

    public static IEnumerable<(PropertyInfo? Client, MethodInfo Method)> Methods()
    {
        foreach (var method in Own(typeof(HelixClient))) yield return (null, method);
        foreach (var client in typeof(HelixClient).GetProperties())
            foreach (var method in Own(client.PropertyType)) yield return (client, method);

        // Obsolete methods call endpoints that Twitch has removed from the reference; the unit tests still cover them.
        static IEnumerable<MethodInfo> Own(Type type) => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName && m.GetCustomAttribute<ObsoleteAttribute>() is null);
    }

    public static string Name(PropertyInfo? client, MethodInfo method)
    {
        var overloads = method.DeclaringType!.GetMethods().Count(m => m.Name == method.Name);
        return $"{client?.Name ?? "Helix"}.{method.Name}{(overloads > 1 ? $"/{method.GetParameters().Length}" : "")}";
    }

    public async Task InitializeAsync()
    {
        await using var server = await HelixContractServer.StartAsync();
        using var http = new HttpClient();
        var results = new List<Result>();
        foreach (var (client, method) in Methods())
        {
            var calls = new List<HelixCall>();
            var problems = new List<string>();
            foreach (var arguments in SampleArguments.For(method))
                foreach (var nulls in (bool[])[false, true])
                {
                    server.RespondWithNulls = nulls;
                    try { await InvokeAsync(server, http, client, method, arguments, problems, calls); }
                    catch (Exception ex) { problems.Add($"{ex.GetType().Name}: {ex.Message}"); }
                    var seen = server.TakeCalls();
                    problems.AddRange(seen.SelectMany(c => c.Problems));
                    calls.AddRange(seen);
                }
            results.Add(new(Name(client, method), calls, problems.Distinct().ToArray()));
        }
        Results = results;
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private static async Task InvokeAsync(HelixContractServer server, HttpClient http, PropertyInfo? client, MethodInfo method, object?[] arguments,
        List<string> problems, List<HelixCall> calls)
    {
        // Twitch documents which credential an endpoint takes; the SDK rejects the others before sending.
        TwitchAuthorizationException? rejected = null;
        foreach (var kind in (TwitchTokenKind[])[TwitchTokenKind.User, TwitchTokenKind.App, TwitchTokenKind.Unknown])
        {
            var token = new AccessToken("acceptance-token", scopes: kind == TwitchTokenKind.User ? TwitchTokenScopes : null, kind: kind);
            var helix = new HelixClient(new TwitchHttpClient(http, new StaticAccessTokenProvider(token),
                new TwitchHttpOptions { ClientId = HelixContractServer.ClientId, BaseAddress = server.BaseAddress }));
            try
            {
                var result = method.Invoke(client?.GetValue(helix) ?? helix, BindingFlags.DoNotWrapExceptions, null, arguments, null);
                var items = await CompleteAsync(result!, method.ReturnType);
                Verify(server, items, method, problems, calls);
                return;
            }
            catch (TwitchAuthorizationException ex) { rejected = ex; }
        }
        throw rejected!;
    }

    private static readonly string[] TwitchTokenScopes = typeof(TwitchScopes).GetFields().Select(f => (string)f.GetRawConstantValue()!).ToArray();

    internal static async Task<object?> CompleteAsync(object result, Type type)
    {
        if (result is Task task)
        {
            await task;
            return type.IsGenericType ? type.GetProperty("Result")!.GetValue(task) : null;
        }
        return await (Task<IList>)typeof(HelixContractRun).GetMethod(nameof(ToListAsync), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(type.GetGenericArguments()).Invoke(null, [result])!;
    }

    private static async Task<IList> ToListAsync<T>(IAsyncEnumerable<T> source)
    {
        var items = new List<T>();
        await foreach (var item in source) items.Add(item);
        return items;
    }

    private static void Verify(HelixContractServer server, object? result, MethodInfo method, List<string> problems, List<HelixCall> calls)
    {
        var seen = server.TakeCalls();
        calls.AddRange(seen);
        problems.AddRange(seen.SelectMany(c => c.Problems));
        if (result is IList items && method.ReturnType.GetGenericTypeDefinition() == typeof(IAsyncEnumerable<>))
        {
            if (seen.Count != 2 || items.Count != 2) problems.Add($"enumerated {items.Count} items in {seen.Count} requests instead of 2 pages with one item each");
            return;
        }
        if (seen.Count != 1) { problems.Add($"sent {seen.Count} requests instead of 1"); return; }
        if (seen[0].Response is not { } response) return;
        ModelInspection.FindBrokenPromises(result!, "", problems);
        // Null properties are written, so a field the model does not know is missing from its JSON.
        var context = new HelixJsonContext(new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, DefaultIgnoreCondition = JsonIgnoreCondition.Never });
        using var expected = JsonDocument.Parse(response);
        using var actual = JsonDocument.Parse(JsonSerializer.Serialize(result, context.GetTypeInfo(result!.GetType())!));
        JsonComparison.Subset(expected.RootElement, actual.RootElement, "", problems);
    }
}

/// <summary>The Helix part of the acceptance suite: all endpoints of the official reference through all public SDK methods.</summary>
public sealed class HelixContractTests(HelixContractRun run) : IClassFixture<HelixContractRun>
{
    public static TheoryData<string> MethodNames()
    {
        var data = new TheoryData<string>();
        foreach (var (client, method) in HelixContractRun.Methods()) data.Add(HelixContractRun.Name(client, method));
        return data;
    }

    [Theory]
    [MemberData(nameof(MethodNames))]
    public void MethodFollowsTheOfficialReference(string method)
    {
        var result = run.Results.Single(r => r.Method == method);
        Assert.True(result.Problems.Count == 0, $"{method}: {string.Join("; ", result.Problems)}");
        Assert.NotEmpty(result.Calls);
    }

    [Fact]
    public void EveryDocumentedEndpointIsReachable()
    {
        var called = run.Results.SelectMany(r => r.Calls).Select(c => c.Endpoint.Id).ToHashSet();
        Assert.Empty(HelixInventory.Endpoints.Select(e => e.Id).Except(called));
    }

    [Fact]
    public void EveryDocumentedParameterCanBeSent()
    {
        var sent = run.Results.SelectMany(r => r.Calls).SelectMany(c => c.Parameters.Select(p => $"{c.Endpoint.Id} {p}")).ToHashSet();
        var documented = HelixInventory.Endpoints.SelectMany(e => e.Query.Select(q => $"{e.Id} ?{q.Name}").Concat(Names(e.RequestBody, "").Select(n => $"{e.Id} {n}")));
        // Twitch documents utc_offset as "Not supported", so the SDK deliberately offers no property for it.
        Assert.Equal(["get-channel-stream-schedule ?utc_offset"], documented.Except(sent));

        static IEnumerable<string> Names(IEnumerable<DocumentedField> fields, string path)
            => fields.SelectMany(f => Names(f.Children, $"{path}{f.Name}.").Prepend(path + f.Name));
    }

    [Theory]
    [MemberData(nameof(MethodNames))]
    public async Task MissingScopesAreReportedBeforeAnythingIsSent(string method)
    {
        await using var server = await HelixContractServer.StartAsync();
        using var http = new HttpClient();
        var documented = run.Results.Single(r => r.Method == method).Calls[0].Endpoint.Scopes;
        var (client, info) = HelixContractRun.Methods().Single(m => HelixContractRun.Name(m.Client, m.Method) == method);
        var helix = new HelixClient(new TwitchHttpClient(http, new StaticAccessTokenProvider(new AccessToken("acceptance-token", scopes: [], kind: TwitchTokenKind.User)),
            new TwitchHttpOptions { ClientId = HelixContractServer.ClientId, BaseAddress = server.BaseAddress }));
        TwitchAuthorizationException? rejected = null;
        try { await HelixContractRun.CompleteAsync(info.Invoke(client?.GetValue(helix) ?? helix, BindingFlags.DoNotWrapExceptions, null, SampleArguments.For(info).First(), null)!, info.ReturnType); }
        catch (TwitchAuthorizationException ex) { rejected = ex; }
        Assert.Equal(rejected is null, server.RequestCount > 0);
        var reported = rejected is null ? [] : rejected.MissingScopes.Concat(rejected.RequiredAnyOfScopes).ToArray();
        Assert.Empty(reported.Except(documented));
        // Endpoints that also work without a scope, or that take no user token at all, report none.
        if (documented.Count > 0 && reported.Length == 0) Assert.Contains(method, WithoutMandatoryScope);
    }

    // Their scopes depend on the subscription type; DocumentedEventSubTests compares those.
    private static readonly string[] WithoutMandatoryScope = ["Helix.CreateEventSubSubscriptionAsync/2", "Helix.CreateEventSubSubscriptionAsync/3"];
}
