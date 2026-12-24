using TwitchDock.Core;
using TwitchDock.Helix.Models;

namespace TwitchDock.Helix.Clients;

/// <summary>Game/category queries using an app or user access token.</summary>
public sealed class GamesClient(TwitchHttpClient transport)
{
    private readonly TwitchHttpClient _transport = transport ?? throw new ArgumentNullException(nameof(transport));

    /// <summary>Gets games or categories by ID, name or IGDB ID, at most 100 in total.</summary>
    public Task<HelixPage<TwitchGame>> GetGamesAsync(GetGamesRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Ids);
        ArgumentNullException.ThrowIfNull(request.Names);
        ArgumentNullException.ThrowIfNull(request.IgdbIds);
        var count = (long)request.Ids.Count + request.Names.Count + request.IgdbIds.Count;
        if (count is < 1 or > 100) throw new ArgumentException("Supply between 1 and 100 game IDs, names and IGDB IDs combined.", nameof(request));
        return _transport.SendAsync(HttpMethod.Get, "games", HelixJsonContext.Default.HelixPageTwitchGame,
            new HelixQuery().AddValues("id", request.Ids).AddValues("name", request.Names).AddValues("igdb_id", request.IgdbIds), cancellationToken: cancellationToken);
    }

    /// <summary>Gets one page of the categories with the most current viewers.</summary>
    public Task<HelixPage<TwitchGame>> GetTopGamesAsync(GetTopGamesRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new();
        return _transport.SendAsync(HttpMethod.Get, "games/top", HelixJsonContext.Default.HelixPageTwitchGame,
#pragma warning disable CS0618 // Before is obsolete; it is still forwarded and checked.
            new HelixQuery().AddPage(request.First, request.After, request.Before), cancellationToken: cancellationToken);
#pragma warning restore CS0618
    }

    /// <summary>
    /// Enumerates every category, fetching further pages of <see cref="GetTopGamesAsync"/> on demand. An <c>After</c> cursor in the request sets the
    /// starting page.
    /// </summary>
    public IAsyncEnumerable<TwitchGame> EnumerateTopGamesAsync(GetTopGamesRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new();
#pragma warning disable CS0618 // Before is obsolete; it is still forwarded and checked.
        if (request.Before is not null) throw new ArgumentException("Forward enumeration cannot use before.", nameof(request));
#pragma warning restore CS0618
        return HelixPagination.EnumerateAsync((cursor, ct) => GetTopGamesAsync(request with { After = cursor ?? request.After }, ct), cancellationToken);
    }
}
