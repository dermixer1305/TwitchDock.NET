using TwitchDock.Core;
using TwitchDock.Helix.Models;

namespace TwitchDock.Helix.Clients;

/// <summary>The current Hype Train and the channel's records.</summary>
public sealed class HypeTrainClient(TwitchHttpClient transport)
{
    private readonly TwitchHttpClient _transport = transport ?? throw new ArgumentNullException(nameof(transport));

    /// <summary>Gets the current Hype Train and the channel's records. Requires the broadcaster's <c>channel:read:hype_train</c>.</summary>
    public Task<HelixPage<HypeTrainStatus>> GetHypeTrainStatusAsync(string broadcasterId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(broadcasterId);
        return _transport.SendAsync(HttpMethod.Get, "hypetrain/status", HelixJsonContext.Default.HelixPageHypeTrainStatus,
            new HelixQuery().AddValue("broadcaster_id", broadcasterId),
            authorization: new([TwitchScopes.ChannelReadHypeTrain], requiredUserId: broadcasterId), cancellationToken: cancellationToken);
    }
}
