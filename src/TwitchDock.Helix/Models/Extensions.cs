using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using TwitchDock.Core;

namespace TwitchDock.Helix.Models;

/// <summary>Case-sensitive configuration segment names.</summary>
public static class ExtensionConfigurationSegmentTypes
{
    public const string Broadcaster = "broadcaster";
    public const string Developer = "developer";
    public const string Global = "global";
}

public sealed class GetExtensionConfigurationSegmentsRequest
{
    public required string ExtensionId { get; init; }
    /// <summary>One or more of broadcaster, developer and global. Twitch answers in request order and repeats duplicates.</summary>
    public IReadOnlyList<string> Segments { get; init => field = value ?? []; } = [];
    /// <summary>Required when broadcaster or developer is requested; Twitch ignores it for the global segment.</summary>
    public string? BroadcasterId { get; init; }
}

public sealed class ExtensionConfigurationSegment
{
    public required string Segment { get; init; }
    /// <summary>Empty (or null when Twitch omits it) for the global segment.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>Plain text or a string-encoded JSON object.</summary>
    public string Content { get; init => field = value ?? ""; } = "";
    public string Version { get; init => field = value ?? ""; } = "";
}

/// <summary>Replaces the whole segment. Null fields are omitted. Content is limited to 5 KB of UTF-8.</summary>
public sealed class SetExtensionConfigurationSegmentRequest
{
    public required string ExtensionId { get; init; }
    public required string Segment { get; init; }
    /// <summary>Required for broadcaster and developer segments; must be null for global.</summary>
    public string? BroadcasterId { get; init; }
    /// <summary>When null, Twitch sets the content to an empty string.</summary>
    public string? Content { get; init; }
    /// <summary>When null, Twitch saves the segment with an empty version.</summary>
    public string? Version { get; init; }
}

public sealed class SetExtensionRequiredConfigurationRequest
{
    public required string ExtensionId { get; init; }
    public required string ExtensionVersion { get; init; }
    public required string RequiredConfiguration { get; init; }
}

/// <summary>Target values for Send Extension PubSub Message.</summary>
public static class ExtensionPubSubTargets
{
    public const string Broadcast = "broadcast";
    public const string Global = "global";

    /// <summary>Addresses one viewer. Pass the viewer's opaque user ID, not the Twitch user ID: the <c>opaque_user_id</c> claim of the
    /// viewer's JWT, which the extension helper also passes to <c>onAuthorized</c> as <c>userId</c>.</summary>
    public static string Whisper(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return "whisper-" + userId;
    }
}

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

public sealed record GetExtensionLiveChannelsRequest
{
    public required string ExtensionId { get; init; }
    public int? First { get; init; }
    public string? After { get; init; }
}

/// <summary>Unlike most Helix lists, pagination is documented as a bare cursor string. An empty or missing cursor means no more pages.</summary>
public sealed class ExtensionLiveChannelsResponse
{
    public IReadOnlyList<ExtensionLiveChannel> Data { get; init => field = value ?? []; } = [];
    [JsonConverter(typeof(CursorStringConverter))]
    public string? Pagination { get; init; }
}

public sealed class ExtensionLiveChannel
{
    public required string BroadcasterId { get; init; }
    /// <summary>May be empty when the broadcaster's information is not available.</summary>
    public required string BroadcasterName { get; init; }
    public string GameName { get; init => field = value ?? ""; } = "";
    /// <summary>May be empty when the category cannot be identified.</summary>
    public string GameId { get; init => field = value ?? ""; } = "";
    /// <summary>May be empty.</summary>
    public string Title { get; init => field = value ?? ""; } = "";
}

public sealed class ExtensionSecretSet
{
    public int FormatVersion { get; init; }
    /// <summary>Unexpired secrets, oldest first.</summary>
    public IReadOnlyList<ExtensionSharedSecret> Secrets { get; init => field = value ?? []; } = [];
}

/// <summary>A shared signing secret. <see cref="Content"/> is a credential and is redacted from <see cref="ToString"/>.</summary>
public sealed class ExtensionSharedSecret
{
    /// <summary>The base64 secret; pass it to <c>ExtensionSecret.FromBase64</c> to sign JWTs.</summary>
    public required string Content { get; init; }
    public DateTimeOffset ActiveAt { get; init; }
    public DateTimeOffset ExpiresAt { get; init; }

    public override string ToString() => string.Create(CultureInfo.InvariantCulture,
        $"ExtensionSharedSecret {{ ActiveAt = {ActiveAt:O}, ExpiresAt = {ExpiresAt:O}, Content = [redacted] }}");
}

public sealed class SendExtensionChatMessageRequest
{
    /// <summary>At most 280 characters.</summary>
    public required string Text { get; init; }
    public required string ExtensionId { get; init; }
    public required string ExtensionVersion { get; init; }
}

/// <summary>An extension returned by Get Extensions and Get Released Extensions.</summary>
public sealed class TwitchExtension
{
    public required string AuthorName { get; init; }
    public bool BitsEnabled { get; init; }
    /// <summary>Get Extensions: whether the JWT's user can install this version. Get Released Extensions: whether broadcasters can install it
    /// without being on a streamer allowlist.</summary>
    public bool CanInstall { get; init; }
    /// <summary>hosted, custom or none.</summary>
    public required string ConfigurationLocation { get; init; }
    public string Description { get; init => field = value ?? ""; } = "";
    public string EulaTosUrl { get; init => field = value ?? ""; } = "";
    public bool HasChatSupport { get; init; }
    public string IconUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Icon URLs keyed by size: 24x24, 100x100 and 300x200, each only if uploaded.</summary>
    public IReadOnlyDictionary<string, string> IconUrls { get; init => field = value ?? new Dictionary<string, string>(); } = new Dictionary<string, string>();
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string PrivacyPolicyUrl { get; init => field = value ?? ""; } = "";
    public bool RequestIdentityLink { get; init; }
    public IReadOnlyList<string> ScreenshotUrls { get; init => field = value ?? []; } = [];
    /// <summary>Approved, "Assets Uploaded", Deleted, Deprecated, "In Review", "Pending Action", Rejected, Released or Testing (local test).
    /// Kept as a string to tolerate new values.</summary>
    public required string State { get; init; }
    /// <summary>none or optional.</summary>
    public required string SubscriptionsSupportLevel { get; init; }
    public string Summary { get; init => field = value ?? ""; } = "";
    public string SupportEmail { get; init => field = value ?? ""; } = "";
    public required string Version { get; init; }
    public string ViewerSummary { get; init => field = value ?? ""; } = "";
    public ExtensionViews Views { get; init => field = value ?? new(); } = new();
    public IReadOnlyList<string> AllowlistedConfigUrls { get; init => field = value ?? []; } = [];
    public IReadOnlyList<string> AllowlistedPanelUrls { get; init => field = value ?? []; } = [];
}

/// <summary>View definitions. A view is null when the extension does not define it.</summary>
public sealed class ExtensionViews
{
    public ExtensionMobileView? Mobile { get; init; }
    public ExtensionPanelView? Panel { get; init; }
    public ExtensionVideoOverlayView? VideoOverlay { get; init; }
    public ExtensionComponentView? Component { get; init; }
    public ExtensionConfigView? Config { get; init; }
    /// <summary>The view shown to broadcasters in a pop-out window from the extension's Quick Action in the Creator Dashboard.</summary>
    public ExtensionConfigView? LiveConfig { get; init; }
}

public sealed class ExtensionMobileView
{
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
}

public sealed class ExtensionPanelView
{
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    public int Height { get; init; }
    public bool CanLinkExternalContent { get; init; }
}

public sealed class ExtensionVideoOverlayView
{
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    public bool CanLinkExternalContent { get; init; }
}

public sealed class ExtensionComponentView
{
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Deprecated by Twitch; use <see cref="AspectRatioX"/>. Null when Twitch omits it.</summary>
    public int? AspectWidth { get; init; }
    /// <summary>Deprecated by Twitch; use <see cref="AspectRatioY"/>. Null when Twitch omits it.</summary>
    public int? AspectHeight { get; init; }
    public int AspectRatioX { get; init; }
    public int AspectRatioY { get; init; }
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
    public bool CanLinkExternalContent { get; init; }
}

public sealed class ExtensionConfigView
{
    public string ViewerUrl { get; init => field = value ?? ""; } = "";
    public bool CanLinkExternalContent { get; init; }
}

public sealed class ExtensionBitsProduct
{
    public required string Sku { get; init; }
    /// <summary>Null when the product has no required amount: Get Extension Bits Products documents this field as nullable.
    /// Check for null although the type does not say so.</summary>
    public required ExtensionProductCost Cost { get; init; }
    public bool InDevelopment { get; init; }
    public required string DisplayName { get; init; }
    /// <summary>Null when the product does not expire (Twitch may send an empty string).</summary>
    [JsonConverter(typeof(EmptyStringAsNullDateTimeOffsetConverter))]
    public DateTimeOffset? Expiration { get; init; }
    public bool IsBroadcast { get; init; }
}

/// <summary>Adds or replaces the product with this SKU. Null optional fields are omitted and Twitch resets them to their defaults.</summary>
public sealed class UpdateExtensionBitsProductRequest
{
    /// <summary>1–255 characters: ASCII letters, digits, '-', '_' and '.'. Cannot be changed later.</summary>
    public required string Sku { get; init; }
    public required ExtensionBitsProductCost Cost { get; init; }
    /// <summary>At most 255 bytes of UTF-8.</summary>
    public required string DisplayName { get; init; }
    public bool? InDevelopment { get; init; }
    /// <summary>Null removes any existing expiration, so the product does not expire; a past date disables it.</summary>
    public DateTimeOffset? Expiration { get; init; }
    public bool? IsBroadcast { get; init; }
}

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
