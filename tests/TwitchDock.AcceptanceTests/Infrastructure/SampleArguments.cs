using System.Collections;
using System.Reflection;
using System.Text.Json;

namespace TwitchDock.AcceptanceTests.Infrastructure;

/// <summary>
/// Fills the parameters of every public Helix method. Text values name the property they were written to (<c>sample:broadcaster_id</c>), so
/// the server notices when the SDK sends a value under the wrong name.
/// </summary>
internal static class SampleArguments
{
    private const string Marker = "sample:";

    /// <summary>One call: the properties it leaves null, and values that replace the default sample.</summary>
    private sealed record Call(string[] Omit, params (string Property, object? Value)[] Set);

    private static readonly DateTimeOffset MidnightPacific = new(2026, 1, 2, 8, 0, 0, TimeSpan.Zero);

    /// <summary>Values that Twitch restricts, keyed by <c>Type.Property</c> or <c>Method.parameter</c>.</summary>
    private static readonly Dictionary<string, object?> Values = new(StringComparer.Ordinal)
    {
        ["StartCommercialRequest.Length"] = 60,
        ["GetExtensionAnalyticsRequest.Type"] = "overview_v2",
        ["GetExtensionAnalyticsRequest.StartedAt"] = new DateOnly(2026, 1, 2),
        ["GetExtensionAnalyticsRequest.EndedAt"] = new DateOnly(2026, 2, 2),
        ["GetGameAnalyticsRequest.Type"] = "overview_v2",
        ["GetGameAnalyticsRequest.StartedAt"] = new DateOnly(2026, 1, 2),
        ["GetGameAnalyticsRequest.EndedAt"] = new DateOnly(2026, 2, 2),
        ["GetBitsLeaderboardRequest.Period"] = "week",
        ["GetBitsLeaderboardRequest.StartedAt"] = MidnightPacific,
        ["CreateCustomPowerUpRequest.Bits"] = 100L,
        ["UpdateCustomPowerUpRequest.Bits"] = 100L,
        ["CreateCustomPowerUpRequest.BackgroundColor"] = "#9147FF",
        ["UpdateCustomPowerUpRequest.BackgroundColor"] = "#9147FF",
        ["CreateCustomPowerUpRequest.GlobalCooldownSeconds"] = 60L,
        ["UpdateCustomPowerUpRequest.GlobalCooldownSeconds"] = 60L,
        ["UpdateCustomRewardRequest.GlobalCooldownSeconds"] = 60L,
        ["CreateCustomRewardRequest.GlobalCooldownSeconds"] = 60L,
        ["CreateCustomRewardRequest.Cost"] = 100L,
        ["UpdateCustomRewardRequest.Cost"] = 100L,
        ["CreateCustomRewardRequest.BackgroundColor"] = "#9147FF",
        ["UpdateCustomRewardRequest.BackgroundColor"] = "#9147FF",
        ["GetCustomRewardRedemptionsRequest.Status"] = "FULFILLED",
        ["GetCustomRewardRedemptionsRequest.Sort"] = "NEWEST",
        ["UpdateRedemptionStatusRequest.Status"] = "FULFILLED",
        ["UpdateChatSettingsRequest.SlowModeWaitTime"] = 30,
        ["UpdateChatSettingsRequest.NonModeratorChatDelayDuration"] = 2,
        ["SendChatAnnouncementRequest.Color"] = "purple",
        ["UpdateUserChatColorAsync.color"] = "blue_violet",
        ["PinChatMessageAsync.durationSeconds"] = 60,
        ["UpdatePinnedChatMessageAsync.durationSeconds"] = 60,
        ["CreateClipFromVodRequest.VodOffset"] = 600,
        ["ConduitShardTransportRequest.Method"] = "webhook",
        ["ConduitShardTransportRequest.Callback"] = "https://example.com/eventsub",
        ["ConduitShardTransportRequest.Secret"] = "acceptance-secret",
        ["EventSubTransportRequest.Method"] = "webhook",
        ["EventSubTransportRequest.Callback"] = "https://example.com/eventsub",
        ["EventSubTransportRequest.Secret"] = "acceptance-secret",
        ["CreateEventSubSubscriptionAsync.webSocketUserRequirement"] = null,
        ["GetDropsEntitlementsRequest.FulfillmentStatus"] = "CLAIMED",
        ["UpdateDropsEntitlementsRequest.FulfillmentStatus"] = "FULFILLED",
        ["GetExtensionConfigurationSegmentsRequest.Segments"] = new[] { "broadcaster", "developer" },
        ["SetExtensionConfigurationSegmentRequest.Segment"] = "broadcaster",
        ["SendExtensionPubSubMessageRequest.Target"] = new[] { "broadcast" },
        ["CreateExtensionSecretAsync.delaySeconds"] = 300,
        ["UpdateExtensionBitsProductRequest.Sku"] = "sku-1",
        ["ExtensionBitsProductCost.Type"] = "bits",
        ["GuestStarUpdateChannelSettingsRequest.GroupLayout"] = "SCREENSHARE",
        ["GuestStarAssignSlotRequest.SlotId"] = "1",
        ["GuestStarDeleteSlotRequest.SlotId"] = "1",
        ["GuestStarUpdateSlotSettingsRequest.SlotId"] = "1",
        ["GuestStarUpdateSlotRequest.SourceSlotId"] = "1",
        ["GuestStarUpdateSlotRequest.DestinationSlotId"] = "2",
        ["AddSuspiciousStatusRequest.Status"] = "RESTRICTED",
        ["ManageHeldAutoModMessageRequest.Action"] = "ALLOW",
        ["GetUnbanRequestsRequest.Status"] = "pending",
        ["UnbanRequestResolution.Status"] = "approved",
        ["CreatePollRequest.Duration"] = 60,
        ["CreatePollRequest.ChannelPointsPerVote"] = 100,
        ["EndPollRequest.Status"] = "TERMINATED",
        ["CreatePredictionRequest.PredictionWindow"] = 60,
        ["EndPredictionRequest.Status"] = "RESOLVED",
        ["CreateScheduleSegmentRequest.Duration"] = 60,
        ["UpdateScheduleSegmentRequest.Duration"] = 60,
        ["GetStreamsRequest.Type"] = "live",
        ["GetVideosRequest.Period"] = "week",
        ["GetVideosRequest.Sort"] = "views",
        ["GetVideosRequest.Type"] = "highlight",
        ["BlockUserRequest.SourceContext"] = "chat",
        ["BlockUserRequest.Reason"] = "spam",
        ["CreateEventSubSubscriptionRequest.Condition"] = new Dictionary<string, string> { ["broadcaster_user_id"] = "1" },
    };

    /// <summary>Methods whose parameters exclude each other or depend on another one. Together the calls send every documented parameter.</summary>
    private static readonly Dictionary<string, Call[]> Calls = new(StringComparer.Ordinal)
    {
        ["EnumerateExtensionAnalyticsAsync"] = [new(["ExtensionId"])],
        ["EnumerateGameAnalyticsAsync"] = [new(["GameId"])],
        ["GetClipsAsync"] =
        [
            new(["GameId", "Ids", "Before"]), new(["GameId", "Ids", "After"]), new(["BroadcasterId", "Ids", "Before"]),
            new(["BroadcasterId", "GameId", "Before", "After", "First", "StartedAt", "EndedAt", "IsFeatured"]),
        ],
        ["EnumerateClipsAsync"] = [new(["GameId", "Ids", "Before"])],
        ["GetVideosAsync"] =
        [
            new(["GameId", "Ids", "Before", "Language"]), new(["GameId", "Ids", "After", "Language"]), new(["UserId", "Ids", "Before", "After"]),
            new(["UserId", "GameId", "Before", "After", "First", "Language", "Period", "Sort", "Type"]),
        ],
        ["EnumerateVideosAsync"] = [new(["GameId", "Ids", "Before", "Language"])],
        ["GetStreamMarkersAsync"] = [new(["VideoId", "Before"]), new(["UserId", "After"])],
        ["EnumerateStreamMarkersAsync"] = [new(["VideoId", "Before"])],
        ["GetTeamsAsync"] = [new(["Id"]), new(["Name"])],
        // The first call of each method is one that a user token with the documented scopes may make.
        ["SendChatMessageAsync"] = [new(["Pin", "ForSourceOnly"]), new(["Pin"]), new(["ReplyParentMessageId", "ForSourceOnly"])],
        ["SendChatAnnouncementAsync"] = [new(["ForSourceOnly"]), new([])],
        ["SendAsync"] = [new(["ReplyParentMessageId", "ForSourceOnly"])],
        ["GetEventSubSubscriptionsAsync"] =
        [
            new(["Type", "UserId", "SubscriptionId", "ConduitId"]), new(["Status", "UserId", "SubscriptionId", "ConduitId"]),
            new(["Status", "Type", "SubscriptionId", "ConduitId"]), new(["Status", "Type", "UserId", "ConduitId"]), new(["Status", "Type", "UserId", "SubscriptionId"]),
        ],
        ["EnumerateEventSubSubscriptionsAsync"] = [new(["Type", "UserId", "SubscriptionId", "ConduitId"])],
        ["CreateEventSubSubscriptionAsync"] =
        [
            new(["SessionId", "ConduitId", "IsBatchingEnabled"]),
            new(["SessionId", "ConduitId"], ("CreateEventSubSubscriptionRequest.Type", "drop.entitlement.grant")),
            new(["Callback", "Secret", "ConduitId", "IsBatchingEnabled"], ("EventSubTransportRequest.Method", "websocket")),
            new(["Callback", "Secret", "SessionId", "IsBatchingEnabled"], ("EventSubTransportRequest.Method", "conduit")),
        ],
        ["UpdateConduitShardsAsync"] = [new(["SessionId"]), new(["Callback", "Secret"], ("ConduitShardTransportRequest.Method", "websocket"))],
        ["SendExtensionPubSubMessageAsync"] = [new(["IsGlobalBroadcast"]), new(["BroadcasterId"], ("SendExtensionPubSubMessageRequest.Target", new[] { "global" }))],
        ["UpdateAutoModSettingsAsync"] =
        [
            new(["OverallLevel"]),
            new(["Aggression", "Bullying", "Disability", "Misogyny", "RaceEthnicityOrReligion", "SexBasedTerms", "SexualitySexOrGender", "Swearing"]),
        ],
        ["GetBroadcasterSubscriptionsAsync"] = [new(["UserIds", "Before"]), new(["UserIds", "After"]), new(["Before", "After"])],
        ["EnumerateBroadcasterSubscriptionsAsync"] = [new(["UserIds", "Before"])],
    };

    /// <summary>SDK names that deliberately differ from Twitch's, as <c>endpoint/twitch_name</c> to the snake-case SDK name.</summary>
    private static readonly Dictionary<string, string> Renamed = new(StringComparer.Ordinal)
    {
        ["delete-custom-power-up/id"] = "power_up_id",
        ["update-custom-power-up/id"] = "power_up_id",
        ["delete-custom-reward/id"] = "reward_id",
        ["update-custom-reward/id"] = "reward_id",
        ["delete-channel-stream-schedule-segment/id"] = "segment_id",
        ["update-channel-stream-schedule-segment/id"] = "segment_id",
    };

    /// <summary>One argument list per call that is needed to send every documented parameter.</summary>
    public static IEnumerable<object?[]> For(MethodInfo method)
    {
        // Paging back and forth exclude each other everywhere, and enumerating only goes forward.
        Call[] fallback = method.Name.StartsWith("Enumerate", StringComparison.Ordinal) ? [new(["Before"])] : [new(["Before"]), new(["After"])];
        var isPagedBothWays = method.GetParameters().Any(p => p.ParameterType.GetProperty("Before") is not null);
        foreach (var call in Calls.GetValueOrDefault(method.Name) ?? (isPagedBothWays ? fallback : [new([])]))
            yield return method.GetParameters().Select(p => call.Omit.Contains(p.Name!) ? null : Create(p.ParameterType, p.Name!, method.Name, call)).ToArray();
    }

    private static object? Create(Type type, string name, string owner, Call call)
    {
        var key = $"{owner}.{name}";
        if (call.Set.FirstOrDefault(s => s.Property == key) is { Property: not null } replacement) return replacement.Value;
        if (Values.TryGetValue(key, out var value)) return value;
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type == typeof(CancellationToken)) return CancellationToken.None;
        if (type == typeof(string)) return Marker + SnakeCase(name);
        if (type == typeof(bool)) return true;
        if (type == typeof(int)) return 1;
        if (type == typeof(long)) return HelixInventory.LargeInteger;
        if (type == typeof(decimal)) return 30m;
        if (type == typeof(DateTimeOffset)) return new DateTimeOffset(2026, name.Contains("End", StringComparison.Ordinal) ? 2 : 1, 2, 3, 4, 5, TimeSpan.Zero);
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>))
        {
            var item = type.GetGenericArguments()[0];
            var list = Array.CreateInstance(item, 2);
            for (var i = 0; i < list.Length; i++)
                list.SetValue(item == typeof(string) ? $"{Marker}{SnakeCase(name)[..^1]}#{i}" : Create(item, name, owner, call), i);
            return list;
        }
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>))
        {
            var item = type.GetGenericArguments()[1];
            var map = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(string), item))!;
            map["1"] = Create(item, name, owner, call);
            return map;
        }
        var instance = Activator.CreateInstance(type) ?? throw new InvalidOperationException($"Cannot create {type}.");
        // Obsolete properties are parameters Twitch no longer documents.
        foreach (var property in type.GetProperties().Where(p => p.SetMethod is { IsPublic: true } && !call.Omit.Contains(p.Name) && p.GetCustomAttribute<ObsoleteAttribute>() is null))
            property.SetValue(instance, Create(property.PropertyType, property.Name, type.Name, call));
        return instance;
    }

    /// <summary>Checks that a marked value arrived in the Twitch parameter that belongs to its SDK property.</summary>
    public static void CheckTarget(DocumentedEndpoint endpoint, string target, string? value, List<string> problems)
    {
        if (value is null) return;
        if (!value.StartsWith(Marker, StringComparison.Ordinal))
        {
            // Restricted values carry no marker, but each of them belongs to only a few properties.
            if (RestrictedSources[value] is var sources && sources.Any() && !sources.Contains(target)) problems.Add($"{target} received the value of {string.Join(" or ", sources)}");
            return;
        }
        var source = value[Marker.Length..].Split('#');
        var expected = Renamed.GetValueOrDefault($"{endpoint.Id}/{target}", target);
        // Items of a list may be repeated query parameters (id=1&id=2) or one JSON list (ids: [1, 2]).
        if (source[0] != expected && !(source.Length == 2 && source[0] + "s" == expected)) problems.Add($"{target} received the value of {source[0]}");
    }

    /// <summary>The parameters that take each restricted string of <see cref="Values"/>.</summary>
    private static readonly ILookup<string, string> RestrictedSources = Values.Where(v => v.Value is string text && !char.IsAsciiDigit(text[0]))
        .Append(new("EventSubTransportRequest.Method", "websocket")).Append(new("EventSubTransportRequest.Method", "conduit"))
        .ToLookup(v => (string)v.Value!, v => SnakeCase(v.Key.Split('.')[1]));

    private static string SnakeCase(string name) => JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
}
