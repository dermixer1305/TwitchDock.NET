using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace TwitchDock.AcceptanceTests.Infrastructure;

/// <summary>
/// Plays id.twitch.tv: it issues, validates, rotates and revokes tokens, runs the device flow and signs ID tokens. Refresh tokens work once,
/// as Twitch documents for public clients, so reusing an old one fails.
/// </summary>
internal sealed class FakeIdentity : IAsyncDisposable
{
    public const string ClientId = "acceptance-client";
    public const string ClientSecret = "acceptance-client-secret";
    public const string UserId = "141981764";
    public const string Login = "twitchdev";
    public static readonly Uri RedirectUri = new("https://localhost:3000/callback");

    private sealed record Grant(string[] Scopes, bool IsUser, string? CodeChallenge = null, string? Nonce = null);

    private readonly RSA _key = RSA.Create(2048);
    private readonly ConcurrentDictionary<string, Grant> _codes = new();
    private readonly ConcurrentDictionary<string, Grant> _refreshTokens = new();
    private readonly ConcurrentDictionary<string, Grant> _accessTokens = new();
    private readonly ConcurrentDictionary<string, (Grant Grant, bool Approved)> _devices = new();
    private LocalServer _server = null!;
    private int _issued;

    public ConcurrentQueue<string> Requests { get; } = new();
    public int RefreshCount => Requests.Count(r => r == "token refresh_token");

    public static async Task<FakeIdentity> StartAsync()
    {
        var identity = new FakeIdentity();
        identity._server = await LocalServer.StartAsync(identity.HandleAsync);
        return identity;
    }

    /// <summary>Sends requests for https://id.twitch.tv to this server. Nothing else may be called through it.</summary>
    public DelegatingHandler CreateRedirect() => new Redirect(_server.Address);

    /// <summary>What the browser does after the user clicked "Authorize": returns the redirect to the app.</summary>
    public Uri Authorize(Uri authorizationUri, bool isGranted = true)
    {
        Assert.Equal("https://id.twitch.tv/oauth2/authorize", authorizationUri.GetLeftPart(UriPartial.Path));
        var query = QueryHelpers.ParseQuery(authorizationUri.Query);
        Assert.Equal(ClientId, query["client_id"]);
        var state = Uri.EscapeDataString(query["state"]!);
        if (!isGranted) return new($"{query["redirect_uri"]}?error=access_denied&error_description=The+user+denied+you+access&state={state}");
        var scopes = query["scope"].ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var grant = new Grant(scopes, true, query.GetValueOrDefault("code_challenge"), query.GetValueOrDefault("nonce"));
        var scope = Uri.EscapeDataString(string.Join(' ', scopes));
        if (query["response_type"] == "code")
        {
            var code = NewSecret("code");
            _codes[code] = grant;
            return new($"{query["redirect_uri"]}?code={code}&scope={scope}&state={state}");
        }
        var token = Issue(grant);
        var idToken = query["response_type"].ToString().Contains("id_token", StringComparison.Ordinal) ? "&id_token=" + CreateIdToken(token, grant.Nonce) : "";
        return new($"{query["redirect_uri"]}#access_token={token}&scope={scope}&state={state}&token_type=bearer{idToken}");
    }

    /// <summary>The user enters the code on twitch.tv/activate.</summary>
    public void ApproveDevice(string deviceCode) => _devices[deviceCode] = (_devices[deviceCode].Grant, true);

    /// <summary>The user follows a printed instruction, so the test does not know the device code.</summary>
    public void ApproveAllDevices() { foreach (var code in _devices.Keys) ApproveDevice(code); }

    /// <summary>Invalidates an access token, like a password change or a disconnected app.</summary>
    public void Invalidate(string accessToken) => _accessTokens.TryRemove(accessToken, out _);

    public bool IsValid(string accessToken) => _accessTokens.ContainsKey(accessToken);

    /// <summary>Signs an ID token with the published key; <paramref name="change"/> alters its claims first.</summary>
    public string CreateIdToken(string accessToken, string? nonce, Action<JsonObject>? change = null, RSA? key = null)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var claims = new JsonObject
        {
            ["aud"] = ClientId, ["azp"] = ClientId, ["exp"] = now + 900, ["iat"] = now, ["iss"] = "https://id.twitch.tv/oauth2", ["sub"] = UserId,
            ["nonce"] = nonce, ["preferred_username"] = Login, ["at_hash"] = WebEncoders.Base64UrlEncode(SHA256.HashData(Encoding.ASCII.GetBytes(accessToken)).AsSpan(0, 16)),
        };
        change?.Invoke(claims);
        var signed = Encode("""{"alg":"RS256","typ":"JWT","kid":"1"}""") + "." + Encode(claims.ToJsonString());
        return signed + "." + WebEncoders.Base64UrlEncode((key ?? _key).SignData(Encoding.ASCII.GetBytes(signed), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));

        static string Encode(string json) => WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(json));
    }

    private async Task HandleAsync(HttpContext context)
    {
        var path = context.Request.Path.Value!["/oauth2/".Length..];
        var form = context.Request.HasFormContentType ? await context.Request.ReadFormAsync() : FormCollection.Empty;
        Requests.Enqueue($"{path} {form["grant_type"]}".TrimEnd());
        var authorization = context.Request.Headers.Authorization.ToString();
        var (status, body) = $"{context.Request.Method} {path}" switch
        {
            "POST token" => Token(form),
            "POST device" => Device(form),
            "POST revoke" => form["client_id"] == ClientId && _accessTokens.TryRemove(form["token"]!, out _) ? (200, null) : Error(400, "Invalid token"),
            "GET validate" => authorization.StartsWith("OAuth ", StringComparison.Ordinal) && _accessTokens.TryGetValue(authorization[6..], out var grant)
                ? (200, Validation(grant)) : Error(401, "invalid access token"),
            "GET userinfo" => authorization.StartsWith("Bearer ", StringComparison.Ordinal) && IsValid(authorization[7..])
                ? (200, new JsonObject { ["aud"] = ClientId, ["iss"] = "https://id.twitch.tv/oauth2", ["sub"] = UserId, ["preferred_username"] = Login }) : Error(401, "invalid access token"),
            "GET keys" => (200, Keys()),
            _ => Error(404, "Not Found"),
        };
        context.Response.StatusCode = status;
        if (body is not null) await context.Response.WriteAsJsonAsync(body);
    }

    private (int, JsonObject?) Token(IFormCollection form)
    {
        if (form["client_id"] != ClientId) return Error(400, "invalid client");
        var isConfidential = form["client_secret"] == ClientSecret;
        switch (form["grant_type"])
        {
            case "client_credentials":
                return isConfidential ? (200, Tokens(new([], false))) : Error(403, "invalid client secret");
            case "authorization_code":
                if (form["redirect_uri"] != RedirectUri.AbsoluteUri) return Error(400, "Parameter redirect_uri does not match registered URI");
                if (!_codes.TryRemove(form["code"]!, out var grant)) return Error(400, "Invalid authorization code");
                var verified = string.IsNullOrEmpty(grant.CodeChallenge) ? isConfidential
                    : grant.CodeChallenge == WebEncoders.Base64UrlEncode(SHA256.HashData(Encoding.ASCII.GetBytes(form["code_verifier"].ToString())));
                return verified ? (200, Tokens(grant)) : Error(403, "invalid client secret");
            case "refresh_token":
                return _refreshTokens.TryRemove(form["refresh_token"]!, out var refreshed) ? (200, Tokens(refreshed)) : Error(400, "Invalid refresh token");
            case "urn:ietf:params:oauth:grant-type:device_code":
                if (!_devices.TryGetValue(form["device_code"]!, out var device)) return Error(400, "invalid device code");
                if (!device.Approved) return Error(400, "authorization_pending");
                _devices.TryRemove(form["device_code"]!, out _);
                return (200, Tokens(device.Grant));
            default:
                return Error(400, "missing or invalid grant type");
        }
    }

    private (int, JsonObject?) Device(IFormCollection form)
    {
        var code = NewSecret("device");
        _devices[code] = (new(form["scopes"].ToString().Split(' '), true), false);
        return (200, new() { ["device_code"] = code, ["expires_in"] = 1800, ["interval"] = 1, ["user_code"] = "ABCDEFGH", ["verification_uri"] = "https://www.twitch.tv/activate?public=true&device-code=ABCDEFGH" });
    }

    private JsonObject Tokens(Grant grant)
    {
        var token = Issue(grant);
        var body = new JsonObject { ["access_token"] = token, ["expires_in"] = 14400, ["token_type"] = "bearer" };
        if (!grant.IsUser) return body;
        var refresh = NewSecret("refresh");
        _refreshTokens[refresh] = grant;
        body["refresh_token"] = refresh;
        body["scope"] = new JsonArray(grant.Scopes.Select(s => (JsonNode)s).ToArray());
        if (grant.Scopes.Contains("openid")) body["id_token"] = CreateIdToken(token, grant.Nonce);
        return body;
    }

    private static JsonObject Validation(Grant grant) => grant.IsUser
        ? new() { ["client_id"] = ClientId, ["login"] = Login, ["scopes"] = new JsonArray(grant.Scopes.Select(s => (JsonNode)s).ToArray()), ["user_id"] = UserId, ["expires_in"] = 5520838 }
        // Twitch returns null instead of an empty list for app tokens.
        : new() { ["client_id"] = ClientId, ["scopes"] = null, ["expires_in"] = 5520838 };

    private JsonObject Keys()
    {
        var key = _key.ExportParameters(includePrivateParameters: false);
        return new() { ["keys"] = new JsonArray(new JsonObject { ["alg"] = "RS256", ["e"] = WebEncoders.Base64UrlEncode(key.Exponent!), ["kid"] = "1", ["kty"] = "RSA", ["n"] = WebEncoders.Base64UrlEncode(key.Modulus!), ["use"] = "sig" }) };
    }

    private string Issue(Grant grant)
    {
        var token = NewSecret("access");
        _accessTokens[token] = grant;
        return token;
    }

    /// <summary>Recognizable values, so tests can look for them in logs.</summary>
    private string NewSecret(string kind) => $"secret{kind}{Interlocked.Increment(ref _issued)}";

    private static (int, JsonObject?) Error(int status, string message) => (status, new() { ["status"] = status, ["message"] = message });

    public async ValueTask DisposeAsync()
    {
        await _server.DisposeAsync();
        _key.Dispose();
    }

    private sealed class Redirect(Uri target) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.GetLeftPart(UriPartial.Authority) == "https://id.twitch.tv") request.RequestUri = new Uri(target, request.RequestUri.PathAndQuery);
            else if (!request.RequestUri.IsLoopback) throw new InvalidOperationException($"The acceptance suite must not call {request.RequestUri.Host}.");
            return base.SendAsync(request, cancellationToken);
        }
    }
}
