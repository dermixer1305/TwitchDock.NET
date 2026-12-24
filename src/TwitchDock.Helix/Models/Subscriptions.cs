using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Broadcaster Subscriptions.</summary>
public sealed record GetBroadcasterSubscriptionsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 100 user IDs to check. Can't be combined with paging cursors.</summary>
    public IReadOnlyList<string> UserIds { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>The cursor for going back to the previous page, taken from <c>Pagination.Cursor</c>.</summary>
    public string? Before { get; init; }
}

/// <summary>One page of a broadcaster's subscribers.</summary>
public sealed class BroadcasterSubscriptionsResponse
{
    /// <summary>The subscriptions on this page.</summary>
    public IReadOnlyList<BroadcasterSubscription> Data { get; init => field = value ?? []; } = [];
    /// <summary>The cursor of the next page; null or without a cursor on the last page.</summary>
    public Pagination? Pagination { get; init; }
    /// <summary>The broadcaster's current subscriber points; null when Twitch omits them.</summary>
    public int? Points { get; init; }
    /// <summary>The number of subscribers; null when user IDs were requested.</summary>
    public int? Total { get; init; }
}

/// <summary>A user's subscription to a broadcaster.</summary>
public sealed class BroadcasterSubscription
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The gifter's user ID, 274598607 for anonymous gifts; empty when <see cref="IsGift"/> is false.</summary>
    public string GifterId { get; init => field = value ?? ""; } = "";
    /// <summary>The gifter's login name; empty when <see cref="IsGift"/> is false.</summary>
    public string GifterLogin { get; init => field = value ?? ""; } = "";
    /// <summary>The gifter's display name; empty when <see cref="IsGift"/> is false.</summary>
    public string GifterName { get; init => field = value ?? ""; } = "";
    /// <summary>Whether the subscription was a gift.</summary>
    public bool IsGift { get; init; }
    /// <summary>True while the user is in the free trial period; false once they pay.</summary>
    public bool IsFreeTrial { get; init; }
    /// <summary>The name of the subscription.</summary>
    public required string PlanName { get; init; }
    /// <summary><c>1000</c> (tier 1), <c>2000</c> (tier 2) or <c>3000</c> (tier 3).</summary>
    public required string Tier { get; init; }
    /// <summary>The subscriber's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The subscriber's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The subscriber's login name.</summary>
    public required string UserLogin { get; init; }
}

/// <summary>Which user and channel Check User Subscription checks.</summary>
public sealed class CheckUserSubscriptionRequest
{
    /// <summary>The broadcaster of the subscription.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The user whose subscription to check; must match the token's user when a user token is used.</summary>
    public required string UserId { get; init; }
}

/// <summary>The user's subscription to the requested broadcaster.</summary>
public sealed class UserSubscription
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The gifter's user ID, 274598607 for anonymous gifts; null when <see cref="IsGift"/> is false.</summary>
    public string? GifterId { get; init; }
    /// <summary>The gifter's login name; null when <see cref="IsGift"/> is false.</summary>
    public string? GifterLogin { get; init; }
    /// <summary>The gifter's display name; null when <see cref="IsGift"/> is false.</summary>
    public string? GifterName { get; init; }
    /// <summary>Whether the subscription was a gift.</summary>
    public bool IsGift { get; init; }
    /// <summary>True while the user is in the free trial period; false once they pay.</summary>
    public bool IsFreeTrial { get; init; }
    /// <summary><c>1000</c> (tier 1), <c>2000</c> (tier 2) or <c>3000</c> (tier 3).</summary>
    public required string Tier { get; init; }
}
