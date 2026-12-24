using TwitchDock.Core;
using TwitchDock.Helix.Models;

namespace TwitchDock.Helix.Clients;

/// <summary>Searches categories and channels using an app or user access token.</summary>
public sealed class SearchClient(TwitchHttpClient transport)
{
    private readonly TwitchHttpClient _transport = transport ?? throw new ArgumentNullException(nameof(transport));

    /// <summary>Gets one page of the games or categories whose name matches the query.</summary>
    public Task<HelixPage<CategorySearchResult>> SearchCategoriesAsync(SearchCategoriesRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Query);
        return _transport.SendAsync(HttpMethod.Get, "search/categories", HelixJsonContext.Default.HelixPageCategorySearchResult,
            new HelixQuery().AddValue("query", request.Query).AddPage(request.First, request.After), cancellationToken: cancellationToken);
    }

    /// <summary>Gets one page of the channels whose name matches the query, live and offline ones unless <c>LiveOnly</c> is set.</summary>
    public Task<HelixPage<ChannelSearchResult>> SearchChannelsAsync(SearchChannelsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Query);
        return _transport.SendAsync(HttpMethod.Get, "search/channels", HelixJsonContext.Default.HelixPageChannelSearchResult,
            new HelixQuery().AddValue("query", request.Query).AddValue("live_only", request.LiveOnly).AddPage(request.First, request.After), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Enumerates every category, fetching further pages of <see cref="SearchCategoriesAsync"/> on demand. An <c>After</c> cursor in the request sets
    /// the starting page.
    /// </summary>
    public IAsyncEnumerable<CategorySearchResult> EnumerateCategoriesAsync(SearchCategoriesRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HelixPagination.EnumerateAsync((cursor, ct) => SearchCategoriesAsync(request with { After = cursor ?? request.After }, ct), cancellationToken);
    }

    /// <summary>
    /// Enumerates every channel, fetching further pages of <see cref="SearchChannelsAsync"/> on demand. An <c>After</c> cursor in the request sets
    /// the starting page.
    /// </summary>
    public IAsyncEnumerable<ChannelSearchResult> EnumerateChannelsAsync(SearchChannelsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HelixPagination.EnumerateAsync((cursor, ct) => SearchChannelsAsync(request with { After = cursor ?? request.After }, ct), cancellationToken);
    }
}
