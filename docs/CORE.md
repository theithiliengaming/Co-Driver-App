# The Uplink Core

One .NET 10 process: an MQTT broker (MQTTnet) the app connects to, the race and lobby logic, and the
HTTP API for the website. Data is JSON files under `data/`, written atomically.

## Connection and permissions

* **Sign-in**: MQTT username = client id = the racer's UUID, password = their key. The Core stores only
  a salted SHA-256 of each 256-bit random key. Keys are issued (and replaced) through the website.
* **TLS**: a self-signed certificate made on first start and kept for ten years. The app pins its
  SHA-256 fingerprint, which travels in every pairing string — so it is never renewed.
* **Publishing**: a racer may publish only on their own `racer/<uuid>/…` topics, and only the kinds the
  app sends. Everything else is dropped.
* **Subscribing**: a racer may subscribe only to their own `racer/<uuid>/…` topics, to
  `race/g/<lobby>/state` for lobbies they are in, and to `race/p/<lobby>/positions` for lobbies whose
  live view includes them. No wildcards.

## What the Core answers (from the app's protocol)

| Topic from the racer | What the Core does |
|---|---|
| `hello`, `status` | Presence: who is online, app version, activity. |
| `pos` | Live position. Collected per lobby and sent to watchers as one frame per lobby several times a second (`race/p/<lobby>/positions`); also feeds race timing and the website live feed. |
| `cmd` → `cmdres` | Lobby host commands: create lobby, invite / kick by RSI handle, leave, delete, live view, publish consent, collect runs, racer looks (colour, marker), ask everyone to go live, and race control — prepare (name + track), countdown, finish, reset, set a racer's standing. |
| `ready` | Ready confirmation for the current race generation. |
| `map/req` → `map/res` | Serves track packages (Core tracks and maps shared into a lobby) in chunks. |
| `map/up` → `map/upres` | A lobby member shares a map into the lobby, or takes one out. |

Sent to racers: `racer/<uuid>/membership` (retained — lobbies, who leads, what to watch, which race to
follow, Core tracks), `race/g/<lobby>/state` (retained race state: phase, countdown start, field,
who is awaited, standings), `racer/<uuid>/control` (go live / stop).

## Race timing

Idle → **Preparing** (everyone in the lobby is entered; each confirms ready) → **CountingDown** (racers
not ready become DidNotStart; one start time for all) → **Running** → **Ended** (by the host, or
automatically when nobody is still racing) → Reset.

While Running, each racer's consecutive positions are checked against the track's next gate using the
app's own gate geometry: a crossing counts only through the gate's rectangle, in its direction, after
the start. Crossing the last gate finishes the racer. The elapsed time is measured from the start
signal to the interpolated moment of the crossing; splits are kept for every gate. Positions must be in
the track's container (local coordinates), so a track on Daymar only times racers on Daymar.

## Not in this version yet

The app also speaks these; the Core logs and ignores them for now (see ROADMAP): organised-event
operator console and rosters, rally (crew, arrivals, radar pings, team requests), notices to racers,
collecting racers' recordings after a race, replay library, Core handoff/failover.
