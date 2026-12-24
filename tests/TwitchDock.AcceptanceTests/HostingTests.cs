using System.Collections.Concurrent;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.Authentication;
using TwitchDock.Chat;
using TwitchDock.Chat.Irc;
using TwitchDock.Core;
using TwitchDock.DependencyInjection;
using TwitchDock.EventSub;
using TwitchDock.Helix;

namespace TwitchDock.AcceptanceTests;

/// <summary>Runs a complete app on the generic host: dependency injection, stored token, hourly validation, Helix, IRC and logging together.</summary>
public sealed class HostingTests
{
    [Fact]
    public async Task ACompleteAppStartsWithAnExpiredTokenAndRecovers()
    {
        var folder = Directory.CreateTempSubdirectory("twitchdock-");
        await using var identity = await FakeIdentity.StartAsync();
        await using var chat = await FakeIrcServer.StartAsync("irc");
        await using var api = await LocalServer.StartAsync(async context =>
        {
            var isValid = identity.IsValid(context.Request.Headers.Authorization.ToString().Replace("Bearer ", "", StringComparison.Ordinal));
            context.Response.StatusCode = isValid ? 200 : 401;
            await context.Response.WriteAsync(isValid ? """{"data":[],"pagination":{}}""" : """{"error":"Unauthorized","status":401,"message":"Invalid OAuth token"}""");
        });
        var log = new ListLoggerProvider();
        try
        {
            // The token of the previous run has expired in the meantime.
            var store = new FileTokenStore(Path.Combine(folder.FullName, "token.json"));
            string expired;
            using (var http = new HttpClient(WithInner(identity.CreateRedirect())))
            {
                var oauth = new TwitchOAuthClient(http);
                string[] scopes = [TwitchScopes.ChatRead, TwitchScopes.ChatEdit];
                var device = await oauth.StartDeviceAuthorizationAsync(FakeIdentity.ClientId, scopes);
                identity.ApproveDevice(device.DeviceCode);
                var token = await oauth.ExchangeDeviceCodeAsync(FakeIdentity.ClientId, device.DeviceCode, scopes);
                await store.SaveAsync(token);
                identity.Invalidate(expired = token.AccessToken);
            }
            var stored = await store.LoadAsync();

            var validated = new TaskCompletionSource<TokenValidation>(TaskCreationOptions.RunContinuationsAsynchronously);
            var builder = Host.CreateApplicationBuilder();
            builder.Logging.ClearProviders().AddProvider(log).SetMinimumLevel(LogLevel.Trace);
            builder.Services.ConfigureHttpClientDefaults(http => http.AddHttpMessageHandler(identity.CreateRedirect));
            builder.Services
                .AddTwitchDock(new() { ClientId = FakeIdentity.ClientId, BaseAddress = new Uri(api.Address, "helix/") }, services => new RefreshingTokenProvider(
                    (refresh, ct) => services.GetRequiredService<TwitchOAuthClient>().RefreshAsync(FakeIdentity.ClientId, refresh!, cancellationToken: ct), stored, store.SaveAsync))
                .AddTwitchTokenValidation(new() { ExpectedClientId = FakeIdentity.ClientId, OnValidated = (result, _) => { validated.TrySetResult(result); return Task.CompletedTask; } })
                .AddTwitchIrc(new() { Login = FakeIdentity.Login, Endpoint = chat.Endpoint });
            using var host = builder.Build();
            await host.StartAsync();

            var helix = host.Services.GetRequiredService<HelixClient>();
            await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => helix.Streams.GetStreamsAsync()));
            Assert.Equal(FakeIdentity.UserId, (await validated.Task.WaitAsync(TimeSpan.FromSeconds(30))).UserId);
            Assert.Equal(1, identity.RefreshCount);
            var current = await host.Services.GetRequiredService<IAccessTokenProvider>().GetTokenAsync();
            Assert.Equal((FakeIdentity.UserId, FakeIdentity.ClientId), (current.UserId, current.ClientId));
            Assert.Equal(current.Value, (await store.LoadAsync())!.AccessToken);
            Assert.NotNull(host.Services.GetRequiredService<TwitchChatClient>());
            Assert.NotSame(host.Services.GetRequiredService<EventSubWebSocketClient>(), host.Services.GetRequiredService<EventSubWebSocketClient>());

            using var stop = new CancellationTokenSource();
            var irc = host.Services.GetRequiredService<TwitchIrcClient>();
            var run = irc.RunAsync((_, _) => Task.CompletedTask, stop.Token);
            var peer = await chat.NextPeerAsync();
            Assert.Equal(current.Value, await peer.AcceptLoginAsync(FakeIdentity.Login));
            await EventSubDeliveryTests.StopAsync(run, stop);
            await host.StopAsync();

            // Even at trace level no credential may reach a log.
            Assert.NotEmpty(log.Lines);
            Assert.DoesNotContain(log.Lines, l => l.Contains(expired, StringComparison.Ordinal) || l.Contains(current.Value, StringComparison.Ordinal) || l.Contains("secretrefresh", StringComparison.Ordinal));
        }
        finally { folder.Delete(recursive: true); }

        static HttpMessageHandler WithInner(DelegatingHandler handler) { handler.InnerHandler = new SocketsHttpHandler(); return handler; }
    }

    private sealed class ListLoggerProvider : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<string> Lines { get; } = new();
        public ILogger CreateLogger(string categoryName) => this;
        public void Dispose() { }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Lines.Enqueue(formatter(state, exception) + exception);
    }
}
