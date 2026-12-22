using System.Net;
using TwitchDock.Authentication;
using TwitchDock.Core;

namespace TwitchDock.Tests;

public sealed class AuthenticationTests
{
    [Fact]
    public async Task ValidationRunsHourlyWhileIdleAndStopsOnCancellation()
    {
        var time = new ManualTimeProvider();
        var calls = 0;
        using var http = new HttpClient(new TestHttpHandler((_, _) =>
        {
            Interlocked.Increment(ref calls);
            return Task.FromResult(TestHttpHandler.Json("{\"client_id\":\"client\",\"scopes\":[],\"expires_in\":7200}"));
        }));
        using var stop = new CancellationTokenSource();
        var loop = TokenValidationLoop.RunAsync(new(http), new StaticAccessTokenProvider(new("token")), "client", (_, _) => Task.CompletedTask, time, stop.Token);
        await ManualTimeProvider.WaitUntilAsync(() => time.TimerCount == 1);
        Assert.Equal(1, calls);
        time.Advance(TimeSpan.FromMinutes(59));
        Assert.Equal(1, calls);
        time.Advance(TimeSpan.FromMinutes(1));
        await ManualTimeProvider.WaitUntilAsync(() => Volatile.Read(ref calls) == 2);
        stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => loop);
    }

    [Fact]
    public async Task ConcurrentRejectionsShareOneRefreshAndRotateRefreshToken()
    {
        var calls = 0;
        var refreshes = new List<string?>();
        using var provider = new RefreshingTokenProvider(async (refresh, ct) =>
        {
            refreshes.Add(refresh);
            await Task.Delay(10, ct);
            var count = Interlocked.Increment(ref calls);
            return new() { AccessToken = $"token-{count}", RefreshToken = $"refresh-{count}", ExpiresIn = 3600 };
        }, new() { AccessToken = "old", RefreshToken = "refresh-old", ExpiresIn = 3600 });
        var old = await provider.GetTokenAsync();
        var results = await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => provider.RefreshTokenAsync(old).AsTask()));
        Assert.All(results, token => Assert.Equal("token-1", token.Value));
        Assert.Equal(1, calls);
        await provider.RefreshTokenAsync(results[0]);
        Assert.Equal(new[] { "refresh-old", "refresh-1" }, refreshes);
    }

    [Fact]
    public async Task RefreshFormEncodesReservedCharactersExactlyOnce()
    {
        using var http = new HttpClient(new TestHttpHandler(async (request, ct) =>
        {
            Assert.Equal("https://id.twitch.tv/oauth2/token", request.RequestUri!.AbsoluteUri);
            var body = await request.Content!.ReadAsStringAsync(ct);
            Assert.Contains("refresh_token=a%2Bb%2Fc%25%26", body);
            Assert.DoesNotContain("client_secret", body);
            return TestHttpHandler.Json("{\"access_token\":\"fresh\",\"refresh_token\":\"rotated\",\"expires_in\":10,\"scope\":[\"user:read:chat\"],\"token_type\":\"bearer\"}");
        }));
        var response = await new TwitchOAuthClient(http).RefreshAsync("client", "a+b/c%&");
        Assert.Equal("rotated", response.RefreshToken);
        Assert.Equal("user:read:chat", Assert.Single(response.Scope));
        Assert.DoesNotContain("fresh", response.ToString());
        Assert.DoesNotContain("rotated", response.ToString());
    }

    [Fact]
    public async Task OAuthErrorsDoNotExposeResponseSecrets()
    {
        using var http = new HttpClient(new TestHttpHandler((_, _) => Task.FromResult(TestHttpHandler.Json("{\"message\":\"secret-leaked\"}", HttpStatusCode.BadRequest))));
        var ex = await Assert.ThrowsAsync<TwitchApiException>(() => new TwitchOAuthClient(http).GetAppTokenAsync("client", "secret"));
        Assert.DoesNotContain("secret-leaked", ex.ToString());
    }

    [Fact]
    public async Task StartupValidationChecksClientIdentity()
    {
        using var http = new HttpClient(new TestHttpHandler((request, _) =>
        {
            Assert.Equal("OAuth token", request.Headers.Authorization!.ToString());
            return Task.FromResult(TestHttpHandler.Json("{\"client_id\":\"wrong\",\"scopes\":[],\"expires_in\":1}"));
        }));
        await Assert.ThrowsAsync<InvalidOperationException>(() => TokenValidationLoop.RunAsync(new(http), new StaticAccessTokenProvider(new("token")), "expected", (_, _) => Task.CompletedTask));
    }

    [Fact]
    public void AuthorizationUriEncodesRedirectScopesAndState()
    {
        var uri = TwitchOAuthClient.CreateAuthorizationUri("client", new("https://example.org/callback?x=1&y=2"), ["user:read:chat"], "state&value");
        Assert.Contains("state=state%26value", uri.AbsoluteUri);
        Assert.Contains("redirect_uri=https%3A%2F%2Fexample.org%2Fcallback%3Fx%3D1%26y%3D2", uri.AbsoluteUri);
        Assert.Contains("response_type=code", uri.AbsoluteUri);
        Assert.False(TwitchOAuthClient.ValidateState(null, null));
        Assert.False(TwitchOAuthClient.ValidateState("saved", "other"));
        Assert.True(TwitchOAuthClient.ValidateState("saved", "saved"));
        Assert.NotEqual(TwitchOAuthClient.CreateState(), TwitchOAuthClient.CreateState());
    }

    [Fact]
    public void PkceChallengeMatchesTheRfc7636ExampleAndVerifiersAreRandom()
    {
        Assert.Equal("E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM", TwitchOAuthClient.CreateCodeChallenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"));
        var verifier = TwitchOAuthClient.CreateCodeVerifier();
        Assert.Matches("^[A-Za-z0-9_-]{43}$", verifier);
        Assert.NotEqual(verifier, TwitchOAuthClient.CreateCodeVerifier());
        Assert.Equal(43, TwitchOAuthClient.CreateCodeChallenge(new string('~', 128)).Length);
        foreach (var invalid in new[] { new string('a', 42), new string('a', 129), new string('a', 42) + "+", new string('a', 42) + "\u00e4" })
            Assert.DoesNotContain(invalid, Assert.Throws<ArgumentException>(() => TwitchOAuthClient.CreateCodeChallenge(invalid)).Message, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => TwitchOAuthClient.CreateCodeChallenge(null!));
    }

    [Fact]
    public void PkceAuthorizationUriCarriesTheS256ChallengeAndRejectsMalformedChallenges()
    {
        const string challenge = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM";
        var redirect = new Uri("http://localhost:3000");
        var uri = TwitchOAuthClient.CreatePkceAuthorizationUri("client", redirect, ["channel:manage:polls", "channel:read:polls"], "state", challenge, forceVerify: true);
        Assert.Equal("https://id.twitch.tv/oauth2/authorize?client_id=client&redirect_uri=http%3A%2F%2Flocalhost%3A3000%2F&response_type=code"
            + "&scope=channel%3Amanage%3Apolls%20channel%3Aread%3Apolls&state=state&force_verify=true&code_challenge=" + challenge + "&code_challenge_method=S256", uri.AbsoluteUri);
        Assert.Throws<ArgumentException>(() => TwitchOAuthClient.CreatePkceAuthorizationUri("client", redirect, [], "state", challenge + "="));
        Assert.Throws<ArgumentException>(() => TwitchOAuthClient.CreatePkceAuthorizationUri("client", redirect, [], "state", challenge[..42] + "+"));
        Assert.Throws<ArgumentException>(() => TwitchOAuthClient.CreatePkceAuthorizationUri("client", redirect, [], " ", challenge));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("secret")]
    public async Task PkceExchangeSendsTheVerifierAndTheSecretOnlyForConfidentialApps(string? secret)
    {
        const string verifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";
        var calls = 0;
        using var http = new HttpClient(new TestHttpHandler(async (request, ct) =>
        {
            calls++;
            Assert.Equal("https://id.twitch.tv/oauth2/token", request.RequestUri!.AbsoluteUri);
            Assert.Equal($"client_id=client&code=code&code_verifier={verifier}&grant_type=authorization_code&redirect_uri=http%3A%2F%2Flocalhost%3A3000%2F"
                + (secret is null ? "" : "&client_secret=secret"), await request.Content!.ReadAsStringAsync(ct));
            return TestHttpHandler.Json("""{"access_token":"user","refresh_token":"refresh","expires_in":14124,"scope":["chat:read"],"token_type":"bearer"}""");
        }));
        var oauth = new TwitchOAuthClient(http);
        var token = await oauth.ExchangePkceCodeAsync("client", "code", verifier, new("http://localhost:3000"), secret);
        Assert.Equal(("user", "refresh", TwitchTokenKind.User, "client"), (token.AccessToken, token.RefreshToken, token.Kind, token.ClientId));
        await Assert.ThrowsAsync<ArgumentException>(() => oauth.ExchangePkceCodeAsync("client", "code", "short", new("http://localhost:3000"), secret));
        await Assert.ThrowsAsync<ArgumentException>(() => oauth.ExchangePkceCodeAsync("client", " ", verifier, new("http://localhost:3000"), secret));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task CallerCancellationNeitherAbortsAcquisitionNorLosesTheRotatedRefreshToken()
    {
        var acquiring = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        OAuthTokenResponse? persisted = null;
        var acquireTokenCancelled = true;
        var persistTokenCancelled = true;
        using var caller = new CancellationTokenSource();
        using var provider = new RefreshingTokenProvider(async (_, ct) =>
        {
            acquiring.SetResult();
            await release.Task;
            acquireTokenCancelled = ct.IsCancellationRequested;
            return new() { AccessToken = "rotated", RefreshToken = "rotated-refresh", ExpiresIn = 3600 };
        }, persist: (response, ct) => { persistTokenCancelled = ct.IsCancellationRequested; persisted = response; return Task.CompletedTask; });
        var pending = provider.GetTokenAsync(caller.Token).AsTask();
        await acquiring.Task;
        caller.Cancel();
        release.SetResult();
        Assert.Equal("rotated", (await pending).Value);
        Assert.Equal("rotated-refresh", persisted!.RefreshToken);
        Assert.False(acquireTokenCancelled);
        Assert.False(persistTokenCancelled);
    }

    [Fact]
    public async Task CallerCancellationStillStopsWaitingForTheGate()
    {
        var release = new TaskCompletionSource<OAuthTokenResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var provider = new RefreshingTokenProvider((_, _) => release.Task);
        var first = provider.GetTokenAsync().AsTask();
        using var caller = new CancellationTokenSource();
        var queued = provider.GetTokenAsync(caller.Token).AsTask();
        caller.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => queued);
        release.SetResult(new() { AccessToken = "token", ExpiresIn = 3600 });
        Assert.Equal("token", (await first).Value);
    }

    [Fact]
    public async Task AcquisitionFailureIsReplayedForFiveSecondsInsteadOfHammeringTheTokenEndpoint()
    {
        var time = new ManualTimeProvider();
        var calls = 0;
        using var provider = new RefreshingTokenProvider((refresh, _) => ++calls == 1
            ? throw new TwitchApiException(HttpStatusCode.BadRequest, "invalid_refresh_token", "Twitch OAuth request failed with HTTP 400.")
            : Task.FromResult(new OAuthTokenResponse { AccessToken = "fresh", RefreshToken = "next", ExpiresIn = 3600 }),
            new() { AccessToken = "old", RefreshToken = "dead", ExpiresIn = 3600 }, timeProvider: time);
        var old = await provider.GetTokenAsync();
        var first = await Assert.ThrowsAsync<TwitchApiException>(() => provider.RefreshTokenAsync(old).AsTask());
        var queued = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Assert.ThrowsAsync<TwitchApiException>(() => provider.RefreshTokenAsync(old).AsTask())));
        Assert.All(queued, error => Assert.Same(first, error));
        time.Advance(TimeSpan.FromSeconds(5) - TimeSpan.FromTicks(1));
        await Assert.ThrowsAsync<TwitchApiException>(() => provider.RefreshTokenAsync(old).AsTask());
        Assert.Equal(1, calls);
        time.Advance(TimeSpan.FromTicks(1));
        Assert.Equal("fresh", (await provider.RefreshTokenAsync(old)).Value);
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task ReplayedCancellationFromTheTokenEndpointIsReportedAsATimeout()
    {
        var time = new ManualTimeProvider();
        var calls = 0;
        using var provider = new RefreshingTokenProvider((_, _) =>
        {
            calls++;
            // What HttpClient throws when its own Timeout elapses.
            return Task.FromException<OAuthTokenResponse>(new TaskCanceledException("The request was canceled due to the configured HttpClient.Timeout.", new TimeoutException()));
        }, timeProvider: time);
        var first = await Assert.ThrowsAsync<TimeoutException>(() => provider.GetTokenAsync().AsTask());
        Assert.IsType<TaskCanceledException>(first.InnerException);
        // Callers whose tokens were never cancelled must not see an OperationCanceledException that looks like shutdown.
        Assert.Same(first, await Assert.ThrowsAsync<TimeoutException>(() => provider.GetTokenAsync().AsTask()));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task HungAcquisitionTimesOutAfterThirtySeconds()
    {
        var time = new ManualTimeProvider();
        using var provider = new RefreshingTokenProvider(async (_, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            throw new InvalidOperationException("unreachable");
        }, timeProvider: time);
        var pending = provider.GetTokenAsync().AsTask();
        await ManualTimeProvider.WaitUntilAsync(() => time.TimerCount == 1);
        time.Advance(TimeSpan.FromSeconds(30));
        await Assert.ThrowsAsync<TimeoutException>(() => pending);
    }

    [Fact]
    public async Task RotatedCredentialIsKeptWhenPersistenceFails()
    {
        var calls = 0;
        using var provider = new RefreshingTokenProvider((_, _) =>
        {
            calls++;
            return Task.FromResult(new OAuthTokenResponse { AccessToken = "rotated", RefreshToken = "rotated-refresh" });
        }, persist: (_, _) => throw new IOException("storage unavailable"));
        await Assert.ThrowsAsync<IOException>(() => provider.GetTokenAsync().AsTask());
        Assert.Equal("rotated", (await provider.GetTokenAsync()).Value);
        Assert.Equal(1, calls);
    }
}
