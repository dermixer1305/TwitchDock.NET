using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TwitchDock.Authentication;
using TwitchDock.Chat;
using TwitchDock.Core;
using TwitchDock.DependencyInjection;
using TwitchDock.EventSub;
using TwitchDock.Helix;

namespace TwitchDock.Tests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public async Task HttpLoggingNeverWritesTheAccessToken()
    {
        var log = new CollectingLoggerProvider();
        var services = new ServiceCollection();
        // Trace is the level at which IHttpClientFactory writes request headers.
        services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Trace).AddProvider(log));
        services.AddTwitchDock(new() { ClientId = "client" }, _ => new StaticAccessTokenProvider(new("secret-token")));
        Task<HttpResponseMessage> Respond(HttpRequestMessage request, CancellationToken _) => Task.FromResult(TestHttpHandler.Json(
            request.RequestUri!.Host == "id.twitch.tv" ? """{"client_id":"client","scopes":[],"expires_in":60}""" : """{"data":[]}"""));
        services.AddHttpClient("TwitchDock.Helix").ConfigurePrimaryHttpMessageHandler(() => new TestHttpHandler(Respond));
        services.AddHttpClient<TwitchOAuthClient>().ConfigurePrimaryHttpMessageHandler(() => new TestHttpHandler(Respond));
        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<HelixClient>().Users.GetUsersAsync(new() { Ids = ["1"] });
        await provider.GetRequiredService<TwitchOAuthClient>().ValidateAsync("secret-token");
        Assert.Contains(log.Messages, m => m.Contains("Client-Id", StringComparison.Ordinal));
        // Each of the two clients logs the headers twice: before and after its message handlers.
        Assert.Equal(4, log.Messages.Count(m => m.Contains("Authorization: *", StringComparison.Ordinal)));
        Assert.DoesNotContain(log.Messages, m => m.Contains("secret-token", StringComparison.Ordinal));
    }

    private sealed class CollectingLoggerProvider : ILoggerProvider, ILogger
    {
        public System.Collections.Concurrent.ConcurrentQueue<string> Messages { get; } = new();
        public ILogger CreateLogger(string categoryName) => this;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull { Messages.Enqueue(state.ToString() ?? ""); return null; }
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) => Messages.Enqueue(formatter(state, exception));
        public void Dispose() { }
    }

    [Fact]
    public void ResolvesModulesWithSharedTransportAndIndependentSocketClients()
    {
        var creations = 0;
        var services = new ServiceCollection();
        services.AddTwitchDock(new() { ClientId = "test" }, _ => { creations++; return new StaticAccessTokenProvider(new("token")); });
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        Assert.Same(provider.GetRequiredService<HelixClient>(), provider.GetRequiredService<HelixClient>());
        Assert.Same(provider.GetRequiredService<TwitchHttpClient>(), provider.GetRequiredService<TwitchHttpClient>());
        Assert.NotSame(provider.GetRequiredService<EventSubWebSocketClient>(), provider.GetRequiredService<EventSubWebSocketClient>());
        Assert.NotNull(provider.GetRequiredService<TwitchChatClient>());
        Assert.NotNull(provider.GetRequiredService<TwitchOAuthClient>());
        Assert.Equal(1, creations);
    }

    [Fact]
    public void InvalidOptionsFailAtRegistration()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => new ServiceCollection().AddTwitchDock(new() { ClientId = "test", MaxRetryDelay = TimeSpan.Zero },
            _ => new StaticAccessTokenProvider(new("token"))));
        Assert.Equal(nameof(TwitchHttpOptions.MaxRetryDelay), error.ParamName);
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddTwitchDock(new() { ClientId = " " }, _ => new StaticAccessTokenProvider(new("token"))));
    }

    [Fact]
    public async Task OAuthClientsCreatedPerUseShareTheRegisteredSigningKeyCache()
    {
        using var fx = new OpenIdFixture();
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(fx.Time);
        services.AddSingleton(fx.Cache);
        services.AddTwitchDock(new() { ClientId = "client" }, _ => new StaticAccessTokenProvider(new("token")));
        services.AddHttpClient<TwitchOAuthClient>().ConfigurePrimaryHttpMessageHandler(fx.CreateHandler);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        var token = fx.Token();
        for (var i = 0; i < 3; i++) await provider.GetRequiredService<TwitchOAuthClient>().ValidateIdTokenAsync(token, "client", "n1");
        Assert.Equal(1, fx.Fetches);
    }

    [Fact]
    public void RegistersOneIrcClientUsingTheSharedTokenProvider()
    {
        var services = new ServiceCollection();
        services.AddTwitchDock(new() { ClientId = "test" }, _ => new StaticAccessTokenProvider(new("token")));
        services.AddTwitchIrc(new() { Login = "bot" });
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        Assert.Same(provider.GetRequiredService<TwitchDock.Chat.Irc.TwitchIrcClient>(), provider.GetRequiredService<TwitchDock.Chat.Irc.TwitchIrcClient>());
    }
}
