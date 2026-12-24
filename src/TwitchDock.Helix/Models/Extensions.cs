using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Case-sensitive configuration segment names.</summary>
public static class ExtensionConfigurationSegmentTypes
{
    /// <summary>The configuration of one channel, writable by the broadcaster and the extension.</summary>
    public const string Broadcaster = "broadcaster";
    /// <summary>The configuration of one channel, writable only by the extension.</summary>
    public const string Developer = "developer";
    /// <summary>The configuration shared by all channels, writable only by the extension.</summary>
    public const string Global = "global";
}

/// <summary>Filters for Get Extension Configuration Segment.</summary>
public sealed class GetExtensionConfigurationSegmentsRequest
{
    /// <summary>The extension whose configuration to get.</summary>
    public required string ExtensionId { get; init; }
    /// <summary>One or more of broadcaster, developer and global. Twitch answers in request order and repeats duplicates.</summary>
    public IReadOnlyList<string> Segments { get; init => field = value ?? []; } = [];
    /// <summary>Required when broadcaster or developer is requested; Twitch ignores it for the global segment.</summary>
    public string? BroadcasterId { get; init; }
}

/// <summary>A stored configuration segment of an extension.</summary>
public sealed class ExtensionConfigurationSegment
{
    /// <summary>The segment type: <c>broadcaster</c>, <c>developer</c> or <c>global</c>.</summary>
    public required string Segment { get; init; }
    /// <summary>Empty (or null when Twitch omits it) for the global segment.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>Plain text or a string-encoded JSON object.</summary>
    public string Content { get; init => field = value ?? ""; } = "";
    /// <summary>The extension-defined version of the content; may be empty.</summary>
    public string Version { get; init => field = value ?? ""; } = "";
}

/// <summary>Replaces the whole segment. Null fields are omitted. Content is limited to 5 KB of UTF-8.</summary>
public sealed class SetExtensionConfigurationSegmentRequest
{
    /// <summary>The extension to update.</summary>
    public required string ExtensionId { get; init; }
    /// <summary>The segment type; see <see cref="ExtensionConfigurationSegmentTypes"/>.</summary>
    public required string Segment { get; init; }
    /// <summary>Required for broadcaster and developer segments; must be null for global.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>When null, Twitch sets the content to an empty string.</summary>
    public string? Content { get; init; }
    /// <summary>When null, Twitch saves the segment with an empty version.</summary>
    public string? Version { get; init; }
}

/// <summary>Body of Set Extension Required Configuration.</summary>
public sealed class SetExtensionRequiredConfigurationRequest
{
    /// <summary>The extension to update.</summary>
    public required string ExtensionId { get; init; }
    /// <summary>The extension version to update.</summary>
    public required string ExtensionVersion { get; init; }
    /// <summary>
    /// The configuration string. It must exactly match the "Required Per Channel Configuration" set for this version in the developer console.
    /// </summary>
    public required string RequiredConfiguration { get; init; }
}

/// <summary>Target values for Send Extension PubSub Message.</summary>
public static class ExtensionPubSubTargets
{
    /// <summary>Every viewer of the extension on one channel.</summary>
    public const string Broadcast = "broadcast";
    /// <summary>Every viewer of the extension on all channels where it is active.</summary>
    public const string Global = "global";

    /// <summary>Addresses one viewer. Pass the viewer's opaque user ID, not the Twitch user ID: the <c>opaque_user_id</c> claim of the
    /// viewer's JWT, which the extension helper also passes to <c>onAuthorized</c> as <c>userId</c>.</summary>
    public static string Whisper(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return "whisper-" + userId;
    }
}

/// <summary>Body of Send Extension PubSub Message.</summary>
public sealed class SendExtensionPubSubMessageRequest
{
    /// <summary>broadcast, global or whisper-&lt;opaque-user-id&gt;. broadcast and global are mutually exclusive; global requires IsGlobalBroadcast.</summary>
    public IReadOnlyList<string> Target { get; init => field = value ?? []; } = [];
    /// <summary>Required unless IsGlobalBroadcast is true, in which case it must be null.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>Null omits the field; Twitch defaults to false.</summary>
    public bool? IsGlobalBroadcast { get; init; }
    /// <summary>Plain text or a string-encoded JSON object, at most 5 KB of UTF-8.</summary>
    public required string Message { get; init; }
}

/// <summary>Filters for Get Extension Live Channels.</summary>
public sealed record GetExtensionLiveChannelsRequest
{
    /// <summary>The extension whose live channels to get.</summary>
    public required string ExtensionId { get; init; }
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>Unlike most Helix lists, pagination is documented as a bare cursor string. An empty or missing cursor means no more pages.</summary>
public sealed class ExtensionLiveChannelsResponse
{
    /// <summary>The live channels on this page.</summary>
    public IReadOnlyList<ExtensionLiveChannel> Data { get; init => field = value ?? []; } = [];
    /// <summary>The cursor of the next page; null or empty on the last page.</summary>
    [JsonConverter(typeof(CursorStringConverter))]
    public string? Pagination { get; init; }
}

/// <summary>A live channel that has activated the extension.</summary>
public sealed class ExtensionLiveChannel
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>May be empty when the broadcaster's information is not available.</summary>
    public required string BroadcasterName { get; init; }
    /// <summary>The name of the streamed category. It may not be the official name when <see cref="GameId"/> is empty.</summary>
    public string GameName { get; init => field = value ?? ""; } = "";
    /// <summary>May be empty when the category cannot be identified.</summary>
    public string GameId { get; init => field = value ?? ""; } = "";
    /// <summary>May be empty.</summary>
    public string Title { get; init => field = value ?? ""; } = "";
}

/// <summary>An extension's shared secrets.</summary>
public sealed class ExtensionSecretSet
{
    /// <summary>The version of the response format, currently 1.</summary>
    public int FormatVersion { get; init; }
    /// <summary>Unexpired secrets, oldest first.</summary>
    public IReadOnlyList<ExtensionSharedSecret> Secrets { get; init => field = value ?? []; } = [];
}

/// <summary>A shared signing secret. <see cref="Content"/> is a credential and is redacted from <see cref="ToString"/>.</summary>
public sealed class ExtensionSharedSecret
{
    /// <summary>The base64 secret; pass it to <c>ExtensionSecret.FromBase64</c> to sign JWTs.</summary>
    public required string Content { get; init; }
    /// <summary>From when the secret may be used to sign JWTs.</summary>
    public DateTimeOffset ActiveAt { get; init; }
    /// <summary>Until when the secret may be used to verify JWTs.</summary>
    public DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Returns a description in which credentials are redacted.</summary>
    public override string ToString() => string.Create(CultureInfo.InvariantCulture,
        $"ExtensionSharedSecret {{ ActiveAt = {ActiveAt:O}, ExpiresAt = {ExpiresAt:O}, Content = [redacted] }}");
}

/// <summary>Body of Send Extension Chat Message.</summary>
public sealed class SendExtensionChatMessageRequest
{
    /// <summary>At most 280 characters.</summary>
    public required string Text { get; init; }
    /// <summary>The extension sending the message.</summary>
    public required string ExtensionId { get; init; }
    /// <summary>The version of the extension.</summary>
    public required string ExtensionVersion { get; init; }
}

/// <summary>An extension returned by Get Extensions and Get Released Extensions.</summary>
public sealed class TwitchExtension
{
    /// <summary>The user or organization that owns the extension.</summary>
    public required string AuthorName { get; init; }
    /// <summary>Whether the extension has features that use Bits.</summary>
    public bool BitsEnabled { get; init; }
    /// <summary>Get Extensions: whether the JWT's user can install this version. Get Released Extensions: whether broadcasters can install it
    /// without being on a streamer allowlist.</summary>
    public bool CanInstall { get; init; }
    /// <summary>hosted, custom or none.</summary>
    public required string ConfigurationLocation { get; init; }
    /// <summary>The long description shown on the details page.</summary>
    public string Description { get; init => field = value ?? ""; } = "";
    /// <summary>The URL of the extension's terms of service.</summary>
    public string EulaTosUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Whether the extension can communicate with the channel's chat.</summary>
    public bool HasChatSupport { get; init; }
    /// <summary>The URL of the extension's 100 x 100 pixel logo.</summary>
    public string IconUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Icon URLs keyed by size: 24x24, 100x100 and 300x200, each only if uploaded.</summary>
    public IReadOnlyDictionary<string, string> IconUrls { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
    /// <summary>The extension's ID, which is its client ID.</summary>
    public required string Id { get; init; }
    /// <summary>The extension's name.</summary>
    public required string Name { get; init; }
    /// <summary>The URL of the extension's privacy policy.</summary>
    public string PrivacyPolicyUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Whether the extension explicitly asks viewers to link their Twitch identity.</summary>
    public bool RequestIdentityLink { get; init; }
    /// <summary>The URLs of the screenshots shown in the extensions directory.</summary>
    public IReadOnlyList<string> ScreenshotUrls { get; init => field = value ?? []; } = [];
    /// <summary>Approved, "Assets Uploaded", Deleted, Deprecated, "In Review", "Pending Action", Rejected, Released or Testing (local test).
    /// Kept as a string to tolerate new values.</summary>
    public required string State { get; init; }
    /// <summary>none or optional.</summary>
    public required string SubscriptionsSupportLevel { get; init; }
    /// <summary>The short description streamers see in the Extensions manager.</summary>
    public string Summary { get; init => field = value ?? ""; } = "";
    /// <summary>The e-mail address for support.</summary>
    public string SupportEmail { get; init => field = value ?? ""; } = "";
    /// <summary>The extension's version number.</summary>
    public required string Version { get; init; }
    /// <summary>The short explanation shown to viewers on the channel.</summary>
    public string ViewerSummary { get; init => field = value ?? ""; } = "";
    /// <summary>How the extension is displayed in each view it supports.</summary>
    public ExtensionViews Views { get; init => field = value ?? new(); } = new();
    /// <summary>The URLs the config and live config views may link to.</summary>
    public IReadOnlyList<string> AllowlistedConfigUrls { get; init => field = value ?? []; } = [];
    /// <summary>The URLs the panel view may link to.</summary>
    public IReadOnlyList<string> AllowlistedPanelUrls { get; init => field = value ?? []; } = [];
}

/// <summary>View definitions. A view is null when the extension does not define it.</summary>
public sealed class ExtensionViews
{
    /// <summary>The view shown on mobile devices.</summary>
    public ExtensionMobileView? Mobile { get; init; }
    /// <summary>The view shown when the extension is activated as a panel.</summary>
    public ExtensionPanelView? Panel { get; init; }
    /// <summary>The view shown when the extension is activated as a video overlay.</summary>
    public ExtensionVideoOverlayView? VideoOverlay { get; init; }
    /// <summary>The view shown when the extension is activated as a video component.</summary>
    public ExtensionComponentView? Component { get; init; }
    /// <summary>The view shown to broadcasters while they configure the extension.</summary>
    public ExtensionConfigView? Config { get; init; }
    /// <summary>The view shown to broadcasters in a pop-out window from the extension's Quick Action in the Creator Dashboard.</summary>
    public ExtensionConfigView? LiveConfig { get; init; }
}

/// <summary>How the extension is displayed on mobile devices.</summary>
public sealed class ExtensionMobileView
{
    /// <summary>The HTML file shown to viewers on mobile devices.</summary>
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
}

/// <summary>How the extension is displayed as a panel.</summary>
public sealed class ExtensionPanelView
{
    /// <summary>The HTML file shown to viewers on the channel page.</summary>
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    /// <summary>The height of the panel in pixels.</summary>
    public int Height { get; init; }
    /// <summary>Whether the view may link to domains outside Twitch.</summary>
    public bool CanLinkExternalContent { get; init; }
}

/// <summary>How the extension is displayed as a video overlay.</summary>
public sealed class ExtensionVideoOverlayView
{
    /// <summary>The HTML file shown to viewers on the video.</summary>
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Whether the view may link to domains outside Twitch.</summary>
    public bool CanLinkExternalContent { get; init; }
}

/// <summary>How the extension is displayed as a video component.</summary>
public sealed class ExtensionComponentView
{
    /// <summary>The HTML file shown to viewers in the component slot.</summary>
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Deprecated by Twitch; use <see cref="AspectRatioX"/>. Null when Twitch omits it.</summary>
    public int? AspectWidth { get; init; }
    /// <summary>Deprecated by Twitch; use <see cref="AspectRatioY"/>. Null when Twitch omits it.</summary>
    public int? AspectHeight { get; init; }
    /// <summary>The width part of the aspect ratio.</summary>
    public int AspectRatioX { get; init; }
    /// <summary>The height part of the aspect ratio.</summary>
    public int AspectRatioY { get; init; }
    /// <summary>Whether Twitch applies a CSS zoom: the view's size varies while its inner width stays at <see cref="ScalePixels"/>.</summary>
    public bool Autoscale { get; init; }
    /// <summary>Ignored by Twitch when Autoscale is false.</summary>
    public int ScalePixels { get; init; }
    /// <summary>Percent of the maximum video component height, multiplied by 100: 100 to 10000, so 5333 means 53.33%.</summary>
    public int TargetHeight { get; init; }
    /// <summary>Deprecated by Twitch; use <see cref="TargetHeight"/>. Null when Twitch omits it.</summary>
    public decimal? Size { get; init; }
    /// <summary>Deprecated by Twitch; use <see cref="Autoscale"/>. Null when Twitch omits it.</summary>
    public bool? Zoom { get; init; }
    /// <summary>Deprecated by Twitch; use <see cref="ScalePixels"/>. Null when Twitch omits it.</summary>
    public int? ZoomPixels { get; init; }
    /// <summary>Whether the view may link to domains outside Twitch.</summary>
    public bool CanLinkExternalContent { get; init; }
}

/// <summary>A configuration view shown to broadcasters.</summary>
public sealed class ExtensionConfigView
{
    /// <summary>The HTML file shown to the broadcaster.</summary>
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Whether the view may link to domains outside Twitch.</summary>
    public bool CanLinkExternalContent { get; init; }
}

/// <summary>A digital product that viewers buy with Bits in an extension.</summary>
public sealed class ExtensionBitsProduct
{
    /// <summary>The product's SKU, unique within the extension.</summary>
    public required string Sku { get; init; }
    /// <summary>Null when the product has no required amount.</summary>
    public required ExtensionProductCost? Cost { get; init; }
    /// <summary>Whether the product is in development and not available to the public.</summary>
    public bool InDevelopment { get; init; }
    /// <summary>The product's name as displayed in the extension.</summary>
    public required string DisplayName { get; init; }
    /// <summary>Null when the product does not expire (Twitch may send an empty string).</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? Expiration { get; init; }
    /// <summary>Whether purchases are broadcast to all instances of the extension on the channel.</summary>
    public bool IsBroadcast { get; init; }
}

/// <summary>Adds or replaces the product with this SKU. Null optional fields are omitted and Twitch resets them to their defaults.</summary>
public sealed class UpdateExtensionBitsProductRequest
{
    /// <summary>1–255 characters: ASCII letters, digits, '-', '_' and '.'. Cannot be changed later.</summary>
    public required string Sku { get; init; }
    /// <summary>The product's price.</summary>
    public required ExtensionBitsProductCost Cost { get; init; }
    /// <summary>At most 255 bytes of UTF-8.</summary>
    public required string DisplayName { get; init; }
    /// <summary>Whether the product is in development and not available to the public. Twitch defaults to false.</summary>
    public bool? InDevelopment { get; init; }
    /// <summary>Null removes any existing expiration, so the product does not expire; a past date disables it.</summary>
    public DateTimeOffset? Expiration { get; init; }
    /// <summary>Whether purchases are broadcast to all instances of the extension on the channel. Twitch defaults to false.</summary>
    public bool? IsBroadcast { get; init; }
}

/// <summary>The price of a Bits product.</summary>
public sealed class ExtensionBitsProductCost
{
    /// <summary>1–10000 Bits.</summary>
    public required int Amount { get; init; }
    /// <summary>The currency; Twitch only accepts bits.</summary>
    public string Type { get; init => field = value ?? "bits"; } = "bits";
}

/// <summary>Reads a cursor sent as a bare string (as documented) or as a standard <c>{"cursor": ...}</c> object, and writes a string.</summary>
internal sealed class CursorStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String) return reader.GetString();
        if (reader.TokenType != JsonTokenType.StartObject) throw new JsonException("Expected a pagination cursor string or object.");
        string? cursor = null;
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var isCursor = reader.ValueTextEquals("cursor"u8);
            reader.Read();
            if (!isCursor) reader.Skip();
            else if (reader.TokenType == JsonTokenType.String) cursor = reader.GetString();
            else if (reader.TokenType != JsonTokenType.Null) throw new JsonException("Expected a string pagination cursor.");
        }
        return cursor;
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value);
    }
}
