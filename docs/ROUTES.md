# My Routes: a racer's own layer on top of a track

> **v2.0:** the app is now **Interstellar Uplink**, for Windows and Linux. Where this page says Co-Driver for the app, read Uplink; Co-Driver is now Uplink's ground plugin (it makes routes). See `RELEASE-NOTES.md` ▸ v2.0.

The race director hands out a **track** (a Core map: the stage, its gates, its landmarks). Each racer can
build their own **route layer** on top of it while practising: their line, hazards, notes. The track is
never changed, and timing still uses only the track's gates.

## For racers

1. **SETUP:** choose the track, as usual.
2. Navigation card ▸ **My routes…** ▸ **New route**. The route is made for that track and becomes your
   overlay layer (● in the list).
   If you skip this, the first press of the mark key on a track starts a route for you
   ("My Daymar line") and makes it your overlay layer.
3. Drive the stage (Practice mode is a good way to try it). At every spot worth remembering, press the **mark key**
   (**Ctrl+F8** unless changed in Settings). The point is added to the end of the route. To name it as
   you mark it, type the name in the navigation card first, or use **Mark here now** in the window.
4. In My Routes, each point can be:
   * **renamed**, with an optional **note**;
   * given an **icon** (the menu is grouped):
     * *Waypoints*: Waypoint, Checkpoint CP, Control waypoint C, Navigation waypoint N, Start, Finish
     * *Cautions*: Caution ! / !! / !!! (rally road-book danger levels), Hazard, Slow down
     * *Terrain*: Rocks, Steep slope, Cliff / drop, Canyon, Mountain / ridge, Crest (blind), Bump,
       Dip / ditch, Rough ground, Water / mud, Jump
     * *Directions & notes*: Turn left, Turn right, Note
   * given a **color**. Picking an icon gives a point its usual color (cautions yellow to red, water blue,
     and so on) unless you chose a color yourself;
   * **moved** up or down (▲ ▼). This sets the order the route is driven in. On the game, markers, the route
     bar and the HUD use each point's **own name** (a point named "1" shows as `1`), never its place in the list;
   * **shown or hidden** (or **Show all / Hide all**);
   * **deleted** (✕).
5. **While driving:**
   * **Bright and faint points.** The next point on your route is drawn bright, with a ring around it.
     By default, points within 4 km are bright too, and the rest of the route is faint, so the next
     point stands out. In My Routes ▸ *While driving* you choose: all points bright, next points only, or
     next plus points within a distance you type (0.5–100 km). Then **marker brightness**, first rule wins:
     1. **Bright: the next N points** (1 = only the next point; the next point is always full).
     2. Points within the distance above.
     3. **Checkpoints at …%** (CP, C, N, Start, Finish) and **Obstacles at …%** (cautions, hazards, terrain),
        each switched on by itself, whatever the distance.
     4. **Beyond 50 km at 20%** (switch on; both numbers can be changed).
     5. **From 10 to 50 km at 60%** (switch on; all three numbers can be changed).
     6. **Other points at 30%.**
   * **Moving on.** The next point moves on by itself when you pass within 80 m of a point. Driving
     through any point (point 1 too, for a restart) puts it back in step. You can also step it by hand:
     **Ctrl+F11** for the next point, **Ctrl+Shift+F11** for the previous one. Change them in
     **Settings ▸ ROUTES**: press **Set…**, then the key, **mouse thumb button** (Mouse4 / Mouse5) or
     **joystick / HOSAS button** (written `Joy2-B14`: joystick 2, button 14; joysticks 1–16, buttons 1–32 as
     Windows numbers them). They step whichever route is your overlay layer. The HUD shows what is next after
     each press, or why nothing happened (no route chosen, route hidden, navigation off, route for another
     track). **Restart from 1** starts over.
   * **Short marker labels** (My Routes ▸ *While driving*). Each marker shows only its name and
     distance (`Shubin·900m`) just above its icon, and faint points show only their name. The top
     banner then always shows the next point's name, distance, heading and climb, and adds the note
     from 1.5 km out. With short labels off, each marker has its name and details beside it.
   * **Route bar** (Settings ▸ ROUTES; **Ctrl+Shift+F8** hides or shows the whole bar). This is one bar at the
     top of the game, made of up to three panels, each switched on or off by itself in any combination:
     **Position** (your place in a live event), **Notes** (stays up for every point while it is on) and **Turn**:
     * **Notes on the left:** the next point's icon, name, distance, heading and climb. Its
       **note** appears in large type from 1.5 km out, followed by "then …" for the point after it.
     * **Turn card on the right**, behind a divider. This is a rally **pace-note card** for the rough way to
       the next point, with the distance below it. A gentle curve means **30**, a firmer one **60**, a square
       corner **90**, and a hairpin (**Hp**) means turn around, with the number in the corner. The
       **color gives the side**: teal for left and orange for right, deeper as the turn gets sharper.
       Straight on is a light grey trapezoid. Right cards lean right edge up, and left cards are mirrored.
     * **Both halves are the same height**, under one colored edge along the top in the next point's
       color. A point with no note still shows its name, distance and heading in the Notes panel.
     * While you move, the turn is measured against your **direction of travel** over the last few seconds,
       so free-look doesn't swing it. When standing still, it's measured against where the camera looks.
       Calls change only 5° past a boundary, so they don't flicker.
     * **Where it sits:** top centre of the Star Citizen window, 40 px down, by default. In **Settings ▸ ROUTES**
       line it up with the game's left, centre or right, move it sideways (pixels), set how far down from the
       top it sits, and its size. It follows the game window. You can also drag the bar (that changes the
       offset and gap) and use the **mouse wheel** over it to resize it, when the Game HUD isn't click-through.
     * Any combination works (Notes + Turn, Position + Turn, Turn alone, Position + Notes, …). All of them
       follow the same placement settings.
   * **Notes.** When the next point has a note, a banner at the top of the overlay shows it from 1.5 km
     out, in large type, like a co-driver's call. With full labels, a point without a note shows no banner. The
     navigation card in the app always shows the next point and its distance.
6. **Race day:** choose the track on SETUP and leave your route ticked as **Use as my overlay layer**. The
   overlay draws the track's points plus your shown points, each with its icon, color and number. The
   navigation card shows `Daymar · chosen on SETUP  +  route My Daymar line`.

**Switches in the window**

| Switch | What it does |
|---|---|
| Use as my overlay layer | This route is drawn on top of the track (only one at a time) |
| Show this layer | Hide the whole layer without changing which points are shown |
| Mark key adds points to the overlay layer | Off: the mark key saves a place as before (*Saved places…*) |

A route made for another track, or on another moon, is not drawn. The window says so in amber.

## Saving edits

Every change in My Routes is written to the route file at once by default. Untick **Save edits automatically**
(next to **Save route**) to keep changes until you press **Save route**. The HUD still shows them straight away.
**Discard changes** goes back to the last saved version, and closing My Routes with unsaved routes asks
Save / Discard / Keep editing. Text typed in a name or note box is kept even if you close the window without
leaving the box first.

## Obstacles that are not waypoints

Untick **Obstacles are waypoints** on a route to make its obstacles (cautions, hazards and terrain icons) plain
markers. They are never the next point, never stepped to by the route keys, and not numbered. Each one
**shows with** a waypoint: by default the next waypoint after it in the list. Under the obstacle you can choose
one waypoint, or a series ("2. Shubin" through "5. Ridge"). It is drawn exactly as bright as the brightest of
those waypoints: bright while one of them is the next point (or near, or one of the next N), faint otherwise.
The route file keeps this as `"obstaclesAreWaypoints": false` and `tieFrom` / `tieTo` point ids.

While a waypoint is next, the route bar's **Notes panel** lists the obstacles tied to it (in route order), under
the waypoint's own note: each with its icon, name, distance and note. Up to three are listed, then "+N more".
An obstacle tied to a series is listed for each waypoint in it.

## Route order

Besides ▲ ▼, each point has **Move to after…**: pick the point it should follow (or *Move to the start*).
**New points go** (next to *Mark here now*) chooses where the next marked point lands in the list: at the end (the
default), at the start, or after a chosen point. After each mark it moves on to the new point, so several marks in
a row stay in the order you made them. It goes back to the end when Co-Driver restarts.

## Nav Map

A heading-up map of your route around your vehicle (**Settings ▸ NAV MAP**):

* **Projection.** Azimuthal equidistant, centred on you: distances and directions from your vehicle are true. Mercator
  would stretch Daymar's race areas (40-50° north) by 1.3-1.5×, unevenly, so it is not used for this map.
* **Heading up.** The top is the way you are travelling; standing still, the way the camera faces. **N** on the rim
  shows north.
* **What it draws.** The route line (driven part dim, the leg to the next waypoint orange, the rest light), waypoints,
  obstacles, the track's own points (switchable), your vehicle as an arrow, range rings, a scale bar and a faint
  wedge for your view. The next waypoint has an orange ring, or sits on the rim with its distance when it is off the
  map. Points in your game view glow and are named. Brightness follows Marker brightness; tied obstacles match their
  waypoints. Icons, line and arrow keep their size at every zoom; zoomed out past 8 km obstacles shrink to dots.
* **When it shows.** Once you are on the moon or planet of the track you navigate by (SETUP) - for a Daymar track,
  when you reach Daymar. Until then it shows a short note: "Fly to Daymar to use the map - 'Daymar Dash' is there",
  "You are on Cellin - … Fly to Daymar", or "Navigation is off - choose a track on SETUP". Before it knows your
  heading it is drawn north-up ("N-up" by the range).
* **Settings.** Show the Nav Map (on/off); Rounded square or Round; place on the game (corners, edge middles) with
  padding sideways and up/down; size; how far ahead it shows (0.5-50 km); **Auto zoom** (keeps the next waypoint on
  the map); zoom in / zoom out keys (keyboard, mouse or joystick buttons); **Rebuild map from route** (also automatic
  whenever the route changes). Drag the map to move it and use the mouse wheel over it to zoom, when the HUD is not
  click-through. Zooming by hand switches Auto zoom off.

## Race position on the route bar

During a live event the event server (Uplink Core) sends each connected racer their place in the field about once
a second, over the link the app already keeps open (topic `racer/<uuid>/place`). It shows on the left of the
route bar: **[Position | Notes | Turn]**. With no route followed, the bar shows the position on its own.

| Event | Big number | Gap line | Small line |
|---|---|---|---|
| Staggered, on the stage | Place by time at your latest checkpoint (can change as later starters arrive) | `+3.8 s` behind the fastest there | `at CP 4 · fastest: Nova` |
| Point-to-point, on the stage | Place by distance left | `−0.4 km` behind the car one place up; leading: `+0.3 km` over P2 | `to P2 · 4.1 km to go` |
| Finished | Place by time | `+10.0 s` behind the leader | `finished · leader: Nova` |
| Not started | `—` | | `start #5 · in 1:20` |

Orange: behind. Green: leading or fastest. The position is real time for you (not held back by the stream
delay) and only tells you about yourself and the one driver you are measured against. It disappears if no update
arrives for 5 seconds. Switch it off with **Race position** under WHILE DRIVING in My Routes.

The server works it out in `PlaceBoard` (Uplink.Protocol) from the same standings the broadcast overlays use;
the words come from `PlaceText`. Both are covered by `tests/Uplink.RouteChecks`.

## Sharing routes

**Export…** writes `<route-name>.route.json`. **Import…** reads one. Importing a newer copy of the same
route replaces it; a different route is added. This lets a director hand out a starter route (the official
line plus known hazards) and lets racers share their lines.

## The file

Each route is `routes/<id>.route.json` next to `Co-Driver.exe`, shaped like a track's `map.json`:

```json
{
  "formatVersion": 1,
  "kind": "route-layer",
  "id": "8a4c0f9e-…",
  "name": "My Daymar line",
  "forMap": { "id": "63e9c66c-81e9-47fd-9b51-a89e0d4e7d00", "name": "Daymar" },
  "frame": { "container": "OOC_Stanton_2b_Daymar" },
  "show": true,
  "points": [
    { "id": "p1", "name": "Rock garden", "icon": "rocks", "colour": "#FFB020", "show": true,
      "note": "stay left of the big boulder", "localKm": [ 201.1, -105.0, 189.9 ] }
  ]
}
```

* `localKm` is local to `frame.container`, in km: the same numbers the HUD's local line and a track's
  points use.
* Points are in the racer's order. `note` is shown on the overlay as the racer comes up to the point;
  `colour` is `#RRGGBB`. Unknown values fall back to a cyan waypoint.
  Icon ids: `waypoint checkpoint wp-control wp-navigation start finish caution-1 caution-2 caution-3 hazard
  slow rocks steep cliff canyon mountain crest bump dip rough water jump left right flag`.
* `routes/routes-settings.json` remembers the overlay layer, the mark-key switch, which points are bright
  (`focus`, `focusKm`), short labels (`shortLabels`) and the step hotkeys (`nextKey`, `previousKey`).
* A track's `map.json` is refused on import with a pointer to the Maps page, and a route file is never
  read as a track.

## For developers

* Model, file, store: `src/Uplink.Navigation/Uplink.Navigation/Routes/` (`RouteLayer`, `RouteFile`,
  `RouteStore`, `RouteTargets`, `RouteIcons`, `RouteColours`).
* Window: `src/Uplink.Panel/Uplink.Panel.Views/RoutesWindow.cs`, built in code with no XAML. Overlay drawing:
  `NavOverlayWindow.RouteMarker`.
* Checks: `dotnet run --project tests/Uplink.RouteChecks` (also in build-and-test).
* `Co-Driver.exe --routes-preview` opens the window on a made-up Daymar route in a temp folder;
  `--icons-preview` shows every icon on dark and bright ground; `--overlay-preview` draws the overlay with
  route markers and the NEXT banner over a made-up scene. CI screenshots all three.
* Following the route: `RouteProgress` (Uplink.Navigation); the banner is `NavOverlayWindow.RouteBanner`.

**Possible next steps:** a setting for the 1.5 km note distance, sharing routes through a lobby, and route points shown on the website's live map for the racer's own
stream.

## Recording a route by flying it

My Routes ▸ **Record a route…**:

1. Choose the spacing: a point **every N metres** flown along the path (500 m to start with), or
   **every N seconds** (nothing is kept while the ship stands still).
2. **● Record**, then fly the route. Co-Driver reads your position from the debug text (r_DisplayInfo 3)
   like it does for everything else. No video is recorded.
3. For a spot that must be kept, press the **mark key** (Ctrl+F8 unless changed) or **Mark here now**.
   The point is kept whatever the spacing and becomes a checkpoint. A name typed in the navigation card
   (or the window) is used for it.
4. **❚❚ Pause / ▶ Resume** at any time. The path flown while paused is not counted.
5. **■ Stop**, name the route, then **Save route**. It's saved as a normal `.route.json` (Start,
   numbered waypoints, your marks as checkpoints, Finish) and becomes your overlay layer. Icons, colors,
   notes and order can then be changed as for any route.

Keep the window open while recording. It can sit behind the game. Points are local to the planet or moon,
so they turn with it. A route holds up to 500 points: at 500 m spacing, that's about 250 km. Points are
kept at the ship's height, so fly low for a ground route.

## A route from saved places

My Routes ▸ **New route from places…** (or **Add places…** on a route) opens a list of places:

1. Choose the **track**.
2. The places come from **your saved places**. You can also use **Load a places file…** to take them
   from a `nav-points.json` (PathFinder's, or a friend's) without adding them to your saved places.
3. Places on the track's moon are ticked. Places elsewhere are shown greyed out, with where they are.
   Local, lat/long and global places all work. A global place is pinned to the moon where it was when
   it was saved.
4. Put them in order with ▲▼. They start out oldest first.
5. Click **Create route** or **Add to route**.

Names and notes carry over, and cautions get the Hazard icon. Icons, colors and notes can then be set
for each point in My Routes.

## Places from PathFinder

Saved places (navigation card ▸ **Saved places…**) has an **Import places…** button. Pick PathFinder's
`nav-points.json`, which is in the PathFinder folder. Its places are added beside yours. A place you
already have is replaced only if the imported copy is newer, and importing the same file twice adds
nothing.
