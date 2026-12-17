# Co-Driver — Interstellar eSports

Co-Driver is Interstellar eSports' race telemetry tool for Star Citizen, with its own race server (the
**Uplink Core**) and a website integration.

*Co-Driver was called Uplink until v0.4. The program is now `Co-Driver.exe` in a `Co-Driver` folder; unzip it beside
your old `Uplink` folder and it brings over your settings, server login, routes and saved places the first time it
starts (or use Settings ▸ APPEARANCE ▸ Bring over from Uplink…). The server keeps its name, Uplink Core, and its
folders (`/opt/uplink-core`), so upgrading the droplet works as before.*

Co-Driver reads your ship's position from the game's debug text (`r_DisplayInfo 3`) 20–30 times a second,
and uses it to navigate, race the clock, and race other people in lobbies and events run on the Core.

## What is in this kit

| Folder | What it is |
|---|---|
| `src/` | The whole solution (`Uplink.slnx`): the app's 13 projects, plus `Uplink.Core`, the new race server. |
| `tests/Uplink.EndToEnd/` | Drives a running Core with the app's own link code: sign-in, lobby, race, timing, results, live feed, permissions. 29 checks. |
| `core/` | A ready-built Core for a Linux VPS (needs the .NET 10 ASP.NET Core runtime). |
| `deploy/` | VPS setup: install script, systemd service, Caddy (HTTPS) config, settings template. |
| `website/` | Wix Velo code: racer sign-up and pairing strings, results, leaderboards, events, and a live radar embed. |
| `maps/` | Core tracks. Each folder is one map, in the shared map format (PathFinder tracks drop straight in). |
| `assets/` | The HUD font atlases the OCR matches against, and the container / POI databases. |
| `docs/` | `SETUP.md` (server + website), `CORE.md` (what the Core does and how), `ROUTES.md` (racers' own route layers), `ROADMAP.md` (what is next). |

## How the pieces fit

```
 Star Citizen ──(screen text)──▶ Co-Driver app ──MQTT over TLS :8883──▶ Uplink Core ◀──HTTPS /api──  Wix website
                                  (Windows)     pinned certificate     (your VPS)                  (sign-up, results,
                                                                                                    leaderboards, live)
```

* A racer signs in on the website and gets a **pairing string** (`uuid:key:fingerprint`), pastes it into
  Co-Driver once, and is connected to the Interstellar Core.
* Lobby hosts invite racers by RSI handle, pick a track, prepare, and start one countdown for everyone.
* The Core times each racer through the track's gates in order, ends the race when everyone is through,
  and publishes the results and per-track leaderboards to the website.

## Building

On Windows with the .NET 10 SDK: `dotnet build src/Uplink.slnx`. The app is `src/Uplink.Panel`; the
server is `src/Uplink.Core` (`dotnet publish src/Uplink.Core -c Release -o out`).

Run the end-to-end test against a Core: `dotnet run --project tests/Uplink.EndToEnd -- http://127.0.0.1:5080/ <admin key> 127.0.0.1 8883`.

## Appearance

The panel comes in **Dark** (as designed) and **Light**: Settings ▸ **APPEARANCE**. The choice is kept in
`appearance.json` beside the app and applies the next time Co-Driver starts (`--light` / `--dark` override it
for one run). **Restart Co-Driver now** next to the choice applies it straight away. The Game HUD and Game Overlay stay dark either way, so they read over the game. In code,
every fixed colour in the panel's windows goes through `UiTheme` (`src/Uplink.Panel/Uplink.Panel/UiTheme.cs`),
which maps each dark-theme colour to its light counterpart by role.

## Status

See `docs/ROADMAP.md`. In short: the Core, website API and all non-UI app libraries build and pass the
end-to-end test. The app's window (`Uplink.Panel`, `Uplink.MapEditor.Views`) is recovered compiled-XAML
code and has not yet been built — it needs the full Avalonia packages from NuGet, which were unavailable
in the environment this kit was made in.

## Releasing

1. Add a `## vX.Y.Z` section at the top of [RELEASE-NOTES.md](RELEASE-NOTES.md) and merge it.
2. Tag `vX.Y.Z` (a GitHub Release). The app-windows workflow builds the app and the server kit, attaches
   `Uplink-kit.zip`, and copies that section into the release notes.
3. Upgrade the server with the kit, then the apps update from Settings ▸ Updates.

## Credits

Co-Driver and the Uplink Core are made by Interstellar eSports. See [NOTICE.md](NOTICE.md).
