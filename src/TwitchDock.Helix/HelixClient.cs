using System.Text;
using System.Text.Json;
using TwitchDock.Core;
using TwitchDock.Helix.Clients;
using TwitchDock.Helix.Models;

namespace TwitchDock.Helix;

/// <summary>The Twitch Helix API. Endpoints are grouped by resource, for example <see cref="Chat"/> or <see cref="Streams"/>.</summary>
/// <param name="transport">The transport that sends the requests. Share it with every client of the same authorization.</param>
public sealed class HelixClient(TwitchHttpClient transport)
{
    private readonly TwitchHttpClient _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    /// <summary>Commercials and the ad schedule.</summary>
    public AdsClient Ads { get; } = new(transport);
    /// <summary>Downloadable analytics reports for extensions and games.</summary>
    public AnalyticsClient Analytics { get; } = new(transport);
    /// <summary>Games and categories.</summary>
    public GamesClient Games { get; } = new(transport);
    /// <summary>Search for categories and channels.</summary>
    public SearchClient Search { get; } = new(transport);
    /// <summary>Creator goals.</summary>
    public GoalsClient Goals { get; } = new(transport);
    /// <summary>Raids.</summary>
    public RaidsClient Raids { get; } = new(transport);
    /// <summary>Clips: creating, finding and downloading them.</summary>
    public ClipsClient Clips { get; } = new(transport);
    /// <summary>Published videos: past broadcasts, highlights and uploads.</summary>
    public VideosClient Videos { get; } = new(transport);
    /// <summary>Charity campaigns and donations.</summary>
    public CharityClient Charity { get; } = new(transport);
    /// <summary>Teams and their members.</summary>
    public TeamsClient Teams { get; } = new(transport);
    /// <summary>Channel information, editors, followed channels and followers.</summary>
    public ChannelsClient Channels { get; } = new(transport);
    /// <summary>Live streams, stream markers and the stream key.</summary>
    public StreamsClient Streams { get; } = new(transport);
    /// <summary>Channel subscriptions.</summary>
    public SubscriptionsClient Subscriptions { get; } = new(transport);
    /// <summary>Bits: the leaderboard, Cheermotes, extension transactions and custom Power-ups.</summary>
    public BitsClient Bits { get; } = new(transport);
    /// <summary>Channel Points custom rewards and their redemptions.</summary>
    public ChannelPointsClient ChannelPoints { get; } = new(transport);
    /// <summary>Polls.</summary>
    public PollsClient Polls { get; } = new(transport);
    /// <summary>Channel Points Predictions.</summary>
    public PredictionsClient Predictions { get; } = new(transport);
    /// <summary>User accounts, blocked users and installed extensions.</summary>
    public UsersClient Users { get; } = new(transport);
    /// <summary>Private messages between users.</summary>
    public WhispersClient Whispers { get; } = new(transport);
    /// <summary>The channel's stream schedule.</summary>
    public ScheduleClient Schedule { get; } = new(transport);
    /// <summary>EventSub conduits and their shards.</summary>
    public ConduitsClient Conduits { get; } = new(transport);
    /// <summary>The current Hype Train and the channel's records.</summary>
    public HypeTrainClient HypeTrain { get; } = new(transport);
    /// <summary>Chat: chatters, emotes, badges, settings, announcements, Shoutouts and pinned messages.</summary>
    public ChatClient Chat { get; } = new(transport);
    /// <summary>Moderation: AutoMod, bans, blocked terms, moderators, VIPs, Shield Mode and warnings.</summary>
    public ModerationClient Moderation { get; } = new(transport);
    // <group:moderation-a>
    // </group:moderation-a>
    // <group:moderation-b>
    // </group:moderation-b>
    // <group:chat-a>
    /// <summary>Stream tags defined by Twitch.</summary>
    public TagsClient Tags { get; } = new(transport);
    /// <summary>Content classification labels.</summary>
    public ContentClassificationClient ContentClassification { get; } = new(transport);
    // </group:chat-a>
    // <group:chat-b>
    // </group:chat-b>
    // <group:extensions>
    /// <summary>EBS JWT endpoints require a separate client built on ExtensionJwtTokenProvider; see docs/helix-extensions.md.</summary>
    public ExtensionsClient Extensions { get; } = new(transport);
    /// <summary>Drops entitlements.</summary>
    public EntitlementsClient Entitlements { get; } = new(transport);
    // </group:extensions>
    // <group:guest-star>
    /// <summary>Guest Star sessions, invitations and slots.</summary>
    public GuestStarClient GuestStar { get; } = new(transport);
    // </group:guest-star>

    /// <summary>Uses an app or user token; no filters means the authenticated user. Email requires user:read:email.</summary>
    public Task<HelixPage<TwitchUser>> GetUsersAsync(GetUsersRequest? request = null, CancellationToken cancellationToken = default)
        => Users.GetUsersAsync(request, cancellationToken);

    /// <summary>Gets one page of live streams, most viewers first. Channels that are offline are left out.</summary>
    public Task<HelixPage<TwitchStream>> GetStreamsAsync(GetStreamsRequest? request = null, CancellationToken cancellationToken = default)
        => Streams.GetStreamsAsync(request, cancellationToken);

    /// <summary>
    /// Enumerates every live stream, fetching further pages of <see cref="GetStreamsAsync"/> on demand. An <c>After</c> cursor in the request sets
    /// the starting page.
    /// </summary>
    public IAsyncEnumerable<TwitchStream> EnumerateStreamsAsync(GetStreamsRequest? request = null, CancellationToken cancellationToken = default)
        => Streams.EnumerateStreamsAsync(request, cancellationToken);

    /// <summary>Gets title, category, language and tags of 1 to 100 channels. Works for offline channels too.</summary>
    public Task<HelixPage<ChannelInformation>> GetChannelInformationAsync(IReadOnlyList<string> broadcasterIds, CancellationToken cancellationToken = default)
        => Channels.GetChannelInformationAsync(broadcasterIds, cancellationToken);

    /// <summary>Requires user:write:chat; app tokens additionally require the documented bot grants. Pin requires moderator:manage:chat_messages.</summary>
    public Task<HelixPage<SendChatMessageResult>> SendChatMessageAsync(SendChatMessageRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.BroadcasterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.SenderId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Message);
        if (request.ReplyParentMessageId is not null) ArgumentException.ThrowIfNullOrWhiteSpace(request.ReplyParentMessageId);
        if (request.Message.EnumerateRunes().Count() > 500) throw new ArgumentException("Chat messages may contain at most 500 Unicode code points.", nameof(request));
        if (request.Pin == true && (request.ReplyParentMessageId is not null || request.ForSourceOnly.HasValue)) throw new ArgumentException("Pinned messages cannot include reply_parent_message_id or for_source_only.", nameof(request));
        return _transport.SendAsync(HttpMethod.Post, "chat/messages", HelixJsonContext.Default.HelixPageSendChatMessageResult,
            jsonBody: JsonSerializer.SerializeToUtf8Bytes(request, HelixJsonContext.Default.SendChatMessageRequest),
            authorization: new(request.Pin == true ? [TwitchScopes.UserWriteChat, TwitchScopes.ModeratorManageChatMessages] : [TwitchScopes.UserWriteChat], true, request.SenderId, !request.ForSourceOnly.HasValue), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Creates an EventSub subscription. WebSocket subscriptions need a user token, webhooks and conduits an app token. The typed specs in
    /// TwitchDock.EventSub build the request for you.
    /// </summary>
    public Task<EventSubSubscriptionsResponse> CreateEventSubSubscriptionAsync(CreateEventSubSubscriptionRequest request, CancellationToken cancellationToken = default)
        => CreateEventSubSubscriptionAsync(request, null, cancellationToken);

    /// <summary>Creates an EventSub subscription and checks the scopes and user of a WebSocket subscription before the request is sent.</summary>
    /// <param name="request">The subscription to create.</param>
    /// <param name="webSocketUserRequirement">Subscription-specific scopes and user that Twitch checks against the user token of a WebSocket
    /// subscription. App-token transports (webhook, conduit) cannot be preflighted for user grants, so it is ignored for them.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    public Task<EventSubSubscriptionsResponse> CreateEventSubSubscriptionAsync(CreateEventSubSubscriptionRequest request,
        TwitchAuthorizationRequirement? webSocketUserRequirement, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Type);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Version);
        ArgumentNullException.ThrowIfNull(request.Condition);
        ArgumentNullException.ThrowIfNull(request.Transport);
        // Twitch documents batching as required for drop.entitlement.grant and not allowed for every other type.
        if ((request.Type == "drop.entitlement.grant") != (request.IsBatchingEnabled == true))
            throw new ArgumentException("is_batching_enabled must be true for drop.entitlement.grant and false or omitted for all other subscription types.", nameof(request));
        switch (request.Transport.Method)
        {
            case "websocket":
                ArgumentException.ThrowIfNullOrWhiteSpace(request.Transport.SessionId);
                if (request.Transport.Callback is not null || request.Transport.Secret is not null || request.Transport.ConduitId is not null) throw new ArgumentException("WebSocket transport may only specify session_id.", nameof(request));
                break;
            case "webhook":
                if (request.Transport.SessionId is not null || request.Transport.ConduitId is not null) throw new ArgumentException("Webhook transport may only specify callback and secret.", nameof(request));
                if (!Uri.TryCreate(request.Transport.Callback, UriKind.Absolute, out var uri) || uri.Scheme != "https" || uri.Port != 443) throw new ArgumentException("Webhook callback must use HTTPS port 443.", nameof(request));
                if (request.Transport.Secret is not { Length: >= 10 and <= 100 } secret || secret.Any(c => c > 127)) throw new ArgumentException("Webhook secret must contain 10 to 100 ASCII characters.", nameof(request));
                break;
            case "conduit":
                ArgumentException.ThrowIfNullOrWhiteSpace(request.Transport.ConduitId);
                if (request.Transport.Callback is not null || request.Transport.Secret is not null || request.Transport.SessionId is not null) throw new ArgumentException("Conduit transport may only specify conduit_id.", nameof(request));
                break;
            default: throw new ArgumentException("Unknown EventSub transport.", nameof(request));
        }
        return _transport.SendAsync(HttpMethod.Post, "eventsub/subscriptions", HelixJsonContext.Default.EventSubSubscriptionsResponse,
            jsonBody: JsonSerializer.SerializeToUtf8Bytes(request, HelixJsonContext.Default.CreateEventSubSubscriptionRequest),
            authorization: request.Transport.Method == "websocket"
                ? new(webSocketUserRequirement?.RequiredUserScopes ?? [], requiredUserId: webSocketUserRequirement?.RequiredUserId, anyUserScopes: webSocketUserRequirement?.AnyUserScopes)
                : new([], allowAppToken: true, allowUserToken: false), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Gets one page of EventSub subscriptions. A user token sees its WebSocket subscriptions, an app token the webhook and conduit ones.
    /// </summary>
    public Task<EventSubSubscriptionsResponse> GetEventSubSubscriptionsAsync(GetEventSubSubscriptionsRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new();
        if (new[] { request.Status, request.Type, request.UserId, request.SubscriptionId, request.ConduitId }.Count(s => s is not null) > 1) throw new ArgumentException("EventSub subscription filters are mutually exclusive.", nameof(request));
        return _transport.SendAsync(HttpMethod.Get, "eventsub/subscriptions", HelixJsonContext.Default.EventSubSubscriptionsResponse,
            [new("status", request.Status), new("type", request.Type), new("user_id", request.UserId), new("subscription_id", request.SubscriptionId), new("conduit_id", request.ConduitId), new("after", request.After)], cancellationToken: cancellationToken);
    }

    /// <summary>Deletes an EventSub subscription.</summary>
    public Task DeleteEventSubSubscriptionAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return _transport.SendAsync(HttpMethod.Delete, "eventsub/subscriptions", [new("id", id)], cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Enumerates every subscription, fetching further pages of <see cref="GetEventSubSubscriptionsAsync"/> on demand. An <c>After</c> cursor in the
    /// request sets the starting page.
    /// </summary>
    public IAsyncEnumerable<EventSubSubscription> EnumerateEventSubSubscriptionsAsync(GetEventSubSubscriptionsRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new();
        return HelixPagination.EnumerateAsync(async (cursor, ct) =>
        {
            var page = await GetEventSubSubscriptionsAsync(request with { After = cursor ?? request.After }, ct).ConfigureAwait(false);
            return new HelixPage<EventSubSubscription> { Data = page.Data, Pagination = page.Pagination, Total = page.Total };
        }, cancellationToken);
    }

}
