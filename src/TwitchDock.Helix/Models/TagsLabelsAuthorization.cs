namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get All Stream Tags.</summary>
public sealed record GetAllStreamTagsRequest
{
    /// <summary>Up to 100 tag IDs. Twitch ignores invalid IDs but not duplicates.</summary>
    public IReadOnlyList<string> TagIds { get; init => field = value ?? []; } = [];
    /// <summary>Page size between 1 and 100. Twitch defaults to 20.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A legacy Twitch-defined stream tag. Channel-defined tags are exposed as Tags on channels and streams.</summary>
public sealed class StreamTag
{
    /// <summary>The tag's ID.</summary>
    public required string TagId { get; init; }
    /// <summary>Whether Twitch applies the tag automatically.</summary>
    public bool IsAuto { get; init; }
    /// <summary>Localized names keyed by locale, for example en-us.</summary>
    public IReadOnlyDictionary<string, string> LocalizationNames { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
    /// <summary>Localized descriptions keyed by locale, for example en-us.</summary>
    public IReadOnlyDictionary<string, string> LocalizationDescriptions { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
}

/// <summary>A content classification label that broadcasters can apply to their channel.</summary>
public sealed class ContentClassificationLabel
{
    /// <summary>The label's ID, for example <c>Gambling</c>.</summary>
    public required string Id { get; init; }
    /// <summary>Localized description.</summary>
    public required string Description { get; init; }
    /// <summary>Localized name.</summary>
    public required string Name { get; init; }
}

/// <summary>Which scopes a user granted to this client ID.</summary>
public sealed class UserAuthorization
{
    /// <summary>The user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>All scopes the user granted to the client ID; empty when the user has not authorized it.</summary>
    public IReadOnlyList<string> Scopes { get; init => field = value ?? []; } = [];
    /// <summary>Whether the user has authorized the client ID.</summary>
    public bool HasAuthorized { get; init; }
}

/// <summary>Filters for Get Custom Power-up.</summary>
public sealed class GetCustomPowerUpsRequest
{
    /// <summary>Must match the token user when a user token is used.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 50 Power-up IDs. If none are found, Twitch returns 404.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>True returns only the Power-ups that this client ID created and may manage. Twitch defaults to false.</summary>
    public bool? OnlyManageableRewards { get; init; }
}

/// <summary>Optional custom Power-up settings. Null omits a field; false and zero are serialized explicitly.</summary>
public abstract class CustomPowerUpOptions
{
    /// <summary>At most 200 characters; shown when <see cref="IsUserInputRequired"/> is true.</summary>
    public string? Prompt { get; init; }
    /// <summary>Whether the Power-up is enabled; viewers see only enabled ones. New Power-ups are enabled by default.</summary>
    public bool? IsEnabled { get; init; }
    /// <summary>A color such as #9147FF.</summary>
    public string? BackgroundColor { get; init; }
    /// <summary>Whether the viewer must enter text when redeeming the Power-up. The default for new Power-ups is false.</summary>
    public bool? IsUserInputRequired { get; init; }
    /// <summary>When true, <see cref="MaxPerStream"/> is required.</summary>
    public bool? IsMaxPerStreamEnabled { get; init; }
    /// <summary>The maximum number of redemptions per live stream, at least 1.</summary>
    public long? MaxPerStream { get; init; }
    /// <summary>When true, <see cref="MaxPerUserPerStream"/> is required.</summary>
    public bool? IsMaxPerUserPerStreamEnabled { get; init; }
    /// <summary>The maximum number of redemptions per user and live stream, at least 1.</summary>
    public long? MaxPerUserPerStream { get; init; }
    /// <summary>When true, <see cref="GlobalCooldownSeconds"/> is required.</summary>
    public bool? IsGlobalCooldownEnabled { get; init; }
    /// <summary>1 to 604800 seconds (7 days). The Creator Dashboard shows whole minutes.</summary>
    public long? GlobalCooldownSeconds { get; init; }
}

/// <summary>Public beta.</summary>
public sealed class CreateCustomPowerUpRequest : CustomPowerUpOptions
{
    /// <summary>1 to 45 characters, unique (case-insensitive) among the broadcaster's custom Power-ups.</summary>
    public required string Title { get; init; }
    /// <summary>The price: 10 to 10000 Bits.</summary>
    public required long Bits { get; init; }
}

/// <summary>Public beta. Set only the fields to change.</summary>
public sealed class UpdateCustomPowerUpRequest : CustomPowerUpOptions
{
    /// <summary>1 to 45 characters, unique (case-insensitive) among the broadcaster's custom Power-ups.</summary>
    public string? Title { get; init; }
    /// <summary>The price: 10 to 10000 Bits.</summary>
    public long? Bits { get; init; }
    /// <summary>Viewers can't redeem a paused Power-up.</summary>
    public bool? IsPaused { get; init; }
}

/// <summary>A custom Bits Power-up. Image, limit and cooldown objects share the custom reward wire shapes.</summary>
public sealed class CustomPowerUp
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The Power-up's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The Power-up's title.</summary>
    public required string Title { get; init; }
    /// <summary>The text shown to the viewer when they redeem the Power-up and <see cref="IsUserInputRequired"/> is true.</summary>
    public string Prompt { get; init => field = value ?? ""; } = "";
    /// <summary>The price in Bits.</summary>
    public long Bits { get; init; }
    /// <summary>Null when the broadcaster did not upload images.</summary>
    public RewardImages? Image { get; init; }
    /// <summary>Twitch's default images for the Power-up.</summary>
    public required RewardImages DefaultImage { get; init; }
    /// <summary>The background color in hex format, for example <c>#00E5CB</c>.</summary>
    public required string BackgroundColor { get; init; }
    /// <summary>Whether the Power-up is enabled. Viewers don't see disabled Power-ups.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>Whether the viewer must enter text when redeeming the Power-up.</summary>
    public bool IsUserInputRequired { get; init; }
    /// <summary>The limit on redemptions per live stream.</summary>
    public RewardMaxPerStreamSetting MaxPerStreamSetting { get; init => field = value ?? new(); } = new();
    /// <summary>The limit on redemptions per user and live stream.</summary>
    public RewardMaxPerUserPerStreamSetting MaxPerUserPerStreamSetting { get; init => field = value ?? new(); } = new();
    /// <summary>The cooldown between redemptions.</summary>
    public RewardGlobalCooldownSetting GlobalCooldownSetting { get; init => field = value ?? new(); } = new();
    /// <summary>Whether the Power-up is paused; viewers can't redeem a paused Power-up.</summary>
    public bool IsPaused { get; init; }
    /// <summary>Whether the Power-up is in stock; viewers can't redeem one that is out of stock.</summary>
    public bool IsInStock { get; init; }
    /// <summary>Null when the stream is offline or no per-stream limit is enabled.</summary>
    public int? RedemptionsRedeemedCurrentStream { get; init; }
    /// <summary>Null when the Power-up is not cooling down.</summary>
    public DateTimeOffset? CooldownExpiresAt { get; init; }
}
