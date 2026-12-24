using System.Text.Json.Serialization;

namespace TwitchDock.Helix.Models;

/// <summary>Send Whisper. The user IDs are sent as query parameters, the message as the body.</summary>
public sealed class SendWhisperRequest
{
    /// <summary>The sender; must match the token's user and have a verified phone number.</summary>
    [JsonIgnore]
    public string FromUserId { get; init => field = value ?? ""; } = "";
    /// <summary>The recipient.</summary>
    [JsonIgnore]
    public string ToUserId { get; init => field = value ?? ""; } = "";
    /// <summary>The message: at most 500 characters when the recipient has never whispered the sender, otherwise at most 10,000.</summary>
    public required string Message { get; init; }
}
