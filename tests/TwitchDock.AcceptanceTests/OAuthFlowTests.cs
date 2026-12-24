using System.Net;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.Authentication;
using TwitchDock.Core;

namespace TwitchDock.AcceptanceTests;

/// <summary>Runs every sign-in flow from the first URL to a revoked token.</summary>
public sealed class OAuthFlowTests : IAsyncLifetime
{
    private static readonly string[] Scopes = [TwitchScopes.UserReadChat, TwitchScopes.UserWriteChat];
    private FakeIdentity _twitch = null!;
    private HttpClient _http = null!;
    private TwitchOAuthClient _oauth = null!;

    public async Task InitializeAsync()
    {
        _twitch = await FakeIdentity.StartAsync();
        var redirect = _twitch.CreateRedirect();
        redirect.InnerHandler = new SocketsHttpHandler { AllowAutoRedirect = false };
        _http = new HttpClient(redirect);
        _oauth = new TwitchOAuthClient(_http);
    }

    public async Task DisposeAsync()
    {
        _http.Dispose();
        await _twitch.DisposeAsync();
    }

    [Fact]
    public async Task ClientCredentialsGiveAnAppToken()
    {
        var response = await _oauth.GetAppTokenAsync(FakeIdentity.ClientId, FakeIdentity.ClientSecret);
        Assert.Equal((TwitchTokenKind.App, null), (response.Kind, response.RefreshToken));
        var validation = await _oauth.ValidateAsync(response.AccessToken);
        Assert.Empty(validation.Scopes);
        Assert.Equal(TwitchTokenKind.App, validation.ToAccessToken(response.AccessToken).Kind);
        await Assert.ThrowsAsync<TwitchApiException>(() => _oauth.GetAppTokenAsync(FakeIdentity.ClientId, "wrong"));
    }

    [Fact]
    public async Task AuthorizationCodeFlowWithSecretRefreshAndRevocation()
    {
        var state = TwitchOAuthClient.CreateState();
        var callback = _twitch.Authorize(TwitchOAuthClient.CreateAuthorizationUri(FakeIdentity.ClientId, FakeIdentity.RedirectUri, Scopes, state));
        var code = TwitchOAuthCallbacks.ParseAuthorizationCode(callback, state);
        Assert.Equal(Scopes, code.Scopes);
        Assert.Throws<TwitchOAuthCallbackException>(() => TwitchOAuthCallbacks.ParseAuthorizationCode(callback, TwitchOAuthClient.CreateState()));

        var token = await _oauth.ExchangeCodeAsync(FakeIdentity.ClientId, FakeIdentity.ClientSecret, code.Code, FakeIdentity.RedirectUri);
        await VerifyUserTokenAsync(token);
        var refreshed = await _oauth.RefreshAsync(FakeIdentity.ClientId, token.RefreshToken!, FakeIdentity.ClientSecret);
        Assert.NotEqual(token.AccessToken, refreshed.AccessToken);
        await VerifyUserTokenAsync(refreshed);

        await _oauth.RevokeAsync(FakeIdentity.ClientId, refreshed.AccessToken);
        var rejected = await Assert.ThrowsAsync<TwitchApiException>(() => _oauth.ValidateAsync(refreshed.AccessToken));
        Assert.Equal(HttpStatusCode.Unauthorized, rejected.StatusCode);
    }

    [Fact]
    public async Task PkceFlowNeedsNoSecretButTheRightVerifier()
    {
        var (state, verifier) = (TwitchOAuthClient.CreateState(), TwitchOAuthClient.CreateCodeVerifier());
        var uri = TwitchOAuthClient.CreatePkceAuthorizationUri(FakeIdentity.ClientId, FakeIdentity.RedirectUri, Scopes, state, TwitchOAuthClient.CreateCodeChallenge(verifier));
        var code = TwitchOAuthCallbacks.ParseAuthorizationCode(_twitch.Authorize(uri), state);
        await VerifyUserTokenAsync(await _oauth.ExchangePkceCodeAsync(FakeIdentity.ClientId, code.Code, verifier, FakeIdentity.RedirectUri));

        var intercepted = TwitchOAuthCallbacks.ParseAuthorizationCode(_twitch.Authorize(uri), state);
        await Assert.ThrowsAsync<TwitchApiException>(() => _oauth.ExchangePkceCodeAsync(FakeIdentity.ClientId, intercepted.Code, TwitchOAuthClient.CreateCodeVerifier(), FakeIdentity.RedirectUri));
    }

    [Fact]
    public async Task ImplicitFlowReturnsTheTokenInTheFragment()
    {
        var state = TwitchOAuthClient.CreateState();
        var callback = _twitch.Authorize(TwitchOAuthClient.CreateAuthorizationUri(FakeIdentity.ClientId, FakeIdentity.RedirectUri, Scopes, state, implicitGrant: true));
        var token = TwitchOAuthCallbacks.ParseImplicitGrant(callback, state);
        Assert.Equal(FakeIdentity.UserId, (await _oauth.ValidateAsync(token.AccessToken!)).UserId);
    }

    [Fact]
    public void DeniedAuthorizationIsReported()
    {
        var state = TwitchOAuthClient.CreateState();
        var callback = _twitch.Authorize(TwitchOAuthClient.CreateAuthorizationUri(FakeIdentity.ClientId, FakeIdentity.RedirectUri, Scopes, state), isGranted: false);
        var denied = Assert.Throws<TwitchOAuthCallbackException>(() => TwitchOAuthCallbacks.ParseAuthorizationCode(callback, state));
        Assert.Equal(("access_denied", "The user denied you access"), (denied.Error, denied.ErrorDescription));
    }

    [Fact]
    public async Task DeviceFlowWaitsUntilTheUserHasApproved()
    {
        var device = await _oauth.StartDeviceAuthorizationAsync(FakeIdentity.ClientId, Scopes);
        Assert.Equal("ABCDEFGH", device.UserCode);
        var waiting = _oauth.WaitForDeviceAuthorizationAsync(FakeIdentity.ClientId, device, Scopes);
        while (!_twitch.Requests.Contains("token urn:ietf:params:oauth:grant-type:device_code")) await Task.Delay(20);
        Assert.False(waiting.IsCompleted);
        _twitch.ApproveDevice(device.DeviceCode);
        var token = await waiting.WaitAsync(TimeSpan.FromSeconds(30));
        await VerifyUserTokenAsync(token);
        // A public client refreshes without a secret.
        await VerifyUserTokenAsync(await _oauth.RefreshAsync(FakeIdentity.ClientId, token.RefreshToken!));
    }

    [Fact]
    public async Task OpenIdConnectVerifiesTheIdentity()
    {
        var (state, nonce) = (TwitchOAuthClient.CreateState(), TwitchOAuthClient.CreateState());
        var uri = TwitchOAuthClient.CreateOpenIdAuthorizationUri(FakeIdentity.ClientId, FakeIdentity.RedirectUri, [], state, nonce);
        var code = TwitchOAuthCallbacks.ParseAuthorizationCode(_twitch.Authorize(uri), state);
        var token = await _oauth.ExchangeCodeAsync(FakeIdentity.ClientId, FakeIdentity.ClientSecret, code.Code, FakeIdentity.RedirectUri);
        var claims = await _oauth.ValidateIdTokenAsync(token.IdToken!, FakeIdentity.ClientId, nonce, token.AccessToken);
        Assert.Equal((FakeIdentity.UserId, FakeIdentity.Login), (claims.Subject, claims.PreferredUsername));
        Assert.Equal(FakeIdentity.UserId, (await _oauth.GetUserInfoAsync(token.AccessToken)).Sub);

        using var foreignKey = RSA.Create(2048);
        string[] forged =
        [
            _twitch.CreateIdToken(token.AccessToken, nonce, key: foreignKey),
            _twitch.CreateIdToken(token.AccessToken, "another-nonce"),
            _twitch.CreateIdToken("another-token", nonce),
            _twitch.CreateIdToken(token.AccessToken, nonce, c => c["aud"] = "another-client"),
            _twitch.CreateIdToken(token.AccessToken, nonce, c => c["iss"] = "https://example.com"),
            _twitch.CreateIdToken(token.AccessToken, nonce, c => c["exp"] = DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds()),
        ];
        foreach (var idToken in forged)
            await Assert.ThrowsAsync<TwitchIdTokenException>(() => _oauth.ValidateIdTokenAsync(idToken, FakeIdentity.ClientId, nonce, token.AccessToken));
    }

    [Fact]
    public async Task RotatedTokensSurviveARestart()
    {
        var folder = Directory.CreateTempSubdirectory("twitchdock-");
        try
        {
            var store = new FileTokenStore(Path.Combine(folder.FullName, "token.json"));
            Assert.Null(await store.LoadAsync());
            var device = await _oauth.StartDeviceAuthorizationAsync(FakeIdentity.ClientId, Scopes);
            _twitch.ApproveDevice(device.DeviceCode);
            await store.SaveAsync(await _oauth.ExchangeDeviceCodeAsync(FakeIdentity.ClientId, device.DeviceCode, Scopes));

            // Each run loads what the previous one persisted. The refresh token works only once, so a lost rotation would fail here.
            var used = new HashSet<string>();
            for (var run = 0; run < 3; run++)
            {
                using var provider = new RefreshingTokenProvider((refresh, ct) => _oauth.RefreshAsync(FakeIdentity.ClientId, refresh!, cancellationToken: ct),
                    await store.LoadAsync(), store.SaveAsync);
                var current = await provider.GetTokenAsync();
                Assert.Equal((TwitchTokenKind.User, FakeIdentity.ClientId), (current.Kind, current.ClientId));
                _twitch.Invalidate(current.Value);
                // Many callers notice the rejected token at once; only one of them refreshes it.
                var refreshed = await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => provider.RefreshTokenAsync(current).AsTask()));
                Assert.True(used.Add(Assert.Single(refreshed.Select(t => t.Value).Distinct())));
                // A second refresh in the same run must use the rotated refresh token.
                Assert.True(used.Add((await provider.RefreshTokenAsync(refreshed[0])).Value));
                Assert.Equal(2 * (run + 1), _twitch.RefreshCount);
                Assert.True(_twitch.IsValid((await provider.GetTokenAsync()).Value));
            }
            if (!OperatingSystem.IsWindows()) Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(store.Path));
            store.Delete();
            Assert.Null(await store.LoadAsync());
        }
        finally { folder.Delete(recursive: true); }
    }

    private async Task VerifyUserTokenAsync(OAuthTokenResponse token)
    {
        Assert.Equal((TwitchTokenKind.User, FakeIdentity.ClientId), (token.Kind, token.ClientId));
        var validation = await _oauth.ValidateAsync(token.AccessToken);
        Assert.Equal((FakeIdentity.ClientId, FakeIdentity.UserId, FakeIdentity.Login), (validation.ClientId, validation.UserId, validation.Login));
        Assert.Equal(Scopes, validation.Scopes);
        Assert.True(validation.ToAccessToken(token.AccessToken).HasScopes(Scopes));
    }
}
