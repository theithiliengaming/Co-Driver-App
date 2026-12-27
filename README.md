# Interstellar Uplink — Interstellar eSports

**Interstellar Uplink** is Interstellar eSports' race app for Star Citizen, for **Windows and Linux**, with its own race
server (the **Uplink Core**) and a website integration. Windows and Linux racers use the same server, events, parties
and race control.

Uplink reads your position from the game's debug text (`r_DisplayInfo 3`) 20–30 times a second, and the game's own
telemetry when you switch it on. It uses them to navigate, race the clock, and race other people in lobbies and
events run on the Core. With no plugins switched on, Uplink can enter and finish every Interstellar event.

**Uplink keeps it, plugins make it (v2.0).** Uplink holds your routes, flight courses, tracks, maps and Rally Card
decks, runs every event, and draws the race panels. Plugins are the tools that make things, and add extra panels:

| Plugin | What it makes |
|---|---|
| **Co-Driver** | Ground routes: the route editor, Record a Route, New from Places and Points, Merge, Copy Points |
| **Co-Pilot** | Flight courses: the Flight Course editor, gates, ceilings and floors; the Flight HUD |
| **Surveyor** | Maps of the ground: terrain capture, Mark My Location, features, mesh shaping, exports |
| **Dashes** | A car or truck dashboard for your vehicle (off until switched on) |

Plugins ship as separate files in the `plugins` folder, each **signed by Interstellar eSports**. Uplink checks every
file before loading it and refuses anything unsigned or changed.

*Co-Driver was the app's name until v2.0. Racers' v1.x apps update themselves to Interstellar Uplink (Settings ▸
Updates); their settings, routes and runs stay where they were, and the old `Co-Driver.exe` shortcut still opens
Uplink. On Windows the program is `Uplink.exe` in an `Interstellar-Uplink` folder; on Linux it's an AppImage, or
`Interstellar-Uplink/Uplink` from the tar.gz. The server keeps its name, Uplink Core, and its folders
(`/opt/uplink-core`).*

## What is in this kit

| Folder | What it is |
|---|---|
| `src/` | The whole solution (`Uplink.slnx`): the app, the plugin kit (`Uplink.Plugins`), the launcher, and `Uplink.Core`, the race server. |
| `plugins/` | The Co-Driver, Co-Pilot and Surveyor plugin files (signed in CI). `samples/` has a sample plugin; `tools/Uplink.PluginSign` makes and checks signatures. |
| `tests/Uplink.EndToEnd/` | Drives a running Core with the app's own link code: sign-in, lobby, race, timing, results, live feed, permissions. 29 checks. |
| `core/` | A ready-built Core for a Linux VPS (needs the .NET 10 ASP.NET Core runtime). |
| `deploy/` | VPS setup: install script, systemd service, Caddy (HTTPS) config, settings template. |
| `website/` | Wix Velo code: racer sign-up and pairing strings, results, leaderboards, events, and a live radar embed. |
| `maps/` | Core tracks. Each folder is one map, in the shared map format (PathFinder tracks drop straight in). |
| `assets/` | The HUD font atlases the OCR matches against, and the container / POI databases. |
| `docs/` | `SETUP.md` (server + website), `CORE.md` (what the Core does and how), `ROUTES.md` (racers' own route layers), `ROADMAP.md` (what is next). |

## How the pieces fit

```
 Star Citizen ──(screen text)──▶ Uplink app ────MQTT over TLS :8883──▶ Uplink Core ◀──HTTPS /api──  Wix website
                             (Windows or Linux)  pinned certificate     (your VPS)                  (sign-up, results,
                                                                                                    leaderboards, live)
```

* A racer signs in on the website and gets a **pairing string** (`uuid:key:fingerprint`), pastes it into
  Uplink once, and is connected to the Interstellar Core.
* Lobby hosts invite racers by RSI handle, pick a track, prepare, and start one countdown for everyone.
* The Core times each racer through the track's gates in order, ends the race when everyone is through,
  and publishes the results and per-track leaderboards to the website.

## Building

With the .NET 10 SDK (Windows or Linux): `dotnet build src/Uplink.slnx`. The app is `src/Uplink.Panel`; the
server is `src/Uplink.Core` (`dotnet publish src/Uplink.Core -c Release -o out`). CI (`.github/workflows/app.yml`)
builds the Windows app, the Linux app (AppImage and tar.gz) and the server kit, and signs the plugin files with the
`UPLINK_PLUGIN_KEY` secret.

Run the end-to-end test against a Core: `dotnet run --project tests/Uplink.EndToEnd -- http://127.0.0.1:5080/ <admin key> 127.0.0.1 8883`.

## Appearance

The panel comes in **Dark** (as designed) and **Light**: Settings ▸ **APPEARANCE**. The choice is kept in
`appearance.json` and applies the next time Uplink starts (`--light` / `--dark` override it
for one run). **Restart Uplink now** next to the choice applies it straight away. The Game HUD and Game Overlay stay dark either way, so they read over the game. In code,
every fixed color in the panel's windows goes through `UiTheme` (`src/Uplink.Panel/Uplink.Panel/UiTheme.cs`),
which maps each dark-theme color to its light counterpart by role.

## Status

See `docs/ROADMAP.md` and `RELEASE-NOTES.md`. v2.0 builds and is tested in CI on Windows and Linux: the route
checks, the end-to-end server test, the plugin kit and signing, and smoke tests and screenshots of the app on both.

## Releasing

1. Add a `## vX.Y.Z` section at the top of [RELEASE-NOTES.md](RELEASE-NOTES.md) and merge it.
2. Tag `vX.Y.Z` (a GitHub Release). The app workflow builds the Windows and Linux apps and the server kit, attaches
   `Uplink-kit.zip`, and copies that section into the release notes.
3. Upgrade the server with the kit (it builds the Windows zip, the Linux tar.gz and the AppImage, each set up for
   the server), then the apps update from Settings ▸ Updates.

## Credits

Interstellar Uplink, its plugins and the Uplink Core are made by Interstellar eSports. See [NOTICE.md](NOTICE.md).
