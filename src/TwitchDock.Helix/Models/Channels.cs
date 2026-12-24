using System.Text.Json.Serialization;

namespace TwitchDock.Helix.Models;

/// <summary>Modify Channel Information. Null omits a field and keeps its current value; set at least one field.</summary>
public sealed class ModifyChannelInformationRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    [JsonIgnore]
    public string BroadcasterId { get; init => field = value ?? ""; } = "";
    /// <summary>The category to set. <c>"0"</c> or an empty string removes the category.</summary>
    public string? GameId { get; init; }
    /// <summary>The ISO 639-1 two-letter language code, for example <c>en</c>, or <c>other</c>.</summary>
    public string? BroadcasterLanguage { get; init; }
    /// <summary>The new stream title; it must not be empty.</summary>
    public string? Title { get; init; }
    /// <summary>The stream delay in seconds, at most 900. Only partners can set it.</summary>
    public int? Delay { get; init; }
    /// <summary>
    /// The channel's tags: at most 10 with 25 characters each, without spaces or special characters. An empty list removes all tags.
    /// </summary>
    public IReadOnlyList<string>? Tags { get; init; }
    /// <summary>The content classification labels to switch on or off.</summary>
    public IReadOnlyList<ChannelContentClassificationLabel>? ContentClassificationLabels { get; init; }
    /// <summary>Whether the channel has branded content.</summary>
    public bool? IsBrandedContent { get; init; }
}

/// <summary>Switches one content classification label of a channel on or off.</summary>
public sealed class ChannelContentClassificationLabel
{
    /// <summary>The label's ID, for example <c>Gambling</c> or <c>DrugsIntoxication</c>. Get Content Classification Labels lists them.</summary>
    public required string Id { get; init; }
    /// <summary>True applies the label, false removes it.</summary>
    public required bool IsEnabled { get; init; }
}

/// <summary>A user with editor permissions for a channel.</summary>
public sealed class ChannelEditor
{
    /// <summary>The editor's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The editor's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>When the user became an editor.</summary>
    public DateTimeOffset CreatedAt { get; init; }
}

/// <summary>Filters for Get Followed Channels.</summary>
public sealed record GetFollowedChannelsRequest
{
    /// <summary>The user whose followed channels to get; must match the token's user.</summary>
    public required string UserId { get; init; }
    /// <summary>Checks whether the user follows this broadcaster; null returns all followed channels.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A channel the user follows.</summary>
public sealed class FollowedChannel
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>When the user started following the broadcaster.</summary>
    public DateTimeOffset FollowedAt { get; init; }
}

/// <summary>Filters for Get Channel Followers.</summary>
public sealed record GetChannelFollowersRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Checks whether this user follows the broadcaster; null returns all followers.</summary>
    public string? UserId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A user who follows the broadcaster.</summary>
public sealed class ChannelFollower
{
    /// <summary>The follower's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The follower's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The follower's display name.</summary>
    public required string UserName { get; init; }
    /// <summary>When the user started following the broadcaster.</summary>
    public DateTimeOffset FollowedAt { get; init; }
}

/// <summary>A channel's current settings: title, category, language, tags and labels.</summary>
public sealed class ChannelInformation
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster's login name.</summary>
    public required string BroadcasterLogin { get; init; }
    /// <summary>The broadcaster's display name.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The ISO 639-1 two-letter code of the broadcaster's preferred language, or <c>other</c>.</summary>
    public string BroadcasterLanguage { get; init => field = value ?? ""; } = "";
    /// <summary>The category the broadcaster is playing or last played; empty when there is none.</summary>
    public string GameId { get; init => field = value ?? ""; } = "";
    /// <summary>The name of the category; empty when there is none.</summary>
    public string GameName { get; init => field = value ?? ""; } = "";
    /// <summary>The title of the current or last stream; empty when the broadcaster has never streamed.</summary>
    public string Title { get; init => field = value ?? ""; } = "";
    /// <summary>The stream delay in seconds. Zero unless a partner requests their own channel with a user token.</summary>
    public uint Delay { get; init; }
    /// <summary>The tags applied to the channel.</summary>
    public IReadOnlyList<string> Tags { get; init => field = value ?? []; } = [];
    /// <summary>The IDs of the content classification labels applied to the channel.</summary>
    public IReadOnlyList<string> ContentClassificationLabels { get; init => field = value ?? []; } = [];
    /// <summary>Whether the channel has branded content.</summary>
    public bool IsBrandedContent { get; init; }
}
