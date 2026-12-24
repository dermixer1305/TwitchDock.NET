# Implementation progress (2026-12-24)

TwitchDock.NET is at **1.0.0**. Every API in the pinned official documentation meets the definition of done and is exercised by the [acceptance suite](testing.md#acceptance-suite) against a local Twitch. Selected tests with real credentials passed; [what has not been seen live](releases.md#live-verification-status) is listed openly. The original goals are in the [project plan](project-plan.md); next steps are in the [roadmap](roadmap.md).

## Coverage

The [coverage matrix](api/coverage.json) inventories the official documentation snapshot of 2026-12-24 with source URLs and hashes. Rendered report: [coverage.md](coverage.md).

| Inventory | Entries | Complete | Availability notes |
| --- | ---: | ---: | --- |
| Helix endpoints | 150 | 150 | 113 public, 15 public beta (12 Guest Star, 3 custom Power-up management), 11 extension owner, 6 affiliate/partner channel points, 2 game or organization owner (Drops), 2 schedule segments with non-recurring restrictions, 1 verified-phone sender (whispers) |
| EventSub type/versions | 83 | 83 | 77 public, 4 public beta (Guest Star), 1 extension owner, 1 game or organization owner |
| Scopes | 81 | n/a | Generated into `TwitchScopes` from the official scope table; the retired `whispers:read` stays as an obsolete constant |

In November 2026 Twitch removed the two deprecated Tags endpoints (Get All Stream Tags, Get Stream Tags) from the reference, so they left the inventory; the obsolete SDK methods remain. The same refresh changed 38 Helix sections and removed the `whispers:read` scope; all 38 were reviewed and updated (see the [changelog](../CHANGELOG.md)).

In December 2026 Twitch added three custom Power-up endpoints and the `channel:manage:power_ups` scope and changed four Helix sections; all were reviewed and implemented. On 2026-12-23 it corrected the reference of all twelve Extensions endpoints; no field was added or removed, and validation and documentation were updated.

"Complete" means: public SDK method or event, every documented parameter and response field, authorization handling, errors, passing tests and user documentation, with linked evidence. `tools/Test-ApiCoverage.ps1 -RequireComplete` passes.

## Delivered

- **Core**: transport with bounded retries, shared rate-limit coordination, one refresh on 401, error mapping, pagination with cycle protection, scope/identity preflight, loopback-only plain HTTP for local mocks, empty-string timestamp converter.
- **Authentication**: client credentials, authorization code, authorization code with PKCE, implicit grant, device code with `WaitForDeviceAuthorizationAsync`, callback parsing with constant-time state checks, OpenID Connect (`CreateOpenIdAuthorizationUri`, `ValidateIdTokenAsync` with RS256/JWKS, `GetUserInfoAsync`), validation, revocation, `RefreshingTokenProvider`, `TokenValidationLoop`.
- **Helix**: all groups, including moderation, chat, Extensions with Extension JWTs, Drops entitlements, Guest Star (beta), Tags (obsolete), content classification labels, authorization by user and custom Power-ups.
- **EventSub**: typed factories and events for all 83 type/versions, registry, router, `TryReadEvent`, WebSocket client with migration, reconnect and optional loopback endpoint, webhook verifier and handler, batching for `drop.entitlement.grant`.
- **Chat**: `TwitchChatClient` over EventSub + Helix; IRC transport (`TwitchIrcClient`, IRCv3 parser, typed views, router, rate limiters, WebSocket/TCP connections).
- **DependencyInjection**: `AddTwitchDock`, `AddTwitchTokenValidation` (hosted, bounded transient retries), `AddTwitchIrc`.
- **XML documentation**: an English summary on every public type and member, enforced by the build (CS1591) and by a test.
- **Samples**: quickstart console app, EventSub chat bot, ASP.NET Core webhook host.

## Verified locally

On Linux on 2026-12-24, with `tools/Test-Release.ps1` (runtimes 8.0 and 10.0):

- `dotnet build TwitchDock.slnx -c Release`: 0 warnings, 0 errors (libraries, samples and tests; warnings are errors, AOT analyzers enabled).
- Unit and contract tests: 992 passed on each framework.
- Acceptance suite: 411 passed on net8.0 and 577 on net10.0, including the comparison of all 83 EventSub types with the downloaded reference (net10.0 only).
- Integration tests against Twitch CLI 1.1.24: all 4 passed on each framework (mock API, mock EventSub WebSocket with reconnect, signed webhooks for every CLI-supported type, callback verification).
- `dotnet pack`: six `1.0.0` packages with icon, per-package descriptions, XML documentation and the README. The package smoke test passed on net8.0 and net10.0 with JSON reflection disabled, and as native linux-x64 executables.
- `tools/Test-ApiCoverage.ps1 -RequireComplete` passes.
- `LiveTwitchTests` against the real Twitch: 4 of 5 passed on each framework; the one that needs app credentials was skipped.
- The [live check](live-verification.md#check-it-with-your-own-channel) with a small channel: 133 passed, 4 declined by Twitch, 0 failed.

On Windows for the release candidates:

- The webhook host sample answered the Twitch CLI's `verify-subscription` challenge, routed `stream.online` and `channel.follow` v2, and rejected a delivery signed with another secret (403).
- The snippets in the README, quickstart, authentication and EventSub docs compile against the current API.
- `tools/Test-ApiCoverage.ps1 -RequireComplete` passed on Windows PowerShell 5.1, and native AOT as win-x64 executables.

CI defines these checks on Ubuntu and Windows (`.github/workflows/ci.yml`), plus native AOT on linux-x64 and a daily `api-drift` workflow. The GitHub release (from a version tag or a package change merged into `main`) requires the complete CI workflow to pass. Check [GitHub Actions](https://github.com/dermixer1305/TwitchDock.NET/actions) for the status of a particular commit.

Selected real Twitch checks passed: 5 automated live tests on each target framework, user authorization through the device flow, user-token validation and profile lookup, an enabled chat subscription, typed chat reception and a Helix chat send with `IsSent = true`. See [live verification](live-verification.md) for the scope and the distinction between the local harness and the sample.

## Not verified yet

- **Broader live Twitch API coverage**: restricted APIs, the authorization code, implicit and OpenID Connect flows, conduits, and reconnects and revocations started by Twitch. Subscriptions to all 78 WebSocket event types were accepted live, but only chat messages and channel updates were delivered.
- **Interactive chat sample**: builds; its new end-to-end onboarding has not been separately live tested. The underlying device login and chat operations were verified by a local harness.

## Publication

All six packages are published on [nuget.org](https://www.nuget.org/profiles/DerMixer1305) through trusted publishing ([setup](releases.md#nugetorg-publication)). The `TwitchDock.*` ID prefix is reserved for the maintainer's account, so the packages show as verified and nobody else can publish under that prefix.

## Known limitations

- Duplicate suppression (`MessageDeduplicator`) is in memory; multi-instance webhook receivers need their own durable inbox.
- `RefreshingTokenProvider` serializes refreshes within one process only.
- Guest Star endpoints and events are public beta; Twitch may change them without a version bump.
- The Tags endpoints are deprecated by Twitch and marked `[Obsolete]`.
