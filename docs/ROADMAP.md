# Roadmap

## Done (this kit)

* PathFinder 1.3.0 recovered to C# source; 13 projects, renamed to Uplink. Decompiler damage repaired so
  the 11 non-UI projects build: trimmed record types (`ClockStatus`, split object initialisers, `with`
  copies), synthesized collection types, duplicate P/Invoke attributes.
* **Uplink Core**: broker, sign-in, permissions, lobbies, races with gate timing, track library and map
  sharing, results, leaderboards, events, website API, live feed.
* VPS installer, Wix Velo code, live radar embed (first pass).
* End-to-end test: 29 checks using the app's own link library.

## Next

1. **Build the app window.** Allow `api.nuget.org` (or build on a Windows PC), restore Avalonia 11.3.18,
   and get `Uplink.Panel` and `Uplink.MapEditor.Views` compiling. Their screens are compiled-XAML C#;
   the plan is to rewrite each screen as real `.axaml` bound to the existing view models (which are
   ordinary C#), screen by screen, which is also where the Interstellar look goes in (icon, colours, logo).
   Then a Windows release zip and an Uplink racer's guide in the style of PathFinder's.
2. **Nyx for 5.0.** Nyx I is the 5.0 planet (Nyx II and III are slated for 5.1). Tracks need nothing new:
   a body map's gates are in the planet's local coordinates, read straight off the HUD. To add one:
   fly it in game, mark the gates (Ctrl+F8), build the map in the map editor, drop the folder in
   `data/maps/`, reload. What does need updating is `assets/sc_containers.csv`: the Nyx rows are
   placeholders (radius 300 km, no rotation) and need Nyx I's real radius, rotation speed and rotation
   offset once 5.0 is live — the app's container-alignment code (`Uplink.Navigation`, `LiveAlignment`) can measure
   them in game. Until then navigation readouts on Nyx I are approximate; race timing is not affected.
3. **Data fixes** found while reading the files: Daymar's spin speed and rotation offset are almost
   identical to Hurston's (likely copied); Pyro rest stops at 0,0,0; a "TEST Moon" row; duplicate Delamar
   rows; a station name with a trailing tab; the Nyx ring's grid radius written as `5 196 152,50000000`;
   POI 1606 (Security Post Kareah) 631 km from where it was measured.
4. **Radar.** Bring the app's 3D viewer (`Uplink.ViewHost`'s `index.html` + `rcv.js`) to the website,
   fed by `/api/live`, with track geometry from `/api/tracks/{id}/package`.
5. **Recordings.** Collect racers' runs after a race (`file/req`), keep them on the Core, and serve
   replays — the app and protocol already support it.
6. **Organised events.** Operator console, rosters, notices, penalties, rally crew/requests — the protocol
   is in `Uplink.Protocol`; the Core side is not written yet.
7. **Scale-up**: move the JSON files to SQLite or Postgres once results run into the tens of thousands.
