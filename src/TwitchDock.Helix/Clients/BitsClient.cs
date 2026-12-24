using System.Text;
using System.Text.Json;
using TwitchDock.Core;
using TwitchDock.Helix.Models;

namespace TwitchDock.Helix.Clients;

/// <summary>Bits: the leaderboard, Cheermotes, extension transactions and custom Power-ups.</summary>
public sealed class BitsClient(TwitchHttpClient transport)
{
    private const string CustomPowerUpsPath = "bits/custom_power_ups";
    private readonly TwitchHttpClient _transport = transport ?? throw new ArgumentNullException(nameof(transport));

    /// <summary>Gets the Bits leaderboard of the authenticated broadcaster. Requires <c>bits:read</c>.</summary>
    public Task<BitsLeaderboardResponse> GetBitsLeaderboardAsync(GetBitsLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new();
        if (request.Count is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(request), "Count must be between 1 and 100.");
        if (request.Period is not null and not "day" and not "week" and not "month" and not "year" and not "all") throw new ArgumentException("Unknown leaderboard period.", nameof(request));
        if (request.StartedAt.HasValue && request.Period is null) throw new ArgumentException("StartedAt requires an explicit period.", nameof(request));
        if (request.Period is not null and not "all" && !request.StartedAt.HasValue) throw new ArgumentException("A bounded leaderboard period requires StartedAt.", nameof(request));
        if (request.UserId is not null) ArgumentException.ThrowIfNullOrWhiteSpace(request.UserId);
        return _transport.SendAsync(HttpMethod.Get, "bits/leaderboard", HelixJsonContext.Default.BitsLeaderboardResponse,
            new HelixQuery().AddValue("count", request.Count).AddValue("period", request.Period).AddValue("started_at", request.StartedAt).AddValue("user_id", request.UserId),
            authorization: new([TwitchScopes.BitsRead]), cancellationToken: cancellationToken);
    }

    /// <summary>Gets the global Cheermotes, plus the channel's own ones when <paramref name="broadcasterId"/> is set.</summary>
    public Task<HelixPage<Cheermote>> GetCheermotesAsync(string? broadcasterId = null, CancellationToken cancellationToken = default)
    {
        if (broadcasterId is not null) ArgumentException.ThrowIfNullOrWhiteSpace(broadcasterId);
        return _transport.SendAsync(HttpMethod.Get, "bits/cheermotes", HelixJsonContext.Default.HelixPageCheermote,
            new HelixQuery().AddValue("broadcaster_id", broadcasterId), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Requires bits:read or channel:manage:power_ups, either on the broadcaster's user token or granted by the broadcaster to the app of an
    /// app token. If none of the requested IDs exist, Twitch returns 404.
    /// </summary>
    public Task<HelixPage<CustomPowerUp>> GetCustomPowerUpsAsync(GetCustomPowerUpsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.BroadcasterId);
        return _transport.SendAsync(HttpMethod.Get, CustomPowerUpsPath, HelixJsonContext.Default.HelixPageCustomPowerUp,
            new HelixQuery().AddValue("broadcaster_id", request.BroadcasterId).AddValues("id", request.Ids, 50).AddValue("only_manageable_rewards", request.OnlyManageableRewards),
            authorization: new([], allowAppToken: true, requiredUserId: request.BroadcasterId, anyUserScopes: [TwitchScopes.BitsRead, TwitchScopes.ChannelManagePowerUps]),
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Public beta. Requires channel:manage:power_ups, either on the broadcaster's user token or granted by the broadcaster to the app of an
    /// app token. A channel may have at most 50 custom Power-ups.
    /// </summary>
    public Task<HelixPage<CustomPowerUp>> CreateCustomPowerUpAsync(string broadcasterId, CreateCustomPowerUpRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(broadcasterId);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Title);
        ValidatePowerUp(request, request.Title, request.Bits);
        return _transport.SendAsync(HttpMethod.Post, CustomPowerUpsPath, HelixJsonContext.Default.HelixPageCustomPowerUp,
            new HelixQuery().AddValue("broadcaster_id", broadcasterId),
            JsonSerializer.SerializeToUtf8Bytes(request, HelixJsonContext.Default.CreateCustomPowerUpRequest),
            authorization: ManagePowerUps(broadcasterId), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Public beta. Same authorization as <see cref="CreateCustomPowerUpAsync"/>. Only the app that created the Power-up may update it.
    /// Enabling a limit or cooldown requires its value in the same request.
    /// </summary>
    public Task<HelixPage<CustomPowerUp>> UpdateCustomPowerUpAsync(string broadcasterId, string powerUpId, UpdateCustomPowerUpRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(broadcasterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(powerUpId);
        ArgumentNullException.ThrowIfNull(request);
        ValidatePowerUp(request, request.Title, request.Bits);
        return _transport.SendAsync(HttpMethod.Patch, CustomPowerUpsPath, HelixJsonContext.Default.HelixPageCustomPowerUp,
            new HelixQuery().AddValue("broadcaster_id", broadcasterId).AddValue("id", powerUpId),
            JsonSerializer.SerializeToUtf8Bytes(request, HelixJsonContext.Default.UpdateCustomPowerUpRequest),
            authorization: ManagePowerUps(broadcasterId), cancellationToken: cancellationToken);
    }

    /// <summary>Public beta. Same authorization as <see cref="CreateCustomPowerUpAsync"/>. Only the app that created the Power-up may delete it.</summary>
    public Task DeleteCustomPowerUpAsync(string broadcasterId, string powerUpId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(broadcasterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(powerUpId);
        return _transport.SendAsync(HttpMethod.Delete, CustomPowerUpsPath,
            new HelixQuery().AddValue("broadcaster_id", broadcasterId).AddValue("id", powerUpId),
            authorization: ManagePowerUps(broadcasterId), cancellationToken: cancellationToken);
    }

    /// <summary>Requires the extension's app token. Twitch verifies that ExtensionId matches that token's client ID.</summary>
    public Task<HelixPage<ExtensionTransaction>> GetExtensionTransactionsAsync(GetExtensionTransactionsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.ExtensionId);
        return _transport.SendAsync(HttpMethod.Get, "extensions/transactions", HelixJsonContext.Default.HelixPageExtensionTransaction,
            new HelixQuery().AddValue("extension_id", request.ExtensionId).AddValues("id", request.Ids).AddPage(request.First, request.After),
            authorization: new([], allowAppToken: true, allowUserToken: false), cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Enumerates every transaction, fetching further pages of <see cref="GetExtensionTransactionsAsync"/> on demand. An <c>After</c> cursor in the
    /// request sets the starting page.
    /// </summary>
    public IAsyncEnumerable<ExtensionTransaction> EnumerateExtensionTransactionsAsync(GetExtensionTransactionsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Ids);
        var snapshot = request with { Ids = request.Ids.ToArray() };
        return HelixPagination.EnumerateAsync((cursor, ct) => GetExtensionTransactionsAsync(snapshot with { After = cursor ?? snapshot.After }, ct), cancellationToken);
    }

    private static TwitchAuthorizationRequirement ManagePowerUps(string broadcasterId)
        => new([TwitchScopes.ChannelManagePowerUps], allowAppToken: true, requiredUserId: broadcasterId);

    private static void ValidatePowerUp(CustomPowerUpOptions options, string? title, long? bits)
    {
        if (title is not null && (title.Length == 0 || title.EnumerateRunes().Count() > 45)) throw new ArgumentException("Power-up title must contain between 1 and 45 Unicode code points.", nameof(title));
        if (bits is < 10 or > 10000) throw new ArgumentOutOfRangeException(nameof(bits), "Bits must be between 10 and 10000.");
        if (options.Prompt?.EnumerateRunes().Count() > 200) throw new ArgumentException("Power-up prompt may contain at most 200 Unicode code points.", nameof(options));
        if (options.BackgroundColor is { } color && (color.Length != 7 || color[0] != '#' || !color.AsSpan(1).ToArray().All(Uri.IsHexDigit)))
            throw new ArgumentException("Background color must have the form #RRGGBB.", nameof(options));
        ValidatePowerUpLimit(options.IsMaxPerStreamEnabled, options.MaxPerStream, long.MaxValue, nameof(options.MaxPerStream));
        ValidatePowerUpLimit(options.IsMaxPerUserPerStreamEnabled, options.MaxPerUserPerStream, long.MaxValue, nameof(options.MaxPerUserPerStream));
        ValidatePowerUpLimit(options.IsGlobalCooldownEnabled, options.GlobalCooldownSeconds, 604800, nameof(options.GlobalCooldownSeconds));
    }

    private static void ValidatePowerUpLimit(bool? enabled, long? value, long maximum, string name)
    {
        // Unlike Channel Points rewards, Twitch requires the value whenever a limit is enabled, also in a PATCH.
        if (enabled == true && (value is null || value < 1 || value > maximum))
            throw new ArgumentOutOfRangeException(name, $"An enabled limit requires a value between 1 and {maximum}.");
    }
}
