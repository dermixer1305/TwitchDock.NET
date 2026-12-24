# Releases and maintenance

Current version: **1.0.0**, set in `Directory.Build.props`. Repository: [TwitchDock.NET](https://github.com/dermixer1305/TwitchDock.NET). Every GitHub release carries the six NuGet packages, a zip bundle of them and SHA-256 checksums for use as a local feed. The same packages are published to [nuget.org](https://www.nuget.org/profiles/DerMixer1305) after maintainer approval ([setup](#nugetorg-publication)) and to GitHub Packages.

## Versioning

All six packages share one version and follow Semantic Versioning:

| Change | Version |
| --- | --- |
| Removed/changed public API or incompatible behavior | Major |
| New endpoints, events or compatible features | Minor |
| Compatible bug fixes | Patch |

Prereleases use `-rc.N` or `-preview.N`. The public API is stable from 1.0.0 on. Beta APIs of Twitch (Guest Star, custom Power-up management) follow Twitch and may change in a minor release; the changelog documents this with migration guidance. When Twitch turns out to send something else than it documents, correcting the affected member is a bug fix. Earlier unpublished builds used `TwitchSdk.*`; this release uses `TwitchDock.*` and `AddTwitchDock`.

Twitch deprecations are marked `[Obsolete]` in a minor release and removed only in a major release. Public API changes require a reviewed [snapshot update](testing.md#public-api-snapshots).

## Automatic releases from main

Every push to `main` that changes `src/**` or `Directory.Build.props` (normally a merged pull request) starts the [release workflow](../.github/workflows/release.yml). No version input is needed:

- If the version in `Directory.Build.props` has no `v<version>` tag yet, that version is released. Raise it there to start a new minor or major version.
- Otherwise the workflow raises the last number above the highest existing tag: `1.0.0-rc.6` becomes `1.0.0-rc.7`, `1.0.0` becomes `1.0.1`. `Directory.Build.props` is not changed, so it holds the base version, not always the latest release.
- If `docs/release-notes/<version>.md` exists, it becomes the release text. Otherwise GitHub generates the notes from the merged pull requests.

The workflow runs the full CI first, then packs with the computed version, creates the tag and GitHub release on the tested commit and pushes to GitHub Packages and nuget.org like a tag release. Changes outside these paths (docs, tests, workflows) create no release. To release without a package change, run the **Release** workflow manually under **Actions** and leave the tag empty. A rerun for a commit that already has a tag publishes that release again instead of a new version. Use either a merge or a manual tag for a version, not both.

## GitHub release procedure

Use this procedure for a version with hand-written notes, for example a new minor or major version. Merging the version change into `main` replaces steps 4 and 5.

1. Update the version and dated changelog. Add **English and German** notes at `docs/release-notes/<version>.md`.
2. Run `tools/Test-Release.ps1`, which builds, tests, validates coverage and tries out the packed packages. Inspect the resulting package metadata and contents as described in [testing](testing.md).
3. Push the reviewed commit to GitHub and confirm the branch's CI is green.
4. Create an annotated version tag on that commit and push it:

   ```sh
   git tag -a v1.1.0 -m "TwitchDock.NET 1.1.0"
   git push origin v1.1.0
   ```

5. The [release workflow](../.github/workflows/release.yml) runs the full reusable CI workflow: Windows/Linux unit and acceptance tests on both frameworks, coverage gate, Twitch CLI integration tests, package smoke tests and native AOT. Only after all required jobs succeed does it check the tag/version match, pack the SDK, bundle the six packages into `TwitchDock.NET-<version>-packages.zip`, generate SHA-256 checksums and create the GitHub release. The `github-packages` job then pushes the same packages to [GitHub Packages](#github-packages). If nuget.org publication is enabled, the `nuget` job waits for approval and pushes them to nuget.org.
6. Verify that the release is marked **latest** (a version with a suffix: **prerelease**), contains all six `.nupkg` assets, the zip bundle and `SHA256SUMS.txt`, and has working tutorial links. Install the release packages into a clean consumer project.

The workflow uses GitHub's per-run token with `contents: write` only in the GitHub release job. It stores no NuGet secret; the optional nuget.org job obtains a short-lived key through trusted publishing. The GitHub release contains the version-specific bilingual notes, not the complete historical changelog.

Do not replace an already published version with different packages. Fix the problem and publish the next version.

## Live verification status

The open points are tested automatically against local servers that follow Twitch's documentation ([testing](testing.md)), but have not been seen working against the real service.

- [x] App token acquisition, validation and revocation, Helix reads, device login, EventSub chat, chat send, IRC, recovery after a network outage, refresh-token rotation across restarts, webhook delivery ([evidence and limits](live-verification.md)).
- [x] [Live check](live-verification.md#check-it-with-your-own-channel) with a small channel (2026-12-24): 46 Helix reads with a user token, subscriptions to all 78 EventSub types that work over WebSocket, chat over Helix, EventSub and IRC. Repeat it before a minor or major version.
- [ ] Refresh after HTTP 401 in a running session, and delivery of real events other than chat messages and channel updates.
- [ ] Authorization code flow (with and without PKCE), implicit flow and a complete OpenID Connect login.
- [ ] Hourly validation over a long session, webhook retries, conduits, session migration and revocation started by Twitch.
- [ ] Helix writes, and APIs for affiliates, extension owners and game organizations (Channel Points, Bits, Extensions, Drops), which need suitable accounts.

Fix every difference from the documentation, add a regression test and note it in the [report](live-verification.md).

## GitHub Packages

Every release is also pushed to the repository's NuGet registry on GitHub Packages with the run's `GITHUB_TOKEN`; no setup is needed. The packages' repository URL links them to this repository, so they appear in its **Packages** section. After the first push, check on the package page that its visibility is **public**. GitHub's NuGet registry requires authentication even for public packages: consumers need a personal access token with `read:packages`. For everyone else the zip bundle on the GitHub release, or nuget.org, remains the simpler way to install. To push an existing release, run the **Release** workflow manually and enter its tag.

## nuget.org publication

The `nuget` job in the [release workflow](../.github/workflows/release.yml) pushes the packages of a GitHub release to nuget.org. It is configured for this repository; without the setup below it is skipped, so tag releases keep working without it. It downloads the release assets, verifies them against `SHA256SUMS.txt` and pushes exactly those files; it never repacks. It uses [NuGet trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing): GitHub's OIDC token is exchanged for an API key that is valid for about an hour, so no NuGet key is stored in the repository.

One-time setup by the maintainer:

1. Sign in to [nuget.org](https://www.nuget.org/) and confirm that all six `TwitchDock.*` package IDs are free or owned by you. Do not assume a prefix is reserved; an ID prefix reservation can be requested separately.
2. On nuget.org open **Trusted Publishing** and add a GitHub Actions policy: owner `dermixer1305`, repository `TwitchDock.NET`, workflow file `release.yml`, environment `nuget`.
3. In the GitHub repository open **Settings → Environments**, create `nuget`, add yourself as a required reviewer and limit deployments to tags matching `v*` plus the `main` branch (manual runs for an existing tag start from `main`).
4. Under **Settings → Secrets and variables → Actions → Variables** add `NUGET_USER` (your nuget.org user name, not your e-mail address) and `NUGET_PUBLISH` with the value `true`.

From then on each release (version tag or automatic release from `main`) creates the GitHub release first; the `nuget` job then waits for your approval in the workflow run and pushes the packages. To publish an earlier GitHub release (for example `v1.0.0-rc.1`), run the **Release** workflow manually under **Actions** and enter the tag. Reruns are safe because versions that already exist are skipped.

Before the first push, review package contents, metadata, dependency versions and README links (`dotnet pack` output or the release assets). A version on nuget.org can be unlisted but never replaced; publish fixes as a new version. Set `NUGET_PUBLISH` to anything other than `true` to stop publishing.

Never commit NuGet keys or Twitch credentials.

## Maintenance

The daily `api-drift` workflow refreshes the pinned inventory from Twitch's documentation. On drift it starts the maintainer's Claude routine, which prepares a pull request, unless one from an `api-drift/*` branch is already open. This needs the repository secrets `CLAUDE_ROUTINE_URL` and `CLAUDE_ROUTINE_TOKEN`; without them the workflow only reports. Changed entries become needs-review, new entries become inventoried, and removed entries stop the importer for manual review. Resolve changes in code, tests and documentation before marking them complete again.

Dependabot proposes dependency and GitHub Actions updates weekly, grouped (Microsoft.Extensions, test tooling, actions) and only for releases at least seven days old. Microsoft.Extensions stays on the 8.x line so .NET 8 consumers keep the lowest dependency versions; moving to a newer major line is a deliberate versioning decision. Keep checks green, review public API changes and use the versioning rules above. See [CONTRIBUTING.md](../CONTRIBUTING.md).
