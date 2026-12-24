namespace TwitchDock.Core;

/// <summary>Preflight checks for known metadata. Twitch remains authoritative for grants, resource ownership and roles.</summary>
public sealed class TwitchAuthorizationRequirement
{
    /// <summary>Describes which token an operation needs.</summary>
    /// <param name="requiredUserScopes">Scopes a user token must have, all of them.</param>
    /// <param name="allowAppToken">Whether an app access token is accepted.</param>
    /// <param name="requiredUserId">The user a user token must belong to, or null for any user.</param>
    /// <param name="allowUserToken">Whether a user access token is accepted.</param>
    /// <param name="anyUserScopes">Scopes of which a user token needs at least one, in addition to <paramref name="requiredUserScopes"/>.</param>
    public TwitchAuthorizationRequirement(IEnumerable<string> requiredUserScopes, bool allowAppToken = false, string? requiredUserId = null, bool allowUserToken = true,
        IEnumerable<string>? anyUserScopes = null)
    {
        ArgumentNullException.ThrowIfNull(requiredUserScopes);
        RequiredUserScopes = Array.AsReadOnly(requiredUserScopes.Distinct(StringComparer.Ordinal).ToArray());
        AllowAppToken = allowAppToken;
        RequiredUserId = requiredUserId;
        AllowUserToken = allowUserToken;
        AnyUserScopes = Array.AsReadOnly((anyUserScopes ?? []).Distinct(StringComparer.Ordinal).ToArray());
    }
    /// <summary>The scopes a user token must have, all of them.</summary>
    public IReadOnlyList<string> RequiredUserScopes { get; }
    /// <summary>When nonempty, at least one of these scopes is required in addition to RequiredUserScopes.</summary>
    public IReadOnlyList<string> AnyUserScopes { get; }
    /// <summary>Whether an app access token is accepted.</summary>
    public bool AllowAppToken { get; }
    /// <summary>Whether a user access token is accepted.</summary>
    public bool AllowUserToken { get; }
    /// <summary>The user a user token must belong to; null when any user is accepted.</summary>
    public string? RequiredUserId { get; }

    private const string NoOAuthToken = "This operation does not accept OAuth tokens; it requires a different credential such as an Extension JWT.";

    /// <summary>
    /// Checks the known metadata of <paramref name="token"/>. Metadata that is unknown is not checked, because Twitch decides in the end.
    /// </summary>
    /// <exception cref="TwitchAuthorizationException">The token is of the wrong kind, belongs to another user or lacks a required scope.</exception>
    public void Validate(AccessToken token)
    {
        ArgumentNullException.ThrowIfNull(token);
        if (token.Kind == TwitchTokenKind.App && !AllowAppToken)
            throw new TwitchAuthorizationException(AllowUserToken ? "This operation requires a user access token." : NoOAuthToken);
        if (token.Kind == TwitchTokenKind.User && !AllowUserToken)
            throw new TwitchAuthorizationException(AllowAppToken ? "This operation requires an app access token." : NoOAuthToken);
        if (token.Kind != TwitchTokenKind.User) return;
        if (RequiredUserId is not null && token.UserId is not null && RequiredUserId != token.UserId)
            throw new TwitchAuthorizationException("The user ID does not match the authenticated user.");
        if (!token.ScopesKnown) return;
        var missing = RequiredUserScopes.Where(scope => !token.Scopes.Contains(scope, StringComparer.Ordinal)).ToArray();
        if (missing.Length > 0) throw new TwitchAuthorizationException("The user token is missing required scopes.", missing);
        if (AnyUserScopes.Count > 0 && !AnyUserScopes.Any(scope => token.Scopes.Contains(scope, StringComparer.Ordinal)))
            throw new TwitchAuthorizationException("The user token requires at least one alternative scope.", requiredAnyOfScopes: AnyUserScopes);
    }
}

/// <summary>The token cannot authorize the operation. It is thrown before the request is sent.</summary>
public sealed class TwitchAuthorizationException : InvalidOperationException
{
    /// <summary>Creates the exception.</summary>
    /// <param name="message">Why the token is not sufficient.</param>
    /// <param name="missingScopes">The required scopes the token lacks.</param>
    /// <param name="requiredAnyOfScopes">The scopes of which the token needs at least one.</param>
    public TwitchAuthorizationException(string message, IEnumerable<string>? missingScopes = null, IEnumerable<string>? requiredAnyOfScopes = null) : base(message)
    {
        MissingScopes = Array.AsReadOnly((missingScopes ?? []).ToArray());
        RequiredAnyOfScopes = Array.AsReadOnly((requiredAnyOfScopes ?? []).ToArray());
    }
    /// <summary>The required scopes the token lacks; empty when the scopes are not the reason.</summary>
    public IReadOnlyList<string> MissingScopes { get; }
    /// <summary>The scopes of which the token needs at least one; empty when that is not the reason.</summary>
    public IReadOnlyList<string> RequiredAnyOfScopes { get; }
}
