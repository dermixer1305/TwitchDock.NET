using System.Text;
using System.Text.Json;
using TwitchDock.Core;
using TwitchDock.Helix.Models;

namespace TwitchDock.Helix.Clients;

/// <summary>Channel information, editors, followed channels and followers.</summary>
public sealed class ChannelsClient(TwitchHttpClient transport)
{
    private readonly TwitchHttpClient _transport = transport ?? throw new ArgumentNullException(nameof(transport));

    /// <summary>Gets title, category, language and tags of 1 to 100 channels. Works for offline channels too.</summary>
    public Task<HelixPage<ChannelInformation>> GetChannelInformationAsync(IReadOnlyList<string> broadcasterIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(broadcasterIds);
        if (broadcasterIds.Count == 0) throw new ArgumentException("At least one broadcaster ID is required.", nameof(broadcasterIds));
        return _transport.SendAsync(HttpMethod.Get, "channels", HelixJsonContext.Default.HelixPageChannelInformation,
            new HelixQuery().AddValues("broadcaster_id", broadcasterIds), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Changes a channel's title, category, language, tags or labels; only properties that are set change. Requires the broadcaster's
    /// <c>channel:manage:broadcast</c>.
    /// </summary>
    public Task ModifyChannelInformationAsync(ModifyChannelInformationRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.BroadcasterId);
        if (request.GameId is null && request.BroadcasterLanguage is null && request.Title is null && request.Delay is null
            && request.Tags is null && request.ContentClassificationLabels is null && request.IsBrandedContent is null)
            throw new ArgumentException("At least one channel property must be supplied.", nameof(request));
        if (request.Title is not null && (request.Title.Length == 0 || request.Title.EnumerateRunes().Count() > 140))
            throw new ArgumentException("Title must contain between 1 and 140 Unicode code points.", nameof(request));
        if (request.Delay is < 0 or > 900) throw new ArgumentOutOfRangeException(nameof(request), "Delay must be between 0 and 900 seconds.");
        if (request.Tags is { } tags)
        {
            if (tags.Count > 10) throw new ArgumentException("At most 10 tags are allowed.", nameof(request));
            foreach (var tag in tags)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(tag);
                if (tag.EnumerateRunes().Count() > 25 || tag.Any(char.IsWhiteSpace)) throw new ArgumentException("Tags must contain at most 25 characters and no spaces.", nameof(request));
            }
        }
        if (request.ContentClassificationLabels is { } labels)
        {
            if (labels.Count > 6) throw new ArgumentException("At most 6 content classification labels are allowed.", nameof(request));
            foreach (var label in labels)
            {
                ArgumentNullException.ThrowIfNull(label);
                ArgumentException.ThrowIfNullOrWhiteSpace(label.Id);
                if (label.Id == "MatureGame") throw new ArgumentException("MatureGame is set by Twitch from the category and cannot be set.", nameof(request));
            }
        }
        return _transport.SendAsync(HttpMethod.Patch, "channels", new HelixQuery().AddValue("broadcaster_id", request.BroadcasterId),
            jsonBody: JsonSerializer.SerializeToUtf8Bytes(request, HelixJsonContext.Default.ModifyChannelInformationRequest),
            authorization: new([], requiredUserId: request.BroadcasterId, anyUserScopes: [TwitchScopes.ChannelManageBroadcast, TwitchScopes.UserEditBroadcast]), cancellationToken: cancellationToken);
    }

    /// <summary>Gets the channel's editors. Requires the broadcaster's <c>channel:read:editors</c>.</summary>
    public Task<HelixPage<ChannelEditor>> GetChannelEditorsAsync(string broadcasterId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(broadcasterId);
        return _transport.SendAsync(HttpMethod.Get, "channels/editors", HelixJsonContext.Default.HelixPageChannelEditor,
            new HelixQuery().AddValue("broadcaster_id", broadcasterId),
            authorization: new([TwitchScopes.ChannelReadEditors], requiredUserId: broadcasterId), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Gets one page of the channels a user follows, or checks whether they follow one channel. Requires the user's <c>user:read:follows</c>.
    /// </summary>
    public Task<HelixPage<FollowedChannel>> GetFollowedChannelsAsync(GetFollowedChannelsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.UserId);
        if (request.BroadcasterId is not null) ArgumentException.ThrowIfNullOrWhiteSpace(request.BroadcasterId);
        return _transport.SendAsync(HttpMethod.Get, "channels/followed", HelixJsonContext.Default.HelixPageFollowedChannel,
            new HelixQuery().AddValue("user_id", request.UserId).AddValue("broadcaster_id", request.BroadcasterId).AddPage(request.First, request.After),
            authorization: new([TwitchScopes.UserReadFollows], requiredUserId: request.UserId), cancellationToken: cancellationToken);
    }

    /// <summary>Without follower scope or broadcaster/moderator status, Twitch returns only the total. Filtering by user requires the scope.</summary>
    public Task<HelixPage<ChannelFollower>> GetChannelFollowersAsync(GetChannelFollowersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.BroadcasterId);
        if (request.UserId is not null) ArgumentException.ThrowIfNullOrWhiteSpace(request.UserId);
        return _transport.SendAsync(HttpMethod.Get, "channels/followers", HelixJsonContext.Default.HelixPageChannelFollower,
            new HelixQuery().AddValue("broadcaster_id", request.BroadcasterId).AddValue("user_id", request.UserId).AddPage(request.First, request.After),
            // Moderator status cannot be inferred from token metadata. Do not require broadcaster identity.
            authorization: new(request.UserId is null ? [] : [TwitchScopes.ModeratorReadFollowers]), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Enumerates every followed channel, fetching further pages of <see cref="GetFollowedChannelsAsync"/> on demand. An <c>After</c> cursor in the
    /// request sets the starting page.
    /// </summary>
    public IAsyncEnumerable<FollowedChannel> EnumerateFollowedChannelsAsync(GetFollowedChannelsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HelixPagination.EnumerateAsync((cursor, ct) => GetFollowedChannelsAsync(request with { After = cursor ?? request.After }, ct), cancellationToken);
    }

    /// <summary>
    /// Enumerates every follower, fetching further pages of <see cref="GetChannelFollowersAsync"/> on demand. An <c>After</c> cursor in the request
    /// sets the starting page.
    /// </summary>
    public IAsyncEnumerable<ChannelFollower> EnumerateFollowersAsync(GetChannelFollowersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HelixPagination.EnumerateAsync((cursor, ct) => GetChannelFollowersAsync(request with { After = cursor ?? request.After }, ct), cancellationToken);
    }
}
