using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using TwitchDock.Authentication;
using TwitchDock.Chat;
using TwitchDock.Core;
using TwitchDock.EventSub;
using TwitchDock.Helix;

namespace TwitchDock.DependencyInjection;

/// <summary>Registers the TwitchDock clients with dependency injection.</summary>
public static class ServiceCollectionExtensions
{
    private static readonly string[] CredentialHeaders = ["Authorization"];

    /// <summary>Registers clients for one authorization. A token provider factory creates an owned singleton.</summary>
    /// <exception cref="ArgumentException">The options are invalid (see <see cref="TwitchHttpOptions.EnsureValid"/>); checked at registration.</exception>
    public static IServiceCollection AddTwitchDock(this IServiceCollection services, TwitchHttpOptions options,
        Func<IServiceProvider, IAccessTokenProvider> tokenProviderFactory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(tokenProviderFactory);
        // Fail at startup rather than when the first client is resolved.
        options.EnsureValid();
        services.AddSingleton(options);
        services.AddSingleton(tokenProviderFactory);
        services.TryAddSingleton(TimeProvider.System);
        // IHttpClientFactory writes request headers at Trace level; the bearer token must not reach any log.
        services.AddHttpClient("TwitchDock.Helix").ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
        {
            AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        }).RedactLoggedHeaders(CredentialHeaders);
        services.AddHttpClient<TwitchOAuthClient>().ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
        {
            AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        }).RedactLoggedHeaders(CredentialHeaders);
        services.AddSingleton(sp => new TwitchHttpClient(sp.GetRequiredService<IHttpClientFactory>().CreateClient("TwitchDock.Helix"),
            sp.GetRequiredService<IAccessTokenProvider>(), options, sp.GetRequiredService<TimeProvider>(), sp.GetService<ILogger<TwitchHttpClient>>()));
        services.AddSingleton<HelixClient>();
        services.AddSingleton<TwitchChatClient>();
        services.AddTransient(sp => new EventSubWebSocketClient(timeProvider: sp.GetRequiredService<TimeProvider>(),
            logger: sp.GetService<ILogger<EventSubWebSocketClient>>()));
        return services;
    }
}
