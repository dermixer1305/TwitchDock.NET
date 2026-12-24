using System.Runtime.CompilerServices;

namespace TwitchDock.Core;

/// <summary>The pagination part of a Helix response.</summary>
public sealed class Pagination
{
    /// <summary>The cursor of the next page, for the <c>After</c> property of the next request; null or empty on the last page.</summary>
    public string? Cursor { get; init; }
}

/// <summary>A Helix response: the returned items, plus paging information where the endpoint supports it.</summary>
public sealed class HelixPage<T>
{
    /// <summary>The returned items; empty when there are none.</summary>
    public IReadOnlyList<T> Data { get; init => field = value ?? []; } = [];
    /// <summary>The cursor of the next page; null when the endpoint does not page.</summary>
    public Pagination? Pagination { get; init; }
    /// <summary>The total number of items across all pages; null when the endpoint does not report it.</summary>
    public int? Total { get; init; }
}

/// <summary>Turns paged Helix endpoints into one asynchronous sequence.</summary>
public static class HelixPagination
{
    /// <summary>Fetches pages on demand and yields their items until Twitch returns no further cursor.</summary>
    /// <param name="fetchPage">Gets the page for a cursor; the cursor is null for the first page.</param>
    /// <param name="cancellationToken">Stops the enumeration and cancels a running request.</param>
    /// <exception cref="InvalidOperationException">Twitch returned the same cursor twice.</exception>
    public static async IAsyncEnumerable<T> EnumerateAsync<T>(
        Func<string?, CancellationToken, Task<HelixPage<T>>> fetchPage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fetchPage);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        string? cursor = null;
        do
        {
            cancellationToken.ThrowIfCancellationRequested();
            var page = await fetchPage(cursor, cancellationToken).ConfigureAwait(false);
            foreach (var item in page.Data) { cancellationToken.ThrowIfCancellationRequested(); yield return item; }
            cursor = page.Pagination?.Cursor;
            if (!string.IsNullOrEmpty(cursor) && !seen.Add(cursor)) throw new InvalidOperationException("Twitch returned a repeated pagination cursor.");
        } while (!string.IsNullOrEmpty(cursor));
    }
}
