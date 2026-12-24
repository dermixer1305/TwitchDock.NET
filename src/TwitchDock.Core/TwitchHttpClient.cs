using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace TwitchDock.Core;

/// <summary>Shared transport. Does not own HttpClient; use IHttpClientFactory or manage its lifetime externally.</summary>
public sealed class TwitchHttpClient
{
    private readonly HttpClient _http;
    private readonly IAccessTokenProvider _tokens;
    private readonly TwitchHttpOptions _options;
    private readonly TimeProvider _time;
    private readonly ILogger<TwitchHttpClient> _logger;
    private long _blockedUntilTicks;

    /// <summary>Creates a transport for one authorization.</summary>
    /// <param name="httpClient">Sends the requests; it is not disposed.</param>
    /// <param name="tokens">Supplies and refreshes the access token.</param>
    /// <param name="options">The client ID and the retry and size limits.</param>
    /// <param name="timeProvider">The clock for retry delays; defaults to the system clock.</param>
    /// <param name="logger">Receives rate-limit retries at debug level, never tokens or bodies.</param>
    /// <exception cref="ArgumentException">The options are invalid.</exception>
    public TwitchHttpClient(HttpClient httpClient, IAccessTokenProvider tokens, TwitchHttpOptions options,
        TimeProvider? timeProvider = null, ILogger<TwitchHttpClient>? logger = null)
    {
        _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        options.Validate();
        _time = timeProvider ?? TimeProvider.System;
        _logger = logger ?? NullLogger<TwitchHttpClient>.Instance;
    }

    /// <summary>
    /// Sends a request and reads the JSON response. An expired token is refreshed once, and rate limits and transient errors are retried within the
    /// limits of <see cref="TwitchHttpOptions"/>.
    /// </summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="path">The path below <see cref="TwitchHttpOptions.BaseAddress"/>, for example <c>chat/settings</c>.</param>
    /// <param name="responseType">The source-generated metadata of the response type.</param>
    /// <param name="query">Query parameters; null values are left out, and a name may occur several times.</param>
    /// <param name="jsonBody">The serialized JSON request body, if any.</param>
    /// <param name="authorization">What the token needs; checked against its known metadata before sending.</param>
    /// <param name="cancellationToken">Cancels waiting, retries and the request.</param>
    /// <exception cref="TwitchApiException">Twitch answered with an error status.</exception>
    /// <exception cref="TwitchAuthorizationException">The token is known to be insufficient.</exception>
    public async Task<T> SendAsync<T>(HttpMethod method, string path, JsonTypeInfo<T> responseType,
        IEnumerable<KeyValuePair<string, string?>>? query = null, ReadOnlyMemory<byte>? jsonBody = null,
        TwitchAuthorizationRequirement? authorization = null,
        CancellationToken cancellationToken = default)
    {
        using var response = await SendCoreAsync(method, path, query, jsonBody, authorization, cancellationToken).ConfigureAwait(false);
        return await ReadContentAsync(response, (stream, ct) => JsonSerializer.DeserializeAsync(stream, responseType, ct), cancellationToken).ConfigureAwait(false)
            ?? throw new JsonException("Twitch returned an empty JSON response.");
    }

    /// <summary>
    /// Sends a request whose response has no content. An expired token is refreshed once, and rate limits and transient errors are retried within the
    /// limits of <see cref="TwitchHttpOptions"/>.
    /// </summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="path">The path below <see cref="TwitchHttpOptions.BaseAddress"/>, for example <c>chat/settings</c>.</param>
    /// <param name="query">Query parameters; null values are left out, and a name may occur several times.</param>
    /// <param name="jsonBody">The serialized JSON request body, if any.</param>
    /// <param name="authorization">What the token needs; checked against its known metadata before sending.</param>
    /// <param name="cancellationToken">Cancels waiting, retries and the request.</param>
    /// <exception cref="TwitchApiException">Twitch answered with an error status.</exception>
    /// <exception cref="TwitchAuthorizationException">The token is known to be insufficient.</exception>
    public async Task SendAsync(HttpMethod method, string path,
        IEnumerable<KeyValuePair<string, string?>>? query = null, ReadOnlyMemory<byte>? jsonBody = null,
        TwitchAuthorizationRequirement? authorization = null,
        CancellationToken cancellationToken = default)
    {
        using var response = await SendCoreAsync(method, path, query, jsonBody, authorization, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a text response through the shared retry/error pipeline. Public endpoints can bypass token acquisition.</summary>
    public async Task<string> SendTextAsync(HttpMethod method, string path,
        IEnumerable<KeyValuePair<string, string?>>? query = null, bool authenticated = true, CancellationToken cancellationToken = default)
    {
        using var response = await SendCoreAsync(method, path, query, null, null, cancellationToken, authenticated).ConfigureAwait(false);
        return await ReadContentAsync(response, async (stream, ct) =>
        {
            using var reader = new StreamReader(stream, ResponseEncoding(response.Content), detectEncodingFromByteOrderMarks: true);
            return await reader.ReadToEndAsync(ct).ConfigureAwait(false);
        }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the response body, enforcing <see cref="TwitchHttpOptions.MaxResponseContentBytes"/> for declared and chunked lengths.
    /// HttpClient.Timeout ends when the headers arrive (ResponseHeadersRead), so the same timeout is applied to the body and
    /// surfaces like HttpClient's own timeout; otherwise a stalled connection would block the caller forever.
    /// </summary>
    private async Task<T> ReadContentAsync<T>(HttpResponseMessage response, Func<Stream, CancellationToken, ValueTask<T>> read, CancellationToken ct)
    {
        var limit = _options.MaxResponseContentBytes;
        if (response.Content.Headers.ContentLength > limit) throw BoundedReadStream.TooLarge(limit);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(_http.Timeout);
        try
        {
            await using var stream = new BoundedReadStream(await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false), limit);
            return await read(stream, timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            var message = $"The Twitch API response body did not arrive within {_http.Timeout.TotalSeconds} seconds.";
            throw new TaskCanceledException(message, new TimeoutException(message, ex));
        }
    }

    private static Encoding ResponseEncoding(HttpContent content)
    {
        var charset = content.Headers.ContentType?.CharSet?.Trim('"');
        if (string.IsNullOrEmpty(charset)) return Encoding.UTF8;
        try { return Encoding.GetEncoding(charset); }
        catch (ArgumentException) { return Encoding.UTF8; }
    }

    private async Task<HttpResponseMessage> SendCoreAsync(HttpMethod method, string path,
        IEnumerable<KeyValuePair<string, string?>>? query, ReadOnlyMemory<byte>? jsonBody, TwitchAuthorizationRequirement? authorization, CancellationToken ct, bool authenticated = true)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        // Callers supply a Helix path, never a URI. An allow-list (not a block-list: Uri trims leading whitespace and control
        // characters, which turned " //host" into another origin) plus an origin check keeps bearer tokens on BaseAddress.
        if (!IsHelixPath(path)) throw new ArgumentException("Expected a relative Helix endpoint path such as \"chat/settings\".", nameof(path));
        var encoded = query?.Where(p => p.Value is not null).Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!)}");
        var suffix = encoded is null ? "" : string.Join("&", encoded);
        var uri = new Uri(_options.BaseAddress, path + (suffix.Length == 0 ? "" : "?" + suffix));
        if (uri.Scheme != _options.BaseAddress.Scheme || !string.Equals(uri.Authority, _options.BaseAddress.Authority, StringComparison.OrdinalIgnoreCase)
            || !uri.AbsolutePath.StartsWith(_options.BaseAddress.AbsolutePath, StringComparison.Ordinal))
            throw new ArgumentException("The endpoint path resolved outside the configured base address.", nameof(path));
        var token = authenticated ? await _tokens.GetTokenAsync(ct).ConfigureAwait(false) : null;
        int rateRetries = 0, transientRetries = 0;
        bool refreshed = false;
        // Snapshot mutable caller memory before retries.
        var body = jsonBody?.ToArray();
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            if (token?.ClientId is not null && token.ClientId != _options.ClientId)
                throw new TwitchAuthorizationException("The token belongs to a different client ID.");
            if (token is not null) authorization?.Validate(token);
            while (true)
            {
                var delay = new DateTimeOffset(Interlocked.Read(ref _blockedUntilTicks), TimeSpan.Zero) - _time.GetUtcNow();
                if (delay <= TimeSpan.Zero) break;
                await Task.Delay(delay, _time, ct).ConfigureAwait(false);
                // Another in-flight response may have extended the shared reset while this request waited.
            }
            using var request = new HttpRequestMessage(method, uri);
            if (token is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
                request.Headers.Add("Client-Id", _options.ClientId);
            }
            if (body is not null)
            {
                request.Content = new ByteArrayContent(body);
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            }
            var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            var advertisedDelay = GetAdvertisedRetryDelay(response);
            var retryDelay = advertisedDelay is { } advertised && advertised > TimeSpan.Zero ? advertised : _options.FallbackRetryDelay;
            if (response.Headers.TryGetValues("Ratelimit-Remaining", out var remaining) && remaining.FirstOrDefault() == "0")
                BlockFor(retryDelay);
            if (response.StatusCode == HttpStatusCode.Unauthorized && !refreshed && token is not null)
            {
                AccessToken next;
                try { next = await _tokens.RefreshTokenAsync(token, ct).ConfigureAwait(false); }
                catch { response.Dispose(); throw; }
                refreshed = true;
                if (next.Value != token.Value) { response.Dispose(); token = next; continue; }
            }
            if (response.StatusCode == HttpStatusCode.TooManyRequests && rateRetries++ < _options.MaxRateLimitRetries && retryDelay <= _options.MaxRetryDelay)
            {
                response.Dispose();
                BlockFor(retryDelay);
                _logger.LogDebug("Twitch rate limit reached; retrying after {Delay}.", retryDelay);
                continue;
            }
            if ((method == HttpMethod.Get || method == HttpMethod.Head) && (int)response.StatusCode is 500 or 502 or 503 or 504 && transientRetries++ < _options.MaxTransientRetries && retryDelay <= _options.MaxRetryDelay)
            {
                response.Dispose();
                await Task.Delay(retryDelay, _time, ct).ConfigureAwait(false);
                continue;
            }
            if (response.IsSuccessStatusCode) return response;
            using (response)
            {
                string? error = null;
                string? existingSubscriptionId = null;
                var message = $"Twitch API returned HTTP {(int)response.StatusCode}.";
                try
                {
                    using var document = await ReadContentAsync(response, async (stream, token) => await JsonDocument.ParseAsync(stream, cancellationToken: token).ConfigureAwait(false), ct).ConfigureAwait(false);
                    if (document.RootElement.ValueKind == JsonValueKind.Object)
                    {
                        if (document.RootElement.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.String) error = e.GetString();
                        if (document.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String) message = m.GetString() ?? message;
                        if (response.StatusCode == HttpStatusCode.Conflict && path == "eventsub/subscriptions"
                            && document.RootElement.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String)
                            existingSubscriptionId = id.GetString();
                    }
                }
                catch (Exception ex) when (ex is JsonException or InvalidDataException or IOException || ex is OperationCanceledException && !ct.IsCancellationRequested)
                {
                    // Preserve the status when the upstream error is not JSON, is oversized, breaks off or never arrives.
                }
                var requestId = response.Headers.TryGetValues("Twitch-Trace-Id", out var ids) ? ids.FirstOrDefault() : null;
                // A 429 that is not retried tells the caller how long Twitch asked to wait.
                var retryAfter = response.StatusCode == HttpStatusCode.TooManyRequests ? advertisedDelay : null;
                throw new TwitchApiException(response.StatusCode, error, message, requestId, existingSubscriptionId, retryAfter);
            }
        }
    }

    /// <summary>Segments of ASCII letters, digits, '_' and '-', separated by single '/' without a leading or trailing slash.</summary>
    internal static bool IsHelixPath(string path)
    {
        if (path.Length == 0 || path[0] == '/' || path[^1] == '/') return false;
        for (var i = 0; i < path.Length; i++)
        {
            var c = path[i];
            if (c == '/') { if (path[i - 1] == '/') return false; }
            else if (!char.IsAsciiLetterOrDigit(c) && c is not '_' and not '-') return false;
        }
        return true;
    }

    /// <summary>The wait Twitch advertised through Retry-After or Ratelimit-Reset (the longer one), never negative; null without either header.</summary>
    private TimeSpan? GetAdvertisedRetryDelay(HttpResponseMessage response)
    {
        var delay = response.Headers.RetryAfter?.Delta;
        if (response.Headers.RetryAfter?.Date is { } date) delay = date - _time.GetUtcNow();
        if (response.Headers.TryGetValues("Ratelimit-Reset", out var reset) && long.TryParse(reset.FirstOrDefault(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds) && seconds is >= 0 and <= 253402300799)
        {
            var resetDelay = DateTimeOffset.FromUnixTimeSeconds(seconds) - _time.GetUtcNow();
            if (!delay.HasValue || resetDelay > delay) delay = resetDelay;
        }
        return delay is { } value && value < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }

    private void BlockFor(TimeSpan delay)
    {
        if (delay > _options.MaxRetryDelay) return;
        var until = (_time.GetUtcNow() + delay).UtcTicks;
        long observed;
        do { observed = Interlocked.Read(ref _blockedUntilTicks); if (observed >= until) return; }
        while (Interlocked.CompareExchange(ref _blockedUntilTicks, until, observed) != observed);
    }
}
