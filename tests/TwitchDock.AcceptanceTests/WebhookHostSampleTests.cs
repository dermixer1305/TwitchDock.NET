using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using TwitchDock.AcceptanceTests.Infrastructure;

namespace TwitchDock.AcceptanceTests;

/// <summary>Starts the published webhook sample as its own process and delivers an event to it.</summary>
public sealed class WebhookHostSampleTests
{
    [Fact]
    public async Task TheSampleReceivesAnEvent()
    {
        // tests/TwitchDock.AcceptanceTests/bin/<configuration>/<framework>/
        var output = new DirectoryInfo(AppContext.BaseDirectory);
        var root = output.Parent!.Parent!.Parent!.Parent!.Parent!.FullName;
        var sample = Path.Combine(root, "samples", "TwitchDock.WebhookHost", "bin", output.Parent!.Name, output.Name, "TwitchDock.WebhookHost.dll");
        const string secret = "acceptance-secret";
        using var process = Process.Start(new ProcessStartInfo(Environment.ProcessPath is { } path && Path.GetFileNameWithoutExtension(path) == "dotnet" ? path : "dotnet", [sample, "--urls", "http://127.0.0.1:0"])
        {
            RedirectStandardOutput = true, Environment = { ["TWITCH_EVENTSUB_SECRET"] = secret, ["Logging__Console__FormatterName"] = "simple" },
        })!;
        try
        {
            var address = (await WaitForLineAsync("Now listening on: ")).Split("Now listening on: ")[1].Trim();
            var body = FakeEventSub.Payload(new JsonObject
            {
                ["id"] = "s1", ["status"] = "enabled", ["type"] = "stream.online", ["version"] = "1", ["cost"] = 0, ["created_at"] = FakeEventSub.Timestamp(),
                ["condition"] = new JsonObject { ["broadcaster_user_id"] = "1" }, ["transport"] = new JsonObject { ["method"] = "webhook", ["callback"] = "https://example.com/eventsub" },
            }, EventSubFixtures.Examples.Single(e => e.Name == "stream.online@1").Json).ToJsonString();
            using var http = new HttpClient();
            Assert.Equal(HttpStatusCode.NoContent, await DeliverAsync(secret));
            Assert.Contains("went live", await WaitForLineAsync("went live"), StringComparison.Ordinal);
            Assert.Equal(HttpStatusCode.Forbidden, await DeliverAsync("another-secret"));

            async Task<HttpStatusCode> DeliverAsync(string key)
            {
                var (id, timestamp) = (Guid.NewGuid().ToString(), FakeEventSub.Timestamp());
                using var request = new HttpRequestMessage(HttpMethod.Post, address + "/eventsub") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
                request.Headers.Add("Twitch-Eventsub-Message-Id", id);
                request.Headers.Add("Twitch-Eventsub-Message-Type", "notification");
                request.Headers.Add("Twitch-Eventsub-Message-Timestamp", timestamp);
                request.Headers.Add("Twitch-Eventsub-Message-Signature",
                    "sha256=" + Convert.ToHexString(HMACSHA256.HashData(Encoding.ASCII.GetBytes(key), Encoding.UTF8.GetBytes(id + timestamp + body))).ToLowerInvariant());
                using var response = await http.SendAsync(request);
                return response.StatusCode;
            }
        }
        finally
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync();
        }

        async Task<string> WaitForLineAsync(string text)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            while (true)
            {
                var line = await process.StandardOutput.ReadLineAsync(timeout.Token) ?? throw new InvalidOperationException("The sample stopped.");
                if (line.Contains(text, StringComparison.Ordinal)) return line;
            }
        }
    }
}
