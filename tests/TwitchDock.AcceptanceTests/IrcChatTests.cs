using System.Collections.Concurrent;
using TwitchDock.AcceptanceTests.Infrastructure;
using TwitchDock.Chat.Irc;
using TwitchDock.Core;

namespace TwitchDock.AcceptanceTests;

/// <summary>Chats over IRC through both transports: plain TCP and WebSocket.</summary>
public sealed class IrcChatTests
{
    private const string Bot = "acceptancebot";

    private static AccessToken Token(string value = "irc-token") => new(value, scopes: [TwitchScopes.ChatRead, TwitchScopes.ChatEdit], kind: TwitchTokenKind.User);

    [Theory]
    [InlineData("irc")]
    [InlineData("ws")]
    public async Task ASessionJoinsReceivesEveryMessageKindAndSends(string scheme)
    {
        await using var twitch = await FakeIrcServer.StartAsync(scheme);
        var seen = new ConcurrentQueue<string>();
        IrcChatMessage? chat = null;
        IrcUserNotice? notice = null;
        var router = new IrcMessageRouter()
            .OnGlobalUserState((s, _) => Seen($"global {s.UserId}"))
            .OnRoomState((s, _) => Seen($"room slow={s.SlowModeDelay?.TotalSeconds} followers={s.FollowersOnlyDuration?.TotalMinutes} subs={s.IsSubscribersOnly}"))
            .OnUserState((s, _) => Seen($"user mod={s.IsModerator}"))
            .OnChatMessage((m, _) => { chat = m; return Seen($"chat {m.Text}"); })
            .OnUserNotice((n, _) => { notice = n; return Seen($"notice {n.Kind}"); })
            .OnNotice((n, _) => Seen($"server {n.MsgId}"))
            .OnClearChat((c, _) => Seen($"clear {c.TargetLogin} {c.BanDuration?.TotalSeconds}"))
            .OnClearMessage((c, _) => Seen($"deleted {c.TargetMessageId}"))
            .OnWhisper((w, _) => Seen($"whisper {w.FromLogin} {w.Text}"));
        using var stop = new CancellationTokenSource();
        var irc = new TwitchIrcClient(new StaticAccessTokenProvider(Token()), new() { Login = Bot, Endpoint = twitch.Endpoint });
        await irc.JoinAsync("TwitchDev");
        var run = irc.RunAsync(async (message, ct) => await router.DispatchAsync(message, ct), stop.Token);

        var peer = await twitch.NextPeerAsync();
        Assert.Equal("irc-token", await peer.AcceptLoginAsync(Bot));
        Assert.Equal("JOIN #twitchdev", await peer.ReadAsync());
        string[] lines =
        [
            "@badge-info=;badges=;color=#8A2BE2;display-name=Bot;emote-sets=0,33;user-id=12345678;user-type= :tmi.twitch.tv GLOBALUSERSTATE",
            "@emote-only=0;followers-only=10;r9k=0;room-id=713936733;slow=30;subs-only=1 :tmi.twitch.tv ROOMSTATE #twitchdev",
            "@badge-info=;badges=moderator/1;color=;display-name=Bot;emote-sets=0;mod=1;subscriber=0;user-type=mod :tmi.twitch.tv USERSTATE #twitchdev",
            "@badge-info=subscriber/8;badges=broadcaster/1,subscriber/6;color=#0000FF;display-name=Kappa\\sFan;emotes=25:0-4;first-msg=1;id=b34ccfc7;mod=0;room-id=713936733;"
                + "subscriber=1;tmi-sent-ts=1642696567751;user-id=713936733;user-type= :kappafan!kappafan@kappafan.tmi.twitch.tv PRIVMSG #twitchdev :Kappa Grüße 👋 : ok",
            "@badge-info=;badges=;display-name=ronni;emotes=;id=db25007f;login=ronni;mod=0;msg-id=resub;msg-param-cumulative-months=6;msg-param-sub-plan=Prime;room-id=1;"
                + "system-msg=ronni\\shas\\ssubscribed;tmi-sent-ts=1507246572675;user-id=87654321;user-type= :tmi.twitch.tv USERNOTICE #twitchdev :Great stream",
            "@msg-id=slow_on :tmi.twitch.tv NOTICE #twitchdev :This room is now in slow mode.",
            "@ban-duration=350;room-id=1;target-user-id=2;tmi-sent-ts=1642719320727 :tmi.twitch.tv CLEARCHAT #twitchdev :ronni",
            "@login=ronni;room-id=;target-msg-id=abc-123;tmi-sent-ts=1642720582342 :tmi.twitch.tv CLEARMSG #twitchdev :HeyGuys",
            "@badges=;color=;display-name=Petsgomoo;emotes=;message-id=1;thread-id=2;turbo=0;user-id=8;user-type= :petsgomoo!petsgomoo@petsgomoo.tmi.twitch.tv WHISPER bot :hello",
        ];
        foreach (var line in lines) await peer.SendAsync(line);
        await EventSubDeliveryTests.WaitUntilAsync(() => seen.Count == lines.Length, run);
        Assert.Equal(["global 12345678", "room slow=30 followers=10 subs=True", "user mod=True", "chat Kappa Grüße 👋 : ok", "notice Resub", "server slow_on",
            "clear ronni 350", "deleted abc-123", "whisper petsgomoo hello"], seen);
        Assert.Equal(("Kappa Fan", true, true, "Kappa"), (chat!.DisplayName, chat.IsBroadcaster, chat.IsFirstMessage, chat.Emotes.Single().GetText(chat.Text)));
        Assert.Equal(("ronni has subscribed", "Great stream", "6"), (notice!.SystemMessage, notice.Text, notice.Parameters[IrcUserNoticeParameters.CumulativeMonths]));

        await irc.SendMessageAsync("twitchdev", "Grüße 👋");
        Assert.Equal("PRIVMSG #twitchdev :Grüße 👋", await peer.ReadAsync());
        await irc.SendMessageAsync("#TwitchDev", "a reply", "b34ccfc7");
        Assert.Equal("@reply-parent-msg-id=b34ccfc7 PRIVMSG #twitchdev :a reply", await peer.ReadAsync());
        await Assert.ThrowsAsync<ArgumentException>(() => irc.SendMessageAsync("twitchdev", "injected\r\nPART #twitchdev"));
        await peer.SendAsync("PING :tmi.twitch.tv");
        Assert.Equal("PONG :tmi.twitch.tv", await peer.ReadAsync());
        await irc.JoinAsync("ronni");
        Assert.Equal("JOIN #ronni", await peer.ReadAsync());
        await irc.PartAsync("twitchdev");
        Assert.Equal("PART #twitchdev", await peer.ReadAsync());

        // Twitch announces maintenance: the client logs in again and restores only the channels it is still in.
        await peer.SendAsync(":tmi.twitch.tv RECONNECT");
        var next = await twitch.NextPeerAsync();
        await next.AcceptLoginAsync(Bot);
        Assert.Equal("JOIN #ronni", await next.ReadAsync());
        // A dropped connection is replaced the same way.
        next.Close();
        next = await twitch.NextPeerAsync();
        await next.AcceptLoginAsync(Bot);
        Assert.Equal("JOIN #ronni", await next.ReadAsync());
        await EventSubDeliveryTests.StopAsync(run, stop);
        Assert.False(irc.IsConnected);

        Task Seen(string value) { seen.Enqueue(value); return Task.CompletedTask; }
    }

    [Fact]
    public async Task AnExpiredTokenIsRefreshedOnceBeforeTheLoginFails()
    {
        await using var twitch = await FakeIrcServer.StartAsync("irc");
        var tokens = new QueueTokenProvider(Token("expired"), Token("fresh"), Token("revoked"));
        using var stop = new CancellationTokenSource();
        var run = new TwitchIrcClient(tokens, new() { Login = Bot, Endpoint = twitch.Endpoint }).RunAsync((_, _) => Task.CompletedTask, stop.Token);
        await RejectAsync("expired");
        var peer = await twitch.NextPeerAsync();
        Assert.Equal("fresh", await peer.AcceptLoginAsync(Bot));
        peer.Close();
        await RejectAsync("fresh");
        await RejectAsync("revoked");
        var error = await Assert.ThrowsAsync<TwitchIrcAuthenticationException>(() => run.WaitAsync(TimeSpan.FromSeconds(30)));
        Assert.Equal("Login authentication failed", error.ServerNotice);
        Assert.DoesNotContain("revoked", error.ToString(), StringComparison.Ordinal);

        async Task RejectAsync(string token)
        {
            var rejecting = await twitch.NextPeerAsync();
            await rejecting.ReadAsync();
            Assert.Equal("PASS oauth:" + token, await rejecting.ReadAsync());
            await rejecting.ReadAsync();
            await rejecting.SendAsync(":tmi.twitch.tv NOTICE * :Login authentication failed");
        }
    }

    [Fact]
    public async Task ASilentConnectionIsProbedAndReplaced()
    {
        await using var twitch = await FakeIrcServer.StartAsync("ws");
        using var stop = new CancellationTokenSource();
        var run = new TwitchIrcClient(new StaticAccessTokenProvider(Token()), new()
        {
            Login = Bot, Endpoint = twitch.Endpoint, KeepaliveInterval = TimeSpan.FromMilliseconds(500), KeepaliveTimeout = TimeSpan.FromMilliseconds(500),
        }).RunAsync((_, _) => Task.CompletedTask, stop.Token);
        var silent = await twitch.NextPeerAsync();
        await silent.AcceptLoginAsync(Bot);
        var ping = await silent.ReadAsync();
        Assert.StartsWith("PING", ping, StringComparison.Ordinal);
        await silent.SendAsync(":tmi.twitch.tv PONG tmi.twitch.tv " + ping["PING ".Length..]);
        Assert.StartsWith("PING", await silent.ReadAsync(), StringComparison.Ordinal);
        await (await twitch.NextPeerAsync()).AcceptLoginAsync(Bot);
        await EventSubDeliveryTests.StopAsync(run, stop);
    }

    /// <summary>Hands out one token after the other whenever the current one is rejected.</summary>
    private sealed class QueueTokenProvider(params AccessToken[] tokens) : IAccessTokenProvider
    {
        private int _index;
        public ValueTask<AccessToken> GetTokenAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(tokens[_index]);
        public ValueTask<AccessToken> RefreshTokenAsync(AccessToken rejectedToken, CancellationToken cancellationToken = default) => ValueTask.FromResult(tokens[++_index]);
    }
}
