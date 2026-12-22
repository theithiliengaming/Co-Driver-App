# Stream overlays, the Google Sheet, and where racer data lives

## Where the data lives

```
Co-Driver app (each racer) ──MQTT──▶ Uplink Core (source of truth: data/*.json on the droplet)
                                      │
           ┌──────────────────────────┼───────────────────────────────┐
           ▼                          ▼                               ▼
  Website API (/api/...)      Broadcast feed (/api/broadcast)   Google Sheet (Drive)
  Wix pages, live radar       OBS overlays, ~1 update/second    Racers, Events, Entries, Results,
                                                                Standings, Leaderboards tabs
                                                                     │
                                                                     ▼
                                                     Sheet web app (JSON): website and
                                                     Discord embeds, bots, your own sheets
```

* The **Core** keeps everything: racer accounts (RSI handle, display name, Discord handle, website
  member), events and their entries, every result with splits and penalties. Back up `/opt/uplink-core/data/`.
* The **Google Sheet** is a copy the Core rewrites a few seconds after anything changes (and once an
  hour). Use it for embeds, Discord, and your own analysis tabs. Don't edit the six synced tabs by hand.
* **Live** data (positions, distances, who is on the stage) comes only from the Core's broadcast feed;
  the sheet gets results once they are final.
* Private columns (Discord handle, Co-Driver id, website member) are in the sheet, which only you can open,
  but never served by the sheet's web app or the Core's public API.

## Google Sheet setup (once)

The sheet is **Co-Driver Results · Interstellar eSports** in your Google Drive (tabs and headers already
made).

1. Open it ▸ **Extensions ▸ Apps Script**. Delete what is there and paste `website/google-sheets/Code.gs`.
2. **Project Settings** (gear) ▸ **Script Properties** ▸ add `UPLINK_SECRET` = the *Google Sheet secret*
   the installer printed (or `Core__SheetsWebhookSecret` in `/etc/uplink-core.env`).
3. **Deploy ▸ New deployment** ▸ type **Web app** ▸ Execute as **Me** ▸ Who has access **Anyone** ▸
   Deploy ▸ allow access. Copy the **Web app URL** (ends in `/exec`).
4. On the droplet: `sudo nano /etc/uplink-core.env`, set `Core__SheetsWebhookUrl=<that URL>`, then
   `sudo systemctl restart uplink-core`.
5. Check: `curl -X POST -H "X-Api-Key: <admin key>" https://core.yourdomain.com/api/admin/sheets/sync`
   should answer `"ok": true`, and the sheet fills in. `GET /api/admin/sheets` shows the last sync or error.

"Anyone" is needed so the Core and your embeds can reach the web app without a Google sign-in. Writing
needs the secret; reading gives only the public columns.

### Reading the sheet from the website or Discord

`GET <web app URL>?table=Standings&series=enduro-2957` returns
`{ ok, table, updated, rows: [ { "Rank": 1, "RSI handle": "...", "Total time": "20:01.000", ... } ] }`.

| Parameter | Use |
|---|---|
| `table` | `Standings` (default), `Results`, `Leaderboards`, `Events`, `Entries`, `Racers` |
| `series` | a season, e.g. `enduro-2957` |
| `event`, `race` | one event's or race's results |
| `track` | a track id or name (Leaderboards) |
| `handle` | one racer |
| `limit` | number of rows |

Answers are cached for 30 seconds and refreshed on every sync. A ready-made table for a Wix
**Embed HTML** element is in `website/embeds/sheet-standings.html` (set `SHEET` at the top). A Discord
bot (or a scheduled webhook) can post the same JSON as an embed in `#rally-leaderboard`.

## Stream overlays (OBS)

The Core serves the overlays itself. Open **`https://core.yourdomain.com/overlay/`**: it lists every
overlay with a live preview and a **Copy** button for its OBS address.

In OBS: **Sources ▸ + ▸ Browser**, paste the address, set the width and height shown on the launcher,
and leave the background transparent (the default).

| View | Shows | Size |
|---|---|---|
| `tower` | Standings: finished drivers with gaps; drivers on the stage with checkpoint, running time (staggered) or distance to the finish (point-to-point), and a progress bar; the start list with countdowns | 480 × 700 |
| `stage` | Up to 3 drivers on the stage (`&rows=` to change): clock, checkpoint, last split against the fastest, distance to the next checkpoint, speed | 560 × 600 |
| `driver` | One driver (`&driver=RsiHandle`, or the latest starter): a lower third to pair with their VDO.Ninja camera | 560 × 200 |
| `next` | Next to start, countdown, ready or not; flashes **STANDBY** in the last minute | 560 × 140 |
| `map` | Checkpoints and drivers on a flat track map | 460 × 500 |
| `ticker` | Starts, checkpoint splits, finishes, penalties, retirements | 1920 × 60 |
| `results` | Classification, final when the event ends | 480 × 700 |
| `season` | Season standings before this event | 480 × 700 |
| `clock` | Countdown to the start, then the event clock | 300 × 120 |

* `event=current` follows whichever event is live, so you set the scenes up once for the season.
* `&demo=1` shows made-up data (12 drivers on a staggered stage) for laying out scenes before race day.
* `&scale=1.25` makes an overlay bigger.

### Overlays on this PC (Race Control)

Race Control ▸ Overlays (or Hosting Tips) ▸ **Make Overlays On This PC**. Co-Driver then serves the same overlays itself at
`http://localhost:47810/overlay/overlay.html?view=…`, for OBS on the same PC.

* However many overlays are open, the server sends **one** real-time feed per event, and only while an overlay is open.
* The event's broadcast delay is kept on this PC: a link without the stream key runs that far behind.
* It answers only this PC. OBS on another PC uses the server's links.
* Keep Co-Driver open while you stream. If the server link drops, overlays keep their last picture and carry on when it returns.
* The setting is kept in `overlays-on-this-pc.json`; change `Port` there if another program uses 47810.

### Embeds on a public page

Add `&every=15` (seconds between updates, 1–60) to any overlay used on a public page. Clocks still run every second. Race
Control ▸ Overlays has the codes ready to paste. For finished events, use the Google Sheet page (`website/embeds/sheet-standings.html`),
which doesn't use the event server at all.

### Stream-sniper protection (broadcast delay)

Each event has a **broadcast delay** (Event Control page, seconds). The public feed — anyone who opens
an overlay or `/api/broadcast` — runs that far behind. Add `&key=<overlay key>` to an overlay in OBS to
get real time instead; do that only when OBS itself delays the stream (Settings ▸ Advanced ▸ Stream
Delay) by at least as much, so viewers never see more than the delay allows. The overlay key is
`Core__OverlayKey` in `/etc/uplink-core.env`.

### Distances

Distances are straight lines between checkpoints, so "to finish" is shorter than the road. They come from
the positions each driver's Co-Driver publishes, and the overlays refresh once a second.

## API for other overlays

`GET /api/broadcast` lists live and recent events and which is current.
`GET /api/broadcast/{eventId or current}` is one snapshot (JSON); `/stream` is the same as Server-Sent
Events, about once a second. Fields per driver: `position, startOrder, rsiHandle, displayName, state,
startUtc, startsInSeconds, elapsedMs, penaltyMs, checkpoints, checkpointsPassed, splitsMs,
lastSplitDeltaMs, gapToLeaderMs, intervalMs, toNextKm, remainingKm, progress, speedKph, mapX, mapY,
online, standby`; plus `track` (with a flat `path`), `nextUp`, `ticker`, `season`, `phase`, `clockMs`.
