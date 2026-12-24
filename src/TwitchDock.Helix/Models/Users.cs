namespace TwitchDock.Helix.Models;

/// <summary>Parameters of Update User.</summary>
public sealed class UpdateUserRequest
{
    /// <summary>The new channel description, at most 300 characters. An empty string removes it.</summary>
    public string? Description { get; init; }
}

/// <summary>Filters for Get User Block List.</summary>
public sealed record GetUserBlockListRequest
{
    /// <summary>The broadcaster's user ID.</summary>
    public required string BroadcasterId { get; init; }
    /// <summary>Up to 100 user IDs to check. When set, Twitch ignores First and After, returns no cursor and only the listed users that are blocked.</summary>
    public IReadOnlyList<string> UserIds { get; init => field = value ?? []; } = [];
    /// <summary>The page size: 1 to 100. Twitch uses 20 when null.</summary>
    public int? First { get; init; }
    /// <summary>The cursor of the page to get, taken from <c>Pagination.Cursor</c> of the previous page; null gets the first page.</summary>
    public string? After { get; init; }
}

/// <summary>A user the broadcaster has blocked.</summary>
public sealed class BlockedUser
{
    /// <summary>The blocked user's user ID.</summary>
    public required string UserId { get; init; }
    /// <summary>The blocked user's login name.</summary>
    public required string UserLogin { get; init; }
    /// <summary>The blocked user's display name.</summary>
    public required string DisplayName { get; init; }
}

/// <summary>Parameters of Block User.</summary>
public sealed class BlockUserRequest
{
    /// <summary>The user to block.</summary>
    public required string TargetUserId { get; init; }
    /// <summary>Where the harassment took place: <c>chat</c> or <c>whisper</c>.</summary>
    public string? SourceContext { get; init; }
    /// <summary>Why the user is blocked: <c>harassment</c>, <c>spam</c> or <c>other</c>.</summary>
    public string? Reason { get; init; }
}

/// <summary>An extension the user has installed.</summary>
public sealed class InstalledUserExtension
{
    /// <summary>The extension's ID.</summary>
    public required string Id { get; init; }
    /// <summary>The extension's version.</summary>
    public required string Version { get; init; }
    /// <summary>The extension's name.</summary>
    public required string Name { get; init; }
    /// <summary>Whether the extension is configured and can be activated.</summary>
    public bool CanActivate { get; init; }
    /// <summary>The slots the extension can be activated in: <c>component</c>, <c>mobile</c>, <c>overlay</c> and/or <c>panel</c>.</summary>
    public IReadOnlyList<string> Type { get; init => field = value ?? []; } = [];
}

/// <summary>A user's activated extensions.</summary>
public sealed class UserActiveExtensionsResponse
{
    /// <summary>The activated extensions by kind of slot.</summary>
    public UserActiveExtensions Data { get; init => field = value ?? new(); } = new();
}

/// <summary>A user's activated extensions, grouped by kind of slot.</summary>
public sealed class UserActiveExtensions
{
    /// <summary>The panel extensions, keyed by slot.</summary>
    public IReadOnlyDictionary<string, ActiveUserExtension> Panel { get; init => field = value ?? new Dictionary<string, ActiveUserExtension>(); } = new Dictionary<string, ActiveUserExtension>();
    /// <summary>The video overlay extension, keyed by slot.</summary>
    public IReadOnlyDictionary<string, ActiveUserExtension> Overlay { get; init => field = value ?? new Dictionary<string, ActiveUserExtension>(); } = new Dictionary<string, ActiveUserExtension>();
    /// <summary>Keyed by slot; Get User Active Extensions always returns the keys 1, 2 and 3.</summary>
    public IReadOnlyDictionary<string, ActiveUserComponentExtension> Component { get; init => field = value ?? new Dictionary<string, ActiveUserComponentExtension>(); } = new Dictionary<string, ActiveUserComponentExtension>();
}

/// <summary>The extension in one slot.</summary>
public class ActiveUserExtension
{
    /// <summary>Whether an extension is activated in this slot. When false, the other properties are null.</summary>
    public bool Active { get; init; }
    /// <summary>The extension's ID.</summary>
    public string? Id { get; init; }
    /// <summary>The extension's version.</summary>
    public string? Version { get; init; }
    /// <summary>The extension's name.</summary>
    public string? Name { get; init; }
}

/// <summary>The video component extension in one slot, with its position.</summary>
public sealed class ActiveUserComponentExtension : ActiveUserExtension
{
    /// <summary>The x-coordinate at which the component is placed.</summary>
    public int? X { get; init; }
    /// <summary>The y-coordinate at which the component is placed.</summary>
    public int? Y { get; init; }
}

/// <summary>Body of Update User Extensions.</summary>
public sealed class UpdateUserExtensionsRequest
{
    /// <summary>The slots to change.</summary>
    public required UserExtensionUpdates Data { get; init; }
}

/// <summary>The extension slots to change. Null leaves a kind of slot unchanged.</summary>
public sealed class UserExtensionUpdates
{
    /// <summary>The panel slots to change, keyed by slot number starting with <c>1</c>.</summary>
    public IReadOnlyDictionary<string, UserExtensionActivation>? Panel { get; init; }
    /// <summary>The video overlay slot to change, keyed by slot number starting with <c>1</c>.</summary>
    public IReadOnlyDictionary<string, UserExtensionActivation>? Overlay { get; init; }
    /// <summary>The video component slots to change, keyed by slot number starting with <c>1</c>.</summary>
    public IReadOnlyDictionary<string, UserComponentExtensionActivation>? Component { get; init; }
}

/// <summary>Activates or deactivates the extension in one slot.</summary>
public class UserExtensionActivation
{
    /// <summary>True activates the extension, false deactivates the slot.</summary>
    public required bool Active { get; init; }
    /// <summary>The extension to activate. Required when <see cref="Active"/> is true.</summary>
    public string? Id { get; init; }
    /// <summary>The extension version to activate. Required when <see cref="Active"/> is true.</summary>
    public string? Version { get; init; }
}

/// <summary>Activates or deactivates a video component extension and sets its position.</summary>
public sealed class UserComponentExtensionActivation : UserExtensionActivation
{
    /// <summary>The x-coordinate at which the component is placed.</summary>
    public int? X { get; init; }
    /// <summary>The y-coordinate at which the component is placed.</summary>
    public int? Y { get; init; }
}

/// <summary>The users to get: at most 100 IDs and login names in total. Without any, Twitch returns the token's user.</summary>
public sealed record GetUsersRequest
{
    /// <summary>The user IDs to look up.</summary>
    public IReadOnlyList<string> Ids { get; init => field = value ?? []; } = [];
    /// <summary>The login names to look up.</summary>
    public IReadOnlyList<string> Logins { get; init => field = value ?? []; } = [];
}

/// <summary>A Twitch user account.</summary>
public sealed class TwitchUser
{
    /// <summary>The user's ID. It never changes, unlike the login name.</summary>
    public required string Id { get; init; }
    /// <summary>The user's login name.</summary>
    public required string Login { get; init; }
    /// <summary>The user's display name.</summary>
    public required string DisplayName { get; init; }
    /// <summary><c>admin</c>, <c>global_mod</c>, <c>staff</c> or an empty string for a normal user.</summary>
    public string Type { get; init => field = value ?? ""; } = "";
    /// <summary><c>affiliate</c>, <c>partner</c> or an empty string for a normal broadcaster.</summary>
    public string BroadcasterType { get; init => field = value ?? ""; } = "";
    /// <summary>The user's description of their channel.</summary>
    public string Description { get; init => field = value ?? ""; } = "";
    /// <summary>The URL of the user's profile image.</summary>
    public string ProfileImageUrl { get; init => field = value ?? ""; } = "";
    /// <summary>The URL of the user's offline image; may be empty.</summary>
    public string OfflineImageUrl { get; init => field = value ?? ""; } = "";
    /// <summary>Deprecated by Twitch; its value is not valid and must not be used.</summary>
    public long ViewCount { get; init; }
    /// <summary>The verified e-mail address. Returned only for the token's own user with the <c>user:read:email</c> scope; otherwise null.</summary>
    public string? Email { get; init; }
    /// <summary>When the account was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }
}
