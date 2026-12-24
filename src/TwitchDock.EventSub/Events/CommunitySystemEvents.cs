using System.ComponentModel;
using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.EventSub.Events;

/// <summary>A charity amount in the currency's minor unit; the major-unit amount is <c>Value / 10^DecimalPlaces</c>.</summary>
public sealed class CharityCampaignAmount
{
    /// <summary>Amount in minor units (for example cents). Use <see cref="DecimalPlaces"/> to convert without floating-point rounding.</summary>
    public long Value { get; init; }
    /// <summary>The number of decimal places of the currency, for example 2 for USD.</summary>
    public int DecimalPlaces { get; init; }
    /// <summary>ISO-4217 three-letter currency code.</summary>
    public required string Currency { get; init; }
}

/// <summary>channel.charity_campaign.donate v1.</summary>
public sealed class ChannelCharityCampaignDonateEvent
{
    /// <summary>Donation ID, unique across campaigns.</summary>
    public required string Id { get; init; }
    /// <summary>The campaign the donation belongs to.</summary>
    public required string CampaignId { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The donor's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The donor's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The donor's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>The charity's name.</summary>
    public required string CharityName { get; init; }
    /// <summary>A description of the charity.</summary>
    public required string CharityDescription { get; init; }
    /// <summary>URL of the charity's 100x100 PNG logo.</summary>
    public required string CharityLogo { get; init; }
    /// <summary>The URL of the charity's website.</summary>
    public required string CharityWebsite { get; init; }
    /// <summary>The donated amount.</summary>
    public required CharityCampaignAmount Amount { get; init; }
}

/// <summary>channel.charity_campaign.start v1. May arrive after a progress event.</summary>
public sealed class ChannelCharityCampaignStartEvent
{
    /// <summary>Campaign ID.</summary>
    public required string Id { get; init; }
    // Twitch documented broadcaster_id/login/name here until November 2026 and broadcaster_user_* since; both are read.
    /// <summary>The broadcaster's user ID.</summary>
    public string BroadcasterId { get; init => field = value ?? field; } = "";
    /// <summary>The broadcaster's login name.</summary>
    public string BroadcasterLogin { get; init => field = value ?? field; } = "";
    /// <summary>The broadcaster's display name.</summary>
    public string BroadcasterName { get; init => field = value ?? field; } = "";
    /// <summary>Fills <see cref="BroadcasterId"/> from the broadcaster_user_id spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_id"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserIdAlias { get => null; init { if (value is not null && BroadcasterId.Length == 0) BroadcasterId = value; } }
    /// <summary>Fills <see cref="BroadcasterLogin"/> from the broadcaster_user_login spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_login"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserLoginAlias { get => null; init { if (value is not null && BroadcasterLogin.Length == 0) BroadcasterLogin = value; } }
    /// <summary>Fills <see cref="BroadcasterName"/> from the broadcaster_user_name spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_name"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserNameAlias { get => null; init { if (value is not null && BroadcasterName.Length == 0) BroadcasterName = value; } }
    /// <summary>The charity's name.</summary>
    public required string CharityName { get; init; }
    /// <summary>A description of the charity.</summary>
    public required string CharityDescription { get; init; }
    /// <summary>The URL of the charity's 100 x 100 pixel PNG logo.</summary>
    public required string CharityLogo { get; init; }
    /// <summary>The URL of the charity's website.</summary>
    public required string CharityWebsite { get; init; }
    /// <summary>The donations the campaign has received so far.</summary>
    public required CharityCampaignAmount CurrentAmount { get; init; }
    /// <summary>The campaign's fundraising goal.</summary>
    public required CharityCampaignAmount TargetAmount { get; init; }
    /// <summary>When the campaign started.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>channel.charity_campaign.progress v1. Sent for donations and target changes; may arrive before the start event.</summary>
public sealed class ChannelCharityCampaignProgressEvent
{
    /// <summary>Campaign ID.</summary>
    public required string Id { get; init; }
    // Twitch documented broadcaster_id/login/name here until November 2026 and broadcaster_user_* since; both are read.
    /// <summary>The broadcaster's user ID.</summary>
    public string BroadcasterId { get; init => field = value ?? field; } = "";
    /// <summary>The broadcaster's login name.</summary>
    public string BroadcasterLogin { get; init => field = value ?? field; } = "";
    /// <summary>The broadcaster's display name.</summary>
    public string BroadcasterName { get; init => field = value ?? field; } = "";
    /// <summary>Fills <see cref="BroadcasterId"/> from the broadcaster_user_id spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_id"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserIdAlias { get => null; init { if (value is not null && BroadcasterId.Length == 0) BroadcasterId = value; } }
    /// <summary>Fills <see cref="BroadcasterLogin"/> from the broadcaster_user_login spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_login"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserLoginAlias { get => null; init { if (value is not null && BroadcasterLogin.Length == 0) BroadcasterLogin = value; } }
    /// <summary>Fills <see cref="BroadcasterName"/> from the broadcaster_user_name spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_name"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserNameAlias { get => null; init { if (value is not null && BroadcasterName.Length == 0) BroadcasterName = value; } }
    /// <summary>The charity's name.</summary>
    public required string CharityName { get; init; }
    /// <summary>A description of the charity.</summary>
    public required string CharityDescription { get; init; }
    /// <summary>The URL of the charity's 100 x 100 pixel PNG logo.</summary>
    public required string CharityLogo { get; init; }
    /// <summary>The URL of the charity's website.</summary>
    public required string CharityWebsite { get; init; }
    /// <summary>The donations the campaign has received so far.</summary>
    public required CharityCampaignAmount CurrentAmount { get; init; }
    /// <summary>The campaign's fundraising goal.</summary>
    public required CharityCampaignAmount TargetAmount { get; init; }
}

/// <summary>channel.charity_campaign.stop v1.</summary>
public sealed class ChannelCharityCampaignStopEvent
{
    /// <summary>Campaign ID.</summary>
    public required string Id { get; init; }
    // Twitch documented broadcaster_id/login/name here until November 2026 and broadcaster_user_* since; both are read.
    /// <summary>The broadcaster's user ID.</summary>
    public string BroadcasterId { get; init => field = value ?? field; } = "";
    /// <summary>The broadcaster's login name.</summary>
    public string BroadcasterLogin { get; init => field = value ?? field; } = "";
    /// <summary>The broadcaster's display name.</summary>
    public string BroadcasterName { get; init => field = value ?? field; } = "";
    /// <summary>Fills <see cref="BroadcasterId"/> from the broadcaster_user_id spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_id"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserIdAlias { get => null; init { if (value is not null && BroadcasterId.Length == 0) BroadcasterId = value; } }
    /// <summary>Fills <see cref="BroadcasterLogin"/> from the broadcaster_user_login spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_login"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserLoginAlias { get => null; init { if (value is not null && BroadcasterLogin.Length == 0) BroadcasterLogin = value; } }
    /// <summary>Fills <see cref="BroadcasterName"/> from the broadcaster_user_name spelling; always reads null.</summary>
    [JsonPropertyName("broadcaster_user_name"), EditorBrowsable(EditorBrowsableState.Never)]
    public string? BroadcasterUserNameAlias { get => null; init { if (value is not null && BroadcasterName.Length == 0) BroadcasterName = value; } }
    /// <summary>The charity's name.</summary>
    public required string CharityName { get; init; }
    /// <summary>A description of the charity.</summary>
    public required string CharityDescription { get; init; }
    /// <summary>The URL of the charity's 100 x 100 pixel PNG logo.</summary>
    public required string CharityLogo { get; init; }
    /// <summary>The URL of the charity's website.</summary>
    public required string CharityWebsite { get; init; }
    /// <summary>Final amount raised.</summary>
    public required CharityCampaignAmount CurrentAmount { get; init; }
    /// <summary>The campaign's fundraising goal.</summary>
    public required CharityCampaignAmount TargetAmount { get; init; }
    /// <summary>When the campaign stopped.</summary>
    public DateTimeOffset StoppedAt { get; init; }
}

/// <summary>channel.goal.begin v1. May arrive after progress events.</summary>
public sealed class ChannelGoalBeginEvent
{
    /// <summary>The goal's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>follow, subscription, subscription_count, new_subscription, new_subscription_count, new_bit or new_cheerer; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>Goal description (at most 40 characters); empty when none was specified.</summary>
    public required string Description { get; init; }
    /// <summary>The current value. What it counts depends on <see cref="Type"/>.</summary>
    public long CurrentAmount { get; init; }
    /// <summary>The value to reach.</summary>
    public long TargetAmount { get; init; }
    /// <summary>When the goal was created.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>channel.goal.progress v1. Progress can be negative, for example when users unfollow.</summary>
public sealed class ChannelGoalProgressEvent
{
    /// <summary>The goal's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>follow, subscription, subscription_count, new_subscription, new_subscription_count, new_bit or new_cheerer; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>The goal's description; empty when none was specified.</summary>
    public required string Description { get; init; }
    /// <summary>The current value. What it counts depends on <see cref="Type"/>.</summary>
    public long CurrentAmount { get; init; }
    /// <summary>The value to reach.</summary>
    public long TargetAmount { get; init; }
    /// <summary>When the goal was created.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>channel.goal.end v1. Only this goal event carries <see cref="IsAchieved"/> and <see cref="EndedAt"/>.</summary>
public sealed class ChannelGoalEndEvent
{
    /// <summary>The goal's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>follow, subscription, subscription_count, new_subscription, new_subscription_count, new_bit or new_cheerer; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>The goal's description; empty when none was specified.</summary>
    public required string Description { get; init; }
    /// <summary>Whether the goal was achieved.</summary>
    public bool IsAchieved { get; init; }
    /// <summary>The current value. What it counts depends on <see cref="Type"/>.</summary>
    public long CurrentAmount { get; init; }
    /// <summary>The value to reach.</summary>
    public long TargetAmount { get; init; }
    /// <summary>When the goal was created.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the goal ended.</summary>
    public DateTimeOffset EndedAt { get; init; }
}

/// <summary>A top Hype Train contributor in a channel.hype_train.* v2 event.</summary>
public sealed class HypeTrainEventContribution
{
    /// <summary>The contributor's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The contributor's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The contributor's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>bits, subscription or other; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>Bits used, or 500/1000/2500 for tier 1/2/3 subscriptions.</summary>
    public long Total { get; init; }
}

/// <summary>A broadcaster participating in a shared Hype Train.</summary>
public sealed class HypeTrainEventParticipant
{
    /// <summary>The participating broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The participating broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The participating broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
}

/// <summary>channel.hype_train.begin v2.</summary>
public sealed class ChannelHypeTrainBeginEvent
{
    /// <summary>The Hype Train's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>All points contributed to the Hype Train.</summary>
    public long Total { get; init; }
    /// <summary>Points contributed at the current level.</summary>
    public long Progress { get; init; }
    /// <summary>Points required to reach the next level.</summary>
    public long Goal { get; init; }
    /// <summary>The contributors with the most points.</summary>
    public IReadOnlyList<HypeTrainEventContribution> TopContributions { get; init => field = value ?? []; } = [];
    /// <summary>The current level.</summary>
    public int Level { get; init; }
    /// <summary>All-time high level for this type of Hype Train on this channel.</summary>
    public int AllTimeHighLevel { get; init; }
    /// <summary>All-time high total for this type of Hype Train on this channel.</summary>
    public long AllTimeHighTotal { get; init; }
    /// <summary>Broadcasters in a shared Hype Train; null when the train is not shared.</summary>
    public IReadOnlyList<HypeTrainEventParticipant>? SharedTrainParticipants { get; init; }
    /// <summary>When the Hype Train started.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the Hype Train expires. Reaching a new level extends it.</summary>
    public DateTimeOffset ExpiresAt { get; init; }
    /// <summary>treasure, golden_kappa, mythic or regular; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>Whether several channels share the Hype Train.</summary>
    public bool IsSharedTrain { get; init; }
}

/// <summary>channel.hype_train.progress v2. May arrive before the begin event.</summary>
public sealed class ChannelHypeTrainProgressEvent
{
    /// <summary>The Hype Train's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>All points contributed to the Hype Train.</summary>
    public long Total { get; init; }
    /// <summary>Points contributed at the current level.</summary>
    public long Progress { get; init; }
    /// <summary>Points required to reach the next level.</summary>
    public long Goal { get; init; }
    /// <summary>The contributors with the most points.</summary>
    public IReadOnlyList<HypeTrainEventContribution> TopContributions { get; init => field = value ?? []; } = [];
    /// <summary>The current level.</summary>
    public int Level { get; init; }
    /// <summary>Broadcasters in a shared Hype Train; null when the train is not shared.</summary>
    public IReadOnlyList<HypeTrainEventParticipant>? SharedTrainParticipants { get; init; }
    /// <summary>When the Hype Train started.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the Hype Train expires. Reaching a new level extends it.</summary>
    public DateTimeOffset ExpiresAt { get; init; }
    /// <summary>treasure, golden_kappa, mythic or regular; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>Whether several channels share the Hype Train.</summary>
    public bool IsSharedTrain { get; init; }
}

/// <summary>channel.hype_train.end v2.</summary>
public sealed class ChannelHypeTrainEndEvent
{
    /// <summary>The Hype Train's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>All points contributed to the Hype Train.</summary>
    public long Total { get; init; }
    /// <summary>The contributors with the most points.</summary>
    public IReadOnlyList<HypeTrainEventContribution> TopContributions { get; init => field = value ?? []; } = [];
    /// <summary>The level the Hype Train ended at.</summary>
    public int Level { get; init; }
    /// <summary>Broadcasters in a shared Hype Train; null when the train is not shared.</summary>
    public IReadOnlyList<HypeTrainEventParticipant>? SharedTrainParticipants { get; init; }
    /// <summary>When the Hype Train started.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the Hype Train ended.</summary>
    public DateTimeOffset EndedAt { get; init; }
    /// <summary>When the next Hype Train can start.</summary>
    public DateTimeOffset CooldownEndsAt { get; init; }
    /// <summary>treasure, golden_kappa, mythic or regular; kept as a string to tolerate new values.</summary>
    public required string Type { get; init; }
    /// <summary>Whether several channels share the Hype Train.</summary>
    public bool IsSharedTrain { get; init; }
}

/// <summary>user.authorization.grant v1.</summary>
public sealed class UserAuthorizationGrantEvent
{
    /// <summary>The client ID of the application.</summary>
    public required string ClientId { get; init; }
    /// <summary>The user ID of the user who authorized the application.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who authorized the application.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who authorized the application.</summary>
    public required string UserName { get; init; }
}

/// <summary>user.authorization.revoke v1. Use it to honor data-deletion requirements such as GDPR, LGPD or CCPA.</summary>
public sealed class UserAuthorizationRevokeEvent
{
    /// <summary>The client ID of the application.</summary>
    public required string ClientId { get; init; }
    /// <summary>The user ID of the user who revoked the authorization.</summary>
    public required string UserId { get; init; }
    /// <summary>Null when the user no longer exists.</summary>
    public string? UserLogin { get; init; }
    /// <summary>Null when the user no longer exists.</summary>
    public string? UserName { get; init; }
}

/// <summary>user.update v1.</summary>
public sealed class UserUpdateEvent
{
    /// <summary>The updated user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The updated user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The updated user's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>Only populated when the user granted user:read:email to your client; otherwise empty (or absent).</summary>
    public string? Email { get; init; }
    /// <summary>Whether Twitch verified the email address. Ignore it when <see cref="Email"/> is empty.</summary>
    public bool EmailVerified { get; init; }
    /// <summary>The user's channel description.</summary>
    public required string Description { get; init; }
}

/// <summary>The whisper body of a user.whisper.message event.</summary>
public sealed class UserWhisperMessageContent
{
    /// <summary>The whisper's text.</summary>
    public required string Text { get; init; }
}

/// <summary>user.whisper.message v1.</summary>
public sealed class UserWhisperMessageEvent
{
    /// <summary>The sender's user ID.</summary>
    public required string FromUserId { get; init; }
    /// <summary>The sender's display name.</summary>
    public required string FromUserName { get; init; }
    /// <summary>The sender's login name.</summary>
    public required string FromUserLogin { get; init; }
    /// <summary>The recipient's user ID.</summary>
    public required string ToUserId { get; init; }
    /// <summary>The recipient's display name.</summary>
    public required string ToUserName { get; init; }
    /// <summary>The recipient's login name.</summary>
    public required string ToUserLogin { get; init; }
    /// <summary>The whisper's ID.</summary>
    public required string WhisperId { get; init; }
    /// <summary>The whisper's content.</summary>
    public required UserWhisperMessageContent Whisper { get; init; }
}

/// <summary>The disabled transport of a conduit.shard.disabled event.</summary>
public sealed class ConduitShardDisabledTransport
{
    /// <summary>websocket or webhook.</summary>
    public required string Method { get; init; }
    /// <summary>Webhook callback URL; null for WebSocket shards.</summary>
    public string? Callback { get; init; }
    /// <summary>WebSocket session ID; null for webhook shards.</summary>
    public string? SessionId { get; init; }
    /// <summary>When the WebSocket session connected; null for webhook shards.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? ConnectedAt { get; init; }
    /// <summary>When the WebSocket session disconnected; null for webhook shards.</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? DisconnectedAt { get; init; }
}

/// <summary>conduit.shard.disabled v1.</summary>
public sealed class ConduitShardDisabledEvent
{
    /// <summary>The conduit's ID.</summary>
    public required string ConduitId { get; init; }
    /// <summary>The ID of the disabled shard.</summary>
    public required string ShardId { get; init; }
    /// <summary>The transport's new status, for example websocket_disconnected; kept as a string to tolerate new values.</summary>
    public required string Status { get; init; }
    /// <summary>The transport of the disabled shard.</summary>
    public required ConduitShardDisabledTransport Transport { get; init; }
}

/// <summary>One entitlement in a batched drop.entitlement.grant v1 notification.</summary>
public sealed class DropEntitlementGrantEvent
{
    /// <summary>Individual event ID assigned by EventSub; use it to de-duplicate events.</summary>
    public required string Id { get; init; }
    /// <summary>The granted entitlement.</summary>
    public required DropEntitlementGrantData Data { get; init; }
}

/// <summary>The entitlement granted by a Drop.</summary>
public sealed class DropEntitlementGrantData
{
    /// <summary>The organization that owns the game that has Drops enabled.</summary>
    public required string OrganizationId { get; init; }
    /// <summary>Category (game) being played when the benefit was entitled.</summary>
    public required string CategoryId { get; init; }
    /// <summary>The name of the category (game).</summary>
    public required string CategoryName { get; init; }
    /// <summary>The Drops campaign's ID.</summary>
    public required string CampaignId { get; init; }
    /// <summary>The user ID of the user who received the Drop.</summary>
    public required string UserId { get; init; }
    /// <summary>The display name of the user who received the Drop.</summary>
    public required string UserName { get; init; }
    /// <summary>The login name of the user who received the Drop.</summary>
    public required string UserLogin { get; init; }
    /// <summary>Unique entitlement ID; use it to de-duplicate entitlements.</summary>
    public required string EntitlementId { get; init; }
    /// <summary>The ID of the benefit (reward).</summary>
    public required string BenefitId { get; init; }
    /// <summary>When the entitlement was granted.</summary>
    public DateTimeOffset CreatedAt { get; init; }
}

/// <summary>The product of an Extension Bits transaction.</summary>
public sealed class ExtensionBitsTransactionProduct
{
    /// <summary>The product's name.</summary>
    public required string Name { get; init; }
    /// <summary>Bits involved in the transaction; 0 when <see cref="InDevelopment"/> is true.</summary>
    public int Bits { get; init; }
    /// <summary>The product's SKU.</summary>
    public required string Sku { get; init; }
    /// <summary>Whether the product is in development; such a purchase costs no Bits.</summary>
    public bool InDevelopment { get; init; }
}

/// <summary>extension.bits_transaction.create v1.</summary>
public sealed class ExtensionBitsTransactionCreateEvent
{
    /// <summary>Transaction ID.</summary>
    public required string Id { get; init; }
    /// <summary>The extension's client ID.</summary>
    public required string ExtensionClientId { get; init; }
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The user ID of the user who bought the product.</summary>
    public required string UserId { get; init; }
    /// <summary>The login name of the user who bought the product.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The display name of the user who bought the product.</summary>
    public required string UserName { get; init; }
    /// <summary>The product that was bought.</summary>
    public required ExtensionBitsTransactionProduct Product { get; init; }
}

/// <summary>channel.guest_star_session.begin beta.</summary>
public sealed class ChannelGuestStarSessionBeginEvent
{
    /// <summary>The user ID of the broadcaster hosting the session.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The display name of the broadcaster hosting the session.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The login name of the broadcaster hosting the session.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>Shown in Twitch's notification example but not in the field table; null when absent.</summary>
    public string? ModeratorUserId { get; init; }
    /// <summary>The display name of the moderator (null when absent).</summary>
    public string? ModeratorUserName { get; init; }
    /// <summary>The login name of the moderator (null when absent).</summary>
    public string? ModeratorUserLogin { get; init; }
    /// <summary>The Guest Star session's ID.</summary>
    public required string SessionId { get; init; }
    /// <summary>When the session began.</summary>
    public DateTimeOffset StartedAt { get; init; }
}

/// <summary>channel.guest_star_session.end beta.</summary>
public sealed class ChannelGuestStarSessionEndEvent
{
    /// <summary>The user ID of the broadcaster hosting the session.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The display name of the broadcaster hosting the session.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The login name of the broadcaster hosting the session.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>Shown in Twitch's notification example but not in the field table; null when absent.</summary>
    public string? ModeratorUserId { get; init; }
    /// <summary>The display name of the moderator (null when absent).</summary>
    public string? ModeratorUserName { get; init; }
    /// <summary>The login name of the moderator (null when absent).</summary>
    public string? ModeratorUserLogin { get; init; }
    /// <summary>The Guest Star session's ID.</summary>
    public required string SessionId { get; init; }
    /// <summary>When the session began.</summary>
    public DateTimeOffset StartedAt { get; init; }
    /// <summary>When the session ended.</summary>
    public DateTimeOffset EndedAt { get; init; }
    /// <summary>Host channel; documented in the field table but missing from Twitch's example, so null when absent.</summary>
    public string? HostUserId { get; init; }
    /// <summary>The display name of the host channel (null when absent).</summary>
    public string? HostUserName { get; init; }
    /// <summary>The login name of the host channel (null when absent).</summary>
    public string? HostUserLogin { get; init; }
}

/// <summary>channel.guest_star_guest.update beta.</summary>
public sealed class ChannelGuestStarGuestUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>The Guest Star session's ID.</summary>
    public required string SessionId { get; init; }
    /// <summary>Moderator (possibly the host) who updated the guest; null when the guest made the update.</summary>
    public string? ModeratorUserId { get; init; }
    /// <summary>The display name of the moderator who updated the guest (null when the guest made the update).</summary>
    public string? ModeratorUserName { get; init; }
    /// <summary>The login name of the moderator who updated the guest (null when the guest made the update).</summary>
    public string? ModeratorUserLogin { get; init; }
    /// <summary>Null when the slot is now empty.</summary>
    public string? GuestUserId { get; init; }
    /// <summary>The display name of the guest (null when the slot is now empty).</summary>
    public string? GuestUserName { get; init; }
    /// <summary>The login name of the guest (null when the slot is now empty).</summary>
    public string? GuestUserLogin { get; init; }
    /// <summary>Null while the guest is invited, removed, ready or accepted.</summary>
    public string? SlotId { get; init; }
    /// <summary>invited, accepted, ready, backstage, live or removed; null when the slot is now empty.</summary>
    public string? State { get; init; }
    /// <summary>Host channel; documented in the field table but missing from Twitch's example, so null when absent.</summary>
    public string? HostUserId { get; init; }
    /// <summary>The display name of the host channel (null when absent).</summary>
    public string? HostUserName { get; init; }
    /// <summary>The login name of the host channel (null when absent).</summary>
    public string? HostUserLogin { get; init; }
    /// <summary>Null when the guest is not slotted.</summary>
    public bool? HostVideoEnabled { get; init; }
    /// <summary>Null when the guest is not slotted.</summary>
    public bool? HostAudioEnabled { get; init; }
    /// <summary>Slot audio level from 0 to 100; null when the guest is not slotted.</summary>
    public int? HostVolume { get; init; }
}

/// <summary>channel.guest_star_settings.update beta.</summary>
public sealed class ChannelGuestStarSettingsUpdateEvent
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterUserId { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterUserName { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterUserLogin { get; init; }
    /// <summary>Whether Guest Star moderators may control whether an assigned guest is live.</summary>
    public bool IsModeratorSendLiveEnabled { get; init; }
    /// <summary>The number of slots the host can add to a call.</summary>
    public int SlotCount { get; init; }
    /// <summary>Whether browser sources subscribed to this channel's sessions output audio.</summary>
    public bool IsBrowserSourceAudioEnabled { get; init; }
    /// <summary>tiled, screenshare, horizontal_top, horizontal_bottom, vertical_left or vertical_right; kept as a string to tolerate new values.</summary>
    public required string GroupLayout { get; init; }
}
