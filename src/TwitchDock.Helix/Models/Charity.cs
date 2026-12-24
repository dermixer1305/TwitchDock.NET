namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Charity Campaign Donations.</summary>
public sealed record GetCharityDonationsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>An amount of money in a currency's minor units.</summary>
public sealed class CharityAmount
{
    /// <summary>Amount in minor currency units. Use DecimalPlaces to interpret it without floating-point rounding.</summary>
    public long Value { get; init; }
    /// <summary>The number of decimal places of the currency, for example 2 for USD: a <see cref="Value"/> of 550 then means 5.50.</summary>
    public int DecimalPlaces { get; init; }
    /// <summary>The ISO 4217 three-letter currency code, for example <c>USD</c>.</summary>
    public required string Currency { get; init; }
}

/// <summary>An active charity fundraising campaign of a broadcaster.</summary>
public sealed class CharityCampaign
{
    /// <summary>The campaign's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The charity's name.</summary>
    public required string CharityName { get; init; }
    /// <summary>A description of the charity.</summary>
    public required string CharityDescription { get; init; }
    /// <summary>The URL of the charity's logo, typically a 100 x 100 pixel PNG.</summary>
    public required string CharityLogo { get; init; }
    /// <summary>The URL of the charity's website.</summary>
    public required string CharityWebsite { get; init; }
    /// <summary>The donations the campaign has received so far.</summary>
    public required CharityAmount CurrentAmount { get; init; }
    /// <summary>The campaign's fundraising goal; null or a value of 0 when the broadcaster defined none.</summary>
    public CharityAmount? TargetAmount { get; init; }
}

/// <summary>A donation to a charity campaign.</summary>
public sealed class CharityDonation
{
    /// <summary>The donation's ID, unique across campaigns.</summary>
    public required string Id { get; init; }
    /// <summary>The campaign the donation belongs to.</summary>
    public required string CampaignId { get; init; }
    /// <summary>The donor's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The donor's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The donor's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The donated amount.</summary>
    public required CharityAmount Amount { get; init; }
}
