using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.Authentication;

/// <summary>The tokens issued by Twitch's token endpoint.</summary>
public sealed class OAuthTokenResponse
{
    /// <summary>The access token. Treat it as a secret.</summary>
    [JsonPropertyName("access_token")] public required string AccessToken { get; init; }
    /// <summary>The refresh token; null for app tokens. Twitch may issue a new one on every refresh, so store the latest.</summary>
    public string? RefreshToken { get; init; }
    /// <summary>The lifetime of the access token in seconds.</summary>
    public int ExpiresIn { get; init; }
    /// <summary>The granted scopes; empty when there are none.</summary>
    public IReadOnlyList<string> Scope { get; init => field = value ?? []; } = [];
    /// <summary>The token type, <c>bearer</c>.</summary>
    public string TokenType { get; init => field = value ?? "bearer"; } = "bearer";
    /// <summary>
    /// Present for authorization-code grants that requested the openid scope. Validate with ValidateIdTokenAsync, or
    /// ValidateIdTokenWithoutNonceAsync when the authorization request carried no nonce.
    /// </summary>
    public string? IdToken { get; init; }
    /// <summary>Whether it is a user or an app token. Set by the client, not part of Twitch's response.</summary>
    [JsonIgnore] public TwitchTokenKind Kind { get; internal set; }
    /// <summary>The client ID the token was requested with. Set by the client, not part of Twitch's response.</summary>
    [JsonIgnore] public string? ClientId { get; internal set; }
    /// <summary>Returns a description in which credentials are redacted.</summary>
    public override string ToString() => "OAuthTokenResponse [redacted]";
}

/// <summary>Twitch's answer to a token validation: who the token belongs to and what it may do.</summary>
public sealed class TokenValidation
{
    /// <summary>The client ID the token was issued to.</summary>
    public required string ClientId { get; init; }
    /// <summary>The login name of the user who granted the token; null for app tokens.</summary>
    public string? Login { get; init; }
    /// <summary>The user ID of the user who granted the token; null for app tokens.</summary>
    public string? UserId { get; init; }
    /// <summary>The granted scopes; empty when there are none.</summary>
    public IReadOnlyList<string> Scopes { get; init => field = value ?? []; } = [];
    /// <summary>The remaining lifetime of the token in seconds.</summary>
    public int ExpiresIn { get; init; }
    /// <summary>Combines the validated token with this metadata, which enables the local authorization checks.</summary>
    /// <param name="value">The token that was validated.</param>
    /// <param name="timeProvider">The clock for the expiry; defaults to the system clock.</param>
    public AccessToken ToAccessToken(string value, TimeProvider? timeProvider = null)
        => new(value, (timeProvider ?? TimeProvider.System).GetUtcNow().AddSeconds(ExpiresIn), Scopes,
            string.IsNullOrEmpty(UserId) ? TwitchTokenKind.App : TwitchTokenKind.User, UserId, ClientId);
}

/// <summary>
/// A started device code flow. Show <see cref="VerificationUri"/> and <see cref="UserCode"/> to the user, then wait with <see
/// cref="TwitchOAuthClient.WaitForDeviceAuthorizationAsync"/>.
/// </summary>
public sealed class DeviceAuthorization
{
    /// <summary>The code this device exchanges for the tokens. Treat it as a secret.</summary>
    public required string DeviceCode { get; init; }
    /// <summary>The code the user enters on the verification page.</summary>
    public required string UserCode { get; init; }
    /// <summary>The page on which the user authorizes the device.</summary>
    public required string VerificationUri { get; init; }
    /// <summary>The lifetime of the codes in seconds.</summary>
    public int ExpiresIn { get; init; }
    /// <summary>The number of seconds to wait between polls.</summary>
    public int Interval { get; init; }
    /// <summary>Returns a description in which credentials are redacted.</summary>
    public override string ToString() => "DeviceAuthorization [redacted]";
}

internal sealed class IdTokenHeader
{
    public string? Alg { get; init; }
    public string? Kid { get; init; }
}

internal sealed class IdTokenPayload
{
    public string? Iss { get; init; }
    public string? Sub { get; init; }
    public System.Text.Json.JsonElement Aud { get; init; }
    public long Exp { get; init; }
    public long Iat { get; init; }
    public string? Nonce { get; init; }
    public string? Azp { get; init; }
    public string? AtHash { get; init; }
    public string? Email { get; init; }
    public bool? EmailVerified { get; init; }
    public string? Picture { get; init; }
    public string? PreferredUsername { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}

internal sealed class JsonWebKeySet
{
    public IReadOnlyList<JsonWebKey> Keys { get; init => field = value ?? []; } = [];
}

internal sealed class JsonWebKey
{
    public string? Kty { get; init; }
    public string? Kid { get; init; }
    public string? Use { get; init; }
    public string? N { get; init; }
    public string? E { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(OAuthTokenResponse))]
[JsonSerializable(typeof(StoredToken))]
[JsonSerializable(typeof(TokenValidation))]
[JsonSerializable(typeof(DeviceAuthorization))]
[JsonSerializable(typeof(OpenIdUserInfo))]
[JsonSerializable(typeof(IdTokenHeader))]
[JsonSerializable(typeof(IdTokenPayload))]
[JsonSerializable(typeof(JsonWebKeySet))]
internal partial class OAuthJsonContext : JsonSerializerContext;
