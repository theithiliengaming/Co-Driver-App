# Roadmap

## v2.0: Interstellar Uplink (in progress, 25–26 Dec 2026)
- **The name:** Interstellar Uplink (`Uplink.exe`, with a small `Co-Driver.exe` launcher so v1.x shortcuts and updaters work).
- **The plugin kit:** signed plugin files (Interstellar eSports' key), Add a Plugin…, the signing tool, a sample plugin.
- **Uplink keeps it, plugins make it:** the race panels and libraries are Uplink's. Co-Driver makes routes, Co-Pilot
  makes flight courses, Surveyor (new) makes maps, and Dashes is the dashboard. They ship as separate signed files.
- **Panels switch by vehicle:** ground panels in ground vehicles, flight panels in ships.
- **Uplink for Linux:** X11 desktops (and XWayland), as an AppImage and a tar.gz, on the same server as Windows.
- **Events:** a minimum Uplink version (v2.0.0 by default), and plugin rules for v2.0.
- **Paused:** the Industry Log (screen-read cargo, mining and salvage logging), waiting on outside data and code.
- **Still to do before release:** an in-game test on Linux, the repo rename to `Interstellar-Uplink`, and the v2.0 release and server update.

The sections below are from v1.x.

## Done

* Co-Driver source set up, Interstellar Reference palette applied.
* All 14 projects build. The Windows app builds in CI against the real Avalonia packages, starts, and
  shows its main window (CI takes a screenshot of it on every build).
* **Uplink Core**: broker, sign-in, permissions, lobbies, races with gate timing, tracks and map sharing,
  results, leaderboards, events, website API, live feed. 29-check end-to-end test runs in CI.
* VPS installer, Wix Velo code, live radar embed (first pass).
* **Events (Core 0.2)**: staggered (WRC-style) and point-to-point formats, website registration with
  RSI + Discord handles, start list ordering and draw, Prepare / ready board / Start Race, HUD notices
  (start position, STANDBY, 30 s, 10 s, GO), DNF and penalties, season standings. Officials' guide:
  `docs/EVENTS.md`. Wix pages: Event Control, Events, Season standings.
* **Broadcast (Core 0.3)**: live feed for stream overlays (standings, splits and deltas, distance to the
  next checkpoint and to the finish, speed, next to start, ticker, track map), nine OBS overlays served by
  the Core with a launcher page and demo mode, per-event broadcast delay. Google Sheet copy of racers,
  events, entries, results, standings and leaderboards, with a public JSON web app for embeds and
  Discord. See `docs/STREAMING-AND-DATA.md`.
* **My Routes**: racers' own route layers on top of a track (mark, name, icon, color, reorder, show/hide,
  export/import as `.route.json`), drawn on the overlay with the track. See `docs/ROUTES.md`.
* **Live-test kit**: one `Uplink-kit.zip` per release (Core, installer, self-test, tracks, website code, Windows
  app); installer works without a domain (sslip.io), serves a racers' page with an app download already set up
  for that server; Discord posts (event live, results, season standings); one-page Wix "Co-Driver" page code.

## Next, in order

### 1. Server live (you) — follow `docs/LIVE-TEST.md`
1. DigitalOcean droplet + DNS record + `deploy/install.sh` (see `docs/SETUP.md`), then the Google Sheet
   web app (`docs/STREAMING-AND-DATA.md`).
2. Repository variables `UPLINK_CORE_HOST`, `UPLINK_CORE_FINGERPRINT` (and `UPLINK_CORE_PORT` if
   not 8883), so the Windows build points at the Interstellar Core.
3. Run the end-to-end test against the live server from any PC.

### 2. Website
1. Secrets Manager: `UPLINK_ADMIN_KEY`. Backend module `backend/uplink.web.js`.
2. Pages: Connect to Co-Driver (members), Results, Leaderboards, Events (with registration), Event
   Control (officials), Season standings, Live radar embed.

### 3. Branding assets
Co-Driver app icon (`.ico`), and website/GitHub images — see `docs/BRAND-ASSETS.md`.

### 4. First release
1. Tag `v0.1.0`; CI attaches the Windows zip to a GitHub Release.
2. Two-person lobby race on Daymar end to end in the real game; check timing against a stopwatch.
3. Co-Driver racer's guide.

### 5. Nyx for 5.0
1. Done for Nyx I (26 Dec 2026). Still to measure: Nyx II and III (position, rotation), and the 5.0 rotation
   offsets of Vuur, Fuego and Pyro V, which are estimates in `assets/sc_containers.csv`.
2. Fly and mark the first Nyx I tracks; add them to the Core.
3. Fix the data issues listed below.

### 6. Event features
Practice mode for event formats (details to confirm); keep race state across Core restarts; collect
recordings after races and serve replays; full 3D radar on the website; rally crew and requests.

### 7. Hardening
Move results to a database once they grow; automated backups of `data/`; rewrite the app's screens as
clean XAML over time.

## Known data issues
Daymar's spin speed and rotation offset are nearly identical to Hurston's (likely copied); Pyro rest stops
at 0,0,0; a "TEST Moon" row; duplicate Delamar rows; a station name with a trailing tab; the Nyx ring's
grid radius written as `5 196 152,50000000`; POI 1606 (Security Post Kareah) 631 km from where it was
measured.
