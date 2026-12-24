using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Http;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.Core;
using TwitchDock.Helix;

namespace TwitchDock.AcceptanceTests;

/// <summary>What the client does when Twitch is busy, broken or rejects the token, over real HTTP connections.</summary>
public sealed class ResilienceTests
{
    private const string Streams = """{"data":[],"pagination":{}}""";

    private static HelixClient Client(HttpClient http, LocalServer server, IAccessTokenProvider? tokens = null, TimeSpan? maxDelay = null)
        => new(new TwitchHttpClient(http, tokens ?? new StaticAccessTokenProvider(new AccessToken("token")), new TwitchHttpOptions
        {
            ClientId = "client", BaseAddress = new Uri(server.Address, "helix/"), FallbackRetryDelay = TimeSpan.FromMilliseconds(50), MaxRetryDelay = maxDelay ?? TimeSpan.FromMinutes(2),
        }));

    [Fact]
    public async Task ManyParallelRequestsStayWithinTheRateLimit()
    {
        // A bucket of 10 points that refills every second, reported with Twitch's headers.
        const int limit = 10;
        var (gate, window, used, rejected) = (new object(), 0L, 0, 0);
        await using var server = await LocalServer.StartAsync(async context =>
        {
            bool isAllowed;
            lock (gate)
            {
                var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (now != window) (window, used) = (now, 0);
                isAllowed = used < limit;
                if (isAllowed) used++; else rejected++;
                context.Response.Headers["Ratelimit-Limit"] = limit.ToString(CultureInfo.InvariantCulture);
                context.Response.Headers["Ratelimit-Remaining"] = (limit - used).ToString(CultureInfo.InvariantCulture);
                context.Response.Headers["Ratelimit-Reset"] = (window + 1).ToString(CultureInfo.InvariantCulture);
            }
            context.Response.StatusCode = isAllowed ? 200 : 429;
            await context.Response.WriteAsync(isAllowed ? Streams : """{"error":"Too Many Requests","status":429,"message":""}""");
        });
        using var http = new HttpClient();
        var helix = Client(http, server);
        await Task.WhenAll(Enumerable.Range(0, 25).Select(_ => helix.Streams.GetStreamsAsync()));
        Assert.True(rejected > 0, "The test did not reach the rate limit.");
    }

    [Fact]
    public async Task ALongRateLimitIsReportedInsteadOfWaitedFor()
    {
        await using var server = await LocalServer.StartAsync(context =>
        {
            context.Response.StatusCode = 429;
            context.Response.Headers["Ratelimit-Reset"] = DateTimeOffset.UtcNow.AddMinutes(10).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
            return Task.CompletedTask;
        });
        using var http = new HttpClient();
        var error = await Assert.ThrowsAsync<TwitchApiException>(() => Client(http, server, maxDelay: TimeSpan.FromSeconds(5)).Streams.GetStreamsAsync());
        Assert.Equal(HttpStatusCode.TooManyRequests, error.StatusCode);
        Assert.InRange(error.RetryAfter!.Value, TimeSpan.FromMinutes(9), TimeSpan.FromMinutes(10));
    }

    [Fact]
    public async Task OutagesAreRetriedForReadsButNeverForWrites()
    {
        var requests = new ConcurrentQueue<string>();
        await using var server = await LocalServer.StartAsync(async context =>
        {
            requests.Enqueue(context.Request.Method);
            context.Response.StatusCode = context.Request.Method == "GET" && requests.Count == 3 ? 200 : 503;
            await context.Response.WriteAsync(context.Response.StatusCode == 200 ? Streams : "<html>Service Unavailable</html>");
        });
        using var http = new HttpClient();
        var helix = Client(http, server);
        await helix.Streams.GetStreamsAsync();
        Assert.Equal(["GET", "GET", "GET"], requests);
        requests.Clear();
        // The first attempt may have taken effect, so repeating it could send a chat message twice.
        var error = await Assert.ThrowsAsync<TwitchApiException>(() => helix.SendChatMessageAsync(new() { BroadcasterId = "1", SenderId = "2", Message = "hi" }));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, error.StatusCode);
        Assert.Equal(["POST"], requests);
    }

    [Fact]
    public async Task ErrorsCarryWhatTwitchReported()
    {
        await using var server = await LocalServer.StartAsync(async context =>
        {
            context.Response.StatusCode = 400;
            context.Response.Headers["Twitch-Trace-Id"] = "trace-1";
            await context.Response.WriteAsync("""{"error":"Bad Request","status":400,"message":"The ID in the id query parameter is not valid."}""");
        });
        using var http = new HttpClient();
        var error = await Assert.ThrowsAsync<TwitchApiException>(() => Client(http, server).Streams.GetStreamsAsync());
        Assert.Equal((HttpStatusCode.BadRequest, "Bad Request", "The ID in the id query parameter is not valid.", "trace-1"), (error.StatusCode, error.Error, error.Message, error.RequestId));
    }

    [Fact]
    public async Task StoppedServersAndCancelledCallsFailCleanly()
    {
        using var http = new HttpClient();
        var server = await LocalServer.StartAsync(context => Task.Delay(Timeout.Infinite, context.RequestAborted));
        var helix = Client(http, server);
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => helix.Streams.GetStreamsAsync(cancellationToken: cancel.Token));
        await server.DisposeAsync();
        await Assert.ThrowsAsync<HttpRequestException>(() => helix.Streams.GetStreamsAsync());
    }
}
