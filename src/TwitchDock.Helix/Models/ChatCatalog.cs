using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Filters for Get Chatters.</summary>
public sealed record GetChattersRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>The broadcaster or one of their moderators; must match the token user.</summary>
    public required string ModeratorId { get; init; }
    /// <summary>Page size between 1 and 1000. Twitch defaults to 100.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A user connected to a broadcaster's chat.</summary>
public sealed class Chatter
{
    /// <summary>The chatter's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The chatter's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The chatter's display name.</summary>
    public required string UserName { get; init; }
}

/// <summary>Static light-theme emote images. Twitch recommends building URLs from the response template instead.</summary>
public sealed class EmoteImages
{
    /// <summary>The URL of the small version (28 x 28 pixels).</summary>
    [JsonPropertyName("url_1x")]
    public required string Url1x { get; init; }
    /// <summary>The URL of the medium version (56 x 56 pixels).</summary>
    [JsonPropertyName("url_2x")]
    public required string Url2x { get; init; }
    /// <summary>The URL of the large version (112 x 112 pixels).</summary>
    [JsonPropertyName("url_4x")]
    public required string Url4x { get; init; }
}

/// <summary>Emote list with the CDN URL template that applies to every emote in it.</summary>
public sealed class ChatEmotesResponse<TEmote>
{
    /// <summary>The emotes.</summary>
    public IReadOnlyList<TEmote> Data { get; init => field = value ?? []; } = [];
    /// <summary>Replace {{id}}, {{format}}, {{theme_mode}} and {{scale}} to build a CDN URL.</summary>
    public required string Template { get; init; }
}

/// <summary>A custom emote of a broadcaster.</summary>
public sealed class ChannelEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote's name: the text viewers type in chat to show it.</summary>
    public required string Name { get; init; }
    /// <summary>Static light-theme images of the emote.</summary>
    public required EmoteImages Images { get; init; }
    /// <summary>Subscriber tier for subscriptions emotes; otherwise an empty string.</summary>
    public string Tier { get; init => field = value ?? ""; } = "";
    /// <summary>bitstier, follower or subscriptions.</summary>
    public required string EmoteType { get; init; }
    /// <summary>The emote set the emote belongs to.</summary>
    public required string EmoteSetId { get; init; }
    /// <summary>animated and/or static.</summary>
    public IReadOnlyList<string> Format { get; init => field = value ?? []; } = [];
    /// <summary>1.0, 2.0 and/or 3.0.</summary>
    public IReadOnlyList<string> Scale { get; init => field = value ?? []; } = [];
    /// <summary>dark and/or light.</summary>
    public IReadOnlyList<string> ThemeMode { get; init => field = value ?? []; } = [];
}

/// <summary>A Twitch emote that everyone can use in every chat.</summary>
public sealed class GlobalEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote's name: the text viewers type in chat to show it.</summary>
    public required string Name { get; init; }
    /// <summary>Static light-theme images of the emote.</summary>
    public required EmoteImages Images { get; init; }
    /// <summary>The available formats: <c>static</c> and/or <c>animated</c>.</summary>
    public IReadOnlyList<string> Format { get; init => field = value ?? []; } = [];
    /// <summary>The available sizes: <c>1.0</c> (28 px), <c>2.0</c> (56 px) and/or <c>3.0</c> (112 px).</summary>
    public IReadOnlyList<string> Scale { get; init => field = value ?? []; } = [];
    /// <summary>The available background themes: <c>dark</c> and/or <c>light</c>.</summary>
    public IReadOnlyList<string> ThemeMode { get; init => field = value ?? []; } = [];
}

/// <summary>An emote of a requested emote set.</summary>
public sealed class EmoteSetEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The emote's name: the text viewers type in chat to show it.</summary>
    public required string Name { get; init; }
    /// <summary>Static light-theme images of the emote.</summary>
    public required EmoteImages Images { get; init; }
    /// <summary>The kind of emote, for example <c>bitstier</c>, <c>follower</c> or <c>subscriptions</c>.</summary>
    public required string EmoteType { get; init; }
    /// <summary>The emote set the emote belongs to.</summary>
    public required string EmoteSetId { get; init; }
    /// <summary>The user ID of the broadcaster who owns the emote.</summary>
    public required string OwnerId { get; init; }
    /// <summary>The available formats: <c>static</c> and/or <c>animated</c>.</summary>
    public IReadOnlyList<string> Format { get; init => field = value ?? []; } = [];
    /// <summary>The available sizes: <c>1.0</c> (28 px), <c>2.0</c> (56 px) and/or <c>3.0</c> (112 px).</summary>
    public IReadOnlyList<string> Scale { get; init => field = value ?? []; } = [];
    /// <summary>The available background themes: <c>dark</c> and/or <c>light</c>.</summary>
    public IReadOnlyList<string> ThemeMode { get; init => field = value ?? []; } = [];
}

/// <summary>Filters for Get User Emotes.</summary>
public sealed record GetUserEmotesRequest
{
    /// <summary>Must match the token user.</summary>
    public required string UserId { get; init; }
    /// <summary>Guarantees that this broadcaster's follower emotes are included.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>One page of the emotes a user can use, with the CDN URL template that applies to every emote.</summary>
public sealed class UserEmotesResponse
{
    /// <summary>The emotes on this page.</summary>
    public IReadOnlyList<UserEmote> Data { get; init => field = value ?? []; } = [];
    /// <summary>Replace {{id}}, {{format}}, {{theme_mode}} and {{scale}} to build a CDN URL.</summary>
    public required string Template { get; init; }
    /// <summary>The cursor of the next page; null or without a cursor on the last page.</summary>
    public Pagination? Pagination { get; init; }
}

/// <summary>An emote the user can use.</summary>
public sealed class UserEmote
{
    /// <summary>The emote's ID.</summary>
    public required string Id { get; init; }
    /// <summary>Case-sensitive emote name.</summary>
    public required string Name { get; init; }
    /// <summary>Evolving discriminator such as none, bitstier, follower, subscriptions, channelpoints, rewards, hypetrain, prime, turbo, smilies, globals, owl2019, twofactor or limitedtime.</summary>
    public required string EmoteType { get; init; }
    /// <summary>Empty when the emote does not belong to a set.</summary>
    public string EmoteSetId { get; init => field = value ?? ""; } = "";
    /// <summary>Empty when the emote has no owner.</summary>
    public string OwnerId { get; init => field = value ?? ""; } = "";
    /// <summary>The available formats: <c>static</c> and/or <c>animated</c>.</summary>
    public IReadOnlyList<string> Format { get; init => field = value ?? []; } = [];
    /// <summary>The available sizes: <c>1.0</c> (28 px), <c>2.0</c> (56 px) and/or <c>3.0</c> (112 px).</summary>
    public IReadOnlyList<string> Scale { get; init => field = value ?? []; } = [];
    /// <summary>The available background themes: <c>dark</c> and/or <c>light</c>.</summary>
    public IReadOnlyList<string> ThemeMode { get; init => field = value ?? []; } = [];
}

/// <summary>A set of chat badges, for example <c>bits</c> or <c>subscriber</c>.</summary>
public sealed class ChatBadgeSet
{
    /// <summary>The set's ID, for example <c>bits</c> or <c>subscriber</c>.</summary>
    public required string SetId { get; init; }
    /// <summary>The badges in the set.</summary>
    public IReadOnlyList<ChatBadgeVersion> Versions { get; init => field = value ?? []; } = [];
}

/// <summary>One badge of a badge set.</summary>
public sealed class ChatBadgeVersion
{
    /// <summary>The badge's ID within its set. Its meaning depends on the set; for Bits it is the tier.</summary>
    public required string Id { get; init; }
    /// <summary>The URL of the small version (18 x 18 pixels).</summary>
    [JsonPropertyName("image_url_1x")]
    public required string ImageUrl1x { get; init; }
    /// <summary>The URL of the medium version (36 x 36 pixels).</summary>
    [JsonPropertyName("image_url_2x")]
    public required string ImageUrl2x { get; init; }
    /// <summary>The URL of the large version (72 x 72 pixels).</summary>
    [JsonPropertyName("image_url_4x")]
    public required string ImageUrl4x { get; init; }
    /// <summary>The badge's title.</summary>
    public required string Title { get; init; }
    /// <summary>The badge's description.</summary>
    public required string Description { get; init; }
    /// <summary>Null when the badge has no click action.</summary>
    public string? ClickAction { get; init; }
    /// <summary>Null when the badge has no click URL.</summary>
    public string? ClickUrl { get; init; }
}
