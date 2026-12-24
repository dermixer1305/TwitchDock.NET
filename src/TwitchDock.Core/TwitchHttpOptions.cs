using System.Net;

namespace TwitchDock.Core;

/// <summary>The client ID, endpoint and limits of a <see cref="TwitchHttpClient"/>.</summary>
public sealed class TwitchHttpOptions
{
    /// <summary>The default <see cref="MaxResponseContentBytes"/>: 32 MiB.</summary>
    public const long DefaultMaxResponseContentBytes = 32L * 1024 * 1024;

    /// <summary>The client ID of your application, sent with every request. It must match the client ID the access token was issued to.</summary>
    public required string ClientId { get; init; }
    /// <summary>
    /// The API root, <c>https://api.twitch.tv/helix/</c> by default. HTTPS is required except for loopback hosts such as the Twitch CLI mock API.
    /// </summary>
    public Uri BaseAddress { get; init => field = value ?? new("https://api.twitch.tv/helix/"); } = new("https://api.twitch.tv/helix/");
    /// <summary>How often a request is repeated after HTTP 429; 2 by default. Zero turns these retries off.</summary>
    public int MaxRateLimitRetries { get; init; } = 2;
    /// <summary>
    /// How often a GET request is repeated after HTTP 500, 502, 503 or 504; 2 by default. Zero turns these retries off, and other methods are never
    /// repeated.
    /// </summary>
    public int MaxTransientRetries { get; init; } = 2;
    /// <summary>The longest wait before a retry; 2 minutes by default. When Twitch asks for more, the error is reported instead.</summary>
    public TimeSpan MaxRetryDelay { get; init; } = TimeSpan.FromMinutes(2);
    /// <summary>The wait before a retry when Twitch names none; 1 second by default.</summary>
    public TimeSpan FallbackRetryDelay { get; init; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// The largest response body read from Twitch. Larger responses, by Content-Length or while streaming a chunked body,
    /// fail with <see cref="InvalidDataException"/>.
    /// </summary>
    public long MaxResponseContentBytes { get; init; } = DefaultMaxResponseContentBytes;

    /// <summary>Throws when a value is invalid, naming the offending property. Call it to fail fast at startup.</summary>
    /// <exception cref="ArgumentException">ClientId or BaseAddress is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A retry or size limit is out of range.</exception>
    public void EnsureValid() => Validate();

    internal void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ClientId);
        // Plain HTTP is only accepted for loopback hosts, such as the Twitch CLI mock API during local testing.
        if (!BaseAddress.IsAbsoluteUri || !(BaseAddress.Scheme == Uri.UriSchemeHttps || (BaseAddress.Scheme == Uri.UriSchemeHttp && IsLoopbackHost(BaseAddress)))
            || !BaseAddress.AbsolutePath.EndsWith('/') || !string.IsNullOrEmpty(BaseAddress.Query) || !string.IsNullOrEmpty(BaseAddress.UserInfo))
            throw new ArgumentException("BaseAddress must be an HTTPS (or loopback HTTP) directory URI without credentials or query parameters.", nameof(BaseAddress));
        if (MaxRateLimitRetries < 0) throw new ArgumentOutOfRangeException(nameof(MaxRateLimitRetries), MaxRateLimitRetries, "Must not be negative.");
        if (MaxTransientRetries < 0) throw new ArgumentOutOfRangeException(nameof(MaxTransientRetries), MaxTransientRetries, "Must not be negative.");
        if (MaxRetryDelay <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(MaxRetryDelay), MaxRetryDelay, "Must be positive.");
        if (FallbackRetryDelay <= TimeSpan.Zero || FallbackRetryDelay > MaxRetryDelay)
            throw new ArgumentOutOfRangeException(nameof(FallbackRetryDelay), FallbackRetryDelay, "Must be positive and not exceed MaxRetryDelay.");
        if (MaxResponseContentBytes <= 0) throw new ArgumentOutOfRangeException(nameof(MaxResponseContentBytes), MaxResponseContentBytes, "Must be positive.");
    }

    /// <summary>
    /// An IP-literal loopback address or the host name localhost (Uri also normalizes "loopback" to it), the same explicit rule
    /// as the EventSub WebSocket endpoint, so the bearer token is only sent in clear text to this machine.
    /// </summary>
    private static bool IsLoopbackHost(Uri uri) => uri.HostNameType switch
    {
        UriHostNameType.IPv4 or UriHostNameType.IPv6 => IPAddress.TryParse(uri.DnsSafeHost, out var address) && IPAddress.IsLoopback(address),
        UriHostNameType.Dns => string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase),
        _ => false,
    };
}
