// Checks TwitchDock.NET against the real Twitch with your own channel. A small channel is enough: nobody else has to watch, follow or subscribe.
// The program changes nothing except for two short messages in your own chat, stores nothing and revokes its token at the end.
using System.Reflection;
using TwitchDock.Core;
using TwitchDock.LiveCheck;

if (args.Contains("--help"))
{
    Console.WriteLine("""
        Checks TwitchDock.NET against the real Twitch with your own channel.

          TWITCH_CLIENT_ID       The client ID of your app from https://dev.twitch.tv/console (asked for when not set).
          TWITCH_CLIENT_SECRET   Only for apps registered as Confidential.

          --no-chat   Writes no messages into your chat.
          --listen    Keeps listening afterwards and prints the type of every event until you press Ctrl+C.
        """);
    return 0;
}

var clientId = Environment.GetEnvironmentVariable("TWITCH_CLIENT_ID");
if (string.IsNullOrWhiteSpace(clientId))
{
    Console.Write("Client ID of your app: ");
    clientId = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(clientId)) { Console.WriteLine("A client ID is required."); return 2; }
}
var secret = Environment.GetEnvironmentVariable("TWITCH_CLIENT_SECRET");
if (string.IsNullOrWhiteSpace(secret) && !Console.IsInputRedirected)
{
    Console.Write("Client secret (press Enter for a Public app; the input stays hidden): ");
    secret = ReadHidden();
}

using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
using var http = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5) });
IReadOnlyList<LiveResult> results;
try
{
    results = await new LiveCheckRunner(http, new()
    {
        ClientId = clientId, ClientSecret = string.IsNullOrWhiteSpace(secret) ? null : secret, UseChat = !args.Contains("--no-chat"), Listen = args.Contains("--listen"),
    }, Console.WriteLine).RunAsync(stop.Token);
}
catch (OperationCanceledException) when (stop.IsCancellationRequested) { Console.WriteLine("Stopped."); return 2; }
// Every later problem is a line of the report.
catch (Exception ex) when (ex is TwitchApiException or HttpRequestException or TimeoutException or InvalidOperationException)
{
    Console.WriteLine($"The sign-in failed: {ex.Message}");
    if (ex is TwitchApiException) Console.WriteLine("Compare the client ID with your app at https://dev.twitch.tv/console.");
    return 2;
}

var counts = Enum.GetValues<LiveOutcome>().Select(o => $"{results.Count(r => r.Outcome == o)} {o.ToString().ToLowerInvariant()}");
const string file = "live-check-report.md";
var version = typeof(TwitchDock.Helix.HelixClient).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0];
await File.WriteAllLinesAsync(file, (string[])[$"# Live check {DateTime.UtcNow:yyyy-MM-dd}", "", $"TwitchDock {version}, .NET {Environment.Version}: {string.Join(", ", counts)}.", "",
    "| Area | Check | Result | Details |", "| --- | --- | --- | --- |",
    .. results.Select(r => $"| {r.Area} | {r.Name} | {r.Outcome} | {r.Details.ReplaceLineEndings(" ").Replace("|", "\\|", StringComparison.Ordinal)} |")]);
Console.WriteLine();
Console.WriteLine($"{string.Join(", ", counts)}. \"Declined\" means that Twitch does not offer it to this account, for example custom rewards without affiliate status, or has nothing to read.");
Console.WriteLine($"The report without names, IDs and credentials is in {Path.GetFullPath(file)}.");
return results.Any(r => r.Outcome == LiveOutcome.Failed) ? 1 : 0;

static string ReadHidden()
{
    var value = new System.Text.StringBuilder();
    while (Console.ReadKey(intercept: true) is var key && key.Key != ConsoleKey.Enter)
    {
        if (key.Key == ConsoleKey.Backspace) value.Length = Math.Max(0, value.Length - 1);
        else if (!char.IsControl(key.KeyChar)) value.Append(key.KeyChar);
    }
    Console.WriteLine();
    return value.ToString();
}
