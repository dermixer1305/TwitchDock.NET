# Live verification / Live-Prüfung

## English

### Check it with your own channel

[tests/TwitchDock.LiveCheck](../tests/TwitchDock.LiveCheck/LiveCheckRunner.cs) checks the SDK against the real Twitch. A small channel is enough: nobody has to watch, follow or subscribe. You need the .NET 10 SDK and the client ID of [your own Twitch app](tutorial.md).

```sh
dotnet run --project tests/TwitchDock.LiveCheck -f net10.0
```

The program asks for the client ID (or reads `TWITCH_CLIENT_ID`), and for the client secret if your app is Confidential. It prints a Twitch address; open it and authorize the app with your own channel. Then it

1. validates the token and forces one refresh after HTTP 401,
2. runs about 50 Helix requests that only read,
3. subscribes to every EventSub type that works over WebSocket, including follows, subscriptions, gift subscriptions, Bits, raids, polls and Hype Trains,
4. writes two short messages into your chat, one through Helix and one through IRC, and waits until they come back over EventSub and IRC (`--no-chat` leaves this out),
5. revokes the token.

| Result | Meaning |
| --- | --- |
| Passed | Twitch accepted the request and the SDK understood the answer |
| Declined | Twitch refuses this for your account, for example custom rewards without affiliate status, or there is nothing to read, for example no schedule. The line shows Twitch's reason |
| Failed | Worth an [issue](https://github.com/dermixer1305/TwitchDock.NET/issues); attach the line from the report |

`live-check-report.md` holds the results without names, IDs and credentials. The permissions you grant are read-only except for chat, `channel:moderate` and `moderator:manage:automod`, which Twitch requires for ban and AutoMod events; the program uses them only to subscribe.

With `--listen` it keeps running and prints every event that arrives. Follow the channel with a second account, change the stream title, raid it or go live to see real events. A real subscription or cheer costs money and is not needed: "Passed" for `channel.subscribe@1` shows that Twitch will deliver it, and the [acceptance suite](testing.md#acceptance-suite) reads Twitch's own example of every event.

The program itself is tested against a local Twitch.

### 2026-12-24: live check with a small channel (1.0.0 before the release)

The live check above, on Linux with .NET 10, a Confidential app without its secret and the channel of the maintainer: **133 passed, 4 declined, 0 failed**.

| Check | Result |
| --- | --- |
| Device login with 43 scopes, token validation, revocation at the end | Passed |
| 49 Helix reads with a user token, among them followers, chatters, moderators, bans, subscriptions, Bits, polls, predictions, ads and Hype Train | 46 passed, 3 declined |
| All 78 EventSub types that work over WebSocket, including follows, subscriptions, gift subscriptions, Bits and raids | Passed: Twitch enabled every subscription in one session |
| A message sent through Helix came back over EventSub and IRC, one sent through IRC came back over EventSub | Passed |
| Refresh after HTTP 401 | Declined: Twitch requires the client secret of a Confidential app (`missing_client_secret`) |

The declined reads are Get Custom Rewards (needs affiliate or partner status), Get Channel Stream Schedule and Get Stream Markers (the channel has no schedule and no video). No event other than chat messages was triggered. Reads that returned an empty list show that Twitch accepts the request, not that the items are read correctly.

### 2026-12-24: checks without credentials (1.0.0 before the release)

The checks of `LiveTwitchTests` that need no credentials, on Linux: 4 passed on .NET 8 and 4 on .NET 10. They receive the welcome of a real EventSub WebSocket session, read the public iCalendar, fetch and parse the OpenID signing keys, and map the errors for invalid credentials and tokens. The fifth check (Helix reads with an app token) was skipped because it needs the credentials of an app; it last passed on 2026-10-09.

### 2026-10-09: first checks

Performed on **2026-10-09** against the real Twitch services with maintainer-controlled credentials and a test channel. No credentials, access tokens, refresh tokens or raw chat logs are included in this report.

| Check | Result | Scope |
| --- | --- | --- |
| Automated `LiveTwitchTests` | 5 passed on .NET 8; 5 passed on .NET 10; none skipped | Windows; real network requests |
| App-token lifecycle | Passed | Acquire through client credentials, validate, revoke test token |
| Helix reads | Passed | Users, games, search, streams, channels, global emotes and badges, cheermotes, content labels, videos, clips, teams, subscription and conduit lists |
| EventSub WebSocket welcome | Passed | Establish a real session and parse its welcome |
| Public iCalendar / signing keys / invalid-credential errors | Passed within test assertions | The calendar test accepts a structured 4xx response when unavailable; the signing-key test checks retrieval/parsing and rejection of a synthetic invalid ID token, not a complete OIDC login |
| Device authorization and user validation | Passed | User approved read/write chat scopes on Twitch; SDK exchanged the device code and checked token identity and scopes |
| User-token Helix read | Passed | Fetch the authorized user's profile |
| EventSub chat subscription and typed message | Passed | Enabled `channel.chat.message` v1 subscription; received and decoded the user's test message |
| Helix Send Chat Message | Passed | One authorized message sent to the test channel; Twitch returned `IsSent = true` and a message ID |

The interactive checks used a local test harness, not the published ChatBot sample. They ran before the project/namespace rename from `TwitchSdk` to `TwitchDock`. The rename and the sample's new interactive onboarding are covered by subsequent build and automated checks; the earlier live runs do not by themselves verify every change in the release commit.

### 2026-10-11: tutorial bot with saved login (1.0.0-rc.3 from nuget.org)

The program from [tutorial step 7](tutorial.md#7-run-the-bot-permanently), built against the published `TwitchDock.DependencyInjection` 1.0.0-rc.3 package on Windows with .NET 10, run against the maintainer's channel with a **Confidential** app. Only the client ID and secret input differed from the tutorial (read from the environment and a hidden prompt).

| Check | Result |
| --- | --- |
| Device login with `user:read:chat`, `user:write:chat`, `moderator:read:followers`, `channel:read:subscriptions`; `FileTokenStore` saves the login | Passed |
| EventSub WebSocket subscriptions for chat message, follow, subscribe and raid; `!ping` answered with `pong` in chat; Ctrl+C stops cleanly | Passed |
| Restart **without** client secret | Failed as expected for a Confidential app: HTTP 400 `missing_client_secret`. This led to the tutorial fix (secret required, clear message) and to OAuth exception messages naming the reason |
| Restart with client secret: saved refresh token exchanged, rotated refresh token saved, bot online without a new login | Passed |
| Second restart with the rotated refresh token | Passed |

Follow, subscription and raid alerts were subscribed but not triggered. Refresh during a running session (after HTTP 401) and a Public app without secret were not exercised.

### 2026-10-11: IRC and recovery after a network outage (1.0.0-rc.3)

A test program ran EventSub chat (`!ping`) and `TwitchIrcClient` (`!irc`) side by side against the maintainer's channel, with a token holding `user:read:chat`, `user:write:chat`, `chat:read` and `chat:edit`.

| Check | Result |
| --- | --- |
| IRC login, join, typed `ROOMSTATE`, receiving chat, sending a reply through `SendMessageAsync` | Passed |
| Network disconnected for about 30 seconds: IRC detected the loss, retried with backoff (1, 2, 4, 8, 16 s), logged in again and rejoined the channel | Passed |
| Same outage: EventSub opened a new session and re-created its subscription; `!ping` answered afterwards | Passed |
| Session stability without an outage | **Failed**: a notification arriving just after the 10 s keepalive window made the client reconnect, and that notification was lost. Fixed by a 5 s grace period (unreleased) |

IRC also logged a full stack trace for every failed attempt during the outage; it now logs one line per attempt.

**Confirmation run with the fix** (local source, same program, 10 minutes): EventSub stayed on session 1 and IRC on connection 1 throughout. Chat messages after gaps of 14 seconds to over a minute (several keepalive windows) were all delivered and answered. The shorter IRC retry log was not exercised because there was no outage in this run.

### 2026-10-12: webhook delivery (1.0.0-rc.4 from nuget.org)

A receiver like [samples/TwitchDock.WebhookHost](../samples/TwitchDock.WebhookHost/Program.cs), reachable through a Cloudflare quick tunnel, with a `channel.update` v2 webhook subscription created with an app token and a random 64-character secret per run.

| Check | Result |
| --- | --- |
| Subscription created; Twitch's `webhook_callback_verification` answered by `EventSubWebhookHandler` (HTTP 200); status `enabled` within two seconds | Passed |
| Stream title change delivered as a signed notification, verified and routed to the typed `ChannelUpdateEvent` handler (HTTP 204) with correct title and category | Passed |
| Subscription deleted through Helix at the end | Passed |

Retries after failed deliveries, revocation and duplicate redelivery were not exercised.

**Not yet live verified:** Helix writes other than sending chat, privileged/paid/account-restricted operations, delivery of real events other than chat messages and channel updates, authorization-code and implicit flows, complete OIDC login, token refresh triggered by HTTP 401 during a running session, hourly validation over an extended session, webhook retries and revocations, conduit shards, Twitch-initiated WebSocket session migration and revocation events. Fixture and local CLI coverage do not replace these checks. See the [release checklist](releases.md).

## Deutsch

### Mit dem eigenen Kanal prüfen

[tests/TwitchDock.LiveCheck](../tests/TwitchDock.LiveCheck/LiveCheckRunner.cs) prüft das SDK gegen das echte Twitch. Ein kleiner Kanal reicht: Niemand muss zuschauen, folgen oder abonnieren. Du brauchst das .NET-10-SDK und die Client-ID [deiner eigenen Twitch-App](tutorial.de.md).

```sh
dotnet run --project tests/TwitchDock.LiveCheck -f net10.0
```

Das Programm fragt nach der Client-ID (oder liest `TWITCH_CLIENT_ID`) und bei einer vertraulichen App nach dem Client-Secret. Es zeigt eine Twitch-Adresse an; öffne sie und gib die App mit deinem eigenen Kanal frei. Danach

1. prüft es das Token und erzwingt eine Erneuerung nach HTTP 401,
2. führt es rund 50 rein lesende Helix-Abfragen aus,
3. abonniert es jeden EventSub-Typ, der über WebSocket möglich ist, darunter Follows, Abos, verschenkte Abos, Bits, Raids, Umfragen und Hype Trains,
4. schreibt es zwei kurze Nachrichten in deinen Chat, eine über Helix und eine über IRC, und wartet, bis sie über EventSub und IRC zurückkommen (`--no-chat` lässt das weg),
5. widerruft es das Token.

| Ergebnis | Bedeutung |
| --- | --- |
| Passed | Twitch hat die Anfrage angenommen und das SDK hat die Antwort verstanden |
| Declined | Twitch lehnt das für dein Konto ab, zum Beispiel eigene Kanalpunkte-Belohnungen ohne Affiliate-Status, oder es gibt nichts zu lesen, zum Beispiel keinen Streamplan. Die Zeile nennt den Grund von Twitch |
| Failed | Bitte als [Issue](https://github.com/dermixer1305/TwitchDock.NET/issues) melden, mit der Zeile aus dem Bericht |

`live-check-report.md` enthält die Ergebnisse ohne Namen, IDs und Zugangsdaten. Die Berechtigungen sind nur lesend, außer für den Chat sowie `channel:moderate` und `moderator:manage:automod`, die Twitch für Bann- und AutoMod-Ereignisse verlangt; das Programm nutzt sie nur zum Abonnieren.

Mit `--listen` läuft es weiter und zeigt jedes eintreffende Ereignis. Folge dem Kanal mit einem Zweitkonto, ändere den Streamtitel, raide ihn oder geh live, um echte Ereignisse zu sehen. Ein echtes Abo oder Bits kosten Geld und sind nicht nötig: „Passed“ bei `channel.subscribe@1` zeigt, dass Twitch das Ereignis zustellen wird, und die [Abnahmetests](testing.md#acceptance-suite) lesen zu jedem Ereignis das Beispiel von Twitch.

Das Programm selbst ist gegen ein lokales Twitch getestet.

### Bisherige Ergebnisse

Am **24.12.2026** lief das Prüfprogramm vor der Veröffentlichung von 1.0.0 mit einem kleinen echten Kanal (Linux, .NET 10, vertrauliche App ohne Secret): **133 Prüfungen bestanden, 4 lehnte Twitch ab, keine schlug fehl.** Bestanden haben die Anmeldung per Gerätecode, 46 von 49 Helix-Abfragen, alle 78 über WebSocket möglichen EventSub-Abonnements (auch Follows, Abos, verschenkte Abos, Bits und Raids), Senden und Empfangen im Chat über Helix, EventSub und IRC sowie der Widerruf des Tokens. Abgelehnt wurden eigene Kanalpunkte-Belohnungen (nur für Affiliates und Partner), Streamplan und Stream-Marker (auf dem Kanal nicht vorhanden) sowie die Token-Erneuerung, für die Twitch bei einer vertraulichen App das Secret verlangt. Außer Chatnachrichten wurde kein Ereignis ausgelöst.

Am selben Tag bestanden die Live-Tests, die keine Zugangsdaten brauchen, jeweils 4 von 4 unter .NET 8 und .NET 10: Aufbau einer echten EventSub-Verbindung, öffentlicher Kalender, OpenID-Schlüssel und Fehlermeldungen bei ungültigen Zugangsdaten. Der fünfte Test (Helix-Abfragen mit App-Token) wurde übersprungen, weil er Zugangsdaten einer App braucht; zuletzt bestand er am 09.10.2026.

Am **09.10.2026** wurden echte Twitch-Dienste mit eigenen Zugangsdaten und einem Testkanal geprüft. Die automatischen Live-Tests bestanden jeweils **5 von 5 Prüfungen unter .NET 8 und .NET 10**; kein Test wurde übersprungen.

Erfolgreich waren App-Token-Erzeugung, -Prüfung und -Widerruf, lesende API-Aufrufe, der WebSocket-Verbindungsaufbau, die Freigabe per Gerätecode, Benutzertoken-Prüfung, Profilabfrage, ein echtes EventSub-Chat-Abonnement sowie Empfang und Versand einer Chatnachricht. Twitch bestätigte den Versand mit `IsSent = true`.

Die interaktiven Tests liefen mit einem lokalen Testprogramm vor der Umbenennung in TwitchDock. Sie sind kein Nachweis dafür, dass das später ergänzte Chatbot-Tutorial bereits vollständig live durchlaufen wurde. Der Kalender-Test toleriert einen strukturierten 4xx-Fehler; die Prüfung der OpenID-Schlüssel ersetzt keine vollständige OpenID-Anmeldung.

Am **11.10.2026** lief zusätzlich das Programm aus [Tutorial-Schritt 7](tutorial.de.md#7-den-bot-dauerhaft-laufen-lassen) mit dem veröffentlichten Paket 1.0.0-rc.3 (Windows, .NET 10, vertrauliche App) gegen den eigenen Kanal: Gerätecode-Anmeldung, Speichern mit `FileTokenStore`, EventSub-Abos für Chat, Follows, Abos und Raids, `!ping` mit Antwort `pong` und sauberes Beenden mit Strg+C waren erfolgreich. Ein Neustart ohne Client-Secret scheiterte wie bei vertraulichen Apps erwartet mit HTTP 400 `missing_client_secret`; daraus entstanden die Korrektur im Tutorial und Fehlermeldungen mit dem Grund. Mit Secret wurde das gespeicherte Refresh-Token erneuert, das neue gespeichert und der Bot ging ohne neue Anmeldung online; auch ein zweiter Neustart mit dem erneuerten Token gelang. Die Alerts selbst wurden nicht ausgelöst.

Am **12.10.2026** wurde außerdem die Webhook-Zustellung live geprüft: Über einen Cloudflare-Tunnel beantwortete `EventSubWebhookHandler` die Prüfanfrage von Twitch, das Abo für `channel.update` wurde sofort aktiv, eine Titeländerung kam als signierte Benachrichtigung mit korrektem Titel und Kategorie an, und das Abo wurde am Ende gelöscht. Wiederholte Zustellungen und Widerrufe wurden nicht geprüft.

Ebenfalls am **11.10.2026** liefen EventSub-Chat und IRC parallel: IRC-Anmeldung, Kanal betreten, Empfangen und Senden funktionierten, und nach einem rund 30-sekündigen Netzausfall verbanden sich beide Wege selbst neu und legten ihre Abos wieder an. Dabei fiel ein Fehler auf: Eine Benachrichtigung, die knapp nach dem 10-Sekunden-Keepalive-Fenster ankam, ließ den Client neu verbinden, und sie ging verloren. Seit 1.0.0-rc.4 gibt es 5 Sekunden Puffer; ein 10-minütiger Lauf damit blieb durchgehend stabil.

Noch offen sind insbesondere schreibende Operationen außer dem Senden von Chatnachrichten, Spezialrechte, echte Ereignisse außer Chatnachrichten und Kanaländerungen, weiterer Anmeldeverfahren, Token-Erneuerung nach HTTP 401 während des Betriebs, länger laufender Token-Prüfung, wiederholter Webhook-Zustellungen und Widerrufe, Conduits sowie von Twitch angestoßener Session-Wechsel.
