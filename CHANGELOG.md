# Changelog

All notable changes are listed here. The project follows [Semantic Versioning](https://semver.org/); see [releases](docs/releases.md#versioning).

## 1.0.0 (2026-12-24)

The first stable version ([release notes](docs/release-notes/1.0.0.md)). The complete SDK was reviewed and tested against a local Twitch that follows the official reference; the defects found are fixed below. From now on the public API follows semantic versioning.

**Source changes since rc.9:** Twitch documents these values as null in some cases, so they are nullable now. Migration: check for null, for example `team.CreatedAt?.Year` or `pin.Message?.Text`.

- `ChannelTeam` and `TwitchTeam`: `CreatedAt` and `UpdatedAt` are `DateTimeOffset?`, `ThumbnailUrl` is `string?`. A null date made the whole response fail before.
- `PinnedChatMessage.Message` is `PinnedChatMessageContent?`.
- `ChannelChatNotificationEvent.ChatterUserId`, `ChatterUserName` and `ChatterUserLogin` are `string?`; they are null when the chatter is anonymous, for example for an anonymous gift.
- `EventSubSubscriptions.DropEntitlementGrantV1` allows only the webhook transport, as Twitch documents. With a conduit, the SDK now refuses it before Twitch does.

**Added:**

- An English XML summary on every public type and member, shown by editors on hover. The build fails when one is missing.
- `ChatNotificationPayItForward.RecipientUserId`, `RecipientUserName` and `RecipientUserLogin`.
- An acceptance suite, a [live check](docs/live-verification.md#check-it-with-your-own-channel) for your own channel and `tools/Test-Release.ps1` in the repository ([testing](docs/testing.md)).

**Fixed:**

- `HttpClient.Timeout` also covers the body of Helix responses. A connection that stalled in the middle of a response blocked the caller forever when no cancellation token was passed.
- The `Authorization` header is hidden in the trace logs of `IHttpClientFactory` for clients registered with `AddTwitchDock`.
- `TwitchApiException` keeps the HTTP status when the error response breaks off.
- A connection that breaks during the hourly token validation is retried instead of stopping the host.
- `FileTokenStore` flushes the new file to disk before it replaces the old one, so a power failure cannot leave an empty login.

## 1.0.0-rc.9 (2026-12-24)

Follows Twitch's corrected Extensions reference of 2026-12-23 ([Twitch changelog](https://dev.twitch.tv/docs/change-log/)). All twelve Extensions endpoints were reviewed; no public members were added or removed.

**Source change:** `ExtensionBitsProduct.Cost` is `ExtensionProductCost?`, because Twitch documents it as null for a product without a required amount. The binary interface is unchanged, but code with nullable reference types enabled may get a new compiler warning. Migration: check for null before reading `Amount`.

- **Fix:** `UpdateExtensionBitsProductAsync` limits `DisplayName` to 255 bytes of UTF-8 instead of 255 characters, as Twitch does. Names with many non-ASCII characters are now rejected locally instead of by Twitch.
- `GetExtensionConfigurationSegmentsAsync` accepts a `BroadcasterId` when only the global segment is requested; Twitch ignores it. `SetExtensionConfigurationSegmentAsync` still rejects it.
- Documentation: `ExtensionPubSubTargets.Whisper` needs the viewer's **opaque** user ID; `TwitchExtension.State` values are `Assets Uploaded`, `In Review`, `Pending Action` and `Testing` (previously documented without spaces and as `InTest`); `ExtensionComponentView.TargetHeight` runs from 100 to 10000; segment and Bits product updates reset omitted fields; existing secrets expire 65 minutes after a new one becomes active.

## 1.0.0-rc.8 (2026-12-22)

Follows the Twitch documentation changes up to 2026-12-22 ([Twitch changelog](https://dev.twitch.tv/docs/change-log/)). No members were removed.

**Added:**

- Custom Power-up management (public beta): `BitsClient.CreateCustomPowerUpAsync`, `UpdateCustomPowerUpAsync` and `DeleteCustomPowerUpAsync`, and `TwitchScopes.ChannelManagePowerUps`.
- `GetCustomPowerUpsRequest.OnlyManageableRewards`. `GetCustomPowerUpsAsync` and `ChannelCustomPowerUpRedemptionAddV1` accept `channel:manage:power_ups` as an alternative to `bits:read`; `GetCustomPowerUpsAsync` also accepts app tokens. The `bits:read` scope of the EventSub spec therefore moved from `RequiredScopes` to `AnyOfScopes`.
- `IsFreeTrial` on `BroadcasterSubscription`, `UserSubscription`, `ChannelSubscribeEvent`, `ChannelSubscriptionEndEvent`, `ChatNotificationSub` and `ChatNotificationResub`, and `IrcUserNoticeParameters.IsFreeTrial`.
- Authorization code flow with PKCE for apps without a client secret: `TwitchOAuthClient.CreateCodeVerifier`, `CreateCodeChallenge`, `CreatePkceAuthorizationUri` and `ExchangePkceCodeAsync`.

**Fix:** the charity amount of `channel.chat.notification` reads `decimal_places`, the field name Twitch corrected in November 2026; the SDK only knew `decimal_place`. Use the new `ChatNotificationCharityAmount.DecimalPlaces`; `DecimalPlace` is an obsolete alias and the old JSON name is still read.

Documentation covers the third component extension slot and the `mythic` Hype Train type.

## 1.0.0-rc.7 (2026-11-26)

Brings the SDK in line with the rebuilt Twitch reference (snapshot 2026-11-25). Twitch changed 38 Helix sections; each was reviewed. Some response types change, so code that reads them must be updated ([release notes](docs/release-notes/1.0.0-rc.7.md)).

**Breaking (response types that did not match what Twitch sends):**

- `AdSchedule.SnoozeRefreshAt`, `NextAdAt`, `LastAdAt` and `AdSnoozeResult.SnoozeRefreshAt`, `NextAdAt` are `DateTimeOffset?` instead of `string`. Twitch sends Unix timestamps in seconds, which the old string properties could not read; 0 becomes null. RFC3339 strings are still accepted. Migration: replace string checks such as `NextAdAt == ""` with `NextAdAt is null`.
- `StreamMarker.Url` reads the field `URL`, which Twitch sends (the old reference table said `url`; its example already showed `URL`).
- `ScheduleSegment.EndTime` is `DateTimeOffset?` (null when a segment has no duration) and `TwitchVideo.PublishedAt` is `DateTimeOffset?` (null for unpublished videos).
- Schedule segment `Duration` is sent as a JSON number instead of a string, as the reference now documents.
- Guest Star (beta): Update Channel Guest Star Settings uses PATCH instead of PUT; `GroupLayout` accepts only `TILED` and `SCREENSHARE`; an update must set a field or `RegenerateBrowserSources = true`. Read operations need `channel:read:guest_star`/`channel:manage:guest_star` when `moderator_id` is the broadcaster and `moderator:read:guest_star`/`moderator:manage:guest_star` otherwise; management operations need `channel:manage:guest_star` or `moderator:manage:guest_star` the same way. `GuestStarChannelSettings.BrowserSourceToken` is nullable (null for moderators).
- `AddSuspiciousStatusToChatUserAsync` and `RemoveSuspiciousStatusFromChatUserAsync` check that a user token belongs to `moderator_id`.
- `GetUnbanRequestsAsync` rejects `First` above 100. `ModifyChannelInformationAsync` rejects more than 6 content classification labels and `MatureGame`. `CreateEventSubSubscriptionAsync` requires `IsBatchingEnabled = true` for drop.entitlement.grant and rejects it for other types.

**Obsolete (removed by Twitch, kept until a major release):** `TwitchScopes.WhispersRead` (use `UserReadWhispers` or `UserManageWhispers`); `Before` on `GetClipsRequest`, `GetTopGamesRequest`, `GetBannedUsersRequest` and `GetStreamMarkersRequest` (still forwarded); `TwitchPoll.BitsVotingEnabled`, `BitsPerVote` and `PollChoice.BitsVotes`; `GuestStarUpdateSlotSettingsRequest.Volume` (still forwarded, no longer a setting on its own); `GuestStarGuest.AudioSettings`/`VideoSettings` (same objects as the new `Audio`/`Video`, both JSON names are read) and `UserDisplayName`/`UserLogin` (empty unless Twitch sends them).

**Added:** `EventSubSubscription.IsBatchingEnabled`; `ExtensionViews.LiveConfig` and the deprecated component fields `AspectWidth`, `AspectHeight`, `Size`, `Zoom`, `ZoomPixels`; `GetUserBlockListRequest.UserIds`; `user:edit:broadcast` as an alternative scope for Modify Channel Information and Create Stream Marker, `channel:manage:extensions` for Update User Extensions and `user:manage:blocked_users` for Get User Block List; video `Language` with several comma-separated codes and with `UserId`, and cursors and enumeration for game listings.

`tools/Update-ScopeConstants.ps1` keeps retired scopes as `[Obsolete]` constants. Documentation for the affected groups follows the new reference.

## 1.0.0-rc.6 (2026-10-15)

Fixes EventSub WebSocket clients going offline on `session_reconnect` ([release notes](docs/release-notes/1.0.0-rc.6.md)).

- **Fix:** `EventSubWebSocketClient.RunAsync` no longer ends with `JsonException` when Twitch sends a `session_reconnect` URL outside the configured origin, which happened several times a week in production and left the host offline until it restarted the client. With the default endpoint the client now follows any `wss://` host under `twitch.tv` on port 443 (exact host or a `.twitch.tv` suffix, so `eviltwitch.tv` and `eventsub.wss.twitch.tv.evil.com` are rejected). A custom endpoint, such as the Twitch CLI mock server, keeps the exact scheme, host and port comparison. URLs with user info are never followed.
- A reconnect URL that is not allowed is handled like a lost connection: the client closes the old socket, backs off, opens a fresh session on the configured endpoint and calls `onSession` with `resubscribe: true`. It logs a warning with scheme, host and path only; the query, which can carry a challenge token, is left out.
- `EventSubWebSocketClient` accepts an optional `ILogger<EventSubWebSocketClient>` as its last constructor parameter, like `TwitchIrcClient`; `AddTwitchDock` passes the container's logger. Source compatible; code compiled against rc.5 must be rebuilt.

## 1.0.0-rc.5 (2026-10-12)

Security hardening after a review of `SECURITY.md` against the code, no breaking changes ([release notes](docs/release-notes/1.0.0-rc.5.md)).

- Security: the `error` field of OAuth error responses is reduced to known HTTP status phrases and RFC 6749 codes before it reaches `TwitchApiException.Error` and the exception message, as the `message` field already was; unknown text is dropped.
- `SECURITY.md` documents `FileTokenStore`, logging and release integrity.

## 1.0.0-rc.4 (2026-10-12)

Fixes found in live tests against Twitch, no breaking changes ([release notes](docs/release-notes/1.0.0-rc.4.md)).

- **Fix:** `EventSubWebSocketClient` waits `keepalive_timeout_seconds` plus 5 seconds before treating a session as lost. Twitch sends its keepalive when the window ends, so a keepalive or notification arriving a few milliseconds late made the client reconnect and lose the notifications in flight (found in a live test).
- `TwitchIrcClient` logs each failed connection attempt as one warning line with the reason; the stack trace moved to debug level, so a network outage no longer floods the log.
- OAuth errors name Twitch's reason in the exception message, for example `Twitch OAuth request failed with HTTP 400 (missing_client_secret).`; previously only `TwitchApiException.Error` carried it.
- Tutorial step 7: a Confidential app needs its client secret to renew the login. The bot now asks for it up front and stops with a clear message when it is missing, instead of requesting a new login at every start (found in a live test).

## 1.0.0-rc.3 (2026-10-11)

Third release candidate: easier long-running bots and typed notice kinds, no breaking changes ([release notes](docs/release-notes/1.0.0-rc.3.md)).

- `ChannelChatNotificationEvent.Kind` returns the notice type as `ChatNotificationKind` (`Sub`, `Resub`, `SubGift`, `Raid`, `Announcement`, `WatchStreak` and the other documented values, `Unknown` for newer ones); `IsSharedChat` tells whether the details are in the `SharedChat*` property. `NoticeType` is unchanged.
- `FileTokenStore` saves a `RefreshingTokenProvider` authorization to a JSON file (atomic replace, user-only permissions on Linux and macOS) so bots restart without signing in again; `SaveAsync` matches the `persist` callback. Tutorial step 7 now builds a bot that signs in once.
- `IrcUserNotice.Kind` returns the notice kind as `IrcUserNoticeKind` (`Sub`, `Resub`, `SubGift`, `Raid`, `Announcement`, `ViewerMilestone` and the other documented `msg-id` values, `Unknown` for newer ones). `IrcUserNoticeParameters` names the documented `msg-param-*` tags, so `TryGetInt32Parameter(IrcUserNoticeParameters.CumulativeMonths, ...)` replaces hand-typed strings. `MsgId` and `Parameters` are unchanged.

## 1.0.0-rc.2 (2026-10-10)

Second release candidate. No public API changes; the packages are easier to find, install and learn ([release notes](docs/release-notes/1.0.0-rc.2.md)).

- Packages are published on nuget.org through trusted publishing and to GitHub Packages, in addition to the GitHub release assets.
- Package icon, a description per package and more NuGet tags. The package README is the new README with runnable bot, event, API and ASP.NET Core examples and a "which package do I need?" guide.
- English and German tutorials rewritten around the NuGet packages: own project, chat bot, alerts, API calls and a long-running bot.
- Dependencies: Microsoft.Extensions.Logging.Abstractions 8.0.3, Microsoft.Extensions.Http 8.0.1. Dependabot groups updates and keeps Microsoft.Extensions on the 8.x line.
- Feature request and pull request templates; questions are directed to GitHub Discussions.

## 1.0.0-rc.1 (2026-10-09)

First public release candidate under the TwitchDock.NET name. Every Helix endpoint (149) and EventSub type/version (83) in the pinned documentation of 2026-10-09 meets the definition of done ([coverage](docs/coverage.md)). Selected real-credential authentication, API and chat checks passed; broader live verification remains open ([report](docs/live-verification.md), [roadmap](docs/roadmap.md)).

### Publication and onboarding

- Renamed packages, namespaces, projects and `AddTwitchSdk` from the unpublished `TwitchSdk` name to `TwitchDock` / `AddTwitchDock`. Live-test and API-snapshot environment variables now use the `TWITCHDOCK_` prefix.
- English and German READMEs, step-by-step tutorials and release notes; repository metadata and private security reporting links.
- The chat sample supports interactive device login without a pre-supplied token, defaults to the user's own channel, and accepts `!ping` from that account for a single-account test.
- GitHub releases attach all six NuGet packages, a zip bundle of them and SHA-256 checksums after the full CI checks succeed. The same packages are published to nuget.org through trusted publishing after maintainer approval, and to GitHub Packages.
- CLI webhook integration tests explicitly bind IPv4 loopback so the Linux listener matches the Twitch CLI's IPv4 connection.

### Breaking changes since 0.1.0-alpha.1

- `TwitchDock.Chat.ChatMessage` and its companion types (`ChatMessageContent`, `ChatFragment`, `ChatBadge`, `ChatCheer`, `ChatCheermote`, `ChatEmote`, `ChatMention`, `ChatGif`, `ChatReply`, `ChatJsonContext`) were removed. `TwitchChatClient.TryReadMessage` now returns EventSub's `ChannelChatMessageEvent`; property names are unchanged, nested types are now `ChatMessageBody`, `ChatMessageFragment`, `ChatMessageBadge` and so on ([migration notes](docs/eventsub-chat-automod.md#chat-module-0x-breaking-change)).
- `TwitchChatClient.SubscribeAsync` now subscribes through the typed `channel.chat.message` spec, so a token without `user:read:chat`, an app token or another user's token fails with `TwitchAuthorizationException` before the request.
- `ScheduleVacation.StartTime` and `EndTime` are nullable; an empty vacation object reads as null timestamps.
- Null request lists now mean "no filter", the same as empty lists, and response properties with defaults keep them when Twitch omits a field.
- `TwitchOAuthClient` takes optional `TimeProvider` and `OpenIdSigningKeyCache` constructor parameters (source compatible, binary breaking).
- `ValidateIdTokenAsync` requires the expected nonce; flows without a nonce use `ValidateIdTokenWithoutNonceAsync`. `ImplicitGrantCallback.AccessToken` is nullable for ID-token-only responses.
- `TwitchHttpClient` accepts only allow-listed endpoint paths (`[A-Za-z0-9_-]` segments separated by `/`).
- `MessageDeduplicator` evicts the oldest ID when full (100,000 IDs, eleven minutes by default); the previous fail-closed behavior is `throwWhenFull: true` and raises `EventSubDeduplicationException`.

### Security and robustness (review follow-ups)

- Fixed a bearer-token exfiltration path: leading whitespace or control characters in an endpoint path could resolve to another host. The resolved URI must now keep the configured origin.
- OpenID Connect: required nonce, `at_hash` and `azp` checks, 16 KiB token limit, and a shared signing-key cache with single-flight refresh, one-hour key expiry and negative caching.
- EventSub: undeserializable events are reported through `EventSubEventRouter.OnDeserializationError` instead of stopping the client; the webhook handler checks the message-type header against the signed body; WebSocket session migration survives the old socket closing first; reconnect backoff has jitter; connections accept plain `ws://` only for loopback addresses.
- `RefreshingTokenProvider` runs refresh and persistence independent of the caller's cancellation (bounded by a timeout) and briefly replays a failed refresh instead of hammering the token endpoint.
- Response size caps (`TwitchHttpOptions.MaxResponseContentBytes`, 32 MiB; OAuth 1 MiB), `TwitchApiException.RetryAfter` for 429s that are not retried, `TwitchHttpOptions.EnsureValid()` called at registration, device polling defaults for missing `expires_in`/`interval`.
- IRC: reconnect backoff grows for accept-then-drop servers and fast RECONNECTs, writes are bounded by the keepalive timeout and no longer use the caller's cancellation, transient TLS handshake failures are retried, join/part races and long PING origins are handled, loopback-only plain endpoints, bounded connection disposal.
- CI: actions pinned to commit SHAs without persisted credentials, and the Twitch CLI download is verified against the release checksums.

### Core

- Plain `http://` base addresses are accepted on loopback hosts for local mock servers such as the Twitch CLI.
- `EmptyStringAsNullDateTimeOffsetConverter` reads empty-string timestamps as null.
- Clearer authorization messages when an operation accepts no OAuth token at all (Extension JWT endpoints).

### Authentication

- Device code flow polling with `WaitForDeviceAuthorizationAsync` (`authorization_pending`, `slow_down`, expiry).
- Callback parsing with `TwitchOAuthCallbacks.ParseAuthorizationCode` and `ParseImplicitGrant`: constant-time state check, error reporting through `TwitchOAuthCallbackException`, rejection of repeated parameters.
- OpenID Connect: `CreateOpenIdAuthorizationUri` with claims requests, `ValidateIdTokenAsync` (RS256 signature against Twitch's JWKS, issuer, audience, lifetime, nonce) and `GetUserInfoAsync`.
- `TokenValidationLoop` tries one refresh when Twitch rejects the token with 401.

### Helix

- Moderation enforcement: AutoMod check, held messages and settings, bans and timeouts, unban requests, blocked terms, chat message deletion.
- Moderation roles and safety: moderated channels, moderators, VIPs, Shield Mode, warnings, suspicious users.
- The moderation endpoints validate parameters locally, preflight known token scopes, kind and user, and offer enumerators for paginated lists.
- Chat catalog: chatters, channel, global, set and user emotes with templates, chat badges.
- Chat settings, announcements, Shoutouts, pins, chat colors and shared chat sessions.
- Extensions (12 endpoints) with EBS support through `ExtensionSecret`, `ExtensionJwt` and `ExtensionJwtTokenProvider` (minimum JWT lifetime 30 seconds).
- Drops entitlements (empty entitlement ID lists are rejected locally), Guest Star (12 endpoints, public beta), Tags (obsolete, deprecated by Twitch), content classification labels, Get Authorization by User and custom Power-ups.

### EventSub

- Typed subscription factories (`EventSubSubscriptions`) and event definitions (`EventSubEvents`) for all 83 type/versions: chat and AutoMod, moderation and channel, monetization and interaction, community and system (including Guest Star beta and batched Drops), with per-type scopes, authorizing user and transports.
- Typed `CreateEventSubSubscriptionAsync(spec, transport)` and `SubscribeWebSocketAsync(spec, sessionId)` with WebSocket preflight and app-token enforcement for webhooks and conduits.
- `EventSubEventRouter`, `TryReadEvent` on messages and payloads, and a registry (`EventSubEvents.All`, `TryGetDefinition`).
- `EventSubWebhookHandler`: framework-independent verification, callback challenge, deduplication and dispatch; handler failures release the message ID so Twitch retries.
- `EventSubWebSocketClient` accepts a `ws://` endpoint on loopback hosts for the Twitch CLI mock server.
- Batched payloads (`events`) and `is_batching_enabled` for `drop.entitlement.grant`.
- Models tolerate documented payload variants (charity `broadcaster_*` and `broadcaster_user_*` fields, missing `stream.offline` and unban request IDs).

### Chat

- IRC transport in `TwitchDock.Chat.Irc`: `TwitchIrcClient` (login with one refresh, rejoin, keepalive, reconnects, rate limits), `IrcMessage` IRCv3 parser and serializer, typed views, `IrcMessageRouter`, rate limiters, WebSocket and TCP connections.

### DependencyInjection

- `AddTwitchTokenValidation` registers a hosted service that validates at startup and hourly, retries transient failures a bounded number of times and faults on invalid tokens, which stops the host under the default host settings.
- `AddTwitchIrc` registers `TwitchIrcClient` with the configured token provider.

### Build, tests and documentation

- Trimming and AOT analyzers on all libraries; native AOT smoke runs of the packed SDK on net8.0 and net10.0.
- XML documentation files ship in the packages.
- Public API snapshot tests detect breaking changes.
- Integration tests against the Twitch CLI mock API, mock EventSub WebSocket server and CLI-signed webhooks.
- CI: test matrix (Ubuntu and Windows, net8.0 and net10.0) with the coverage release gate, integration job, pack with package smoke and native AOT; weekly `api-drift` workflow; Dependabot.
- Documentation index, authentication and EventSub guides, testing guide, generated coverage report (`tools/New-CoverageReport.ps1`), chat bot and webhook host samples.

## 0.1.0-alpha.1 (not published)

- Create independent .NET 8/.NET 10 modules and a pinned official API inventory.
- Add HTTP retries, rate-limit coordination, error mapping and pagination.
- Add OAuth grant requests, token validation/revocation and serialized refresh.
- Add initial Users, Streams, Channels, Chat and EventSub subscription methods.
- Add EventSub WebSocket sessions/migration, webhook authentication and chat models.
- Add DI, offline tests, CI, documentation and local NuGet packaging.
- Add reviewed Ads, Analytics, Games, Search, Goals and Raids groups with full wire-model fixtures and examples.
- Check known token kinds, scopes and identities before sending, including after refresh; apply validation metadata without racing token rotation.
- Honor rate-limit extensions from concurrent responses while requests are already waiting.
- Add reviewed Clips, Videos, Charity and Teams groups, including VOD clip creation, temporary clip-download URLs, exact decimal durations and nullable media fields.
- Support alternative user-scope requirements and generate the complete scope-name catalog directly from Twitch's tables.
- Review the initial Users, Streams, Channels, Send Chat, List EventSub and Delete EventSub contracts; add subscription enumeration and preserve existing subscription IDs in duplicate-subscription errors.
- Separate EventSub request and response transports and reject fields that belong to a different transport. Explicit creation initializers must now use EventSubTransportRequest.
- Add channel updates, editor lists, followed channels and followers, including total-only follower responses without follower scope and both forward paginators.
- Complete the Streams group with stream keys, followed live streams and marker creation/listing; allow editor access and alternative marker-read scopes.
- Add broadcaster/user subscriptions, Bits leaderboards, Cheermotes and extension-owned transactions, preserving nullable totals, nested image dictionaries and mixed-case product JSON fields.
- Add all six custom reward/redemption endpoints with creator-app rules, conditional settings, 64-bit costs, nullable images/cooldowns and pagination.
- Add all Polls and Predictions endpoints, including ten-outcome predictions, alternate read scopes, state transitions and nullable lifecycle fields.
- Complete Users with profile changes, block lists, installed extensions and typed active-extension slot maps; add Whispers with documented truncation, delivery and rate-limit semantics.
- Add all Schedule endpoints, including vacation settings, recurring segment operations, string-encoded minute durations and a public iCalendar text path that bypasses token acquisition.
- Add Get Hype Train Status with shared-train participants, nullable records and 64-bit point counters. Contract tests now compare timestamps with more than seven fractional digits by truncation, matching System.Text.Json.
- Add all six Conduits endpoints with app-only authorization, shard pagination, separate secret-bearing request transports and explicit per-shard errors in HTTP 202 results.
