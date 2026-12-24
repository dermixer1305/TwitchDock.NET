using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace TwitchDock.AcceptanceTests.Infrastructure;

/// <summary>What one Helix request looked like, compared with the official reference.</summary>
internal sealed record HelixCall(DocumentedEndpoint Endpoint, string Query, IReadOnlySet<string> Parameters, IReadOnlyList<string> Problems, string? Response);

/// <summary>
/// Plays the Helix API on a local port. Every request is checked against the pinned official reference (method, path, credentials,
/// query parameters, body fields and their types) and answered with the documented response.
/// </summary>
internal sealed class HelixContractServer : IAsyncDisposable
{
    public const string ClientId = "acceptance-client";
    public const string Calendar = "BEGIN:VCALENDAR\r\nVERSION:2.0\r\nEND:VCALENDAR\r\n";
    private readonly ConcurrentQueue<HelixCall> _calls = new();
    private LocalServer _server = null!;

    /// <summary>Answers with null wherever the reference allows it.</summary>
    public bool RespondWithNulls { get; set; }
    /// <summary>Sees every request (endpoint, access token, body) before the answer; a returned status code refuses it like Twitch does.</summary>
    public Func<DocumentedEndpoint, string, string, Task<int?>>? OnRequest { get; set; }
    public Uri BaseAddress => new(_server.Address, "helix/");
    public int RequestCount => _requests;
    private int _requests;

    public static async Task<HelixContractServer> StartAsync()
    {
        var server = new HelixContractServer();
        server._server = await LocalServer.StartAsync(server.HandleAsync);
        return server;
    }

    /// <summary>Returns the calls since the last invocation.</summary>
    public List<HelixCall> TakeCalls()
    {
        var calls = new List<HelixCall>();
        while (_calls.TryDequeue(out var call)) calls.Add(call);
        return calls;
    }

    private async Task HandleAsync(HttpContext context)
    {
        Interlocked.Increment(ref _requests);
        var request = context.Request;
        var endpoint = HelixInventory.Find(request.Method, request.Path.Value!["/helix/".Length..]);
        if (endpoint is null)
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsJsonAsync(new { error = "Not Found", status = 404, message = $"{request.Method} {request.Path} is not documented." });
            return;
        }
        var problems = new List<string>();
        var parameters = new HashSet<string>(StringComparer.Ordinal);
        var isPublic = endpoint.Id == "get-channel-icalendar";
        if (!isPublic && request.Headers["Client-Id"] != ClientId) problems.Add("Client-Id header is missing");
        if (request.Headers.Authorization.ToString().StartsWith("Bearer ", StringComparison.Ordinal) == isPublic) problems.Add("unexpected Authorization header");
        CheckQuery(endpoint, request.Query, parameters, problems);
        using var body = new MemoryStream();
        await request.Body.CopyToAsync(body);
        if (body.Length > 0 && request.ContentType != "application/json") problems.Add($"body has content type {request.ContentType}");
        if (body.Length > 0 && endpoint.RequestBody.Count == 0) problems.Add("sent an undocumented body");
        else if (endpoint.RequestBody.Any(f => f.IsRequired) || body.Length > 0) CheckBody(endpoint, body.ToArray(), parameters, problems);

        if (OnRequest is not null && await OnRequest(endpoint, request.Headers.Authorization.ToString().Replace("Bearer ", "", StringComparison.Ordinal), Encoding.UTF8.GetString(body.ToArray())) is { } refused)
        {
            context.Response.StatusCode = refused;
            await context.Response.WriteAsJsonAsync(new { error = "Refused", status = refused, message = "Refused by the test." });
            return;
        }

        string? response = null;
        if (isPublic)
        {
            context.Response.ContentType = "text/calendar";
            await context.Response.WriteAsync(Calendar);
        }
        else if (endpoint.ResponseBody.Count == 0) context.Response.StatusCode = 204;
        else
        {
            response = HelixInventory.Response(endpoint, RespondWithNulls, request.Query["after"] == HelixInventory.SecondPage).ToJsonString();
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(response);
        }
        _calls.Enqueue(new(endpoint, request.QueryString.Value ?? "", parameters, problems, response));
    }

    private static void CheckQuery(DocumentedEndpoint endpoint, IQueryCollection query, HashSet<string> parameters, List<string> problems)
    {
        foreach (var (name, values) in query)
        {
            var field = endpoint.Query.FirstOrDefault(q => q.Name == name);
            if (field is null) { problems.Add($"query parameter {name} is not documented"); continue; }
            parameters.Add("?" + name);
            foreach (var value in values)
            {
                var valid = field.Type switch
                {
                    "Integer" or "Int64" => long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _),
                    "Boolean" => value is "true" or "false",
                    "Float" => decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out _),
                    _ => !string.IsNullOrEmpty(value),
                };
                if (!valid) problems.Add($"query parameter {name}={value} is not a valid {field.Type}");
                SampleArguments.CheckTarget(endpoint, name, value, problems);
            }
        }
        problems.AddRange(endpoint.Query.Where(q => q.IsRequired && !query.ContainsKey(q.Name)).Select(q => $"required query parameter {q.Name} is missing"));
    }

    private static void CheckBody(DocumentedEndpoint endpoint, byte[] body, HashSet<string> parameters, List<string> problems)
    {
        JsonDocument document;
        try { document = JsonDocument.Parse(body); }
        catch (JsonException) { problems.Add("the required JSON body is missing or invalid"); return; }
        using (document) CheckObject(endpoint, endpoint.RequestBody, document.RootElement, "", parameters, problems);
    }

    private static void CheckObject(DocumentedEndpoint endpoint, IReadOnlyList<DocumentedField> fields, JsonElement element, string path,
        HashSet<string> parameters, List<string> problems)
    {
        if (element.ValueKind != JsonValueKind.Object) { problems.Add($"body {path} is {element.ValueKind} instead of an object"); return; }
        foreach (var property in element.EnumerateObject())
        {
            var name = path + property.Name;
            var field = fields.FirstOrDefault(f => f.Name == property.Name);
            if (field is null) { problems.Add($"body field {name} is not documented"); continue; }
            parameters.Add(name);
            if (field.IsMap)
            {
                foreach (var entry in property.Value.EnumerateObject()) CheckValue(field, entry.Value, name);
            }
            else if (field.IsList)
            {
                if (property.Value.ValueKind != JsonValueKind.Array) problems.Add($"body field {name} is not a list");
                else foreach (var item in property.Value.EnumerateArray()) CheckValue(field, item, name);
            }
            else CheckValue(field, property.Value, name);
        }
        problems.AddRange(fields.Where(f => f.IsRequired && !element.TryGetProperty(f.Name, out _)).Select(f => $"required body field {path}{f.Name} is missing"));

        void CheckValue(DocumentedField field, JsonElement value, string name)
        {
            if (field.Children.Count > 0) { CheckObject(endpoint, field.Children, value, name + ".", parameters, problems); return; }
            var type = field.IsList ? field.Type[..^2] : field.Type;
            var valid = type switch
            {
                "String" => value.ValueKind == JsonValueKind.String,
                "Integer" or "Int64" => value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out _),
                "Boolean" => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
                "Object" => value.ValueKind == JsonValueKind.Object,
                _ => throw new InvalidOperationException($"Unknown documented type {type}."),
            };
            if (!valid) problems.Add($"body field {name} is {value.ValueKind} instead of {type}");
            if (value.ValueKind == JsonValueKind.String) SampleArguments.CheckTarget(endpoint, field.Name, value.GetString(), problems);
        }
    }

    public ValueTask DisposeAsync() => _server.DisposeAsync();
}
