# My Routes: a racer's own layer on top of a track

The race director hands out a **track** (a Core map: the stage, its gates, its landmarks). Each racer can
build their own **route layer** on top of it while practising: their line, hazards, notes. The track is
never changed, and timing still uses only the track's gates.

## For racers

1. **SETUP:** choose the track, as usual.
2. Navigation card ▸ **My routes…** ▸ **New route**. The route is made for that track and becomes your
   overlay layer (● in the list).
3. Drive the stage (Race the clock is a good way to practise). At every spot worth remembering, press the **mark key**
   (**Ctrl+F8** unless changed in Settings). The point is added to the end of the route. To name it as
   you mark it, type the name in the navigation card first, or use **Mark here now** in the window.
4. In My Routes, each point can be:
   * **renamed**, with an optional **note**;
   * given an **icon**: Waypoint, Hazard, Bump, Cliff / drop, Rocks, Steep terrain, Jump / crest,
     Slow down, Turn left, Turn right, Water / mud, Line / note;
   * given a **colour**;
   * **moved** up or down (▲ ▼). The overlay labels points with their number in this order;
   * **shown or hidden** (or **Show all / Hide all**);
   * **deleted** (✕).
5. **Race day:** choose the track on SETUP and leave your route ticked as **Use as my overlay layer**. The
   overlay draws the track's points plus your shown points, each with its icon, colour and number. The
   navigation card shows `Daymar · chosen on SETUP  +  route My Daymar line`.

**Switches in the window**

| Switch | What it does |
|---|---|
| Use as my overlay layer | This route is drawn on top of the track (only one at a time) |
| Show this layer | Hide the whole layer without changing which points are shown |
| Mark key adds points to the overlay layer | Off: the mark key saves a place as before (*Saved places…*) |

A route made for another track, or on another moon, is not drawn. The window says so in amber.

## Sharing routes

**Export…** writes `<route-name>.route.json`. **Import…** reads one. Importing a newer copy of the same
route replaces it; a different route is added. This lets a director hand out a starter route (the official
line plus known hazards) and lets racers share their lines.

## The file

Each route is `routes/<id>.route.json` next to `Uplink.Panel.exe`, shaped like a track's `map.json`:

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
* Points are in the racer's order. `icon` is one of `waypoint hazard bump cliff rocks steep jump slow
  left right water flag`; `colour` is `#RRGGBB`. Unknown values fall back to a cyan waypoint.
* `routes/routes-settings.json` remembers the overlay layer and the mark-key switch.
* A track's `map.json` is refused on import with a pointer to the Maps page, and a route file is never
  read as a track.

## For developers

* Model, file, store: `src/Uplink.Navigation/Uplink.Navigation/Routes/` (`RouteLayer`, `RouteFile`,
  `RouteStore`, `RouteTargets`, `RouteIcons`, `RouteColours`).
* Window: `src/Uplink.Panel/Uplink.Panel.Views/RoutesWindow.cs`, built in code with no XAML. Overlay drawing:
  `NavOverlayWindow.RouteMarker`.
* Checks: `dotnet run --project tests/Uplink.RouteChecks` (also in build-and-test).
* `Uplink.Panel.exe --routes-preview` opens the window on a made-up Daymar route in a temp folder. CI
  screenshots it.

**Possible next steps:** a "next point" pointer that steps through the route in order as you pass each
point, sharing routes through a lobby, and route points shown on the website's live map for the racer's own
stream.
