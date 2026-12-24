using System.Net;

namespace TwitchDock.Core;

/// <summary>
/// Twitch answered with an error. <see cref="HttpRequestException.StatusCode"/> holds the HTTP status and <see cref="Exception.Message"/> Twitch's
/// explanation.
/// </summary>
/// <param name="statusCode">The HTTP status of the response.</param>
/// <param name="error">Twitch's error name or code.</param>
/// <param name="message">Twitch's explanation.</param>
/// <param name="requestId">The request ID from the response headers.</param>
/// <param name="existingSubscriptionId">The ID of the EventSub subscription that already exists.</param>
/// <param name="retryAfter">How long Twitch asked to wait.</param>
public sealed class TwitchApiException(HttpStatusCode statusCode, string? error, string message, string? requestId = null, string? existingSubscriptionId = null,
    TimeSpan? retryAfter = null)
    : HttpRequestException(message, null, statusCode)
{
    /// <summary>
    /// Twitch's error name or code, for example <c>Not Found</c>, or <c>authorization_pending</c> from the OAuth endpoints; null when the response
    /// had none.
    /// </summary>
    public string? Error { get; } = error;
    /// <summary>The ID Twitch assigned to the request, useful when contacting Twitch support; null when the response had none.</summary>
    public string? RequestId { get; } = requestId;
    /// <summary>The existing EventSub subscription ID returned with a duplicate-subscription conflict.</summary>
    public string? ExistingSubscriptionId { get; } = existingSubscriptionId;
    /// <summary>
    /// For a Helix HTTP 429 that TwitchHttpClient did not (or no longer) retry: how long Twitch asked to wait, from Retry-After
    /// or Ratelimit-Reset. Null when Twitch sent neither header, the status is not 429, or the error came from the OAuth client.
    /// </summary>
    public TimeSpan? RetryAfter { get; } = retryAfter;
}
