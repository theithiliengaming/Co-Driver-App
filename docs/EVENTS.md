# Running an event with Co-Driver

Two formats, both decided on **fastest overall time**:

| | Staggered start (WRC-style) | Point-to-point |
|---|---|---|
| Start | One driver at a time, every *gap* seconds (default 60) | Everyone together |
| Clock | Each driver timed from **their own** start | Everyone timed from the one start |
| HUD before the start | Start position, start time, how many ahead; **STANDBY** when next | Countdown |
| Typical use | Enduro Rally stages | Daymar Rally style mass start |

## Events made in Co-Driver (no website needed)

Coordinators make and run events from the app: **Co-Driver ▸ Events…** (beside *Party…*).

**Becoming a coordinator.** A coordinator key (`CO-XXXX-XXXX-XXXX`) works once and stays with the Co-Driver login that
used it. The server makes the first one - a *lead* key - when it starts with no coordinators: it is printed at the end
of `install.sh`, and kept in `/opt/uplink-core/data/first-coordinator-key.txt` until it is used
(`sudo cat` it). Enter it under *Event coordinator ▸ Unlock*. A lead coordinator hands out keys to event staff in the
same window (*Event staff ▸ Make a coordinator key*; tick *Lead* to let them hand out keys too) and can remove
coordinators. Coordinators see and run their own events; lead coordinators see everyone's. (The admin API can also make
keys: `POST /api/admin/coordinator-keys {"lead":true}`.)

**Making an event.** First record the course in *My routes*: mark the start, each checkpoint and the finish as waypoints
(on the track for that moon or planet). Then *Events ▸ + New event*:

* name; **Staggered** (one at a time, a gap apart, STANDBY then each driver's own countdown) or **Everyone together**;
  gap and countdown;
* **From route**: the first point is the **start** (where drivers line up - the clock starts at the start signal), the
  last is the **finish**, and every waypoint between is a **locked checkpoint** (drivers must pass through each, in
  order). Any point can be changed to a guide point. *Gates* sets how close (m) a driver must pass. The server makes the
  course into a track (it appears in every racer's map list);
* **Drivers**: one name per line, in start order - the name each driver gave you when they signed up.

The event gets a key, `EV-XXXX-XXXX`. Send it to your drivers.

**Linking.** Each driver opens *Events…*, enters the event key and the name they gave you, and presses *Link*. The
server checks the pair matches; your board shows them linked (green dot: Co-Driver online). No login needed: a driver
without one gets one made. A wrong person on a name? *Unlink* frees it.

**Race day.**

1. **Request ready.** Every linked driver's Co-Driver switches to the event and asks them to mark themselves ready
   (*I'm ready* in Events, or the Ready key, Ctrl+F6). Your board shows *READY* / *Not ready*. Drivers who link late join
   the ready check; drivers already ready stay ready if the list changes.
2. **Start race** - when everyone is ready, or whenever you choose. Staggered: driver #1 gets the countdown, each next
   one starts a gap later; the board shows each start time, *STANDBY · next*, *Counting down*, *Racing*, gates passed
   and times, live. Everyone together: one countdown.
3. During the race: *Rulings* sets a time penalty or a DNF. The event ends by itself when everyone is through, or
   *Finish event*. Results are stored and published like a website event's (`/api/events/<id>/results`).

*Back to setup* cancels a ready check. An event can be edited until it starts; deleted before it starts or once it
is finished (its results stay).

## Website pages## Website pages

| Page | Code | Who |
|---|---|---|
| Event Control | `website/pages/event-control.js` | Officials (restrict to admins) |
| Events + registration | `website/pages/events.js` | Public; registering needs a member login |
| Season standings | `website/pages/season-standings.js` | Public |
| Results / leaderboards | `website/pages/results-and-leaderboards.js` | Public |

Each file lists the element IDs to add in the Wix editor at the top.

## Before race day

1. **Event Control ▸ New event.** Name, type, track, start time (UTC), start gap (staggered), countdown
   (default 30 s), vehicle (e.g. Cyclone / G12), max entrants, series id (e.g. `enduro-2957`, which
   adds the event to the season standings), whether racers see each other on the radar
   (off for the rally: stream-sniper protection), and the broadcast delay for the public overlay feed
   (`docs/STREAMING-AND-DATA.md`). Status **Draft**, Save.
2. Set status to **Registration** and Save. The event appears on the Events page with a Register button.
3. Racers register with their **RSI handle** and **Discord handle**. A racer's first registration makes
   their Co-Driver account and shows their pairing string once; they paste it into Co-Driver ▸ SETUP.
4. Close registration (status **Closed**). Arrange the start list with ▲/▼ and **Save order**, or
   **Shuffle** for a random draw. Racers without a set position start after those with one, in
   registration order.

## Race day

1. **Prepare.** Every entrant's Co-Driver switches to the event (its name shows in place of the lobby), and
   staggered drivers see *"Start #n of N · HH:mm:ss UTC · k ahead of you"* on their HUD.
2. Drivers fly to the start gate and press **Ctrl+F6** to confirm ready.
3. Watch the **ready board** (refreshes every 2 s): *"9 of 12 ready · 11 online"*, with names of
   anyone not ready or offline.
4. **Start Race.**
   * Point-to-point: everyone sees **30 SECONDS**, **10 SECONDS**, the 3·2·1 count and **GO** together.
   * Staggered: driver #1 gets the 30 s countdown; each next driver starts one gap later. The driver
     next in line sees **STANDBY · you are next · start #n in m:ss**, then their own 30 / 10 / 3·2·1 / GO.
     Drivers only ever see their own start.
   * Anyone not ready at 30 seconds gets a reminder to press Ctrl+F6. A driver who never confirms is DNS.
5. During the stage, the board shows each driver's state, gates passed, elapsed time and penalties.
   **DNF** marks a driver withdrawn; **Penalty** adds seconds to their time (it replaces any earlier
   penalty; enter 0 to clear).
6. The event ends by itself when everyone has finished or dropped out, or press **Finish** (anyone still
   on the stage becomes DNF). The result is stored, published to Results, and added to the season.

## Notes

* Race state lives in the Core's memory: avoid restarting the Core during an event.
* For practice, racers use Co-Driver's **Race the clock** mode on any track (no event needed).
