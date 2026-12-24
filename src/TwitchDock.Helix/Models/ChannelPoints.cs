using System.Text.Json.Serialization;

namespace TwitchDock.Helix.Models;

/// <summary>Optional reward settings. Null omits a field; false and zero are serialized explicitly.</summary>
public abstract class CustomRewardOptions
{
    /// <summary>
    /// The text shown to the viewer when they redeem the reward, at most 200 characters. Used only when <see cref="IsUserInputRequired"/> is true.
    /// </summary>
    public string? Prompt { get; init; }
    /// <summary>Whether the reward is enabled; viewers see only enabled rewards. New rewards are enabled by default.</summary>
    public bool? IsEnabled { get; init; }
    /// <summary>The reward's background color in hex format, for example <c>#9147FF</c>.</summary>
    public string? BackgroundColor { get; init; }
    /// <summary>Whether the viewer must enter text when redeeming the reward. The default for new rewards is false.</summary>
    public bool? IsUserInputRequired { get; init; }
    /// <summary>Whether to limit the redemptions per live stream. When true, <see cref="MaxPerStream"/> is required.</summary>
    public bool? IsMaxPerStreamEnabled { get; init; }
    /// <summary>The maximum number of redemptions per live stream, at least 1.</summary>
    public long? MaxPerStream { get; init; }
    /// <summary>Whether to limit the redemptions per user and live stream. When true, <see cref="MaxPerUserPerStream"/> is required.</summary>
    public bool? IsMaxPerUserPerStreamEnabled { get; init; }
    /// <summary>The maximum number of redemptions per user and live stream, at least 1.</summary>
    public long? MaxPerUserPerStream { get; init; }
    /// <summary>Whether to apply a cooldown between redemptions. When true, <see cref="GlobalCooldownSeconds"/> is required.</summary>
    public bool? IsGlobalCooldownEnabled { get; init; }
    /// <summary>The cooldown between redemptions in seconds, at least 1. Twitch's own interface shows it only from 60 seconds on.</summary>
    public long? GlobalCooldownSeconds { get; init; }
    /// <summary>
    /// Whether redemptions are set to <c>FULFILLED</c> immediately. When false, they start as <c>UNFULFILLED</c> and pass through the request queue.
    /// </summary>
    public bool? ShouldRedemptionsSkipRequestQueue { get; init; }
}

/// <summary>Body of Create Custom Rewards. A channel can have at most 50 custom rewards, including disabled ones.</summary>
public sealed class CreateCustomRewardRequest : CustomRewardOptions
{
    /// <summary>The reward's title: 1 to 45 characters, unique (case-insensitive) among the broadcaster's custom rewards.</summary>
    public required string Title { get; init; }
    /// <summary>The price in Channel Points: 1 to 1,000,000,000.</summary>
    public required long Cost { get; init; }
}

/// <summary>Body of Update Custom Reward. Set only the fields to change.</summary>
public sealed class UpdateCustomRewardRequest : CustomRewardOptions
{
    /// <summary>The new title: 1 to 45 characters, unique (case-insensitive) among the broadcaster's custom rewards.</summary>
    public string? Title { get; init; }
    /// <summary>The new price in Channel Points: 1 to 1,000,000,000.</summary>
    public long? Cost { get; init; }
    /// <summary>Whether the reward is paused; viewers can't redeem a paused reward.</summary>
    public bool? IsPaused { get; init; }
}

/// <summary>Filters for Get Custom Reward.</summary>
public sealed class GetCustomRewardsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 50 reward IDs to filter by; empty returns all custom rewards of the channel.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>True returns only the rewards that this client ID created and may manage. Twitch defaults to false.</summary>
    public bool? OnlyManageableRewards { get; init; }
}

/// <summary>A custom Channel Points reward.</summary>
public sealed class CustomReward
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The reward's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The reward's title.</summary>
    public required string Title { get; init; }
    /// <summary>The text shown to the viewer when they redeem the reward and <see cref="IsUserInputRequired"/> is true.</summary>
    public string Prompt { get; init => field = value ?? ""; } = "";
    /// <summary>The price in Channel Points.</summary>
    public long Cost { get; init; }
    /// <summary>The broadcaster's own images; null when none were uploaded.</summary>
    public RewardImages? Image { get; init; }
    /// <summary>Twitch's default images for the reward.</summary>
    public required RewardImages DefaultImage { get; init; }
    /// <summary>The background color in hex format, for example <c>#00E5CB</c>.</summary>
    public required string BackgroundColor { get; init; }
    /// <summary>Whether the reward is enabled. Viewers don't see disabled rewards.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>Whether the viewer must enter text when redeeming the reward.</summary>
    public bool IsUserInputRequired { get; init; }
    /// <summary>The limit on redemptions per live stream.</summary>
    public RewardMaxPerStreamSetting MaxPerStreamSetting { get; init => field = value ?? new(); } = new();
    /// <summary>The limit on redemptions per user and live stream.</summary>
    public RewardMaxPerUserPerStreamSetting MaxPerUserPerStreamSetting { get; init => field = value ?? new(); } = new();
    /// <summary>The cooldown between redemptions.</summary>
    public RewardGlobalCooldownSetting GlobalCooldownSetting { get; init => field = value ?? new(); } = new();
    /// <summary>Whether the reward is paused; viewers can't redeem a paused reward.</summary>
    public bool IsPaused { get; init; }
    /// <summary>Whether the reward is in stock; viewers can't redeem a reward that is out of stock.</summary>
    public bool IsInStock { get; init; }
    /// <summary>
    /// Whether redemptions are set to <c>FULFILLED</c> immediately instead of passing through the request queue as <c>UNFULFILLED</c>.
    /// </summary>
    public bool ShouldRedemptionsSkipRequestQueue { get; init; }
    /// <summary>
    /// The redemptions during the current live stream, counted against <see cref="MaxPerStreamSetting"/>; null when the stream is offline or no such
    /// limit is enabled.
    /// </summary>
    public int? RedemptionsRedeemedCurrentStream { get; init; }
    /// <summary>When the cooldown ends; null when the reward is not cooling down.</summary>
    public DateTimeOffset? CooldownExpiresAt { get; init; }
}

/// <summary>Image URLs of a custom reward or custom Power-up in three sizes.</summary>
public sealed class RewardImages
{
    /// <summary>The URL of the small image.</summary>
    [JsonPropertyName("url_1x")]
    public required string Url1x { get; init; }
    /// <summary>The URL of the medium image.</summary>
    [JsonPropertyName("url_2x")]
    public required string Url2x { get; init; }
    /// <summary>The URL of the large image.</summary>
    [JsonPropertyName("url_4x")]
    public required string Url4x { get; init; }
}

/// <summary>The limit on redemptions per live stream.</summary>
public sealed class RewardMaxPerStreamSetting
{
    /// <summary>Whether the limit applies.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>The maximum number of redemptions per live stream.</summary>
    public long MaxPerStream { get; init; }
}

/// <summary>The limit on redemptions per user and live stream.</summary>
public sealed class RewardMaxPerUserPerStreamSetting
{
    /// <summary>Whether the limit applies.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>The maximum number of redemptions per user and live stream.</summary>
    public long MaxPerUserPerStream { get; init; }
}

/// <summary>The cooldown between redemptions.</summary>
public sealed class RewardGlobalCooldownSetting
{
    /// <summary>Whether the cooldown applies.</summary>
    public bool IsEnabled { get; init; }
    /// <summary>The cooldown in seconds.</summary>
    public long GlobalCooldownSeconds { get; init; }
}

/// <summary>Filters for Get Custom Reward Redemption. Only the client ID that created the reward can read its redemptions.</summary>
public sealed record GetCustomRewardRedemptionsRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The custom reward whose redemptions to get.</summary>
    public required string RewardId { get; init; }
    /// <summary><c>CANCELED</c>, <c>FULFILLED</c> or <c>UNFULFILLED</c> (case-sensitive). Required unless <see cref="Ids"/> is set.</summary>
    public string? Status { get; init; }
    /// <summary>Up to 50 redemption IDs to filter by.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary><c>OLDEST</c> (default) or <c>NEWEST</c> (case-sensitive).</summary>
    public string? Sort { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
    /// <summary>The page size: 1 to 50. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
}

/// <summary>Update Redemption Status. The broadcaster, reward and redemption IDs are sent as query parameters, the status as the body.</summary>
public sealed class UpdateRedemptionStatusRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    [JsonIgnore]
    public string BroadcasterId { get; init => field = value ?? ""; } = "";
    /// <summary>The custom reward the redemptions belong to.</summary>
    [JsonIgnore]
    public string RewardId { get; init => field = value ?? ""; } = "";
    /// <summary>The 1 to 50 redemptions to update. Only redemptions that are still <c>UNFULFILLED</c> can be updated.</summary>
    [JsonIgnore]
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary><c>FULFILLED</c>, or <c>CANCELED</c> to refund the viewer's Channel Points.</summary>
    public required string Status { get; init; }
}

/// <summary>A viewer's redemption of a custom Channel Points reward.</summary>
public sealed class CustomRewardRedemption
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The redemption's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The login name of the user who redeemed the reward.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The user ID of the user who redeemed the reward.</summary>
    public required string UserId { get; init; }
    /// <summary>The display name of the user who redeemed the reward.</summary>
    public required string UserName { get; init; }
    /// <summary>The text the viewer entered; empty when the reward asks for no input.</summary>
    public string UserInput { get; init => field = value ?? ""; } = "";
    /// <summary><c>CANCELED</c>, <c>FULFILLED</c> or <c>UNFULFILLED</c>.</summary>
    public required string Status { get; init; }
    /// <summary>When the reward was redeemed.</summary>
    public DateTimeOffset RedeemedAt { get; init; }
    /// <summary>The reward that was redeemed.</summary>
    public required RedeemedReward Reward { get; init; }
}

/// <summary>The custom reward a redemption belongs to.</summary>
public sealed class RedeemedReward
{
    /// <summary>The reward's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The reward's title.</summary>
    public required string Title { get; init; }
    /// <summary>The text shown to the viewer when the reward asks for input.</summary>
    public string Prompt { get; init => field = value ?? ""; } = "";
    /// <summary>The price in Channel Points.</summary>
    public long Cost { get; init; }
}
