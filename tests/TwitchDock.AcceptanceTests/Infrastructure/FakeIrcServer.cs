using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Channels;

namespace TwitchDock.AcceptanceTests.Infrastructure;

/// <summary>One IRC client connection, seen from Twitch's side.</summary>
internal sealed class FakeIrcPeer(Func<string, Task> send, ChannelReader<string> lines, Action close)
{
    /// <summary>The next line of the client; throws when none arrives in time or the client has disconnected.</summary>
    public async Task<string> ReadAsync() => await lines.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(30));

    public Task SendAsync(string line) => send(line + "\r\n");

    public void Close() => close();

    /// <summary>Answers a login exactly like Twitch and returns the token that was sent.</summary>
    public async Task<string> AcceptLoginAsync(string login)
    {
        Assert.Equal("CAP REQ :twitch.tv/tags twitch.tv/commands twitch.tv/membership", await ReadAsync());
        var pass = await ReadAsync();
        Assert.StartsWith("PASS oauth:", pass, StringComparison.Ordinal);
        Assert.Equal("NICK " + login, await ReadAsync());
        await SendAsync(":tmi.twitch.tv CAP * ACK :twitch.tv/tags twitch.tv/commands twitch.tv/membership");
        await SendAsync($":tmi.twitch.tv 001 {login} :Welcome, GLHF!\r\n:tmi.twitch.tv 002 {login} :Your host is tmi.twitch.tv\r\n:tmi.twitch.tv 003 {login} :This server is rather new\r\n"
            + $":tmi.twitch.tv 004 {login} :-\r\n:tmi.twitch.tv 375 {login} :-\r\n:tmi.twitch.tv 372 {login} :You are in a maze of twisty passages.\r\n:tmi.twitch.tv 376 {login} :>");
        return pass["PASS oauth:".Length..];
    }
}

/// <summary>Twitch's chat server on a local port, over plain TCP or over WebSocket.</summary>
internal sealed class FakeIrcServer : IAsyncDisposable
{
    private readonly Channel<FakeIrcPeer> _peers = Channel.CreateUnbounded<FakeIrcPeer>();
    private readonly CancellationTokenSource _stop = new();
    private TcpListener? _listener;
    private LocalServer? _server;

    public Uri Endpoint { get; private set; } = null!;

    public static async Task<FakeIrcServer> StartAsync(string scheme)
    {
        var fake = new FakeIrcServer();
        if (scheme == "irc")
        {
            fake._listener = new TcpListener(IPAddress.Loopback, 0);
            fake._listener.Start();
            fake.Endpoint = new($"irc://127.0.0.1:{((IPEndPoint)fake._listener.LocalEndpoint).Port}");
            _ = fake.AcceptTcpAsync();
            return fake;
        }
        fake._server = await LocalServer.StartAsync(async context =>
        {
            using var socket = await context.WebSockets.AcceptWebSocketAsync();
            await fake.ServeAsync(async buffer => (await socket.ReceiveAsync(buffer, fake._stop.Token)).Count,
                line => socket.SendAsync(Encoding.UTF8.GetBytes(line), WebSocketMessageType.Text, true, fake._stop.Token), socket.Abort);
        });
        fake.Endpoint = new UriBuilder(fake._server.Address) { Scheme = "ws" }.Uri;
        return fake;
    }

    public async Task<FakeIrcPeer> NextPeerAsync() => await _peers.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(30));

    private async Task AcceptTcpAsync()
    {
        try
        {
            while (true)
            {
                var client = await _listener!.AcceptTcpClientAsync(_stop.Token);
                var stream = client.GetStream();
                _ = ServeAsync(async buffer => await stream.ReadAsync(buffer, _stop.Token), line => stream.WriteAsync(Encoding.UTF8.GetBytes(line), _stop.Token).AsTask(), client.Dispose);
            }
        }
        catch (Exception ex) when (ex is OperationCanceledException or SocketException or ObjectDisposedException) { }
    }

    private async Task ServeAsync(Func<Memory<byte>, Task<int>> receive, Func<string, Task> send, Action close)
    {
        var lines = Channel.CreateUnbounded<string>();
        _peers.Writer.TryWrite(new(send, lines.Reader, close));
        var (buffer, pending) = (new byte[8192], new List<byte>());
        try
        {
            while (await receive(buffer) is > 0 and var count)
            {
                pending.AddRange(buffer.AsSpan(0, count));
                while (pending.IndexOf((byte)'\n') is >= 0 and var end)
                {
                    lines.Writer.TryWrite(Encoding.UTF8.GetString(pending.GetRange(0, end).ToArray()).TrimEnd('\r'));
                    pending.RemoveRange(0, end + 1);
                }
            }
        }
        catch (Exception ex) when (ex is OperationCanceledException or IOException or WebSocketException or ObjectDisposedException) { }
        lines.Writer.TryComplete();
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        _listener?.Stop();
        if (_server is not null) await _server.DisposeAsync();
        _stop.Dispose();
    }
}
