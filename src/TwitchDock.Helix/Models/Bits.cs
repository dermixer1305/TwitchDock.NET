using System.Text.Json.Serialization;

namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Bits Leaderboard.</summary>
public sealed class GetBitsLeaderboardRequest
{
    /// <summary>How many entries to return: 1 to 100. Twitch uses 10 when null.</summary>
    public int? Count { get; init; }
    /// <summary>
    /// The aggregation period in Pacific time: <c>day</c>, <c>week</c>, <c>month</c>, <c>year</c> or <c>all</c> (default). Every period except
    /// <c>all</c> requires <see cref="StartedAt"/>.
    /// </summary>
    public string? Period { get; init; }
    /// <summary>
    /// A moment inside the wanted period, converted by Twitch to Pacific time. Requires <see cref="Period"/>; ignored for <c>all</c>.
    /// </summary>
    public DateTimeOffset? StartedAt { get; init; }
    /// <summary>Returns the entries around this user; null returns the top of the leaderboard.</summary>
    public string? UserId { get; init; }
}

/// <summary>The Bits leaderboard and its reporting window.</summary>
public sealed class BitsLeaderboardResponse
{
    /// <summary>The ranked users.</summary>
    public IReadOnlyList<BitsLeaderboardEntry> Data { get; init => field = value ?? []; } = [];
    /// <summary>The reporting window derived from the requested period and start date.</summary>
    public BitsLeaderboardDateRange DateRange { get; init => field = value ?? new(); } = new();
    /// <summary>The number of ranked users in <see cref="Data"/>: the requested count or the size of the leaderboard, whichever is less.</summary>
    public int Total { get; init; }
}

/// <summary>One user on the Bits leaderboard.</summary>
public sealed class BitsLeaderboardEntry
{
    /// <summary>The ranked user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The ranked user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The ranked user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The user's position on the leaderboard.</summary>
    public int Rank { get; init; }
    /// <summary>The number of Bits the user cheered.</summary>
    public long Score { get; init; }
}

/// <summary>Dates may be empty strings when started_at was not supplied.</summary>
public sealed class BitsLeaderboardDateRange
{
    /// <summary>The start of the reporting window as an RFC 3339 timestamp, or an empty string.</summary>
    public string StartedAt { get; init => field = value ?? ""; } = "";
    /// <summary>The end of the reporting window as an RFC 3339 timestamp, or an empty string.</summary>
    public string EndedAt { get; init => field = value ?? ""; } = "";
}

/// <summary>A Cheermote: an animated emote that viewers use in chat to cheer Bits.</summary>
public sealed class Cheermote
{
    /// <summary>
    /// The name part of the Cheermote. The full chat text is the prefix followed by the number of Bits, for example <c>Cheer100</c>.
    /// </summary>
    public required string Prefix { get; init; }
    /// <summary>The tier levels the Cheermote supports, each with its minimum Bits and images.</summary>
    public IReadOnlyList<CheermoteTier> Tiers { get; init => field = value ?? []; } = [];
    /// <summary><c>global_first_party</c>, <c>global_third_party</c>, <c>channel_custom</c>, <c>display_only</c> or <c>sponsored</c>.</summary>
    public required string Type { get; init; }
    /// <summary>The position in the Bits card. Numbers are not necessarily consecutive and are unique only within a Cheermote type.</summary>
    public int Order { get; init; }
    /// <summary>When the Cheermote was last updated.</summary>
    public DateTimeOffset LastUpdated { get; init; }
    /// <summary>Whether the Cheermote provides a charitable contribution match during charity campaigns.</summary>
    public bool IsCharitable { get; init; }
}

/// <summary>One Cheermote tier: a range of Bits and the images shown for it.</summary>
public sealed class CheermoteTier
{
    /// <summary>The minimum number of Bits for this tier. The maximum is one less than the minimum of the next tier.</summary>
    public int MinBits { get; init; }
    /// <summary>The tier level: 1, 100, 500, 1000, 5000, 10000 or 100000.</summary>
    public required string Id { get; init; }
    /// <summary>The hex color code of the tier, for example <c>#979797</c>.</summary>
    public required string Color { get; init; }
    /// <summary>The tier's images for dark and light backgrounds.</summary>
    public CheermoteImages Images { get; init => field = value ?? new(); } = new();
    /// <summary>Whether users can cheer at this tier level.</summary>
    public bool CanCheer { get; init; }
    /// <summary>Whether this tier level is shown in the Bits card.</summary>
    public bool ShowInBitsCard { get; init; }
}

/// <summary>A Cheermote tier's images by background theme.</summary>
public sealed class CheermoteImages
{
    /// <summary>The images to use on a dark background.</summary>
    public CheermoteImageFormats Dark { get; init => field = value ?? new(); } = new();
    /// <summary>The images to use on a light background.</summary>
    public CheermoteImageFormats Light { get; init => field = value ?? new(); } = new();
}

/// <summary>A Cheermote tier's animated and static images for one background theme.</summary>
public sealed class CheermoteImageFormats
{
    /// <summary>Animated GIF URLs keyed by size: 1, 1.5, 2, 3 and 4.</summary>
    public IReadOnlyDictionary<string, string> Animated { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
    /// <summary>Static PNG URLs keyed by size: 1, 1.5, 2, 3 and 4.</summary>
    public IReadOnlyDictionary<string, string> Static { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
}

/// <summary>Filters for Get Extension Transactions.</summary>
public sealed record GetExtensionTransactionsRequest
{
    /// <summary>The extension whose transactions to get.</summary>
    public required string ExtensionId { get; init; }
    /// <summary>Up to 100 transaction IDs to filter by; empty returns all transactions.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A completed Bits transaction in an extension.</summary>
public sealed class ExtensionTransaction
{
    /// <summary>The transaction ID.</summary>
    public required string Id { get; init; }
    /// <summary>When the transaction took place.</summary>
    public DateTimeOffset Timestamp { get; init; }
    /// <summary>The user ID of the broadcaster on whose channel the transaction took place.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The login name of the broadcaster on whose channel the transaction took place.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The display name of the broadcaster on whose channel the transaction took place.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The user ID of the user who bought the digital product.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who bought the digital product.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who bought the digital product.</summary>
    public required string UserName { get; init; }
    /// <summary>The transaction type, currently <c>BITS_IN_EXTENSION</c>.</summary>
    public required string ProductType { get; init; }
    /// <summary>The digital product that was bought.</summary>
    public required ExtensionTransactionProduct ProductData { get; init; }
}

/// <summary>The digital product of an extension transaction.</summary>
public sealed class ExtensionTransactionProduct
{
    /// <summary>The product's SKU.</summary>
    public required string Sku { get; init; }
    /// <summary><c>twitch.ext.</c> followed by the extension ID.</summary>
    public required string Domain { get; init; }
    /// <summary>The product's price.</summary>
    public required ExtensionProductCost Cost { get; init; }
    /// <summary>Whether the product is in development; such a product can't be exchanged.</summary>
    [JsonPropertyName("inDevelopment")]
    public bool InDevelopment { get; init; }
    /// <summary>The product's name.</summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName { get; init; }
    /// <summary>Always empty, because only unexpired products can be bought.</summary>
    public string Expiration { get; init => field = value ?? ""; } = "";
    /// <summary>Whether the transaction was broadcast to all instances of the extension.</summary>
    public bool Broadcast { get; init; }
}

/// <summary>The price of a digital extension product.</summary>
public sealed class ExtensionProductCost
{
    /// <summary>The number of Bits.</summary>
    public int Amount { get; init; }
    /// <summary>The currency, always <c>bits</c>.</summary>
    public required string Type { get; init; }
}
