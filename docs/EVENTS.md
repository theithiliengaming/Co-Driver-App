# Running an event with Co-Driver

Two formats, both decided on **fastest overall time**:

| | Staggered start (WRC-style) | Point-to-point |
|---|---|---|
| Start | One driver at a time, every *gap* seconds (default 60) | Everyone together |
| Clock | Each driver timed from **their own** start | Everyone timed from the one start |
| HUD before the start | Start position, start time, how many ahead; **STANDBY** when next | Countdown |
| Typical use | Enduro Rally stages | Daymar Rally style mass start |

## Events made in Co-Driver (no website needed)

Coordinators make and run events from the app: **Co-Driver ▸ Race Control** in the menu on the left. Drivers link
to an event under **Race ▸ Event**.

**Becoming a coordinator.** A coordinator key (`CO-XXXX-XXXX-XXXX`) works once and stays with the Co-Driver login that
used it. The server makes the first one - a *lead* key - when it starts with no coordinators: it is printed at the end
of `install.sh`, and kept in `/opt/uplink-core/data/first-coordinator-key.txt` until it is used
(`sudo cat` it). Enter it under *Race Control* (it shows **Restricted area** with the sign-in until you are event staff). A lead coordinator hands out keys to event staff in the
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

**Linking.** Each driver opens *Race ▸ Event*, enters the event key and the name they gave you, and presses *Link*. The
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

### Race Control

Race Control is a page in the main window's menu (**Race Control**), with a **Pop out** button that opens it in its
own big window (handy on a second monitor). Anyone who is not event staff sees **Restricted area** and the sign-in:
name + coordinator key, and the passphrase for moderators and the owner. On the page, *Events* holds the left and
middle columns below; *Live map*, *Log*, *Checks & files* and *Overlays* (the stream kit) are tabs of their own.
In the pop-out window they sit in the right-hand column:

* **Left:** **Check Server Uplink** (web address, the certificate your login trusts, the live link on 8883, round
  trip, clock, who you are signed in as); storage used by event files; *Clean up all finished events* (lead).
* **Middle:** the event desk: events, *+ New event* / *Edit* with the **driver list** (add names, ▲▼ order, ✕,
  *Load from file…* .txt or .csv, *Shuffle*, *Clear list*; up to 150 drivers; *Save* updates the server), the live
  board, rulings, and **Marshals** (add other coordinators to an event: they see its board and can set penalties
  and DNFs, unlink, check courses and download files).
* **Right**, for the selected event:
  * **Live map** - the course and every driver, real time.
  * **Log** - every action (who pressed what) and every checkpoint the server timed, with the crossing point.
  * **Stream kit** - OBS links for all nine overlays fixed to this event (optionally real time with the event's
    stream key), the **driver cam scene** (`/overlay/cam.html`: the current driver's VDO.Ninja game feed, full screen,
    with the lower third), and each driver's VDO.Ninja links. Drivers also see their own *Send my game feed* link.
    **Make Overlays On This PC** serves the overlays from Co-Driver itself, so the server sends one feed however many
    scenes are open; website embed codes update every 15 seconds. **Hosting Tips** (its own tab) explains when to use what.
  * **Checks & files** - *Check every driver*: each trail against the course (checkpoints timed and closest
    approach, gaps over 10 s, moves faster than 1000 km/h, distance off the course line) → clean / check;
    *Download event files…* (one zip: event, full log, trails as CSV, the checks, results); *Remove files from
    server* once kept (results stay).

**On the racer's game:** the **race panel** (Settings ▸ RACE PANEL) shows the start number, STANDBY, the 3·2·1
count, GO, the running time, a green **CP1/3 ✓ LOGGED** each time the server times them through a checkpoint, and
**FINISH ✓ LOGGED** with the time. These come from the server's record (`racer/<uuid>/run`), so what the driver
sees is what is logged.

**Files on the server:** `data/event-files/<event id>/log.jsonl` and `trails/<driver uuid>.csv`.

*Back to setup* cancels a ready check. An event can be edited until it starts; deleted before it starts or once it
is finished (its results stay).

## Industry events (Industry Series and Sprint Series)

Teams of 1-3 log runs (salvage, hauling contracts or mining) with a screenshot each, inside a live window: 3 hours for a
sprint, 24 or 48 hours for a series event.

**Staff: Race Control ▸ Industry**
1. **New Industry Event** ▸ pick a preset (Salvage / Cargo / Mining Sprint, or one of the Freight Frenzy, Mining Mayhem
   and Salvage Scramble themes). The scoring, length and brief are filled in from the series plans. Set the code
   (e.g. `SS_001`), start time, prize and anything else, then **Make Event**.
2. **Open Registration** and post the key (`IN-XXXX-XXXX`, **Copy Key**). Pilots without Co-Driver: **Add Team** by name;
   staff log their runs.
3. **Staging (T-30):** sign-ups close and every team is told to get in voice and share screens. **Check In** each team.
4. **Start Clock:** the clock runs for the event's hours and closes by itself (**Close Now** ends it early).
5. **Review Runs:** accept, reject with a reason, or **View Shot**. A run counts unless it's rejected, as long as its
   screenshot is in (staff can accept one without, e.g. seen on stream). **DQ** a team with a reason if needed.
6. **Publish Final Results** locks the standings. They're public at `GET /api/industry`.

**Teams: Race ▸ Industry**
- Enter the key and **Register**: solo, or the captain picks a team from Account ▸ Teams and who flies. Team size is
  locked at registration.
- Once the clock runs, fill in **Log a Run** (the panel shows what it's worth), add the screenshot (**Use Latest
  Screenshot** or **Choose File…**) and press **Log Run**. **Pop Out HUD ⧉** keeps it on top of the game.

**Scoring** (`src/Uplink.Protocol/Uplink.Protocol/Industry.cs`):
- Salvage Sprint: SCU of RMC. Cargo Sprint: Σ(Rank × Distance × Size × Payout). Mining Sprint: Σ(SCU × Ore Tier). Each
  is × the team size multiplier (Solo 2.0, Duo 1.4, Trio 1.0).
- Series events use the full weighted formulas: Freight Frenzy Rank × Distance × Size × Payout; Mining Mayhem Tier ×
  Method × SCU × Sale Value (× Quality in Purity Challenge); Salvage Scramble Wreck Size × Type × SCU × Sale Value.
  Theme bonuses multiply the run (In the Wake +20%, Long Haul Pyro/Nyx +30%, Large/Capital components +30%).
- The top team gets 100 points and the rest are scaled. Salvation Sprint: first to the target SCU, 100 / 75 / 55 / 40 /
  30, then 15 for other finishers; teams short of it get their share of 14.
- Discord: set `Core__DiscordIndustryWebhookUrl` to post every run with its screenshot to the event-log channel.

## Website pages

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
* For practice, racers use Co-Driver's **Practice** mode on any track (no event needed).
