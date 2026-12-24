namespace TwitchDock.Helix.Models;

/// <summary>Case-sensitive entitlement fulfillment statuses.</summary>
public static class DropsFulfillmentStatuses
{
    /// <summary>The user claimed the benefit.</summary>
    public const string Claimed = "CLAIMED";
    /// <summary>The developer granted the claimed benefit.</summary>
    public const string Fulfilled = "FULFILLED";
}

/// <summary>Per-group results of Update Drops Entitlements.</summary>
public static class DropsEntitlementUpdateStatuses
{
    /// <summary>The entitlement IDs are not valid.</summary>
    public const string InvalidId = "INVALID_ID";
    /// <summary>The entitlement IDs were not found.</summary>
    public const string NotFound = "NOT_FOUND";
    /// <summary>The entitlements were updated.</summary>
    public const string Success = "SUCCESS";
    /// <summary>The token's user or client's organization doesn't own the entitlements.</summary>
    public const string Unauthorized = "UNAUTHORIZED";
    /// <summary>Transient failure; retry these IDs later.</summary>
    public const string UpdateFailed = "UPDATE_FAILED";
}

/// <summary>
/// App tokens may filter by user, game or both (none returns every entitlement of the organization).
/// User tokens are implicitly limited to the token user and may filter only by game; UserId is invalid with them.
/// </summary>
public sealed record GetDropsEntitlementsRequest
{
    /// <summary>Up to 100 entitlement IDs.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>App tokens only: returns the entitlements of this user.</summary>
    public string? UserId { get; init; }
    /// <summary>Returns the entitlements of this game.</summary>
    public string? GameId { get; init; }
    /// <summary>CLAIMED or FULFILLED.</summary>
    public string? FulfillmentStatus { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>1–1000; Twitch defaults to 20.</summary>
    public int? First { get; init; }
}

/// <summary>Entitlements are not sorted by any returned field.</summary>
public sealed class DropsEntitlement
{
    /// <summary>The entitlement's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The ID of the benefit (reward).</summary>
    public required string BenefitId { get; init; }
    /// <summary>When the entitlement was granted.</summary>
    public DateTimeOffset Timestamp { get; init; }
    /// <summary>The user the entitlement was granted to.</summary>
    public required string UserId { get; init; }
    /// <summary>The game the user was playing when the reward was entitled.</summary>
    public required string GameId { get; init; }
    /// <summary>CLAIMED or FULFILLED.</summary>
    public required string FulfillmentStatus { get; init; }
    /// <summary>When the entitlement was last updated.</summary>
    public DateTimeOffset LastUpdated { get; init; }
}

/// <summary>Both fields are optional per the reference; null fields are omitted from the body.</summary>
public sealed class UpdateDropsEntitlementsRequest
{
    /// <summary>Up to 100 entitlement IDs.</summary>
    public IReadOnlyList<string>? EntitlementIds { get; init; }
    /// <summary>CLAIMED or FULFILLED.</summary>
    public string? FulfillmentStatus { get; init; }
}

/// <summary>One status group. HTTP 200 does not mean every entitlement was updated; inspect each group.</summary>
public sealed class DropsEntitlementUpdate
{
    /// <summary>See <see cref="DropsEntitlementUpdateStatuses"/>.</summary>
    public required string Status { get; init; }
    /// <summary>The entitlements that <see cref="Status"/> applies to.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
}
