namespace TwitchDock.Core;

/// <summary>The kind of Twitch access token.</summary>
public enum TwitchTokenKind
{
    /// <summary>The kind is not known, so local checks are skipped and Twitch decides.</summary>
    Unknown,
    /// <summary>A user access token, granted by a Twitch user.</summary>
    User,
    /// <summary>An app access token, issued to the application itself.</summary>
    App,
}

/// <summary>A credential snapshot. Token values are deliberately excluded from ToString.</summary>
public sealed class AccessToken
{
    /// <summary>Creates a snapshot. Pass the metadata that is known; it enables the local authorization checks.</summary>
    /// <param name="value">The token itself, without a <c>Bearer</c> or <c>oauth:</c> prefix.</param>
    /// <param name="expiresAt">When the token expires, if known.</param>
    /// <param name="scopes">The granted scopes, or null when they are unknown.</param>
    /// <param name="kind">Whether it is a user or an app token.</param>
    /// <param name="userId">The user who granted a user token, if known.</param>
    /// <param name="clientId">The client ID the token was issued to, if known.</param>
    public AccessToken(string value, DateTimeOffset? expiresAt = null, IEnumerable<string>? scopes = null,
        TwitchTokenKind kind = TwitchTokenKind.Unknown, string? userId = null, string? clientId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
        ExpiresAt = expiresAt;
        Scopes = Array.AsReadOnly((scopes ?? []).Distinct(StringComparer.Ordinal).ToArray());
        ScopesKnown = scopes is not null;
        Kind = kind;
        UserId = userId;
        ClientId = clientId;
    }

    /// <summary>The token itself. Treat it as a secret: never log or display it.</summary>
    public string Value { get; }
    /// <summary>When the token expires; null when unknown.</summary>
    public DateTimeOffset? ExpiresAt { get; }
    /// <summary>The granted scopes; empty when none were granted or <see cref="ScopesKnown"/> is false.</summary>
    public IReadOnlyList<string> Scopes { get; }
    /// <summary>Whether the granted scopes are known. Scope checks are left to Twitch when they are not.</summary>
    public bool ScopesKnown { get; }
    /// <summary>Whether it is a user or an app token.</summary>
    public TwitchTokenKind Kind { get; }
    /// <summary>The user who granted the token; null for app tokens and when unknown.</summary>
    public string? UserId { get; }
    /// <summary>The client ID the token was issued to; null when unknown.</summary>
    public string? ClientId { get; }
    /// <summary>Whether all <paramref name="required"/> scopes are known to be granted. Use the constants in <see cref="TwitchScopes"/>.</summary>
    public bool HasScopes(params string[] required) => required.All(s => Scopes.Contains(s, StringComparer.Ordinal));
    /// <summary>Returns a description in which credentials are redacted.</summary>
    public override string ToString() => "AccessToken [redacted]";
}

/// <summary>Supplies the access token for each request and replaces it when Twitch rejects it.</summary>
public interface IAccessTokenProvider
{
    /// <summary>Returns the current token, acquiring one first when there is none.</summary>
    ValueTask<AccessToken> GetTokenAsync(CancellationToken cancellationToken = default);

    /// <summary>Refreshes a rejected token, reusing a newer token if another request already refreshed it.</summary>
    ValueTask<AccessToken> RefreshTokenAsync(AccessToken rejectedToken, CancellationToken cancellationToken = default);
}

/// <summary>A token provider that accepts the scopes, user ID and expiry learned by validating its token.</summary>
public interface ITokenMetadataSink
{
    /// <summary>Updates metadata only if the validated token is still current. Returns false after concurrent rotation.</summary>
    ValueTask<bool> UpdateMetadataAsync(AccessToken validatedToken, CancellationToken cancellationToken = default);
}

/// <summary>Always supplies the same token. A token that Twitch rejects cannot be refreshed, so the request then fails with HTTP 401.</summary>
/// <param name="token">The token to supply.</param>
public sealed class StaticAccessTokenProvider(AccessToken token) : IAccessTokenProvider
{
    private readonly AccessToken _token = token ?? throw new ArgumentNullException(nameof(token));
    /// <summary>Returns the token.</summary>
    public ValueTask<AccessToken> GetTokenAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(_token);
    }
    /// <summary>Returns the same token, because it cannot be refreshed.</summary>
    public ValueTask<AccessToken> RefreshTokenAsync(AccessToken rejectedToken, CancellationToken cancellationToken = default)
        => GetTokenAsync(cancellationToken);
}
