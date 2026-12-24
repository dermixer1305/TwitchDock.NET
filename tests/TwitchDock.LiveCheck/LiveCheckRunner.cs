using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using TwitchDock.Authentication;
using TwitchDock.Chat.Irc;
using TwitchDock.Core;
using TwitchDock.EventSub;
using TwitchDock.Helix;
using TwitchDock.Helix.Models;

namespace TwitchDock.LiveCheck;

/// <summary>Passed: Twitch answered and the SDK understood it. Declined: Twitch does not offer this to the account. Failed: something to look into.</summary>
public enum LiveOutcome { Passed, Declined, Failed }

public sealed record LiveResult(string Area, string Name, LiveOutcome Outcome, string Details = "");

/// <summary>The defaults are the real Twitch services; the acceptance suite replaces them with local ones.</summary>
public sealed record LiveCheckOptions
{
    public required string ClientId { get; init; }
    /// <summary>Needed to refresh the token of an app registered as Confidential.</summary>
    public string? ClientSecret { get; init; }
    /// <summary>Writes two short messages into the chat of the signed-in user.</summary>
    public bool UseChat { get; init; } = true;
    /// <summary>Afterwards prints every event that arrives until the program is stopped.</summary>
    public bool Listen { get; init; }
    public Uri? HelixAddress { get; init; }
    public Uri? EventSubEndpoint { get; init; }
    public Uri? IrcEndpoint { get; init; }
    public TimeSpan ChatTimeout { get; init; } = TimeSpan.FromSeconds(20);
}

/// <summary>
/// Signs in, reads the channel of the signed-in user, subscribes to every EventSub type the account may use, chats with itself and revokes the
/// token. Results never contain credentials, names or IDs.
/// </summary>
public sealed class LiveCheckRunner(HttpClient http, LiveCheckOptions options, Action<string> print)
{
    private readonly List<LiveResult> _results = [];
    private readonly ConcurrentQueue<(string Type, string Text)> _events = new();
    private readonly TwitchOAuthClient _oauth = new(http);
    private TokenValidation _user = null!;
    private CancellationToken _cancellation;
    private volatile bool _isListening;

    /// <summary>Every scope that a check needs. Scopes that allow changes are requested only where Twitch offers no read-only alternative.</summary>
    public static IReadOnlyList<string> Scopes { get; } = typeof(TwitchScopes).GetFields().Where(f => f.GetCustomAttribute<ObsoleteAttribute>() is null)
        .Select(f => (string)f.GetRawConstantValue()!)
        .Where(s => s.Contains(":read", StringComparison.Ordinal) && s is not (TwitchScopes.ChannelReadStreamKey or TwitchScopes.UserReadEmail))
        .Concat(Subscriptions("1").SelectMany(s => s.AnyOfScopes.Count == 0 ? s.RequiredScopes
            : s.RequiredScopes.Append(s.AnyOfScopes.FirstOrDefault(a => a.Contains(":read", StringComparison.Ordinal)) ?? s.AnyOfScopes[0])))
        .Append(TwitchScopes.UserWriteChat).Append(TwitchScopes.ChatEdit).Distinct().Order(StringComparer.Ordinal).ToArray();

    public async Task<IReadOnlyList<LiveResult>> RunAsync(CancellationToken cancellationToken = default)
    {
        _cancellation = cancellationToken;
        var device = await _oauth.StartDeviceAuthorizationAsync(options.ClientId, Scopes, cancellationToken);
        print($"Open {device.VerificationUri} in your browser, check the code {device.UserCode} and authorize the app with your own channel.");
        var grant = await _oauth.WaitForDeviceAuthorizationAsync(options.ClientId, device, Scopes, cancellationToken);
        _user = await _oauth.ValidateAsync(grant.AccessToken, cancellationToken);
        if (string.IsNullOrEmpty(_user.UserId) || string.IsNullOrEmpty(_user.Login)) throw new InvalidOperationException("Twitch returned no user for this token.");
        Add("Sign-in", "Device login and token validation", LiveOutcome.Passed, $"{_user.Scopes.Count} scopes");

        using var tokens = await CheckRefreshAsync(grant, cancellationToken);
        var helix = new HelixClient(new TwitchHttpClient(http, tokens, options.HelixAddress is { } address
            ? new() { ClientId = options.ClientId, BaseAddress = address } : new() { ClientId = options.ClientId }));
        try
        {
            await CheckHelixAsync(helix, _user.UserId, cancellationToken);
            await CheckEventSubAndChatAsync(helix, tokens, _user.UserId, _user.Login, cancellationToken);
        }
        finally { await CheckRevocationAsync(tokens, grant.AccessToken); }
        return _results;
    }

    /// <summary>Starts with a token Twitch does not know, so the first API call must recover through a refresh after HTTP 401.</summary>
    private async Task<RefreshingTokenProvider> CheckRefreshAsync(OAuthTokenResponse grant, CancellationToken ct)
    {
        const string name = "Refresh after HTTP 401";
        Task<OAuthTokenResponse> RefreshAsync(string? refreshToken, CancellationToken cancellation) => _oauth.RefreshAsync(options.ClientId, refreshToken!, options.ClientSecret, cancellation);
        var expired = new RefreshingTokenProvider(RefreshAsync, new OAuthTokenResponse { AccessToken = "twitchdockexpiredtoken00000000", RefreshToken = grant.RefreshToken, ExpiresIn = 60 });
        try
        {
            var helix = new HelixClient(new TwitchHttpClient(http, expired, options.HelixAddress is { } address
                ? new() { ClientId = options.ClientId, BaseAddress = address } : new() { ClientId = options.ClientId }));
            await helix.GetUsersAsync(cancellationToken: ct);
            var current = await expired.GetTokenAsync(ct);
            await expired.UpdateMetadataAsync((await _oauth.ValidateAsync(current.Value, ct)).ToAccessToken(current.Value), ct);
            Add("Sign-in", name, LiveOutcome.Passed);
            return expired;
        }
        catch (TwitchApiException ex)
        {
            Add("Sign-in", name, options.ClientSecret is null ? LiveOutcome.Declined : LiveOutcome.Failed,
                options.ClientSecret is null ? $"{ex.Message} Set TWITCH_CLIENT_SECRET if the app is registered as Confidential." : ex.Message);
        }
        expired.Dispose();
        var provider = new RefreshingTokenProvider(RefreshAsync, grant);
        await provider.UpdateMetadataAsync(_user.ToAccessToken(grant.AccessToken), ct);
        return provider;
    }

    private async Task CheckHelixAsync(HelixClient helix, string id, CancellationToken ct)
    {
        await ReadAsync("Get Users", async () => (await helix.GetUsersAsync(cancellationToken: ct)).Data.Count);
        await ReadAsync("Get Channel Information", async () => (await helix.GetChannelInformationAsync([id], ct)).Data.Count);
        await ReadAsync("Get Channel Followers", async () => (await helix.Channels.GetChannelFollowersAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Followed Channels", async () => (await helix.Channels.GetFollowedChannelsAsync(new() { UserId = id }, ct)).Data.Count);
        await ReadAsync("Get Channel Editors", async () => (await helix.Channels.GetChannelEditorsAsync(id, ct)).Data.Count);
        await ReadAsync("Get Streams", async () => (await helix.GetStreamsAsync(new() { UserIds = [id] }, ct)).Data.Count);
        await ReadAsync("Get Followed Streams", async () => (await helix.Streams.GetFollowedStreamsAsync(new() { UserId = id }, ct)).Data.Count);
        await ReadAsync("Get Stream Markers", async () => (await helix.Streams.GetStreamMarkersAsync(new() { UserId = id }, ct)).Data.Count);
        await ReadAsync("Get Chat Settings", async () => (await helix.Chat.GetChatSettingsAsync(id, id, ct)).Data.Count);
        await ReadAsync("Get Chatters", async () => (await helix.Chat.GetChattersAsync(new() { BroadcasterId = id, ModeratorId = id }, ct)).Data.Count);
        await ReadAsync("Get Pinned Chat Message", async () => (await helix.Chat.GetPinnedChatMessageAsync(id, id, ct)).Data.Count);
        await ReadAsync("Get Shared Chat Session", async () => (await helix.Chat.GetSharedChatSessionAsync(id, ct)).Data.Count);
        await ReadAsync("Get User Chat Color", async () => (await helix.Chat.GetUserChatColorsAsync([id], ct)).Data.Count);
        await ReadAsync("Get User Emotes", async () => (await helix.Chat.GetUserEmotesAsync(new() { UserId = id }, ct)).Data.Count);
        await ReadAsync("Get Channel Chat Badges", async () => (await helix.Chat.GetChannelChatBadgesAsync(id, ct)).Data.Count);
        await ReadAsync("Get Global Chat Badges", async () => (await helix.Chat.GetGlobalChatBadgesAsync(ct)).Data.Count);
        await ReadAsync("Get Global Emotes", async () => (await helix.Chat.GetGlobalEmotesAsync(ct)).Data.Count);
        await ReadAsync("Get Moderators", async () => (await helix.Moderation.GetModeratorsAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Moderated Channels", async () => (await helix.Moderation.GetModeratedChannelsAsync(new() { UserId = id }, ct)).Data.Count);
        await ReadAsync("Get VIPs", async () => (await helix.Moderation.GetVipsAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Banned Users", async () => (await helix.Moderation.GetBannedUsersAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Unban Requests", async () => (await helix.Moderation.GetUnbanRequestsAsync(new() { BroadcasterId = id, ModeratorId = id, Status = "pending" }, ct)).Data.Count);
        await ReadAsync("Get Blocked Terms", async () => (await helix.Moderation.GetBlockedTermsAsync(new() { BroadcasterId = id, ModeratorId = id }, ct)).Data.Count);
        await ReadAsync("Get AutoMod Settings", async () => (await helix.Moderation.GetAutoModSettingsAsync(id, id, ct)).Data.Count);
        await ReadAsync("Get Shield Mode Status", async () => (await helix.Moderation.GetShieldModeStatusAsync(id, id, ct)).Data.Count);
        await ReadAsync("Get Broadcaster Subscriptions", async () => (await helix.Subscriptions.GetBroadcasterSubscriptionsAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Custom Rewards", async () => (await helix.ChannelPoints.GetCustomRewardsAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Bits Leaderboard", async () => (await helix.Bits.GetBitsLeaderboardAsync(cancellationToken: ct)).Data.Count);
        await ReadAsync("Get Cheermotes", async () => (await helix.Bits.GetCheermotesAsync(id, ct)).Data.Count);
        await ReadAsync("Get Polls", async () => (await helix.Polls.GetPollsAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Predictions", async () => (await helix.Predictions.GetPredictionsAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Ad Schedule", async () => (await helix.Ads.GetAdScheduleAsync(id, ct)).Data.Count);
        await ReadAsync("Get Creator Goals", async () => (await helix.Goals.GetCreatorGoalsAsync(id, ct)).Data.Count);
        await ReadAsync("Get Hype Train Status", async () => (await helix.HypeTrain.GetHypeTrainStatusAsync(id, ct)).Data.Count);
        await ReadAsync("Get Charity Campaign", async () => (await helix.Charity.GetCharityCampaignAsync(id, ct)).Data.Count);
        await ReadAsync("Get Channel Stream Schedule", async () => (await helix.Schedule.GetChannelStreamScheduleAsync(new() { BroadcasterId = id }, ct)).Data.Segments.Count);
        await ReadAsync("Get Channel Guest Star Settings", async () => (await helix.GuestStar.GetChannelGuestStarSettingsAsync(id, id, ct)).Data.Count);
        await ReadAsync("Get User Block List", async () => (await helix.Users.GetUserBlockListAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get User Extensions", async () => (await helix.Users.GetUserExtensionsAsync(ct)).Data.Count);
        await ReadAsync("Get User Active Extensions", async () => { await helix.Users.GetUserActiveExtensionsAsync(cancellationToken: ct); return 1; });
        await ReadAsync("Get Game Analytics", async () => (await helix.Analytics.GetGameAnalyticsAsync(cancellationToken: ct)).Data.Count);
        await ReadAsync("Get Extension Analytics", async () => (await helix.Analytics.GetExtensionAnalyticsAsync(cancellationToken: ct)).Data.Count);
        await ReadAsync("Get Channel Teams", async () => (await helix.Teams.GetChannelTeamsAsync(id, ct)).Data.Count);
        await ReadAsync("Get Videos", async () => (await helix.Videos.GetVideosAsync(new() { UserId = id }, ct)).Data.Count);
        await ReadAsync("Get Clips", async () => (await helix.Clips.GetClipsAsync(new() { BroadcasterId = id }, ct)).Data.Count);
        await ReadAsync("Get Top Games", async () => (await helix.Games.GetTopGamesAsync(cancellationToken: ct)).Data.Count);
        await ReadAsync("Search Categories", async () => (await helix.Search.SearchCategoriesAsync(new() { Query = "just chatting" }, ct)).Data.Count);
        await ReadAsync("Search Channels", async () => (await helix.Search.SearchChannelsAsync(new() { Query = "twitchdev" }, ct)).Data.Count);
        await ReadAsync("Get Content Classification Labels", async () => (await helix.ContentClassification.GetContentClassificationLabelsAsync(cancellationToken: ct)).Data.Count);
    }

    private Task ReadAsync(string name, Func<Task<int>> read) => CheckAsync("Helix", name, async () => $"{await read()} items");

    private async Task CheckEventSubAndChatAsync(HelixClient helix, IAccessTokenProvider tokens, string id, string login, CancellationToken ct)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var subscribed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var eventSub = new EventSubWebSocketClient(endpoint: options.EventSubEndpoint).RunAsync(async (session, resubscribe, cancellation) =>
        {
            if (!resubscribe) return;
            var isFirst = !subscribed.Task.IsCompleted;
            foreach (var subscription in Subscriptions(id).Where(s => s.Transports.HasFlag(EventSubTransports.WebSocket)))
            {
                async Task<string> SubscribeAsync() => (await helix.SubscribeWebSocketAsync(subscription, session.Id, cancellation)).Data.Single().Status;
                if (isFirst) await CheckAsync("EventSub", subscription.ToString(), SubscribeAsync);
                else try { await SubscribeAsync(); } catch (Exception ex) when (ex is TwitchApiException or TwitchAuthorizationException) { /* Reported by the first session. */ }
            }
            subscribed.TrySetResult();
        }, OnEventAsync, stop.Token);

        var isJoined = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var irc = new TwitchIrcClient(tokens, options.IrcEndpoint is { } endpoint ? new() { Login = login, Endpoint = endpoint } : new() { Login = login });
        await irc.JoinAsync(login, ct);
        var router = new IrcMessageRouter()
            .OnRoomState((_, _) => { isJoined.TrySetResult(); return Task.CompletedTask; })
            .OnChatMessage((message, _) => { _events.Enqueue(("irc", message.Text)); return Task.CompletedTask; });
        var chat = options.UseChat ? irc.RunAsync((message, cancellation) => router.DispatchAsync(message, cancellation), stop.Token) : Task.CompletedTask;
        try
        {
            await CheckAsync("EventSub", "WebSocket session", async () => { await await Task.WhenAny(subscribed.Task, eventSub).WaitAsync(TimeSpan.FromMinutes(3), ct); return ""; });
            if (options.UseChat && subscribed.Task.IsCompleted)
            {
                await CheckAsync("Chat", "IRC login and join", async () => { await await Task.WhenAny(isJoined.Task, chat).WaitAsync(options.ChatTimeout, ct); return ""; });
                var code = Guid.NewGuid().ToString("N")[..6];
                var (first, second) = ($"TwitchDock live check {code} (1/2)", $"TwitchDock live check {code} (2/2)");
                await CheckAsync("Chat", "Send through Helix", async () =>
                {
                    var result = (await helix.SendChatMessageAsync(new() { BroadcasterId = id, SenderId = id, Message = first }, ct)).Data.Single();
                    return result.IsSent ? "" : throw new InvalidOperationException($"Twitch dropped the message: {result.DropReason?.Code}");
                });
                await CheckAsync("Chat", "Receive it through EventSub", () => ReceiveAsync("channel.chat.message", first, ct));
                await CheckAsync("Chat", "Receive it through IRC", () => ReceiveAsync("irc", first, ct));
                await CheckAsync("Chat", "Send through IRC", async () => { await irc.SendMessageAsync(login, second, cancellationToken: ct); return ""; });
                await CheckAsync("Chat", "Receive that through EventSub", () => ReceiveAsync("channel.chat.message", second, ct));
            }
            if (options.Listen)
            {
                print("Listening for events. Follow, raid, change the title or go live to see them here. Press Ctrl+C to finish.");
                _isListening = true;
                await await Task.WhenAny(eventSub, chat == Task.CompletedTask ? eventSub : chat);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested && _isListening) { /* The user has finished listening. */ }
        finally
        {
            await stop.CancelAsync();
            foreach (var client in (Task[])[eventSub, chat])
            {
                try { await client; }
                catch (OperationCanceledException) { }
                catch (Exception ex) { Add("EventSub", "Connections stay up", LiveOutcome.Failed, ex.Message); }
            }
        }
    }

    /// <summary>Reads every notification with its typed model, so a field that differs from the documentation is noticed.</summary>
    private Task OnEventAsync(EventSubMessage message, CancellationToken cancellationToken)
    {
        if (message.Payload.Subscription is not { } subscription) return Task.CompletedTask;
        var name = $"{subscription.Type}@{subscription.Version}";
        if (message.Metadata.MessageType == "revocation") { print($"Twitch revoked {name}: {subscription.Status}"); return Task.CompletedTask; }
        try
        {
            var text = "";
            if (EventSubEvents.TryGetDefinition(subscription.Type, subscription.Version, out var definition) && message.Payload.Event is { } json) definition.Deserialize(json);
            if (message.TryReadEvent(EventSubEvents.ChannelChatMessageV1, out var chat)) text = chat.Message.Text;
            _events.Enqueue((subscription.Type, text));
            if (_isListening) print($"Received {name}");
        }
        catch (JsonException ex) { Add("EventSub", $"Read a {name} event", LiveOutcome.Failed, ex.Message); }
        return Task.CompletedTask;
    }

    private async Task<string> ReceiveAsync(string type, string text, CancellationToken ct)
    {
        for (var waited = TimeSpan.Zero; waited < options.ChatTimeout; waited += TimeSpan.FromMilliseconds(50))
        {
            if (_events.Any(e => e.Type == type && e.Text == text)) return "";
            await Task.Delay(50, ct);
        }
        throw new TimeoutException($"The message did not arrive within {options.ChatTimeout.TotalSeconds} seconds.");
    }

    private Task CheckRevocationAsync(IAccessTokenProvider tokens, string firstToken) => CheckAsync("Sign-in", "Revoke the token", async () =>
    {
        // Runs after Ctrl+C as well, so nothing here may be canceled.
        var token = await tokens.GetTokenAsync();
        await _oauth.RevokeAsync(options.ClientId, token.Value);
        if (firstToken != token.Value)
        {
            // The token from before the refresh may still be valid.
            try { await _oauth.RevokeAsync(options.ClientId, firstToken); }
            catch (TwitchApiException) { }
        }
        try { await _oauth.ValidateAsync(token.Value); }
        catch (TwitchApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized) { return ""; }
        throw new InvalidOperationException("Twitch still accepts the revoked token.");
    });

    private async Task CheckAsync(string area, string name, Func<Task<string>> check)
    {
        try { Add(area, name, LiveOutcome.Passed, await check()); }
        // Twitch refuses what the account is not eligible for, such as custom rewards without being an affiliate, and answers 404 when a channel has no schedule or video. HTTP 400 would mean that the request is wrong.
        catch (TwitchApiException ex) when ((int?)ex.StatusCode is 403 or 404 or 409 or 410 || ex.StatusCode is not null && ex.Message.Contains("affiliate", StringComparison.OrdinalIgnoreCase)) { Add(area, name, LiveOutcome.Declined, $"HTTP {(int)ex.StatusCode!}: {ex.Message}"); }
        catch (TwitchAuthorizationException ex) { Add(area, name, LiveOutcome.Declined, $"{ex.Message} {string.Join(", ", ex.MissingScopes.Concat(ex.RequiredAnyOfScopes))}"); }
        catch (Exception ex) when (ex is not OperationCanceledException || !_cancellation.IsCancellationRequested) { Add(area, name, LiveOutcome.Failed, $"{ex.GetType().Name}: {ex.Message}"); }
    }

    private void Add(string area, string name, LiveOutcome outcome, string details = "")
    {
        foreach (var personal in (string?[])[_user?.UserId, _user?.Login])
            if (!string.IsNullOrEmpty(personal)) details = details.Replace(personal, "<you>", StringComparison.OrdinalIgnoreCase);
        lock (_results) _results.Add(new(area, name, outcome, details.Trim()));
        print($"{outcome,-8} {area}: {name}{(details.Length > 0 ? $" ({details.Trim()})" : "")}");
    }

    /// <summary>Every subscription the SDK offers, for the user as broadcaster, moderator and chatter.</summary>
    private static IEnumerable<EventSubSubscriptionSpec> Subscriptions(string userId)
        => typeof(EventSubSubscriptions).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            // channel.raid takes one of its two optional users; everything else that is optional only narrows the subscription.
            .Select(factory => (EventSubSubscriptionSpec)factory.Invoke(null, BindingFlags.DoNotWrapExceptions, null,
                factory.GetParameters().Select(p => p.IsOptional && p.Name != "toBroadcasterUserId" ? null : (object)userId).ToArray(), null)!)
            .DistinctBy(s => s.ToString());
}
