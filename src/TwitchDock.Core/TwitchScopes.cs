// Generated from docs/api/coverage.json by tools/Update-ScopeConstants.ps1.
// Includes documented legacy scopes; a constant does not imply transport availability.
namespace TwitchDock.Core;

/// <summary>The OAuth scopes of the Twitch API, EventSub and IRC. Request only the ones your app needs.</summary>
public static class TwitchScopes
{
    /// <summary><c>analytics:read:extensions</c>: read analytics reports of the user's extensions.</summary>
    public const string AnalyticsReadExtensions = "analytics:read:extensions";
    /// <summary><c>analytics:read:games</c>: read analytics reports of the user's games.</summary>
    public const string AnalyticsReadGames = "analytics:read:games";
    /// <summary><c>bits:read</c>: read the Bits leaderboard, Bits events and custom Power-ups of the channel.</summary>
    public const string BitsRead = "bits:read";
    /// <summary><c>channel:bot</c>: let a bot join the channel's chat room and perform chat actions there as the bot user.</summary>
    public const string ChannelBot = "channel:bot";
    /// <summary><c>channel:edit:commercial</c>: run commercials on the channel.</summary>
    public const string ChannelEditCommercial = "channel:edit:commercial";
    /// <summary><c>channel:manage:ads</c>: snooze ads in the channel's ad schedule.</summary>
    public const string ChannelManageAds = "channel:manage:ads";
    /// <summary><c>channel:manage:broadcast</c>: change the channel's title, category and tags, and manage stream markers.</summary>
    public const string ChannelManageBroadcast = "channel:manage:broadcast";
    /// <summary><c>channel:manage:clips</c>: download the channel's clips and create clips from its videos.</summary>
    public const string ChannelManageClips = "channel:manage:clips";
    /// <summary><c>channel:manage:extensions</c>: manage and activate the channel's extensions.</summary>
    public const string ChannelManageExtensions = "channel:manage:extensions";
    /// <summary><c>channel:manage:guest_star</c>: manage Guest Star for the user's channel.</summary>
    public const string ChannelManageGuestStar = "channel:manage:guest_star";
    /// <summary><c>channel:manage:moderators</c>: add and remove the channel's moderators.</summary>
    public const string ChannelManageModerators = "channel:manage:moderators";
    /// <summary><c>channel:manage:polls</c>: create, end and read the channel's polls.</summary>
    public const string ChannelManagePolls = "channel:manage:polls";
    /// <summary><c>channel:manage:power_ups</c>: manage the channel's custom Power-ups.</summary>
    public const string ChannelManagePowerUps = "channel:manage:power_ups";
    /// <summary><c>channel:manage:predictions</c>: create, end and read the channel's Channel Points Predictions.</summary>
    public const string ChannelManagePredictions = "channel:manage:predictions";
    /// <summary><c>channel:manage:raids</c>: start and cancel raids.</summary>
    public const string ChannelManageRaids = "channel:manage:raids";
    /// <summary><c>channel:manage:redemptions</c>: manage the channel's custom Channel Points rewards and their redemptions.</summary>
    public const string ChannelManageRedemptions = "channel:manage:redemptions";
    /// <summary><c>channel:manage:schedule</c>: manage the channel's stream schedule.</summary>
    public const string ChannelManageSchedule = "channel:manage:schedule";
    /// <summary><c>channel:manage:videos</c>: delete the channel's videos.</summary>
    public const string ChannelManageVideos = "channel:manage:videos";
    /// <summary><c>channel:manage:vips</c>: add and remove the channel's VIPs.</summary>
    public const string ChannelManageVips = "channel:manage:vips";
    /// <summary><c>channel:moderate</c>: receive the moderation events of the channel.</summary>
    public const string ChannelModerate = "channel:moderate";
    /// <summary><c>channel:read:ads</c>: read the channel's ad schedule and ad breaks.</summary>
    public const string ChannelReadAds = "channel:read:ads";
    /// <summary><c>channel:read:charity</c>: read the channel's charity campaign and its donations.</summary>
    public const string ChannelReadCharity = "channel:read:charity";
    /// <summary><c>channel:read:editors</c>: read the channel's editors.</summary>
    public const string ChannelReadEditors = "channel:read:editors";
    /// <summary><c>channel:read:goals</c>: read the channel's creator goals.</summary>
    public const string ChannelReadGoals = "channel:read:goals";
    /// <summary><c>channel:read:guest_star</c>: read Guest Star details of the user's channel.</summary>
    public const string ChannelReadGuestStar = "channel:read:guest_star";
    /// <summary><c>channel:read:hype_train</c>: read the channel's Hype Trains.</summary>
    public const string ChannelReadHypeTrain = "channel:read:hype_train";
    /// <summary><c>channel:read:polls</c>: read the channel's polls.</summary>
    public const string ChannelReadPolls = "channel:read:polls";
    /// <summary><c>channel:read:predictions</c>: read the channel's Channel Points Predictions.</summary>
    public const string ChannelReadPredictions = "channel:read:predictions";
    /// <summary><c>channel:read:redemptions</c>: read the channel's custom Channel Points rewards and their redemptions.</summary>
    public const string ChannelReadRedemptions = "channel:read:redemptions";
    /// <summary><c>channel:read:stream_key</c>: read the user's stream key.</summary>
    public const string ChannelReadStreamKey = "channel:read:stream_key";
    /// <summary><c>channel:read:subscriptions</c>: read the channel's subscribers.</summary>
    public const string ChannelReadSubscriptions = "channel:read:subscriptions";
    /// <summary><c>channel:read:vips</c>: read the channel's VIPs.</summary>
    public const string ChannelReadVips = "channel:read:vips";
    /// <summary><c>chat:edit</c>: send chat messages over IRC.</summary>
    public const string ChatEdit = "chat:edit";
    /// <summary><c>chat:read</c>: read chat messages over IRC.</summary>
    public const string ChatRead = "chat:read";
    /// <summary><c>clips:edit</c>: create clips.</summary>
    public const string ClipsEdit = "clips:edit";
    /// <summary><c>editor:manage:clips</c>: download clips and create clips from videos as an editor of the channel.</summary>
    public const string EditorManageClips = "editor:manage:clips";
    /// <summary><c>moderation:read</c>: read the channel's moderators, bans, timeouts and AutoMod settings.</summary>
    public const string ModerationRead = "moderation:read";
    /// <summary><c>moderator:manage:announcements</c>: send announcements in channels the user moderates.</summary>
    public const string ModeratorManageAnnouncements = "moderator:manage:announcements";
    /// <summary><c>moderator:manage:automod</c>: approve or deny messages held by AutoMod in channels the user moderates.</summary>
    public const string ModeratorManageAutomod = "moderator:manage:automod";
    /// <summary><c>moderator:manage:automod_settings</c>: change the AutoMod settings of channels the user moderates.</summary>
    public const string ModeratorManageAutomodSettings = "moderator:manage:automod_settings";
    /// <summary><c>moderator:manage:banned_users</c>: ban, time out and unban users in channels the user moderates.</summary>
    public const string ModeratorManageBannedUsers = "moderator:manage:banned_users";
    /// <summary><c>moderator:manage:blocked_terms</c>: manage the blocked terms of channels the user moderates.</summary>
    public const string ModeratorManageBlockedTerms = "moderator:manage:blocked_terms";
    /// <summary><c>moderator:manage:chat_messages</c>: delete chat messages and manage pinned messages in channels the user moderates.</summary>
    public const string ModeratorManageChatMessages = "moderator:manage:chat_messages";
    /// <summary><c>moderator:manage:chat_settings</c>: change the chat settings of channels the user moderates.</summary>
    public const string ModeratorManageChatSettings = "moderator:manage:chat_settings";
    /// <summary><c>moderator:manage:guest_star</c>: manage Guest Star in channels where the user is a Guest Star moderator.</summary>
    public const string ModeratorManageGuestStar = "moderator:manage:guest_star";
    /// <summary><c>moderator:manage:shield_mode</c>: turn Shield Mode on and off in channels the user moderates.</summary>
    public const string ModeratorManageShieldMode = "moderator:manage:shield_mode";
    /// <summary><c>moderator:manage:shoutouts</c>: send Shoutouts in channels the user moderates.</summary>
    public const string ModeratorManageShoutouts = "moderator:manage:shoutouts";
    /// <summary><c>moderator:manage:suspicious_users</c>: change the suspicious user status in channels the user moderates.</summary>
    public const string ModeratorManageSuspiciousUsers = "moderator:manage:suspicious_users";
    /// <summary><c>moderator:manage:unban_requests</c>: resolve unban requests in channels the user moderates.</summary>
    public const string ModeratorManageUnbanRequests = "moderator:manage:unban_requests";
    /// <summary><c>moderator:manage:warnings</c>: warn users in channels the user moderates.</summary>
    public const string ModeratorManageWarnings = "moderator:manage:warnings";
    /// <summary><c>moderator:read:automod_settings</c>: read the AutoMod settings of channels the user moderates.</summary>
    public const string ModeratorReadAutomodSettings = "moderator:read:automod_settings";
    /// <summary><c>moderator:read:banned_users</c>: read bans and unbans in channels the user moderates.</summary>
    public const string ModeratorReadBannedUsers = "moderator:read:banned_users";
    /// <summary><c>moderator:read:blocked_terms</c>: read the blocked terms of channels the user moderates.</summary>
    public const string ModeratorReadBlockedTerms = "moderator:read:blocked_terms";
    /// <summary><c>moderator:read:chat_messages</c>: read deleted and pinned chat messages in channels the user moderates.</summary>
    public const string ModeratorReadChatMessages = "moderator:read:chat_messages";
    /// <summary><c>moderator:read:chat_settings</c>: read the chat settings of channels the user moderates.</summary>
    public const string ModeratorReadChatSettings = "moderator:read:chat_settings";
    /// <summary><c>moderator:read:chatters</c>: read who is in the chat room of channels the user moderates.</summary>
    public const string ModeratorReadChatters = "moderator:read:chatters";
    /// <summary><c>moderator:read:followers</c>: read the followers of channels the user moderates.</summary>
    public const string ModeratorReadFollowers = "moderator:read:followers";
    /// <summary><c>moderator:read:guest_star</c>: read Guest Star details in channels where the user is a Guest Star moderator.</summary>
    public const string ModeratorReadGuestStar = "moderator:read:guest_star";
    /// <summary><c>moderator:read:moderators</c>: read the moderators of channels the user moderates.</summary>
    public const string ModeratorReadModerators = "moderator:read:moderators";
    /// <summary><c>moderator:read:shield_mode</c>: read the Shield Mode status of channels the user moderates.</summary>
    public const string ModeratorReadShieldMode = "moderator:read:shield_mode";
    /// <summary><c>moderator:read:shoutouts</c>: read the Shoutouts of channels the user moderates.</summary>
    public const string ModeratorReadShoutouts = "moderator:read:shoutouts";
    /// <summary><c>moderator:read:suspicious_users</c>: read messages from and the status of suspicious users in channels the user moderates.</summary>
    public const string ModeratorReadSuspiciousUsers = "moderator:read:suspicious_users";
    /// <summary><c>moderator:read:unban_requests</c>: read the unban requests of channels the user moderates.</summary>
    public const string ModeratorReadUnbanRequests = "moderator:read:unban_requests";
    /// <summary><c>moderator:read:vips</c>: read the VIPs of channels the user moderates.</summary>
    public const string ModeratorReadVips = "moderator:read:vips";
    /// <summary><c>moderator:read:warnings</c>: read the warnings in channels the user moderates.</summary>
    public const string ModeratorReadWarnings = "moderator:read:warnings";
    /// <summary><c>user:bot</c>: join chat rooms as the user, appear as a bot and perform chat actions as the user.</summary>
    public const string UserBot = "user:bot";
    /// <summary><c>user:edit</c>: change the user's description.</summary>
    public const string UserEdit = "user:edit";
    /// <summary><c>user:edit:broadcast</c>: read and change the user's broadcasting configuration, including extensions.</summary>
    public const string UserEditBroadcast = "user:edit:broadcast";
    /// <summary><c>user:manage:blocked_users</c>: block and unblock users for the user.</summary>
    public const string UserManageBlockedUsers = "user:manage:blocked_users";
    /// <summary><c>user:manage:chat_color</c>: change the color of the user's name in chat.</summary>
    public const string UserManageChatColor = "user:manage:chat_color";
    /// <summary><c>user:manage:whispers</c>: send and receive whispers as the user.</summary>
    public const string UserManageWhispers = "user:manage:whispers";
    /// <summary><c>user:read:blocked_users</c>: read the user's block list.</summary>
    public const string UserReadBlockedUsers = "user:read:blocked_users";
    /// <summary><c>user:read:broadcast</c>: read the user's broadcasting configuration, including extensions.</summary>
    public const string UserReadBroadcast = "user:read:broadcast";
    /// <summary><c>user:read:chat</c>: receive chat messages and notifications as the user.</summary>
    public const string UserReadChat = "user:read:chat";
    /// <summary><c>user:read:email</c>: read the user's email address.</summary>
    public const string UserReadEmail = "user:read:email";
    /// <summary><c>user:read:emotes</c>: read the emotes available to the user.</summary>
    public const string UserReadEmotes = "user:read:emotes";
    /// <summary><c>user:read:follows</c>: read the channels the user follows.</summary>
    public const string UserReadFollows = "user:read:follows";
    /// <summary><c>user:read:moderated_channels</c>: read the channels the user moderates.</summary>
    public const string UserReadModeratedChannels = "user:read:moderated_channels";
    /// <summary><c>user:read:subscriptions</c>: check whether the user subscribes to a channel.</summary>
    public const string UserReadSubscriptions = "user:read:subscriptions";
    /// <summary><c>user:read:whispers</c>: receive whispers sent to the user.</summary>
    public const string UserReadWhispers = "user:read:whispers";
    /// <summary><c>user:write:chat</c>: send chat messages as the user.</summary>
    public const string UserWriteChat = "user:write:chat";
    /// <summary><c>whispers:read</c>: receive whispers sent to the user (retired).</summary>
    [Obsolete("Twitch removed whispers:read from the scope reference in November 2026. Use user:read:whispers or user:manage:whispers.")]
    public const string WhispersRead = "whispers:read";
}
