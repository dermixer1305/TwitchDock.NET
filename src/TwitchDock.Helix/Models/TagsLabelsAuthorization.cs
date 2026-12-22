namespace TwitchDock.Helix.Models;

public sealed record GetAllStreamTagsRequest
{
    /// <summary>Up to 100 tag IDs. Twitch ignores invalid IDs but not duplicates.</summary>
    public IReadOnlyList<string> TagIds { get; init => field = value ?? []; } = [];
    /// <summary>Page size between 1 and 100. Twitch defaults to 20.</summary>
    public int? First { get; init; }
    public string? After { get; init; }
}

/// <summary>A legacy Twitch-defined stream tag. Channel-defined tags are exposed as Tags on channels and streams.</summary>
public sealed class StreamTag
{
    public required string TagId { get; init; }
    public bool IsAuto { get; init; }
    /// <summary>Localized names keyed by locale, for example en-us.</summary>
    public IReadOnlyDictionary<string, string> LocalizationNames { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
    /// <summary>Localized descriptions keyed by locale, for example en-us.</summary>
    public IReadOnlyDictionary<string, string> LocalizationDescriptions { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
}

public sealed class ContentClassificationLabel
{
    public required string Id { get; init; }
    /// <summary>Localized description.</summary>
    public required string Description { get; init; }
    /// <summary>Localized name.</summary>
    public required string Name { get; init; }
}

public sealed class UserAuthorization
{
    public required string UserId { get; init; }
    public required string UserName { get; init; }
    public required string UserLogin { get; init; }
    /// <summary>All scopes the user granted to the client ID; empty when the user has not authorized it.</summary>
    public IReadOnlyList<string> Scopes { get; init => field = value ?? []; } = [];
    public bool HasAuthorized { get; init; }
}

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
    public bool? IsEnabled { get; init; }
    /// <summary>A color such as #9147FF.</summary>
    public string? BackgroundColor { get; init; }
    public bool? IsUserInputRequired { get; init; }
    /// <summary>When true, <see cref="MaxPerStream"/> is required.</summary>
    public bool? IsMaxPerStreamEnabled { get; init; }
    public long? MaxPerStream { get; init; }
    /// <summary>When true, <see cref="MaxPerUserPerStream"/> is required.</summary>
    public bool? IsMaxPerUserPerStreamEnabled { get; init; }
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
    public required string BroadcasterId { get; init; }
    public required string BroadcasterLogin { get; init; }
    public required string BroadcasterName { get; init; }
    public required string Id { get; init; }
    public required string Title { get; init; }
    public string Prompt { get; init => field = value ?? ""; } = "";
    public long Bits { get; init; }
    /// <summary>Null when the broadcaster did not upload images.</summary>
    public RewardImages? Image { get; init; }
    public required RewardImages DefaultImage { get; init; }
    public required string BackgroundColor { get; init; }
    public bool IsEnabled { get; init; }
    public bool IsUserInputRequired { get; init; }
    public RewardMaxPerStreamSetting MaxPerStreamSetting { get; init => field = value ?? new(); } = new();
    public RewardMaxPerUserPerStreamSetting MaxPerUserPerStreamSetting { get; init => field = value ?? new(); } = new();
    public RewardGlobalCooldownSetting GlobalCooldownSetting { get; init => field = value ?? new(); } = new();
    public bool IsPaused { get; init; }
    public bool IsInStock { get; init; }
    /// <summary>Null when the stream is offline or no per-stream limit is enabled.</summary>
    public int? RedemptionsRedeemedCurrentStream { get; init; }
    /// <summary>Null when the Power-up is not cooling down.</summary>
    public DateTimeOffset? CooldownExpiresAt { get; init; }
}
