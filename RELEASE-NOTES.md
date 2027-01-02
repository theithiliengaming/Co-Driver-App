# Co-Driver release notes

What each release brings, newest first. **Every release updates this file before it is tagged**: add a
`## vX.Y` or `## vX.Y.Z` section at the top (exactly the same name as the tag). When the tag is pushed, the app-windows workflow copies that
section into the GitHub Release, with the kit install line under it. A tag with no section here gets a placeholder and
a warning in the build log.

Write for racers and staff, not developers: what's new, what changed, what was fixed, and how to update.

## v2.1.5

- **Fixed: out and back routes.**
  - A route can pass the same spot more than once under different names, like the same marks on the way out and on the way back, or a loop that ends where it began. The route bar, Nav Map and markers now follow the route's order: they count the next copy of a spot ahead of you, not the one from the way out.
  - Before, coming back past a spot counted as its copy from the way out, which threw the order off for every point after it.
  - A start that's also the finish works too. Reaching it at the end finishes the run, and coming back to it after that starts a new run.
- **Add the Way Back from Here:** right-click a point in My Routes. It adds copies of the marks from that point back to the first one, in reverse, at the same spots, named "… (back)". Hazards attached to those marks come along. It ends with a Finish at the start's spot. Use it on the point where the way back begins, for example where a loop at the far end rejoins the route.
- **Add a Finish at the Start:** in the route menu, for a route that finishes where it starts.

## v2.1.4

- **Arena Commander:** routes, flight courses, practice and racing now work on Arena Commander race maps, for driving and for flight.
  - **Crossroads of Crime** (raced as Hathor Highlands) and **Winner's Circle** (on Ellis 3) are recognized. More maps can be added from one r_DisplayInfo capture each.
  - Every route and flight course there has an **Arena map** box, for example "Hathor Highlands · Crossroads of Crime". It shows in your lists and is saved with the route.
- **Player Loadout:** write your on-foot kit. Open it from Telemetry ▸ Dashboard ▸ Loadout ▸ Shows ▾ ▸ Player Loadout….
  - **What goes in a kit:** weapons (slot, magazines, optic, barrel, underbarrel, crafted bonuses), grenades, med and oxy pens, gadgets, armor pieces, and your backpack and its capacity.
  - Keep several kits and switch between them.
  - The **Loadout** panel shows your kit while you're on foot or in EVA, and the ship view when you're seated. Shows ▾ can keep it to one or the other.
  - It shows what you wrote, not what's left, because the game doesn't send any of this.
- **Player panel:**
  - **State:** a chip shows ON FOOT, EVA, PILOT, GUNNER or CREW with the current mode (e.g. PILOT · FLIGHT), DOWNED or DEAD.
  - **CrimeStat** now sits beside your name, so a long place name no longer cuts it off on a small panel.
- **Route Map Previewer:** zooms out far enough to show a whole long route in a small panel, and fits again when you resize it.
- **Lap Practice:** drive the same loop over and over and Uplink times every lap.
  - **Timing gates in route creation:** in My Routes, right-click a point ▸ **Make It a Timing Gate** ▸ Start/Finish Line or Ring, Checkpoint Line or Ring. Each gate has a width (or radius) slider and a turn slider. A route has one start/finish gate; checkpoints split the lap into sectors. A line counts when you drive through it the right way, a ring (a sphere around the point) when you come into it.
  - **Endless laps:** in Race ▸ Practice with the route as your route, the clock starts the first time you go through the start/finish gate, and every pass after that ends one lap and starts the next. Skip a checkpoint or drive through the wrong way, and the lap doesn't count (the board says why).
  - **Lap board on the Race Panel:** the lap under way in 00'00"000, your split and its difference to your best at each checkpoint, your best lap on top (★), the ideal lap from your best sectors, and your latest laps under it with their differences and sector times. Your laps are kept per route, so the best carries over between sessions.
  - **Sizes:** Small (lap, best, last lap), Normal, or Large (bigger, with every sector time).
  - **Look:** the lap board is in the same glass look as the other panels, in your theme's colors. The results stay centered, and the panel is only as wide as what it shows.
  - **Who turns it on:** each route with a start/finish line has a **Lap Timing** switch, or you can set lap timing to be yours (Settings ▸ Race Panel ▸ Lap Board ▸ Lap timing is set by).
  - **Stopwatch (no route needed):** time laps by hand with your own keys. **Start/Stop** starts the clock, or stops it and keeps the time as a lap. **Lap** keeps the time and carries straight on with the next lap. **Reset** clears it. It shows on the same lap board, with your best on top and your latest laps under it. It doesn't show during an event.
  - **Keys:** Lap Timing On/Off, Restart the Lap, Board Size, and the stopwatch's Start/Stop, Lap and Reset. Bind any key, mouse button, or joystick, HOTAS or HOSAS button with **Set…**. Each press does one thing in Uplink only.
  - Settings ▸ Race Panel ▸ Lap Board also sets how many latest laps to list (0–15) and whether sector times show.
- **Routes belong to their moon or planet, not to a track:**
  - The **Nav Map** now works with no track chosen: put a route on the game (Nav Map ⚙ ▸ Route on the Game) and it draws once you're on that route's moon or planet.
  - With a track chosen, a route on another moon or planet still shows when you're there. Before, choosing a track hid it.
  - With no route on the game, the mark key starts one for the moon or planet you're on, named after it (e.g. "My Daymar route").
  - Route pickers show where each route is, e.g. "Night Run  ·  Daymar  ·  12 points".
  - The map's notes name the route's moon or planet ("You are on Cellin - 'My Daymar route' is on Daymar").
- **Fixed: track files.**
  - On the Tracks page, **Import a track file (.pfmap)…** now opens a window to pick the file. Before, it did nothing.
  - On the Tracks page, **Export…** now opens a save window. Before, it did nothing. If it can't save, it says why.
  - My Routes ▸ **Save as a Track File…** works on a moon or planet that has no track yet. It takes the frame from the container list.

## v2.1.3

- **Player panel** (it was called Pilot) now covers you on foot too. It shows:
  - your name, role and credits;
  - health, oxygen, hunger and thirst as rings;
  - heart rate and body temperature;
  - the air: **HELMET NEEDED** when it isn't breathable, and a warning if you're intoxicated;
  - pressure, outside temperature, radiation and gravity;
  - where you are and your CrimeStat;
  - with the screen reader (r_DisplayInfo) on: your position and the way to Nav To, with distance and an arrow.
  - **Shows ▾** (Telemetry ▸ Dashboard) picks which parts appear. The choice applies on the game, in the Side Bar and on the Touch Deck, and a part with no data hides by itself.
  - The game's telemetry doesn't send FPS weapons, ammo, gadgets, armor, injuries, your helmet or your backpack yet, so those aren't shown.
- **Edit the Side Bar on screen** (Panels / HUD ▸ Side Bar ▸ Edit on Screen…): the bar becomes editable where it is, at full size.
  - Drag a panel's grip to reorder it; − and + size it; ✕ takes it out.
  - Drag the orange grip to move the bar to any edge.
  - A toolbar picks the list from a drop-down, places the bar with a click on a small screen diagram (edge, and start, middle or end), sets size, gap, length and distance from the edge with sliders, and adds panels. The settings in Panels / HUD follow along.
- **Fixed:** the Side Bar (and the Touch Deck, when it's on the game's screen) now stays on top of the game in borderless mode, like the other panels.
- **Simpler placement controls for the Side Bar:** the same click-on-the-screen diagram and sliders in Panels / HUD, instead of rows of number boxes and buttons; drag a panel's grip in the list to reorder it.
- **Touch Deck race pages** (Panels / HUD ▸ Touch Deck ▸ Race pages):
  - **Racer:**
    - your event and start, and the countdown and running time with checkpoints;
    - I'm Ready, Take Back, and Finish when the event lets you end your own run;
    - the Turn Arrow and Rally Cards, when the event allows them.
  - **Race Control (staff):**
    - the event's state and drivers;
    - Ping Racers, Start or Stop Event, Hold Starts, Red Flag, Continue and End Event;
    - tap a driver for DNF, a penalty (+5, +10, +30 s) or Clear Penalty.
  - Each button that changes an event takes a **second tap** to confirm, so nothing happens by accident and the game keeps focus.

## v2.1.2

- **Side Bar** (Panels / HUD ▸ Side Bar): telemetry panels in one bar that stays put - upright on the left or right, or across the top or bottom - on the game or on a tablet or second screen such as a Xeneon Edge.
  - **Two lists:** In a Vehicle (Flight, Fuel & Quantum, Ship, Mission to start) and On Foot (Pilot, Mission, Game & Performance). The bar swaps between them on its own when you take or leave a vehicle's controls.
  - Pick the panels, their order and their size (Large, Normal, Small or Tiny) for each list.
  - **One shared column:** the panels take the same width (across: the same height) and nest into one block; with Gap 0 they share one frame.
  - Place the group with Edge, Length, Size, Gap, From Edge, Group (start, middle or end) and Nudge. The panels look the same as anywhere else: the bar only sizes them, and shrinks them all a little when they wouldn't fit.
  - At Start, a panel that changes height (Vector on or off, quantum shown or not) no longer moves the panels above it.
  - On another screen the bar never takes focus from the game.
- **Flight:** the altitude tag now curves around the dial, centered on its marker, so it never gets cut off.
- **New panel: Flight Compact.** The speed and boost dial with altitude around it, a fuel ring (hydrogen, quantum) and a ring for you (health, hunger, thirst) beside it, then height, climb and G.
- **New panel: Loadout.** Shields as a shield with a quadrant for each face (front, right, back, left), your guns as a segmented ring (lit ready, dim not ready, dark no power), and a row for each kind of gun, missile, decoy and noise: dots, or a segmented line when there are many. It fits any ship's loadout, and lays itself out as a column or, in a bar across the screen, side by side.
  - The game sends counts for decoys and noise. For guns and missiles it only sends whether each one is ready, so those rows show ready, not ammo left.
- Updates keep your Side Bar settings (side-bar.json).

## v2.1.1

- **Flight:** the altitude tag that rides around the top of the dial stays inside the panel now, at both ends of its scale, and the scale's 0 and top sit clear of the speed ring.
- **Flight:** the orange ring shows the boost you have left, not how hard boost is in use; it reads "Boost 82% left".
- **Vector on or off** (Telemetry ▸ Dashboard ▸ Vector): leave it out of the Flight panel when you don't want it. The Vector panel still shows it on its own.
- **Configure Screen Overlay draws telemetry panels at their real size**, even before they're on the game, so a layout made there fits when you turn them on.
- **Telemetry ▸ Dashboard ▸ Place on Screen…** opens Configure Screen Overlay, to put telemetry panels on the game and group them with the others.

## v2.1

- **Instruments, a new look for telemetry panels** (Telemetry ▸ Dashboard ▸ Look). It's the new default. Six panels take the place of thirteen, drawn as rings, icons and lit tiles on dark glass:
  - **Flight:** speed (teal) and boost (orange) in one dial, with your altitude as a white arc over the top: 0 at the left, the top of the scale at the right, and a marker with the height that moves along it. Height above ground, climb and G beside it; heading tape; flight assists as tiles.
  - **Vector:** where your stick, throttle and keys are sending the ship: forward and back, strafe, up and down, pitch, yaw and roll. It sits inside Flight, or on its own: turn Vector on as a panel and Flight leaves it out.
  - **Ship:** your ship with the shield faces around it and the hull as a ring, which systems have power, and the warning lights. The lights stay quiet green outlines while all is well and light up solid yellow or red when not.
  - **Fuel & Quantum:** hydrogen, quantum fuel and boost as rings inside each other; the quantum spool with calibration inside it; where you're going, how far, how long, and a bar to get there.
  - **Combat:** each weapon ready or not, the group, gimbals and stagger, decoys and noise.
  - **Pilot:** health, oxygen, hunger and thirst as rings inside each other; CrimeStat, where you are, credits, temperature, gravity and radiation.
  - **Mission:** the contract you track, as a ring of objectives with time left and what's next, plus your recent events.
- **Three levels of detail** for each panel (Panels ▾ ▸ Detail): Labeled (icon, value and name), Icons (icon and value) or Graphic (shapes and color, numbers only where they matter).
- **Seven color themes:** Interstellar (teal, blue and orange; the default), Skyline, Hazard, Xeno, Hauler, Gunmetal and Navy. Green, yellow and red mean the same in every theme.
- **Missions you can tab between.** Mission remembers the contracts you tracked this session; tap the arrows to look back at one. The game sends only the contract you track now, so the others show as they were when you last tracked them.
- **Nav to a mission's place.** When an objective names one of your saved points or route points, Mission shows it with a Nav To button: the Game Overlay and Nav Map then mark it. Only you see it.
- **Panels that join up.** In Configure Screen Overlay, an orange bar shows where a dragged panel will join a group, and dashed lines show where it will snap; the screen's center line is a snap line too. On the game, Instruments panels that touch share one glass frame.
- Glass and Classic are still there, with the thirteen panels of v2.0.
- **Co-Driver and Co-Pilot panels in the new look** (Panels / HUD ▸ Look and Theme): the route bar, race panel, Nav Map, trip meter, heading tape, flight HUD, Game HUD, party and team status, rally cards and the markers over the game sit on dark glass in your theme. They keep their one colored edge, now in the theme's color unless the color means something (the turn's side, a race state). The speedometer becomes a ring like Flight's. The turn plates don't change. Classic is one click away.
- **Touch Deck** (Panels / HUD ▸ Touch Deck): big buttons for a touch screen beside the game, like a Corsair Xeneon Edge, a touch monitor or a tablet.
  - **App tabs** open Home, Race, Routes, Maps, Tracks, Telemetry, Panels, Party or Settings in Uplink on its own screen.
  - **Builder tools** show by themselves for what's open: the Route Builder, the Map, 3D Terrain or the Course Builder. Select, pan, zoom, mark, move, erase, undo, save and the rest, lit when on.
  - **Quick commands:** Mark Here, previous and next point, route on or off, Ready, start or stop, previous and next rally card, and the Game HUD. Pick which ones show.
  - **Telemetry panels** in the deck if you like: the commands in one row with the panels above or below, made for a tablet or the Edge.
  - **Shapes:** the whole screen, one bar along the top or bottom, or one column on the left or right; a size slider; names under the icons, or icons only.
  - It never takes focus: the game keeps the keyboard and your hands stay on the stick and throttle. Its buttons act in Uplink only and send nothing to the game.

## v2.0.8

- **Inputs** (Telemetry ▸ Inputs): see what your ship is being told to do. It reads your sticks, throttles and pedals, and the keys and mouse buttons you bound to flying, using your Star Citizen binds (your actionmaps.xml, plus the game's usual keys).
  - Live boxes show strafe (left/right, forward/back), up/down, roll, boost, brake, and pitch · yaw.
  - **Calibrate** sets each stick's middle. Pick your actionmaps.xml if Uplink doesn't find it.
  - Read on your PC only, never from the game's memory or telemetry, and never sent anywhere. Keys are checked only as held or not, only the ones bound to these controls, and only while Star Citizen is in front. Mouse steering isn't shown. Windows only for now.
- **Input overlay:** your inputs over the game, for you or your stream. OBS can capture it (Window Capture of "Uplink Inputs"). It never takes the mouse or keyboard from the game, except while you move it. It has three sizes and an adjustable background, and needs the game in Borderless.
- **Flight practice keeps every run for Replay.** Each run is kept by itself when it finishes, or when you re-arm or stop after the start gate: its line, gate splits and, if you turn it on, your inputs. Flight Course ▸ Replay and the Stream Window show the inputs of the racer you follow, next to their speed and direction arrow.
- **Glass look for telemetry panels** (Telemetry ▸ Dashboard ▸ Look): see-through dark glass with thin cyan edges and a cut corner. On the game, the panel blurs what's behind it where Windows allows. Classic stays the default. Co-Driver and Co-Pilot panels keep their own look.
- **New telemetry panel, Power & Systems:**
  - the ship's warning lights (PWR, WPN, THR, SHLD, COOL, QTM, RADR, PROX, HIT, MISL);
  - which systems have power, as a 3×3 grid of ON/OFF tiles;
  - the shield faces round the ship;
  - boost as a segmented bar, and health.
- **Fixed:** the telemetry dashboard's status text no longer runs into the buttons in narrow windows.

## v2.0.7

- **Where You're Mapping.** Maps ▸ 3D (Terrain) now starts with one card: pick the moon or planet you're building a map of, then everything on the page works on it.
  - **Map of** lists every moon and planet Uplink knows, not only ones with something on them. ● marks the ones with something already kept. A moon or planet you pick shows in 3D even before there's anything on it.
  - **Import Terrain to (moon or planet)** brings in captures (.terrain.json), ground maps (.ground.json) and points files (.xyz, .csv, .txt, .pts). Each becomes a capture under Saved Terrain and joins the ground map, as if you'd mapped it yourself. A file mapped to another moon or planet is turned away and tells you which one to pick. The ribbon's Import Ground is now **Import Terrain**.
  - **Kept for this moon or planet** shows the ground map, captures, marks and features, and library files (backgrounds), with how much of each. Each has its own **Clear**, and hovering over it says what it deletes. **Start (moon or planet) Over** clears all four for that moon or planet only. Every Clear asks once more first.
  - **Saved Terrain** shows only the captures on the moon or planet you picked.
  - The side panel runs Where You're Mapping, then the mesh, then the making tools, then the library.
- **Flight Course: Ground Map and Backgrounds have their own switches.** ⛰ Ground Map shows or hides the live ground (the green mesh from your ground map, captures and picked marks). ▣ Backgrounds shows or hides your library files. Before, one switch hid both, so a saved background couldn't be shown without the live mesh on top of it.
- **Save to Library and the .obj, .dxf and .xyz exports save the mesh you're looking at:** the shaping sliders, picked marks, captures shown and features. Before, they saved only the ground map's cells.
- **Import Capture adds the capture to the ground map**, like one you recorded.
- Points files you import stay on this PC (they're kept as flown ground) and are left out when you tick "Leave out flown ground", because they may hold ground from game telemetry.

## v2.0.6

- **Fixed: 3D (Terrain) said "No terrain yet" when there was something to show.** The moon or planet you pick is now the one shown, whenever it has anything on it (ground, captures, marks or library files). Mark My Location marks alone are enough to show the place, and Reset View fits them. The Moon or Planet list includes every body with something on it.
- **The marks list** (3D (Terrain) ▸ Mark My Location):
  - shows every mark on the chosen moon or planet, in a scrolling list;
  - tick marks to pick them, or click one to pick just it and turn the view to it; picked marks are orange and larger in the 3D view;
  - has Select All, Select None, Fit To, Delete Picked and Clear All (click twice to confirm);
  - **Rebuild Mesh** builds the mesh and topo lines again, using the picked marks as ground points;
  - **Extract Points** makes marks from a library file's points, mesh corners and line ends (up to 2,000, evenly spread, in place). They start picked, so Rebuild Mesh builds ground from them.

## v2.0.5

- **Replay: fly your runs again in 3D.** Flight Course ▸ Replay plays saved runs over the course and the ground.
  - Each racer has a line, a small icon pointing the way they're going, a speed and direction arrow (where they'd be in 2 s), their speed and how hard they're turning (g).
  - **Compare your runs:** pick up to 8 saved runs and line them up at the start gate to see where one line beats another. Or play them in real time.
  - **Moments:** gates passed, the finish, time out of bounds and dips into the ground are listed. Click one to jump there; out of bounds and into the ground are also marked in the view.
  - Play, pause, 0.25× to 8×, a time slider, follow one racer, and choose how much line trails behind.
  - **Event replays:** Open Event Files… takes race control's event download (the .zip from the Core) and plays every driver's line in real time.
  - **Stream Window:** a clean replay view with the clock and standings, to add to OBS as a Window Capture for Twitch or YouTube.
  - Replays use your position from the game's display info (r_DisplayInfo), never telemetry.
- **Flight Course boundaries.** Make 3D boundaries from points you fly to and mark:
  - **Walls,** made one of three ways: Free Points (the wall is fitted through every mark: low, high and in between), Top + Bottom Edges, or Base Line + Height. Close a wall into a loop to make a zone.
  - **Nets:** an outline of marks pulled flat to one height. Type the height, take it from any point you click in the 3D view (a gate, a mark, a point in a 3D file or terrain), or use the marks' average.
  - **A rule for each boundary:** Keep Out or Keep In for walls, and also Stay Above or Stay Below for nets. Time out of bounds is logged like ceilings and floors, and the practice HUD shows OUT OF BOUNDS.
  - While a boundary is open for marking, the Mark My Location key adds a mark in the game.
- **Out of Bounds Rule** is the new name for "Grace": how long a racer can be out of bounds before it's logged. Courses you've already made keep their setting.
- **Colors by kind** for gates, ceilings, floors and boundaries, saved with each course.
- **3D files like CAD xrefs.** In Maps ▸ 3D (Terrain) ▸ Library and Flight Course ▸ Backgrounds, **Layers & Colors** lets you:
  - show or hide a file's surfaces and meshes, lines and points, and give each its own color;
  - show or hide each of its layers and color them, or use the file's own layer colors;
  - make the file see-through.
  - Layers are read from Rhino (.3dm, with layer colors), DXF and OBJ groups, and DXF export keeps them.
- **Save to Library** in 3D (Terrain) keeps the ground you've made on this PC, in place: the mesh, topo lines and points, each on its own layer. You don't need to export it first.
- **Flight Course ▸ Backgrounds** shows library files on the course's moon or planet under the course, before, during or after you build it. Import 3D files from there too.
- **Fixed: 3D files on their side.** A file that holds the moon or planet's own X/Y/Z stood on its side (the pole as "up") and landed far from the course. It's now recognized and placed correctly.
  - A file already in your library can be fixed with its new **Body X/Y/Z** switch.
  - Ground that comes in with Y up (Rhino's usual .obj export) gets Y Up turned on automatically.
- **Bloom and other planets by their own names.** The Moon or Planet lists show everyday names, for example Bloom instead of pyro3.
- **Same Spot as a File in the Library:** a new placement choice when importing, for a file you cleaned up in Rhino. It goes exactly where the original was.
- **Fixed: the Route Map's Flat view now stays a flat 2D map.** Panning and zooming slide the map instead of bending it like a globe. Globe still turns as a 3D globe.

## v2.0.4

- **Measure follows the curve of the moon or planet.** From the start point to your last click it shows the distance over the ground, the heading to set off on and the heading you arrive on (over long distances these differ), the straight line through the body for comparison, and the height difference. The measured line is drawn along the curve, and the size of the body comes from the points you click.
- **Importing a 3D file asks where it goes.** A file Uplink didn't export (Rhino .3dm, OBJ, STL...) doesn't say where it belongs in the game. Maps ▸ 3D (Terrain) ▸ Library ▸ Import 3D Files now asks for the moon or planet (any Uplink knows) and where the file's origin goes: where you are in the game, the ground map's export point, a latitude and longitude, or X, Y, Z. Files exported from Uplink still go straight back where they came from.

## v2.0.3

- **My Routes toolbar starts small.** It opens as one slim row: **Tools ▾** plus Save, Undo, Redo, Copy, Paste and Erase. Tools ▾ shows every group, and Tools ▴ folds it again. Keyboard shortcuts work either way.
- **Toolbars show only what a view can use.** My Routes, Flight Course and 3D (Terrain) no longer show tools they don't have. A tool that's only unavailable right now (Copy with nothing selected) still shows, faded.
- **Fixed:** on a narrow window (or with the In-App Panels open), the My Routes toolbar ran past the edge of the panel. It now wraps to the part you can see.

## v2.0.2

- **Race ▸ Community Tracks: the Interstellar Community Leaderboard.** Race Control publishes tracks that anyone can race solo, whenever they like, as often as they like.
  - Filter the library by place, race type and prize, see each track's top times and your own best, and show a track on the Route Map.
  - **Race This Track:** work through the track's **Before You Start** steps, for example "line up at the pad", "begin inside the shelter", "leave the vehicle here" or "screen share on". **Start** unlocks when every step is met and begins the countdown (30 s unless the track says otherwise).
  - **Every time is verified:** the server times the run from your position (r_DisplayInfo), to each checkpoint and the finish. A finish can be the finish gate, or entering a zone such as a shelter through its airlock.
  - **New records:** follow a track, or turn on alerts for every track, to hear when someone sets a new record. New records are also posted to the community Discord channel and listed on the website.
  - "On foot" and "in a vehicle" steps are read from game telemetry on your PC only. Only "done" is sent, never the telemetry.
- **Race Control ▸ Tracks ▸ Community… (staff):** publish a track on the Community Leaderboard. Set its race type, place, prize, instructions, countdown, pre-start steps (spots and zones set from where you stand in the game, with **Use My Position**) and an optional finish zone.
  - Tracks made from routes work too: each point after the first is a checkpoint, reached within a radius you set (50 m unless you change it).
- **Server owners:** new records go to `Core__DiscordCommunityWebhookUrl` in the server's env file, or to the race channel when that's empty. The website reads `/api/community/tracks`, `/api/community/tracks/{id}` and `/api/community/records`.
- **One toolbar for the maps.** The Route Map, 3D (Terrain), Flight Course and My Routes share one toolbar of small icons, in groups that wrap onto more rows on a narrow window. Hover over a tool to see its name, what it does and its shortcut.
  - **Edit like a CAD tool:** select with a click, Shift-click or a box; Undo and Redo; Copy, Cut, Paste and Erase; Move, Rotate and Set X / Y / Z; Group and Ungroup.
  - **Draw:** Line, Arc, Circle, Square and Rectangle, as points on the route or as a marked area (a no-go zone or staging area). Add a point a set distance and bearing from another point or from you, without going there.
  - **Route tools:** Define Start and Finish, Make Checkpoint and Make Type for many points at once, attach hazards to their nearest waypoint, Clear Duplicates, Reorder, Regenerate, Merge and a Route Profile chart.
  - **Map tools:** Measure (distance, bearing and area), Zoom, Pan, Zoom Fit, Compass Lock (the map turns to the way you're going), and Navigate To a point on the game overlay.
  - **Files:** Export As also writes GPX and KML for Google Earth, Gaia GPS, onX and CalTopo, and Import reads them.
  - **My Routes:** click a point's number to select it (Shift or Ctrl adds more), then use the toolbar on the selection. Undo and Redo are one history for typing in the rows and the toolbar.
  - Keyboard shortcuts (Ctrl+Z, Ctrl+C, Del, Esc...) work while Uplink has focus, never in the game.
- **Smaller toolbars.** The tool ribbons on the Route Map, 3D (Terrain) and Flight Course show small icons only, so they take much less room. Hover over a tool to see its name and what it does. Every map tool works the same way.
- **Race Control ▸ Tracks: the Track Library.** It lists every official track on the server, who sent it, and whether your PC has it yet.
  - Event staff can send one of their routes there, and it becomes an official track for everyone. Sending the same route again replaces its track.
  - Whoever sent a track, or a moderator, can take it out again.
- **Only event staff can send routes to Race Control.** In My Routes, a route's **Send to Race Control as a Track** now sends it straight to the Track Library, and it needs a staff key. Everyone can still use **Save as a Track File…**.
- **Refresh in the Track Library** makes the server read its tracks again, including tracks put on the server by hand, and downloads what changed. When the server's tracks change, every open library and every racer's Tracks list updates by itself.
- **Fixed:** official tracks on the server now download to every racer's Uplink by themselves.

## v2.0.1

- **The Nav Map, Rally Cards and the speedometer are Co-Driver's.** They show under Co-Driver in Panels / HUD, come off the game when Co-Driver is switched off, and follow an event's Co-Driver rule. The route bar, trip meter and heading tape stay Uplink's own.
- **Plugin groups in order:** Panels / HUD, custom tabs and the event editor's panel rules now list Uplink first, then Co-Driver, Co-Pilot, Surveyor and Dashes.
- **Place icons:** a new **Places** set of route icons: outpost, settlement, derelict, facility, fort and military base, security post, bunker, cave, wreck, station, landing zone, rest stop, depot, scrapyard, comm array, racetrack, jump point, mission area, wildlife area and cache.
- **Imported places get their icon by themselves:** importing a spreadsheet of places (SC Org Tracker, Starmap.space) with a Type column now gives each one its place icon (Outpost, Underground Facility, Fort, Forward Operating Base, Security Outpost, Cave, Wreck…), so routes around Nyx I and elsewhere read at a glance. A row's own Icon column still wins.
- **My Routes:** the Route Map Previewer on the right is no longer cut off at the window's edge.
- **The Telemetry page shows the game's own readouts only.** The Dash is under Panels / HUD with Dashes, where you switch it on and place it.

## v2.0

**Co-Driver is now Interstellar Uplink.** One app for every Interstellar event, with Co-Driver (ground) and Co-Pilot (flight) as plugins inside it.

### The new name
- The program is **Uplink.exe**, in an **Interstellar-Uplink** folder and download. Window titles, the racers' page and messages say Interstellar Uplink.
- **Nothing to do if you have Co-Driver:** Settings ▸ Updates brings Uplink in like any other update. Your settings, logins, keys, routes, runs, decks and courses stay where they are, and your **Co-Driver shortcut still opens Uplink**: a small Co-Driver.exe stays beside Uplink.exe and starts it.
- The server's download is **Interstellar-Uplink-win-x64.zip**. The old Co-Driver and Uplink download links still work.

### Uplink keeps it, plugins make it
- **Uplink holds your libraries:** routes, flight courses, tracks, maps and Rally Card decks. It also runs every event with its own race panels: the route bar, Nav Map, Rally Cards, trip meter, speedometer and heading tape, so no event needs a plugin.
- **Plugins are the tools that make things:**
  - **Co-Driver** makes routes: the route editor, Record a Route, New from Places and from Points, Merge, Copy Points, editing on the Route Map, and the route mark key. Its extra panels are Notes and the Turn Arrow.
  - **Co-Pilot** makes flight courses: the Flight Course editor, Save to My Routes and Save as a Track. Its extra panel is the Flight HUD.
  - **Surveyor (new)** makes maps of the ground. Terrain capture, Map as I Drive, Mark My Location (and its hotkey), Features, the mesh settings, and the ground and CAD exports move into it.
- **Switching a plugin off hides its tools, never your work.** With Co-Driver off, My Routes still lists, imports, exports and puts routes on the game. With Surveyor off, Maps ▸ 3D (Terrain) still shows your terrain and ground maps, and imports shared ones.
- **Surveyor is off until you switch it on, unless you already map terrain:** if you have terrain captures, marks or a ground map, or Map as I Drive is on, the update switches Surveyor on for you, once.

### Events: minimum version and plugin rules
- **Events can set a minimum Uplink version.** New events need **v2.0.0** by default; race control can change it, or leave it empty for any version. A racer with an older Uplink can't enter the event or a team, and is told which version is needed and to update under Settings ▸ Updates. If staff raise the minimum later, the ready check holds back anyone it knows is below it. Older apps (v1.x) send no version, so they count as older.
- **Event plugin rules follow v2.0.** The race panels (route bar, Nav Map, Rally Cards, trip meter, speedometer, heading tape) are Uplink's own, so each has its own rule. A Co-Driver rule now covers its extras (Notes and the Turn Arrow), and a Co-Pilot rule covers the Flight HUD. Events can also set rules for the **Dashes** and **Surveyor** plugins, and for any plugin file's panels.

### Uplink for Linux
- **Interstellar Uplink now runs on Linux too,** and Windows and Linux racers use the same server, events, parties and race control.
- **Two downloads** on the racers' page, both set up for the server: an **AppImage** (one file: make it runnable and open it) and a **tar.gz** folder. Both update themselves from Settings ▸ Updates, like the Windows version.
- **For X11 desktops**, and Star Citizen under XWayland, through Wine, Lutris or Proton. Uplink finds the game's window and reads r_DisplayInfo from it. Hotkeys, panels on the game (with click-through), game telemetry, the start beeps and Feed Check work as on Windows. Saved keys and passphrases are encrypted with a key only you can read.
- Your files are kept in `~/.local/share/Interstellar/Uplink`.
- **Not on Linux yet:** native Wayland, Steam Deck game mode, joystick-button hotkeys and the Dash's engine sound.

### Co-Driver, Co-Pilot and Surveyor as plugin files
- **They ship as separate plugin files** in Uplink's `plugins` folder, each signed by Interstellar eSports and checked before it loads. Their tools show while their plugin file is loaded and switched on.
- If a plugin file is missing or refused, its card under Plugins says why, and the things you made with it stay in Uplink's libraries.
- An update replaces the plugins that come with Uplink whole. Plugins you added yourself are kept.

### Panels switch by vehicle
- **Ground panels in ground vehicles, flight panels in ships.** With game telemetry on, Uplink sees what you're sitting in. Notes, the Turn Arrow, Rally Cards, the trip meter and the Dash show in rovers, buggies, bikes and hover bikes. The Flight HUD, Flight, Flight Assists, Warning Lights and Quantum Drive show in ships.
- **On foot:** your last vehicle's panels stay, so getting out for a repair doesn't change your HUD. The vehicle-only panels (Vehicle, Shields & Power, Fuel & Boost, Weapons, Speedometer) are put away until you're back in a seat.
- **Without telemetry,** or before you've sat in anything, Uplink follows the plugin in front: Co-Driver leads with ground, Co-Pilot with flight.
- **You choose:** each panel card on Panels / HUD has **Shows In** (Always, Ground Vehicles, Ships or Any Vehicle). **Switch Panels by Vehicle** turns the whole thing off. A panel that's on but put away for now shows ◐ and why.
- The Race panel, route bar, Nav Map and heading tape show always. Event rules still decide what's allowed, and panels in the app or on custom tabs always show.

### Plugin files
- **Uplink can load plugins as files.** Plugins from Interstellar eSports come as a **.uplink-plugin** file: **Plugins ▸ Add a Plugin…** checks it and adds it, and it loads the next time Uplink starts. A plugin you added has a **Remove** button on its card.
- **Only Interstellar's plugins load.** Every plugin is signed by Interstellar eSports, and Uplink checks the signature on every file in it before loading. A plugin that is unsigned, signed by anyone else, or changed after signing is refused, and Plugins ▸ Plugin Files says why.
- **Plugins only show things.** A plugin reads the same position and telemetry Uplink reads on your PC and adds panels and settings. It can't drive the game or a race, and an event's rules switch its panels off like any telemetry panel.
- **Dashes now runs through the plugin kit**, the same way plugin files do. Its panel, places and settings are unchanged.
## v1.5.6.1

- **3D file library:** DXF files no longer say "Not shown: 1 EOF". That was only the file's end mark; the files always loaded whole.
- Everything else is as in v1.5.6: planets and moons for Alpha 5.0, the globe and Lines on the Route Map, the 3D file library, and any number of place list files.

## v1.5.6

### Planets and moons for Alpha 5.0
- **Nyx I works:** routes can be marked there and marks show on the game. Before, Mark Here said "no local position" because the app didn't know the planet's name, and its size, position and turn were placeholders. Checked against a real reading taken on Nyx I.
- **Pyro and Yela:** updated to the turn measured in 5.0 (Pyro's had moved by about 85°, Yela's by about 3°), so marks there should line up again. Vuur, Fuego and Pyro V haven't been measured in 5.0; theirs are worked out from the rest of Pyro and may be off by up to about half a degree.
- **Fuego** doesn't turn, and marks there were never drawn. Now they are.
- **Nyx II and Nyx III** haven't been measured yet, so marks can be saved there but aren't drawn on the game.
- The game's names are matched whatever their capitals.

### Maps ▸ 3D (Terrain): a library of 3D files
- **Library** (on the right) keeps your 3D files together: show or hide each, **View** to turn to it, rename or remove it. They stay on your PC, in the terrain folder.
- **Import 3D Files** reads, several at once: Rhino (**.3dm**, Rhino 4 and later), meshes (**.obj**, **.stl**, **.ply**, **.glb**/.gltf, **.3mf**, .off), CAD (**.dxf**) and points (**.xyz**, **.csv**, **.las**, .pts, .asc, .txt). For STEP, IGES, DWG, FBX and SketchUp files, open them in Rhino and save as one of these.
- **Export…** on any library file, and **Any Format** in the ribbon for your ground map, save as Rhino (.3dm, Rhino 7 and later), OBJ, DXF, STL, PLY, GLB, XYZ or CSV. So the library also turns one kind of file into another.
- From Rhino files: meshes, points, lines and curves; surfaces and solids show if Rhino saved their mesh (view them shaded before saving, and don't use Save Small).
- **What you export is kept too:** the mesh, points and topo lines each get a copy in the Library, hidden at first, and go back exactly where they came from.
- A file that doesn't say where it goes is put at the ground map's export point, so an export you changed in Rhino lines up again. **Place Here** puts it where you stand, and each file has its own unit and a **Y Up** switch (for terrain that stands on its side).

### Route Map: globe and lines
- **Globe** (Maps ▸ Route Map, in the View group): the whole moon or planet as a globe, to see how points relate to each other. Drag to turn it, wheel to zoom, Fit to turn your points to the front. Lines follow the ground, and points on the far side are faint. Editing works on the near side as on the flat map.
- **Lines:** hides or shows the line from point to point, on both the flat map and the globe. It only changes this map, not the game or the Nav Map.

### Your own place lists: as many as you like
- **Settings ▸ Data & Storage ▸ Game Data Database** now takes any number of files. Choose one and an empty row opens for the next, or pick several at once in Browse. ✕ takes one off the list.
- Your files are now **added on top of** the list that ships with the app, instead of replacing it. A file can hold just the places you want to add or correct. If two files have the same place, the lower one wins.
- If you loaded a list by hand to get Nyx I working, you can take it off now.

## v1.5.5

### New Route from Points
- **Build a route from points you already have:** Routes ▸ My Routes ▸ **New from Points…**. It's also on the right-click menus ("New Route from These Points…") and beside New Route in the editor.
  - Pick a route, tick its points and press **Add Ticked**, then pick another route and add more.
  - Reorder the list by dragging a point by its **≡** handle, as in the route editor (✕ takes one out), then name the route and press **Create Route**.
  - Every point must be on the same moon or planet: once the first is added, routes elsewhere can't be picked.
  - Each point keeps its name, note, icon, color, group and lock, and an attached hazard stays attached when its point comes too. The routes you pick from aren't changed.
- **Copy Points from Another Route** and **Merge** now keep attachments pointing at the copied points, and Copy Points only offers routes on the same moon or planet.

## v1.5.4

### Dashes plugin
- **New, optional plugin: Dashes** - dashboards styled after real cars and trucks (Nineties Diesel Pickup, Seventies Pickup, Eighties Sport Coupe), driven by the game's telemetry: working gauges, warning lamps, an odometer, a backlight and an engine you can hear. In a quantum jump the OVERDRIVE lamp flashes, check engine flashes, and oil, volts and temperature pin high. A Flight Controls layout adds an artificial horizon (using the camera's real pitch and bank while position reading is on) and a G ball. The sample drive says SAMPLE DRIVE on the dash and hands back to the game after 20 seconds. Just for fun - no event needs it.
- It's **off until you switch it on** under Plugins. Its panel works on the game, in the app, in its own window or on a custom tab, and counts as a telemetry panel, so an event that switches telemetry panels off switches it off too.
- Hotkeys that work while the game is in front (change them in the dash's settings): Ctrl+Alt+F5 show or hide, F6 next dash, F7 reset the trip, F8 select, F9 lights, F10 dimmer, F11 engine sound.
- **Rovers and parked vehicles:** the game sends no vehicle data for rovers such as the Ursa, so their speed comes from Uplink's position reading. The dash works out whether a vehicle is running from the first frame, so a parked rover idles and the app can start mid-drive, and a vehicle left running keeps the dash on after you get out. The dash's settings have a live telemetry check and a **Refresh Telemetry** button, and the dash reconnects by itself if the game's stream sticks.
- **Starting up and driving:** the starter cranks the engine over before it catches, and a cold diesel takes two tries, shaped to a real 7.3L below freezing. Forward and back work on any key, stick, pedal or button you choose, R lights while backing, and the revs and turbo only fall when you slow down.
- **Your plugins stay as they are:** Co-Driver and Co-Pilot keep their switches, and your plugins.json is read the same way. If you used the separate "Uplink with Dashes" build, this release replaces it - your settings and dash choices carry over.

### Flight courses: practice them, keep them as routes and tracks
- **Routes ▸ Flight Course ▸ Use It** has five new commands:
  - **Check My Location:** whether you're on the course's moon or planet, and how far you are from the start and the nearest gate.
  - **Test the Route:** arms the course and opens Race ▸ Practice. The clock starts at the start gate, and no track is needed.
  - **Save to My Routes:** a new route with the gates in flying order, with the start and finish marked.
  - **Save as a Track:** your own track on the course's moon or planet, with each gate kept once as a real gate. It appears under Tracks ▸ Track Files You Imported, where you can share it into a lobby, and it's chosen in Race ▸ Practice ▸ Track. It works anywhere Uplink knows the moon or planet, including Pyro (Bloom and the rest), where Race Control has no track yet. Saving the same course again updates its track.
  - **Track File:** the course's track as a .pfmap file to send to Race Control, so they can make it official.
- **Race ▸ Practice and Navigate: No Track.** Practice anywhere without picking a track. A flight course times your run by its own gates.
- Flight courses show their moon or planet by name (Bloom, not "pyro3").

### 3D views: stay put, recenter, names
- **The view no longer jumps:** in Maps ▸ 3D (Terrain) and the Flight Course view, the center stays where it was when new captures, ground or gates come in. Reset View sets it again.
- **Center On** (in the 3D View ribbon): Everything Shown, Me (where you are now), or any mark, terrain capture or gate. The view turns to it and comes close, keeping its angle.
- **Names** switch: hides or shows the names beside marks, captures and gates.
- **Only the course:** the Flight Course view has **Ground** and **Marks** switches. Ground hides the 3D mesh, your ground map and terrain captures; Marks hides your marks and features. With both off, only the course is drawn. Maps ▸ 3D (Terrain) isn't affected.

### Settings ▸ More Hotkeys
- **All the feature keys in one place**, right under Settings ▸ Hotkeys: route Next Point, Previous Point and Hide or Show the Route Overlay; Nav Map Zoom In and Out; Rally Cards Next, Previous and First; Trip Meter resets; Restart Course; and Mark My Location. Each is still beside its feature too. Settings ▸ Routes has them again too: since the new Settings page, the route Next and Previous Point keys couldn't be set anywhere.


### 3D Terrain: codes, features and a better mesh
- **Codes:** every mark has a short code (P-0007 for a point, K- for a peak, V- for a valley), so marks with the same name can be told apart. The **Codes** switch shows or hides them. Marks made before get their codes once, oldest first.
- **Features** (Maps ▸ 3D (Terrain) ▸ Features): group marks into a **ridge, valley, draw, spur, cliff, saddle, peak, outpost or other**.
  - Each feature has its own code (R-01, V-01 and so on) and color, and its marks keep their order.
  - Make a feature, then mark along it: with **Collecting** on, every new mark joins it.
  - You can also add marks you made before (+ beside them), reorder them, or take them out.
- **The mesh follows your features:** ridges, valleys, draws, spurs and cliffs are lines the 3D mesh follows. The ground along them runs straight between their marks, so like points connect instead of making separate bumps.
- **New mesh sliders** (3D View ▸ Mesh): **Follow Feature Lines**, **Sharp ↔ Smooth**, **Fill Toward Edges** and **Smoothing**. Measured ground and feature lines never move; the sliders only shape what's filled in between.
- **Hotkey for Mark My Location:** **Ctrl+Shift+F7** by default, and it works while you're in the game. Change it in the Mark My Location card. It uses the kind and name chosen there, and adds to the collecting feature.

### Routes as spreadsheets
- **Import a spreadsheet:** Routes ▸ My Routes ▸ **Import** now also takes CSV files (comma, tab or semicolon), such as a **Starmap.space** location sheet. Each moon or planet in the file becomes a new route, named after the file; press Save to keep it.
- **Add from CSV** (beside Add Places in the route editor) adds a spreadsheet's points for that route's moon or planet to its end.
- **Columns** are found by their heading, in any order: the name (Name or PoiName), the position (X / Y / Z or XCoord / YCoord / ZCoord, in km - a "(m)" heading means meters), the moon or planet (Planet, Body or Container - "Daymar", "Stanton2b" or "OOC_Stanton_2b_Daymar"), and optionally Icon or Kind (an icon name, or the short codes st / cp / fi for Start, Checkpoint and Finish), Color, Note or Comment, Type (kept in the note) and Shown. Rows without a position are skipped and counted. Latitude and longitude alone aren't enough - keep Starmap's XCoord, YCoord and ZCoord columns.
- **Export as:** **Export** and **Export Points** ask which kind of file: an Uplink route (.route.json) or a **spreadsheet (.csv)** - one row per point in route order, with Starmap-style headings, so it opens in Excel or Google Sheets and imports back the same.


### Layout on a full-screen window
- **Race ▸ Navigate, Practice and Lobby** lay their panels out in **two left-aligned columns** on a wide window (one column, still left-aligned, when it's narrow) instead of one centered strip.
- **Teams & Party** has two columns too: **Party** (with the status panels under it) and **Team**, under your Racer ID.
- **Activity ▸ Runs** (Recorded Runs) is as wide as the Tracks panels instead of the full window.
- **Panels line up:** on Race ▸ Practice and Lobby the blue Race Time, Live Readout, This Session and Messages panels now share the column's edges with the cards above and below them (Flight Course Practice, Party Race), instead of sitting 16 px inside.

### News ▸ Discord Channel
- **Link the news channel from the app:** Race Control ▸ News ▸ **Discord Channel** - paste the channel's webhook link (Discord: channel settings ▸ Integrations ▸ Webhooks ▸ Copy Webhook URL) and press Link. A short hello posts in the channel so you can see it worked.
- The link goes to the server once and is kept only there: it isn't saved on your PC and is never shown again - the app shows only the webhook's number. It replaces the server's own Core__DiscordNewsWebhookUrl; **Unlink** goes back to it.
- The **Automatic** switches line up on one edge, with their notes under the switch text.

## v1.5.3

### Home
- **Two columns:** Race, **On the Game** (just the switches' names now - hover for what each does), **My Events** and **Quick Check** on the left; **News** on the right. On a narrow window News moves below.
- **Quick Check** puts the game, the screen reader, the server and the mode in one card, each with a status light like the title bar's.

### Telemetry ▸ Create a Tab
- **Your own tabs:** **+ Create a Tab** on the Telemetry page makes a blank tab of your own (up to 8) - nothing is on it until you add it. **+ Add Panel** puts any telemetry panel and any HUD panel on it, the speedometer and every plugin's panels included (grouped by plugin) - live, working as they do on the game - in the order you choose (◀ ▶), e.g. for a second screen. Rename or delete it from the tab.
- **Telemetry panels** are their own copies, so one can be on several tabs. **HUD panels** are in one place at a time: adding one to a tab moves it there (Panels / HUD shows it as "On Telemetry ▸ your tab"), and taking it off puts it back on the game.
- **Event rules still apply** to every copy: a panel the event doesn't allow shows as blocked, with the event's name.

### News from Interstellar eSports
- **Home ▸ News:** posts from Interstellar eSports - events, app updates, important notices - at the top of Home, newest first (pinned ones stay on top), with a dot on the ones you haven't read and **Mark All Read**. Each post can carry a few details (dates, prizes) and one link. The app checks for news at launch and every 10 minutes, signed in or not.
- **A count on Home** in the menu shows how many posts are new. **Important** posts open by themselves once.
- **Posts for some people only:** a post can be for everyone, for event staff, or for the racers registered in one event (they see it with their other news).
- **Race Control ▸ News (owner):** write a post as a small JSON file, or open one or a saved draft; pick who it's for, **Send Later** at a set time, and whether it also goes to **Discord**; see it exactly as racers will, then **Publish**. **Edit** changes a post (in Discord too); **Take Down** removes it (from Discord too). **Save Draft** keeps posts on your PC until they're ready.
- **Automatic, with switches:** when an event's registration opens, an Event post goes out by itself with its dates, classes and (if you allow it) the event key, ending when registration closes. Switches in Race Control ▸ News turn off the Discord copy, the automatic posts, the key in them, and Important pop-ups; each event can also opt out of its post (Registration ▸ Announce in News).
- **Discord:** the server copies posts for everyone to a news channel once it has that channel's webhook (`Core__DiscordNewsWebhookUrl`).

## v1.5.2

### Race Control is for staff only
- **One download for everyone.** Racers no longer see Race Control in the menu; it shows only for event staff (the owner, moderators, staff and marshals).
- **Upgrade a user:** Race Control ▸ **Staff** (the owner's staff page, also the old owner dashboard) has **Upgrade a User**: type someone's RSI handle, name or account ID and pick Staff or Moderator. Their account becomes staff with a key of its own - nothing to send them - and Race Control appears for them straight away if they're online, otherwise on their next launch. **Remove** takes it back.
- **Staff keys still work:** someone given a key signs in from **Account ▸ Event Staff ▸ Sign In With a Staff Key**.

## v1.5.1

Fixes and polish after v1.5: Routes ▸ My Routes, one key box on Race, and a pass over the whole app's look.

### Look (the UI pass)
- **Two button sizes:** every standard button, dropdown and text box is **24 px** tall with 12 px text, so a row of them lines up. Main actions (Mark Here, New Route, Race this mode, Download, Update Screen) are **52 px** - two small buttons stacked with a 4 px gap.
- **Corners:** 6 px on everything you click or read in (buttons, dropdowns, boxes, cards, map frames, dialogs); 4 px on small parts inside a card (swatches, tags, chips). Only switches are round. The Config. Overlay pill, the round panel ⚙ and the round Rally Card color swatches are now rounded squares.
- **Spacing and text on one scale:** gaps and insets snap to 2 · 4 · 6 · 8 · 12 · 16 · 24 and text to 9.5 · 11 · 12 · 13 · 15.5 · 17 (and the display sizes), across the app's pages and windows. The panels on the game keep their own in-game look.

### Routes ▸ My Routes
- **New Route and Mark Here** sit inside the editor, on the title's row (they no longer hang past its edge).
- **The Route List widens:** drag its right edge (from its narrowest, 260 px). The editor and the map make room, and the width is remembered.
- **Mark beside an attached hazard or obstacle:** + makes it at its mark, unmarked (an orange Mark button). Go to it in the game and press Mark to take where you are, in 3D, on the route's moon or planet. Mark again any time to move it.
- **Saving with unmarked points** still saves, with a warning naming the points whose location is undefined.
- **An active route shows without a navigation track:** making a route active draws it on the overlay even with no track chosen on SETUP. A track still adds its own places, and hides a route made for another track (the editor says so, and what to do).
- **Closing the app with unsaved route changes** asks Save / Discard over the main window even when the Routes page isn't open; before, the question could fail to appear and the app wouldn't close.

### Race
- **One key box for every event:** the Industry tab is gone. Race ▸ Race takes race keys (EV-…) and Industry Series keys (IN-…) in Enter Event and Register for New Event; an Industry key opens the Industry join card there, and once you're in an Industry event its card (clock, runs) shows on Race too.

## v1.5

### Routes ▸ My Routes, rebuilt
- **Three columns:** the **Route List**, the **Current Route Editor** and a live **Route Map Previewer**, with **Route Overlay Settings** on top.
- **Route List:** click a route to pick it (blue), **double-click** to put it on the game (orange) - the Route List is where the overlay's route is chosen. **Import**, **Export**, **Export Points** and **Edit →** (opens the picked route in the editor). Right-click a route for rename, merge, copy points, show/hide all, send to Race Control, remove or delete.
- **Current Route Editor:** **New Route** and **Mark Here** on top; **Save** (writes the route's file), **Save as**, **Undo** (step by step; right-click it to discard everything since the last save), **Clear**, **Show All** and **Record**; **Mark Party** for a party member's spot; **Add Places**, and where new places go.
- **One row per mark:** its number, an **icon** square and a **color** swatch (click either for every icon or color), name, note, **+** to attach a hazard or obstacle, an on/off switch (HUD, Nav Map and maps), delete, and **≡ to drag** it to a new place (no more ▲▼). Hidden marks are dimmed.
- **Attached points** sit indented under their mark with a **−** to remove them. They're never waypoints, they show with their mark, and they move with it.
- **Sort list by:** route order, newest at the top, from the finish, or hazards first - only how the list is shown; the driving order changes only by dragging.
- **Right-click a mark:** attach a hazard or obstacle, clear attached points, group it with the mark above or below (a group moves as one), lock or unlock its position (a locked mark can't be moved, dragged, re-logged or deleted), and **Location…** (also when you hover over its number).
- Older Co-Driver versions read these routes too; they show attached points as ordinary marks.

### Panels
- **Panel ⚙ only where you point:** after you Alt+Tab out of the game, a panel's settings gear shows only while the cursor is over that panel.
- **Nav Map and Heading Tape** are listed under both **Co-Driver** and **Co-Pilot** in Panels / HUD - still one panel each, on while either plugin is. An event's rule for either plugin covers them (the stricter one wins).

### Command Ribbons
- **Maps ▸ 3D (Terrain), Routes ▸ Flight Course and the Route Map** each have a ribbon across the top, like Rhino or AutoCAD: every tool for that panel in one strip, in labeled groups, with an icon over each name. Switches light up while they're on. On a narrow window the ribbon scrolls sideways.
- **3D (Terrain):** Capture (Record / Stop and Save, Discard, Mark My Location), Ground Map (Map as I Drive, On Foot Too, Show in 3D), 3D View (Reset View, Grid, Build Mesh), Files (Import Capture, Import Ground, Export Ground) and Export for CAD (Mesh .obj, Points .xyz, Topo .dxf). The cards on the right keep the settings behind them, and both stay in step.
- **Flight Course:** Course (open a course, New from a Route, New, Save, Save a Copy), Files (Import, Export), Build Here (Gate Here, Ceiling Here) and View (Reset View).
- **Route Map:** View (Fit, Me, Names), Edit Route (Add Point, Mark My Location) and Layers (jump to the layers or the points).

### Event Registration
- **Racers register themselves.** Race Control can let an event take registrations with its key: a **Registration Opens** and **Registration Closes** time, or **Open Registration** (no close time - it takes racers until race control presses **Close Registration** on the board, or the race starts).
- **While registration is open** the key registers racers (solo) and teams (by their captain). **Once it closes** the key registers no one: it only enters registered racers, and race control confirms, verifies and logs results as before.
- **Racers Can Enter From:** an optional time before which registered racers can't enter yet (the key tells them when).
- **Classes for solo events:** racers pick one when they register (team events keep their own classes).
- **Race ▸ Race** has two buttons: **Enter Event** (the key and your name, as before) and **Register for New Event** (the key → the event's details → your name, class, or your team's members and roles → **Register**). It answers **Registered** or **Registration Failed** with the reason.
- **Home ▸ My Events** (in place of Your Events): every event you're registered or entered in, newest first - when you registered, the event, your class or team, and where it stands (registered, entered, racing, finished with your place). **Edit** changes your class or your team (not the name or the key) and **Delete** takes the registration back, after "Are you sure?" - both while registration is open.

### Race Control
- **+ New Event asks the kind of event first:** Rally / Ground Race, Flight Course Race (Sprint or Pyromaniac), Ultra Marathon (Exo Terra Series) or Industry Series Event. Its form follows; the type can change until the start.
- **Industry events** are now a kind of event under Events (+ New Event, or **Industry Events** beside it) instead of a tab of their own.
- **Past Events** (in place of the Industry tab): the library of past events on this PC, one file per event - the event as race control saw it (settings, course, entrants, results, penalties and the log) and the server's raw files. Finished events are saved by themselves; **Save Now** saves any of your events again.
- **Live Map:** fills the tab, as large as it fits, with its **Stream Overlay for OBS** link (and Copy) above it.

### Rally Cards
- **Hold Shift with the Pen or Marker** for straight lines in 15° steps (let go of Shift to draw freehand again).

### Updating
- **Server:** upgrade it with the attached Uplink-kit.zip so the apps can download this version.
- **Apps:** the start-up prompt offers it (or Settings ▸ Updates ▸ Update now). Settings and routes are kept.

## v1.4.4

### Fixes
- **Flight courses and terrain maps work anywhere, with no map chosen:** Co-Driver now knows which moon or planet you're on
  (and where) even when no navigation track is chosen, so **Add a gate here**, terrain **Record** and **Mark**, and the
  ground map work on any moon or planet - Bloom included - instead of saying "No position on a moon or planet right now".

### Updating
- **Server:** upgrade it with the attached Uplink-kit.zip so the apps can download this version.
- **Apps:** the start-up prompt offers it (or Settings ▸ Updates ▸ Update now). Settings and routes are kept.

## v1.4.3

Everything since v1.4.2: Industry events, overlay groups, the new Interstellar Uplink look, and panels on the game, in the app or in a window with event rules. One example of each kind, all removable.

### Look
- **Interstellar Uplink:**
  - The title bar shows the Interstellar logo, INTERSTELLAR **UPLINK**, and "Interstellar eSports" with the version. The
    "development build" note is in Settings ▸ About.
  - Top right: SERVER, GAME and TELEMETRY lights (hover for detail; click Server or Telemetry to open them), help,
    standard window buttons and a link to the GitHub repository.
- **New menu icons** (gray, orange when the page is open, teal in the light look). The menu is: Home, Telemetry, Race,
  Teams & Party, Panels / HUD, Maps, Tracks, Routes, Activity, Race Control and **Plugins**, with Account and Settings
  at the bottom.
- **Page headers:** a big orange title with a short description beside it.
- **Colors:**
  - The new Interstellar palette: teal #3dc9d6 accents and buttons, orange #fd904c / #ff7700, status yellow #ffe55f
    and red #ff5f6d.
  - Switches are teal with a white knob when on, gray when off.
  - Cards have their colored edge on the left.
- **Title Case** for headings, tabs and labels. Only the app and window titles are in capitals; status words like
  LIVE and GO, and everything drawn on the game, stay as they were.

### Panels / HUD
- Panels are shown as cards **grouped by plugin** (Co-Driver, Co-Pilot, Interstellar Uplink).
  - Each card has its name, a ⚙ for its own settings, its switch, a sample of the panel and a short description.
  - The card's left edge is orange when the panel is on and teal when it's off. Right-click a card to refresh it on the
    game.
- The Turn Card sample shows the real pace-note cards (teal left, orange right).
- **Config. Overlay** opens Configure Screen Overlay. The other overlay settings are under **Overlay Settings** at the
  bottom.

### Panels on the game, in the app, or in a window
- **Every panel can show in three places**, chosen on its card in Panels / HUD (Game · App · Window):
  - **On the Game:** drawn over Star Citizen, as before.
  - **In the App:** in the **In-App Panels** sheet beside every page, live and working, without anything over the game.
    Fold the sheet with ».
  - **In a Window:** its own window you can move, size (the panel scales with it) and keep on top, e.g. on a second
    screen. Closing it puts the panel in the app.
- The Game Overlay (markers on the game) can only be drawn over the game.

### Events decide where panels may be
- **Race Control ▸ event ▸ Panels Drivers May Use** (and **Panels Teams May Use** for Industry events): for each
  plugin, and for each panel, choose **Allowed Anywhere**, **In the App Only** or **Not Allowed**.
- The rules go with the event key to every linked driver or registered team. For a race event they apply from the ready
  check until the event is over; for an Industry event, from Staging until it closes.
- **In the App Only** moves a panel that's on the game into the app (or keeps it in its window). **Not Allowed**
  switches it off everywhere.
- In more than one event at once, the strictest rule wins.
- The panel's card shows 🔒 with the event's rule while it applies.
- Older events' "panels on the game" ticks still work: an unticked panel is Not Allowed.

### Plugins (new page)
- Co-Driver and Co-Pilot are plugins. Each card has its logo, a switch, ⚙ (its settings) and ⓘ (what it is).
- Switching a plugin off takes its panels off the game and out of Panels / HUD; your routes, courses and decks stay
  saved. With only Co-Pilot on, Uplink leads with flight.
- The Co-Driver / Co-Pilot switch in the title bar is gone (use Plugins).

### Panels / HUD ▸ Configure Screen Overlay
- **Joined panels line up:** drop a panel against another and they become a group. **Side by side** they share one
  height; **stacked** they share one width.
- **Groups (docking):** a group keeps its panels together and moves and sizes as one.
  - Drag its **⠿ tab** to move it and its corner to size it.
  - Right-click the tab to switch between **Stacked** and **Side by Side**, or **Ungroup**.
  - For example, one group with the speedometer, trip meter and telemetry panels, and another with the Nav Map, Rally
    Cards and the turn panel.
- **Changing a group:**
  - **Drag a panel out of a group** to take it out (or right-click ▸ **Remove from Group**).
  - **Drop a panel on a group's edge** to put it in there. Above or below a whole row it spans the whole row; against
    one panel of a longer edge it joins just that panel.
  - Right-click ▸ **Set Custom Width** gives a panel a width of its own; **Match the Group's Width** undoes it.
- **Pick several panels with Ctrl+click.** **Ctrl+G** groups them, laid out as they sit on screen. **Ctrl+Shift+G**
  ungroups. Esc clears the picks.
- **Groups list** (right side): New Group (from the picked panels, or empty), rename, Stacked / Side by Side, Ungroup,
  **Remove** a panel, **Add a panel…**.
- **A panel is in one group at most:** adding it to a group takes it out of any other. Del takes it out of its group too.
- Panels joined in earlier versions become groups with the same arrangement the first time you open the editor.

### Industry events (new)
- **Race ▸ Industry** is the panel for the Industry Series and the Industrial Sprint Series: the event's clock, what
  counts and how it's scored, your team's score, place and points, the standings, and the brief.
- **Register with the event key** (IN-XXXX-XXXX): solo, or the captain registers a team from Account ▸ Teams and ticks
  who flies (up to 3). Team size locks at registration. Everyone registered sees the event in their panel.
- **Log a run** while the clock runs, with the fields the event scores - salvage (collected, SCU, wreck size, salvage
  type, sale value), cargo (contract, rank, distance, size, payout, from and to) or mining (ore, tier, method, SCU, sale
  value, quality). Before you send it, the panel shows what the run is worth, with your team multiplier.
- **Screenshots:** **Use Latest Screenshot** takes the newest picture in Star Citizen's ScreenShots folder (Print
  Screen in the game), or **Choose File…**. It goes to the server with the run. No screenshot, no count. A run without
  one can get it later with **Add Screenshot**.
- **Your runs** show their state: waiting, needs its screenshot, accepted, or rejected with the reason. You can delete
  a run while it's waiting.
- **Pop Out HUD ⧉** opens the event in a small window that stays on top of the game: the clock, your score and the log
  form.
- **Race Control ▸ Industry** (staff): make an event from a preset, with the scoring set up:
  - **Sprints (3 h):** Salvage, Cargo and Mining.
  - **Freight Frenzy:** Standard, The Long Haul, Bulk or Bust, Pyro Circuit, Senior Circuit.
  - **Mining Mayhem:** Standard, Quantanium Rush, Purity Challenge, Multi-Crew Only, Refinery Run (48 h).
  - **Salvage Scramble:** Standard, In The Wake, Component Hunt, and Salvation Sprint (first to 500 SCU).
- **Running an event:** Open Registration ▸ Staging (T-30, sign-ups close and teams are told) ▸ Start Clock ▸ it closes
  by itself when time runs out (or Close Now) ▸ Publish Final Results.
- **Teams and runs (staff):** check teams in, disqualify or remove them, and **add a team by name** for pilots without
  Co-Driver (staff log their runs). **Review runs:** accept, reject with a reason, or open the screenshot.
- **Scoring:**
  - Sprints use the team size multiplier (Solo ×2.0, Duo ×1.4, Trio ×1.0).
  - The top team gets 100 points and the rest are scaled.
  - The Salvation Sprint scores by place (100 / 75 / 55 / 40 / 30 / 15). Teams that don't reach the target get their
    share of 14.
  - Theme bonuses and limits are applied for you, e.g. In the Wake of Disaster +20%, Pyro Circuit needs a Pyro endpoint.

### Examples
- **One example of each kind**, all by Shubin SCD-1 on Daymar:
  - the route "Example · Daymar dune sprint";
  - the flight course "Example · Shubin figure 8";
  - the terrain "Example · Shubin terrain" (under both);
  - the Rally Cards deck "Interstellar Rally Deck - Example" (written for the route).
- The extra examples from earlier versions (Shubin loop, crater circuit, Kareah ring) are taken out once when you update.
- **Settings ▸ Routes ▸ Remove the Examples** deletes all of them in one go; **Put the Examples Back** brings them
  back. Any example can still be deleted on its own where it lives.
- **Tracks ▸ Shipped with Co-Driver:** **Hide** takes a shipped track off the list (routes built on it keep working);
  **Show Hidden Tracks** brings them back.

### Light and dark
- **Light Mode is a toggle** in Settings ▸ General ▸ Appearance. Flipping it saves the choice and restarts the app to
  apply it, so don't use it during a race. The Game HUD and overlay stay dark.
- **Light mode uses the light Interstellar logo:** in the title bar, the window icon, About and the invite card.

### For server admins
- Upgrade the server kit for Industry events and event panel rules. Optional: to post every logged run with its screenshot to your event-log
  channel (e.g. #📒-event-logs), add `Core__DiscordIndustryWebhookUrl=` to `/etc/uplink-core.env`, then restart the
  server. Screenshots are kept in the server's data folder under `industry/`.
- Public standings for live and finished Industry events: `GET /api/industry` (team names and scores, no accounts).

## v1.4.2

Panels shown as sample cards, a speedometer, right-click menus, Rally Cards from a route, terrain mapping that's all
about the ground, and ready-made examples.

### Panels / HUD
- **Panels on the game is a grid of cards**, like the Telemetry dashboard: each card has its switch and ↻ refresh at
  the left, its status (✓ working, ⚠ missing something), what it shows, and **a sample of the panel** with made-up
  figures. **Show a sample** switches the samples off and on.
- **Speedometer** (new panel): a round dial in the Interstellar colors - cyan ticks, the speed arc turning orange near
  the top, an orange needle and big figures. It uses the game's speed when game telemetry sends it, otherwise it works it
  out from your position. Units (km/h, mph, m/s), dial top (or one that grows with you) and see-through are under
  Panels / HUD ▸ Speedometer; drag it to move, Ctrl + wheel to resize.
- **Configure Screen Overlay ▸ Panel library:** each panel has an **Add** or **Del** button (first, at the left); Del
  takes it off the screen. The selected panel's Hide is now Del too.
- **The debug text box covers the whole r_DisplayInfo block**, not just the lines Co-Driver reads, so no panel is placed
  on any of it.

### Right-click menus
- **Rally Cards:** right-click a card in the list for **Lock / Unlock**, **Duplicate**, **Add New Card Before / After**,
  **Insert Deck Before / After** (copies another deck's cards in), **Move to Start / End** and **Delete Card**. A locked
  card (🔒) can't be drawn on, moved or deleted until it's unlocked. Cards still reorder by dragging them in the list.
- **Route points:** right-click a point on the Route Map, or a point's row in Routes ▸ My Routes, for **Edit Point**,
  **Center the Map Here**, **Move Earlier / Later / to Start / to End**, **Duplicate**, **Show / Hide**, **Re-log in the
  Game**, **Copy Position** and **Delete Point**. On the Route Map, changes need the route's ✎ on - **Edit Route…** in
  the menu turns it on.
- **Configure Screen Overlay:** right-click a panel in the preview for **Select**, **Size 100 %**, **Center on Screen**,
  **Split from All**, **Refresh on the Game** and **Del**.

### Rally Cards ▸ Auto Generate
- **Auto Generate ▾** makes a new deck from one of your recorded routes: a Dakar-style roadbook card per point - box
  number, total and partial distance, the heading on to the next point (CAP), a tulip for the turn (from the point's own
  icon, or from how sharply the route bends there: easy, medium, hard, hairpin) and the point's note (cautions in red).
  It's a starting point - edit the cards as you like.

### Easier to read
- **Sections fold:** click a section's title (▾ / ▸) to close or open it - in Panels / HUD, and the 3D VIEW, terrain
  and ground map parts of Maps ▸ 3D (Terrain) - so what you use stays near the top instead of far down a long list.
  Each remembers whether you left it open.
- **Short titles in Title Case:** Route Bar, Race Panel, Trip Meter, Heading Tape, Party Status, Team Status, Saved
  Runs, Live Map, Feed Check, and the telemetry panels (Flight Assists, Warning Lights, …).

### Maps ▸ 3D (Terrain)
- **Terrain mapping only:** captures record the ground and nothing else - no more guessed peaks, valleys or edges
  (edges are gone). Peaks, valleys and any spot you like are **marks** you make.
- **◎ Mark My Location:** stand (or park) on the ground and press it - that spot of the ground map is taken as exact and
  settled, the mesh is rebuilt around it, and a mark (point, peak ▲ or valley ▼, with an optional name) shows in 3D.
  Marks are listed with Remove.
- **Topo lines every 1 m, with a major line every 10 m** (every tenth line), unless you choose otherwise.
- **3D VIEW** card, every box first at the left:
  - **View:** Shaded (the mesh, lit, with topo lines), Hidden line (the mesh as lines, the ground behind hidden) or
    Linework (topo lines only).
  - **Mesh color:** White, Gray, Green, Tan or Brown - shaded by the light, no longer colored by height.
  - **Background grid** on or off, and **Height** (×1-×10).
  - **Mark colors** for points, peaks and valleys.
  - Mesh detail, Fill between points and Topo lines every, as before.
- The preview's example ground is smaller (about 1.2 km, a 22 m hill and a 9 m hollow) so the 1 m lines show, and it's
  no longer put in twice.

### Routes ▸ Flight Course
- **Number boxes are plain boxes** (no up/down arrows), and a note beside a box wraps instead of being cut off - e.g.
  Grace "s outside a limit before it's logged".

### Examples
- **Interstellar Rally Deck - Example** (Routes ▸ Rally Cards): eight Dakar-style roadbook cards for the dune sprint -
  box number, total and partial distance, heading (CAP), the tulip and a note.
- **Two more Daymar routes** on the Route Map: **Example · Daymar dune sprint** and **Example · Daymar crater circuit**,
  next to the Shubin loop. Delete them whenever you like.
- **Example · Shubin terrain** (Maps ▸ 3D (Terrain)): made-up ground under the figure-8 flight course, recorded the way
  driving it would be, so the mesh and topo lines show under the course. It's an example - map the area in the game for
  the real ground. (Kareah ring is flown around Security Post Kareah, high above Cellin, so there's no ground under it.)
- Installed once for everyone, including anyone who already had the first examples; Settings can put them back.

### Updating
- Install over v1.4.1 as usual (or press Update). Your settings, logins, routes and files are kept.

## v1.4.1

Your settings and logins survive any update or reinstall, a 3D mesh built from your recorded ground, updating always finishes, and a way to reinstall.

### Your own Co-Driver folder
- **Settings, logins and your files now live in a folder of your own Windows user** -
  `%LOCALAPPDATA%\Interstellar\Co-Driver` - not the folder the program is in. Updating, reinstalling, or downloading
  Co-Driver again into any folder finds the same server login, coordinator key, telemetry passphrase, settings, routes,
  runs, decks, flight courses and terrain. No more logging in again after a new download.
- **The first start of v1.4.1 brings them over** from beside the program (a message says what); the originals are left
  where they were. After that, a new install never overwrites them.
- **Settings ▸ My files ▸ Your Co-Driver folder:** where it is, Open, and **Bring in from another Co-Driver folder…** -
  pick an older install's folder and its settings, login, telemetry passphrase and key replace the ones here, and its
  routes, runs, decks, courses and terrain are added. Restart Co-Driver to use them.
- Each kind of file can still be moved somewhere else (a synced or backed-up folder) under Settings ▸ My files.
- Want it all beside the program instead (a USB stick)? Put an empty file named `portable.txt` next to Co-Driver.exe.

### Maps ▸ 3D (Terrain): build a 3D mesh from your recorded points
- **3D MESH** card: your recorded points - the ground map and the terrain captures shown - become a 3D mesh with topo
  lines. **Build 3D mesh** rebuilds it from every point now.
  - **Fill between points** (default 150 m) joins a few driven or flown lines into one surface: gaps between recorded
    ground close up, but nothing is ever extended past its edge. Pick "Only at points" for measured ground alone.
  - **Mesh detail** (automatic, or 2-50 m), **Topo lines every** (automatic, or 1-25 m) and **Height** (×1 to ×10, so
    gentle ground shows its shape - only the view; files and exports stay true to scale).
  - The Rhino/CAD exports (mesh .obj, topo .dxf) use the same choices.
- Tab names: **Maps ▸ 3D (Terrain)**, **Routes ▸ Flight Course**, **Telemetry ▸ Raw Data**.

### Fixed
- **Update now replaces every file.** Before, a Co-Driver window left running from an earlier session could hold the
  program files, so an update changed the version number but kept the old program (v1.1.4 → v1.4 could end up saying
  v1.4 with the old screens). Now the update waits up to 20 seconds for Co-Driver to close, ends any Co-Driver still
  running from that folder, copies the new files in (with a second try for any file still held), and only then writes
  the new version number - so an update that doesn't finish still says the old version and is offered again.
- **New icons show straight away:** Windows' icon cache is refreshed after an update, so the shortcut and taskbar show
  the new icon.
- **You're told when an update didn't finish:** a message at start and a line in Settings ▸ Updates.

### New
- **Settings ▸ Updates ▸ Reinstall this version:** after Check for updates, when you already have the latest, this
  downloads it again and replaces every program file - for an update that didn't finish or files that went wrong.
  Your settings, logins, telemetry passphrase, routes, runs, courses and terrain are kept.

### Updating
- **Two Co-Driver folders (an old one with your login, a new download without)?** Update or install v1.4.1 in either,
  then Settings ▸ My files ▸ **Bring in from another Co-Driver folder…** and pick the other one.
- **If your Co-Driver says v1.4 but still looks like v1.1.4:** its program files were never replaced, and that copy
  can't repair itself (Reinstall needs v1.4.1's own program). Close Co-Driver, end any Co-Driver left in Task Manager,
  download Co-Driver from your server's page and unzip it **over the same folder**, replacing the files - your
  settings, logins, routes and runs in that folder are kept. From v1.4.1 on, Update and Reinstall do this for you.
- **Server:** upgrade it with the attached Uplink-kit.zip; the apps update from it.

## v1.4

Everything since v1.1.4 (v1.2 and v1.3 were never released on their own): Star Citizen 5.0's game telemetry, read on
your PC; Maps, Tracks and Routes, each with one job; terrain and ground mapping in 3D; Co-Driver and Co-Pilot set up
from one place; the Interstellar mark; switches that stay where you can reach them; and closing the app closes
everything.

### Game telemetry (Star Citizen 5.0)
- **Telemetry tab** in the left menu (under Home), like CIG's Telemetry Viewer:
  - **Dashboard:** telemetry panels - Flight, Vehicle, Flight assists, Warning lights, Shields & power, Fuel & boost,
    Quantum drive, Weapons, Pilot, Vitals, Contract, Game & performance, and Events. A panel grays out with "no data
    now" when its part doesn't apply (vehicle panels on foot, weapons without weapon controls).
  - **Panels ▾** chooses, for each panel, whether it shows **in the app** (put Co-Driver on a second screen) and/or
    **on the game** as a HUD panel. On the game they're HUD panels like the others: listed in Panels / HUD, moved and
    sized in Configure Screen Overlay, dragged when the HUD isn't click-through.
  - **Raw data:** every field and the events, with a filter - new fields from a game patch show up by themselves.
  - **Show a sample** fills the panels with a made-up frame so you can see them without the game.
- **Settings ▸ Telemetry** (top of the list): switch on the game's telemetry and paste the passphrase from the game
  (Options ▸ Comms, FOIP, VR & Head Tracking ▸ Game Telemetry: Yes, then Game Telemetry Passphrase). The passphrase is
  stored encrypted for your Windows user. The status line says whether the game is running, refused the passphrase or
  is connected; Reconnect tries again. **It's off until you switch it on.**
- **Heading tape and Flight HUD** use the vehicle's compass from the game while you're at the controls - smoother than
  working it out from your position. The Flight HUD also shows altitude above sea level and your speed.
- **Practice runs:** dying, being downed or leaving the seat during a Co-Pilot practice run marks it "doesn't count"
  and it isn't kept as a best; in a ground practice run Co-Driver tells you the time isn't a fair one.
- **Top bar:** "Game · … · in menus / loading / in game / paused" while telemetry is connected.
- **Your data:** the telemetry has no position - Co-Driver still reads that from r_DisplayInfo. Everything the game
  sends stays on your PC: it is never sent to the Interstellar server or anyone else, and Co-Driver never sends
  anything to the game (Settings ▸ About). Co-Driver is unofficial and independent, compatible with the Star Citizen
  SDK; the schema it uses is CIG's own, unchanged, under the Star Citizen Developer Terms.

### Maps, Tracks and Routes
Three tabs, side by side in the menu:
- **Maps** is the ground itself. **Route Map** draws your routes in layers; **3D & terrain** shows the ground you've
  mapped as a mesh with contour lines, with the terrain tools and exports beside it (see Terrain below).
- **Tracks** are what Interstellar Race Control gives you: **From Race Control** (the Core), **Shipped with Co-Driver**,
  **Shared in your lobbies**, and **Track files you imported**. Each has **Build a route on it**, which makes a new route
  of yours on that track and opens it in Routes.
- **Routes** are yours to make and share: **My Routes**, **Flight courses** (moved here from Maps) and **Rally Cards**.
  **Send to Race Control as a track…** saves the open route as a track file (.pfmap); Race Control can check it and make
  it a track on the Core for everyone.
- **Your own maps are routes now.** The layouts you made yourself (the old My maps) are turned into routes the first
  time v1.4 runs, on the official track for the same moon or planet, and a message says which. The original files are
  kept, just no longer listed.
- Race ▸ Navigate and the rest of the app say **track** where they meant a .pfmap. Files and the server keep their
  names, so your files, routes and events work as before.

### Terrain and the ground map (Maps ▸ 3D & terrain, until Surveyor)
- **Terrain capture:** pick what to look for - **peaks**, **valleys & canyons**, **edges & cliffs**, a **perimeter** -
  press Record, fly or drive over it, and Stop. Co-Driver finds them in the ground under you and shows them in 3D
  (peaks and valleys as markers with their size, edges as red lines, the perimeter dashed). Sensitivity sets how big a
  peak or valley must be and how sharp an edge.
  - **Fly** uses the game's height above the ground (game telemetry; up to 3 km). **Drive** uses your own position.
  - Each capture is its own **terrain file**, separate from courses and routes, so any course can show it and it can
    be uploaded later. Show or hide, delete, export and import them.
  - **Flown terrain stays on your PC** (it comes from game telemetry); **driven terrain can be exported** and shared.
- **Ground map:** switch on **Map the ground as I drive** and every position while you drive a ground vehicle (and on
  foot, if ticked) adds to a map of that moon or planet in 10 m cells - the more you drive an area, the fuller it gets.
  Terrain captures add to it too.
  - **A mesh and topo lines, not points:** the 3D view builds a shaded mesh with contour lines, on its own or under a
    flight course. The points stay in your local files and are only used to rebuild it. Detail follows the data, and
    the topo interval follows the height range (about ten lines; every fifth is darker). Ground never driven stays a
    hole - nothing is invented.
  - **It refines, then holds:** each cell improves with every pass until it's settled; after that, matching readings
    are ignored, and only a run of readings more than 3 m off replaces it. One odd reading never moves a settled cell.
  - **Export driven ground** shares the driven cells only; **Import a ground map** adds someone else's into yours.
- **For Rhino, CAD and your own pipelines:** export the ground as a **mesh (.obj)**, **points (.xyz)** or **topo lines
  (.dxf)**, or switch on a **live points file** that grows as you drive (point Grasshopper's Read File at it). All in
  meters - X east, Y north, Z up - from a fixed point on each moon or planet, so exports from different days line up.
  **Leave out flown ground** before sharing. How to use them: `docs/terrain-files.md`.
- **Nothing is written until you ask:** recording, Map the ground as I drive and the live points file are all off
  until you switch them on. **Settings ▸ My files ▸ Terrain** chooses where terrain files go (beside the app unless you
  pick a folder; moving it copies the files, subfolders too).

### Co-Driver and Co-Pilot
- **One app, two looks:** everything that differs between Co-Driver and Co-Pilot - the left menu, which tab a page
  opens on, the order of Race ▸ Practice and Panels / HUD, which panels come first, the words - is set in one place.
  Both share the same routes, courses, decks, runs and settings, with one editor for each.
- **About ▸ Co-Driver and Co-Pilot:** both logos side by side, who each look is for and how it's used.

### Look and feel
- **The Interstellar mark** is the app icon and the badge at the top of the window, in both looks.
- **Switches on the left, everywhere:** every on/off switch now comes before its words, and in Panels / HUD, the
  telemetry panel chooser, Home and Game check the switch, refresh and buttons come first with the name and its note
  after them - so they stay put however wide the window is.
- **Marker brightness lines up:** in Panels / HUD ▸ Route overlay, every brightness box sits in one column and nothing
  is cut off; the Navigate from, Route and Compare with pickers shrink to fit a narrow window.

### Fixed
- **Closing Co-Driver closes everything.** The HUD, every panel over the game, the panels' gear buttons and their
  settings windows (HUD settings, Race panel settings, Route bar settings…) close with the main window, and the app
  ends - nothing is left on screen or in Task Manager.

### Updating from v1.1.4
- **Server:** upgrade it with the attached Uplink-kit.zip. Nothing changes on the server itself, but the apps download
  their update from it, so this is what makes v1.4 available to them.
- **Apps:** the start-up prompt offers it (or Settings ▸ Updates ▸ Update now). Settings, routes, decks, runs and
  courses are kept. Your own maps become routes the first time it runs (my-maps-moved.json beside the app remembers
  them).

## v1.1.4

Gates on the game for Co-Pilot, and a key to reset both trip meters.

### Co-Driver and Co-Pilot

- **Gates on the game (Co-Pilot):** the course's gates are drawn over the game like route markers - a sphere gate as
  its circle on a disc that always faces you (fixed on the gate's middle), a plane gate as its frame, the next gate in
  orange with its name and distance, passed ones faint green, and ceilings and floors as dashed red circles at their
  height. It's the course armed in Race ▸ Practice (or the last one armed). Timing still uses the real spheres and
  planes; this is only how they look. Panels / HUD ▸ Flight HUD ▸ Show the gates / Show ceilings and floors.

### Panels

- **Trip meter: Reset both key** (Panels / HUD ▸ Trip meter), beside the Reset Trip A and Reset Trip B keys.

### Updating
- **Server:** upgrade it with the attached Uplink-kit.zip. Nothing changes on the server itself, but the apps download
  their update from it, so this is what makes v1.1.4 available to them.
- **Apps:** the start-up prompt offers it (or Settings ▸ Updates ▸ Update now). Settings and routes are kept.

## v1.1.3

Co-Pilot gets its own flight practice and Flight HUD; routes move to files you choose with manual saving and a Route Map that can drive navigation; a monitor size and edge buffer for panels; and fixes for party markers, gears and borderless mode.

### Party and Lobby

- **Team markers:** in a team event your teammates show on the overlay and the Nav Map like party members (their
  role under the name), even when they aren't in your party. Not in transponder events. Needs the new server.
- **Marker height** (Teams & Party, under Party markers on): moves every party marker up or down on your screen, -10 to
  +10 m, if they sit a little low or high.

### Routes

- **Route files live where you choose:** a new route has no file until its first **Save route…**, which opens Save As
  so you pick the folder and name. After that, **Save route** overwrites that same file, wherever it is (**Save as…**
  moves it to a new file). **Import** adds a route file where it is (no copy), and saves go back to it.
- **My Routes keeps up with your files:** a route file changed outside Co-Driver is read again, a new file dropped in
  the routes folder shows up by itself, and a file that's been moved or deleted shows as "file missing". **Remove from
  My Routes** takes a route off the list and leaves its file alone; **Delete route file** deletes it.
- **Saving is yours:** edits (names, icons, notes, points) show on the game straight away and stay put when you click
  elsewhere, but only go to the file when you press Save. Discarding asks first, and so does closing Co-Driver or
  stopping editing a route on the Route Map with unsaved changes. The auto-save switch is gone.
- **Route overlay (Panels / HUD):** navigate from the **Route Map** (the layer ticked NAV is your route; the other shown
  layers are reference marks on the Nav Map, the markers and the heading tape, colored or ghosted as on the Route Map)
  or from **My Routes** (pick a route; Compare with and Underlay as before). "Follow the route open in the editor" is
  gone.
- **Ctrl+Shift+F8** hides the route on the game without touching the route's file.
- **Route Map:**
  - Each layer has **NAV** (one at a time: the route you navigate by), **✎** (edit this route; nothing else can
    change), 💾 Save, ↻ Refresh, ✕, 👁, **Colored / Ghosted**, and **⚙** for its opacity. The ▲▼ order arrows are
    gone.
  - While editing: drag a point to move it, click one to edit it, **+ Point** then click the map to drop one (it
    waits for **Confirm**), **📍 Mark my location**. A plain click on the map never adds a point.
  - Not editing: click a route to highlight the whole string and see its points.
- **Route overlay moved to Panels / HUD:** where the route on the game comes from, **↻ Refresh on game**, Restart
  from point 1, Compare with, marker brightness and short labels are now in **Panels / HUD ▸ Route overlay** (and in
  the ⚙ of the overlay, route bar and Nav Map). The Routes page shows what's on the game with a button there.
- **My Routes is where routes come in and go out:** Import…, Export… and Export points… are all under My Routes.
- **Save route, Save as… and Discard changes** are under **Route tools**. A route file is laid out exactly as Export
  makes it; older files in the routes folder named by an id are renamed after the route the next time it's saved.

### Panels

- **Monitor & screen area (Panels / HUD):**
  - **Monitor size** from a standard list, ultrawides and super-ultrawides included (2560 × 1080 up to 7680 × 2160),
    or Automatic (the game's window). It sets the screen panels live on and scales the debug-text box with it.
  - **Edge buffer:** a band inboard of the screen's edge where no panel goes. Panels anchored bottom left, bottom right
    and so on measure their padding from its inner edge, and out-of-view party and team markers ride in it.
  - **Keep party and team markers in focus:** out-of-view (and outside-the-box) markers ride the edge of a box in the
    middle of the screen instead (its width and height are settings).
  - A small picture shows it all: the buffer (yellow), where panels may go (green), the debug text (red) and the focus
    box (white). Configure Screen Overlay keeps panels inside the green area, off the debug text, and draws the same
    zones. Before the debug text has been found, its usual top-right corner is kept clear.
- **Heading tape follows the camera:** it now turns the moment you do, like the overlay markers (it used to wait for
  you to travel a few meters in the new direction), and glides between readings instead of jumping. Turn **Follow the
  camera** off to go back to the direction of travel.
- **The Nav Map's ⚙ has the Route overlay settings,** so you can change what it shows right from the game.
- **Nav to any route:** Nav to lists the points of your other routes on the same moon or planet too, under each
  route's name.
- **The Nav to bar keeps a set width** (centered over the Nav Map), and is narrower only when the Nav Map is.
- **Panels off your screen?** **Bring all panels inside** (Panels / HUD, and in Configure Screen Overlay) moves any
  panel that's off the edge or in the edge buffer back in, keeping its size.

### Route Map (new: Maps ▸ Route Map)

- Each point's name shows beside its icon (the **Names** button turns them off). Other layers' names show in gray
  once you zoom in.

### Co-Driver and Co-Pilot

- **Fly a course on the clock (Race ▸ Practice ▸ Flight course practice):** pick a flight course and **Arm** it. The
  clock starts when you fly through the start gate and stops at the finish; gates count only in order, laps too. Each
  gate shows your split against your best run on that course (kept on your PC), with lap times and any time spent
  above a ceiling or below a floor. **Restart** (or a key you set) goes again; after a finish it re-arms by itself.
- **Flight HUD on the game (Panels / HUD ▸ Flight HUD):** the clock, lap and gate, the next gate's distance, how far
  above or below you it is and which way to turn, your split at each gate, altitude and heading, and **TOO HIGH /
  TOO LOW** in red when you're past a ceiling or floor (amber within 50 m). Right-click it to restart. Events can hide
  it like any other panel (transponder events do by default).
- **Co-Pilot puts flight first:** in Co-Pilot, Race ▸ Practice opens with flight course practice and Panels / HUD
  with the Flight HUD. The first time you switch to Co-Pilot, the Flight HUD and heading tape are turned on.

### Flight courses (new: Maps ▸ Flight Course, first part)

- **Save, Save a copy, Export…, Import…** under the course picker. Every change is still saved as you make it; Save
  says where the file is, Save a copy starts a new course from this one, and Export / Import share courses as
  `.flight.json` files.

### Rally Cards

- **Wheel shortcuts for icons:** with an icon picked, over the card **Ctrl + wheel** sizes it before you place it (or
  sizes the selected icon) and **Shift + wheel** steps through the icons in the order they're listed. Small / Medium
  / Large are still there.
- **Smoother pen:** lines are drawn as curves and evened out when you let go (**Smoothing**: Off, Some, Lots), and can
  be **solid, dashed or dotted** (LINE). The line type also changes a selected line.

### Updates

- **At start-up Co-Driver / Co-Pilot first asks your server whether there's a newer version.** If there is, a window
  says so - "A new version is available! Please download the latest version; not downloading may leave it
  incompatible with the server's configuration" - with a link to the release notes and a **Download** button (it
  downloads, checks, swaps the files and restarts, keeping your settings and routes). **Not now** keeps this version.

### Fixes

- **No party or team marker for someone on foot** outside a ship or hab: the debug text has no local line there, so
  nothing was sent. Co-Driver now works their position out from the global one and sends that.
- **Panels falling behind the game in borderless mode** (the Nav Map seeming to vanish): Star Citizen's window can
  come in front of always-on-top windows when it gets focus. While the game is in front, Co-Driver now puts its
  panels back on top straight away, then about once a second.
- **Trip meter counted while standing still** on a moon: when the debug text's local line was missed for a reading,
  Co-Driver worked the position out from the global one, which can sit some meters away and drift slowly as the moon
  turns, and each switch between the two added distance. Switching no longer counts, and slow drift on worked-out
  positions is ignored.
- **Party markers missing for some members:** a member whose PC clock ran a few seconds slow was treated as "no recent
  position" by the server and the other apps, so nobody saw them. Freshness now goes by when a position arrives, not
  the time on the sender's PC. **Needs the server upgraded too.**
- **Panel gears (⚙) stayed on while playing** when Star Citizen had another of its own windows in front; any game
  window now counts as playing. Each gear now sits on its panel's real top-right corner.

### Updating
- **Server first:** upgrade it with the Uplink-kit.zip attached to this release (`sudo bash Uplink-kit/deploy/install.sh`).
  The party-marker and team-marker fixes need the new server. No new settings in `/etc/uplink-core.env`.
- **Then the apps:** Settings ▸ Updates ▸ Update now. Settings, routes, runs, decks and saved keys are kept. From this
  version on, the app asks at start-up when a newer one is on the server.
- **Routes:** your existing routes stay in My Routes. From now on edits are saved only when you press Save route.

## v1.1.2

### Race against a saved run (Practice)
- Every practice race is recorded. **Save run** keeps it (in `runs/ghosts`, a file you can share).
- **Race against:** pick a saved run (or **Load file…**). Its **^** marker drives along with your clock on the game and
  the Nav Map, the route bar's **Position** shows P1 or P2 with the gap, and each checkpoint you both pass is paired
  (^ saved time, your time, ±) on the Practice tab and the race panel. Checkpoints are your route's waypoints.
- The **race panel** shows your practice clock in Practice too.

### Party and Lobby
- **Disband party:** the host can end the party for everyone with one button, instead of each person leaving.
- **Race on my own (test):** Race ▸ Lobby can host a party just for you, so you can try a party race alone.
- Picking a color no longer loses the name you typed.

### Routes
- **Add their spot:** add where a party member is right now to your route (Add points).
- **Refresh on game** (Route tools): shows your latest edits on the game straight away.
- **Merge…** (Route tools): makes a new route from this one and others you tick, in order, with names, notes, icons
  and colors, ready to reorder and edit.
- Notes save as you type (after a short pause) and show on the route bar without leaving the box; clicking elsewhere no
  longer loses what you typed.
- **While driving** brightness settings lined up in two columns.
- **New points copy the last one:** a newly marked point takes the icon and color of the point you marked last (the
  first point is still a blue waypoint). On by default; turn it off in **Settings ▸ Routes**.
- **Copy points from…** (Route tools): pick another route, tick the points you want, and they're added to the end of the
  route in the editor.
- **Export points…** (Route tools): tick some points and save just those as a route file to share.
- **Move to after…** lists just the point names (no list numbers, which got confusing when names are numbers).
- **Which route is on the game** is chosen at the top of While driving: **the route in the editor** (so you see it on
  the game as you build it), **a route from my list**, or none. It replaces "Use as my overlay layer" and "Show this
  layer"; While driving's settings are for that route.
- The points list is now the **Current route editor**; **New route**, **New route from places** and **Record a route**
  moved into **Route tools** (My Routes keeps Import).

### Panels
- **Rally Cards: see the next card.** The next card in the deck shows small over a corner of the current one (lower
  left by default). Turn it off, size it and pick the corner in Panels / HUD ▸ Rally Cards.
- The route bar's **Position**, **Notes** and **Turn card** are in the Panels / HUD list, each with its own switch, in
  every mode. Position always shows: P1 of 1 on your own, against a saved run, in a party race, or your event place.
- **Heading tape** (new panel): a wide compass strip like the game's own, but bigger and always there - ground
  vehicles lose the game's heading. It follows your direction of travel on a moon or planet. Set its width, size, how many
  degrees it shows and its opacity under Panels / HUD ▸ Heading tape.
- **Events decide the panels:** whoever runs an event can tick which panels drivers may show (Game HUD, overlay, route
  bar, Nav Map, race panel, trip meter, heading tape, party and team status; Rally Cards keeps its own switch). Unticked
  panels switch off on every driver's screen from the ready check until the event is over, and the panel list says why.
  Transponder events start with only the race panel, trip meter and heading tape.
- **⚙ on every panel:** Alt+Tab out of the game and each panel shows a gear; it opens just that panel's settings (the
  same controls as in Panels / HUD, so a change in one shows in the other). Switch the gears off in Panels / HUD.
- **Nav to:** pick any point of your route, or a party member on your moon or planet, and the Nav Map draws a straight
  line to it with the distance (the heading tape shows it too). Turn on the **Nav to bar** to pick from just above the
  Nav Map; the same pick is in Panels / HUD ▸ Nav to.
- **Route points on the heading tape:** the route's points sit on the tape at their bearing; the next one is ringed
  with its name and distance, or shown as an arrow at the edge when it's behind you.
- **Trip meter** (new panel): Trip A and Trip B count the distance you drive, like a rally car's trip computer. Reset
  each to 0 from Panels / HUD ▸ Trip meter, with its own keys, or right-click it on the game. It shows no route or race
  data, so transponder events allow it by default.
- **Settings match the overlay editor:** moving or sizing a panel in Configure Screen Overlay now updates the numbers in
  Panels / HUD (Nav Map place, padding and size; route bar; Rally Cards size).
- **Nav Map opacity** (Panels / HUD ▸ Nav Map), 20-100%.
- **Panels stay off the debug text:** Configure Screen Overlay shows the game's debug text (what Co-Driver reads) as a
  red box and moves any panel dropped on it just off it. A panel placed over it some other way gets a ⚠ in the panel
  list.

### Events: heats, the clock, and run videos
- **Heats** (new start format): put drivers in heats in the event editor; a heat starts together, then the next heat a
  gap later (with STANDBY). Change heats and Save at any time before the start - same key; drivers see their heat and
  start time in their app straight away.
- **When the clock starts:** at 3·2·1 GO, or when each driver passes a checkpoint you pick (GO is still called; their
  time starts at that checkpoint).
- **How a run ends:** passing the finish, race control's **FINISH** button on the driver's line, or the driver's own
  **FINISH** button (Race ▸ Event).
- **Locked when ready:** from "I'm ready" until you turn ready off or your run is done, panels and their settings
  can't be changed (Panels / HUD, Configure Screen Overlay, the ⚙ on panels, the route overlay key).
- **Video of your run:** drivers can paste a link (an unlisted YouTube link is fine) under Race ▸ Event once the event
  has started, even after it's over. Event staff are told, and it shows on the driver's line in Race Control.
- **Team entries close when you say.** In the editor, *Entries close at* sets when captains can no longer enter or change
  their team (left off: until the start). After that, race control can still change a team: **✎ Edit team…** under
  the team's name on the board puts each member in a role (or leaves them out) and the class, then **Save changes**.
  It's checked against the event's team rules and logged as changed by race control.
- **Race Control ▸ Feed check** grows up:
  - **Calibrate…** walks you through it: it shows what to ask the driver in voice (r_DisplayInfo off, then on for 5 s)
    and samples each step for you, and rates the feed clear, fair or weak.
  - Boxes and calibrations are kept per event and driver, so a restart doesn't lose them.
  - When a light turns yellow, a still of that driver's feed is saved on your PC as evidence (**Stills** opens the
    folder).
  - **Open all feeds** and **Check every calibrated feed** buttons.
- **Ctrl+Shift+F8** now hides or shows the route overlay (the route on the game). An event that doesn't allow the
  overlay keeps it off.

### Examples to try
- Co-Driver now comes with examples, put in on first start:
  - **Example · Shubin loop** (Routes): a 9-point ground loop just north of Shubin Mining Facility SCD-1 on Daymar.
    Heights are a guess until you re-log the points.
  - **Example · Shubin figure 8** (Maps ▸ Flight Course): the figure-8 relay layout 4 km east of Shubin, 500 m up,
    three laps, with a ceiling and a floor.
  - **Example · Kareah ring** (Maps ▸ Flight Course): eight gates in a ring around Security Post Kareah, two laps.
- Deleted one? Settings ▸ Routes ▸ **Put the examples back**.

### Route Map (new: Maps ▸ Route Map)
- A big top-down map of your routes, drawn like the Nav Map. Drag to pan, wheel to zoom, **Fit** and **Me** to jump.
- **Layers:** up to 5 routes. The selected layer is in color and is the one you edit; the others are gray so they sit
  back. Each layer has its own opacity, can be hidden, and moves up or down with ▲▼.
- **Edit route:** click the map to add a point to the selected route, drag a point to move it, click one to edit its
  name, icon, color and note (or hide or delete it). The side list sets the order with ▲▼. Everything saves as you go.
- **Heights:** a flat map doesn't know how high the ground is, so a point placed or moved on the map gets a height
  guessed from the points around it and shows dashed ("~h" in the list). **Re-log in the game**, then go there and press
  the mark key: the point moves to where you are, with its real height.
- **One layer system everywhere:** Panels / HUD ▸ Nav Map ▸ **Underlay** draws the Route Map's layers (or any one
  route) faintly in gray under your route; Routes ▸ While driving ▸ **Compare with** puts another route's points on the
  game beside your overlay route.

### Co-Driver and Co-Pilot
- One app, two faces: the switch next to the name at the top flips between **Co-Driver** (ground racing) and
  **Co-Pilot** (ship racing). Both use the same position reading, routes, server, party and panels; Co-Pilot opens
  Maps on Flight Course. Your choice is remembered.

### Flight courses (new: Maps ▸ Flight Course, first part)
- Build a 3D course for ship races and see it in a 3D view: drag to turn it, right-drag to move it, wheel to zoom,
  click a gate to select it.
- **Gates:** spheres (count anywhere through them) and planes (upright rectangles facing a heading; either side or
  one way only). Start from a route (every point becomes a sphere gate) or add gates where you are in the game.
- **Order and laps:** the order gates are passed in, where a gate can come up more than once (a crossover), and a lap
  block that repeats. Only the next gate in the order counts, so passing one early or out of turn does nothing. A
  figure-8 is: Start, Crossover, [Loop 1, Crossover, Loop 2, Crossover] x laps, then out to the finish.
- **Ceiling and floor:** level disks at a gate's or your height (plus an offset), reaching out a set distance. A breach
  is logged only when it lasts longer than the grace time (3 s by default), so a brief touch doesn't count.
- **Check a run:** pick a saved run (fly it in Race ▸ Practice and save it, or import one) and see its path in 3D with
  every pass, lap times, and each breach with its lap, length and depth, and the total time outside per lap.
- Team relay rules are in (not yet on the server): each pilot owes sets of laps, taken in turn; a pilot who dies presses
  GO next, the lap they were on doesn't count, and the laps still owed (plus the event's death penalty) go to the back of
  the team's queue.
- Still to come: flight events on the server (timing every pass, the relay, breaches for marshals) and the HUD's
  TOO HIGH / TOO LOW warning.

### Saved runs
- **Race a run from another route** in Practice: Position goes by how far along each route you are, and the finish
  times decide it - a quick way to test which route is faster.
- **Activity ▸ Saved runs:** every run you saved plus run files friends share with you. **Import run…** (several at
  once), **Race it in Practice**, or delete. Practice's **Import run…** puts files here too.

### Rally Cards
- **Drag a card** in the strip to reorder the deck.
- **Save deck** and **Show on game** in the deck bar: pick any of your decks, edit, save, and put it on the game.
- **Route marker icons** can go on cards too, so a card matches what you see on the route.
- **See it before you place it:** the chosen icon follows the mouse, see-through, until you click.
- **Turn and flip icons:** ⟲ / ⟳ turn by 45°, ⇋ and ⇵ flip (keys R, Shift+R and F). Works on the next icon or the selected one.
- The Rally Cards window's on/off, size, opacity and keys moved to **Panels / HUD ▸ Rally Cards**.
- Rally Cards still work in transponder events, unless the event turns them off.

### Settings
- **Saves as you go:** your party name now saves when you click away from it, like route notes, settings and decks.
- **Settings ▸ My files:** choose where routes, Rally Card decks, saved runs and flight courses are kept (beside the app by default).
  Your files are copied to the new folder; nothing is overwritten or deleted. Exports still ask where to save.
- **Account ▸ Setup** became **Settings ▸ Game check**: Star Citizen running, the debug text, and Start / Stop OCR to test
  it. The map (Maps) and mode (Race tabs) are picked where they live, so they're gone from here. Account keeps the server
  login.

### Fixes
- **Routes page:** clicking a different route in the list no longer closes Co-Driver.
- **Crash log:** if something goes wrong in a window, Co-Driver writes it to `crash.log` beside the app and keeps running
  where it can. Send that file with Settings ▸ Support (or in Discord) so it can be fixed.
- **Race tabs:** routes you make or import on the Routes page now show in the Route list on Navigate, Practice and Lobby
  straight away.
- **Configure Screen Overlay:** the Rally Cards window now moves to where you put it, and its size in the preview
  matches the real window.
- **Configure Screen Overlay:** "Apply to the game" is now **Update Screen**, and the Size slider's % stays inside the
  panel.

### Updating
- **Server first:** upgrade it with the Uplink-kit.zip attached to this release (`sudo bash Uplink-kit/deploy/install.sh`).
  Heats, the clock start and end, FINISH buttons, run video links, team entries closing, Edit team and Disband party
  all need the new server. No new settings in `/etc/uplink-core.env`; events, teams and results are kept.
- **Then the apps:** Settings ▸ Updates ▸ Update now. Settings, routes, runs, decks and saved keys are kept.
  Drivers still on v1.1.1 can race on the new server, but won't see the new event features.

## v1.1.1

### New look
- The new **Co-Driver logo** in the title bar, on the taskbar and on the app's icon, with more room round it.
- A narrower menu on the left (Teams & Party, Panels / HUD and Race Control on two lines).
- Clearer sizes: every page's title is in capitals and the largest text, then its tabs, then section headings, then
  buttons and text.
- **Settings ▸ About:** what Interstellar eSports is about, our mission, and what Co-Driver is for, with the Discord
  invite.

### Race page
- One tab per mode: **Navigate**, **Practice**, **Lobby** and **Race**. Tabs only change what you see; **Race this mode**
  switches Co-Driver to that mode.
- The start button now sits on your mode's tab (Start Race is on **Practice**), not on Home.
- **Practice:** map, finish gate and route, then the race clock, live readout and session.
- **Navigate:** map and route, the panels on the game, and the live readout.

### Party races (Race ▸ Lobby)
- Lobby is now party racing. The host turns one of their routes into the course; everyone can add it to their own routes.
- **Ready check**, then **I'm ready** (or Ctrl+F6), then the host starts a 10-second countdown.
- The server times each driver through the checkpoints and the finish, shows live standings, and logs the run.
- Drivers (and members with no role) race; co-drivers, support and spectators watch.
- Being in a party keeps you connected in Navigate or Practice, and Co-Driver reconnects to it when it starts.

### Teams & Party
- New page in the menu: your **racer ID** (your RSI handle, with Copy), your party, your teams, and the
  **Party status** and **Team status** panels on the game.
- **Interstellar Discord** button, with the Interstellar and Discord logos.

### Panels / HUD
- Every panel has an on/off switch, a ✓ or ⚠ (hover to see what it's missing), and ↻ **Refresh**.
- **Rally Cards** has its own section: on/off, size, opacity.
- **Configure Screen Overlay:** your screen in miniature. Drag panels to move them, drag a corner to size them; panels
  snap together and join into one block (✂ **Split** separates them). Hide panels or add them from the library, then
  **Apply**.

### Support
- **Settings ▸ Support:** send a request to Interstellar from inside Co-Driver. Moderators are told straight away (or when
  they next sign in) and mark it handled; you see when it has been. The Discord ticket system in our server works too.

### Fixes and polish
- **Light mode:** text across the app is now dark and readable (panels on the game stay dark on purpose).
- **Routes page** reorganised into cards: Route, Use, Add points, Route tools, Points.
- One account per RSI name is checked by the server's tests.

### Updating
- **Server first:** upgrade it with the Uplink-kit.zip attached to this release (`sudo bash Uplink-kit/deploy/install.sh`).
  To post support requests to a staff Discord channel, add `Core__DiscordSupportWebhookUrl=` (and optionally
  `Core__DiscordSupportMention=`) to `/etc/uplink-core.env`, then restart the server.
- **Then the apps:** Settings ▸ Updates ▸ Update now. Settings, routes, runs, decks and saved keys are kept.

## v1.1

### New look
- New layout with a menu on the left: Home, Race, Panels/HUD, Routes, Maps, Activity, Race Control, Account, Settings.
- Interstellar title bar, on/off switches for settings, and dropdowns for picking events.
- Server status in the title bar, plus a new **Settings ▸ Server** page (connect, disconnect, check connection).
- Modes renamed: **Navigate**, **Practice**, **Lobby**, **Race**.

### Race Control
- New Events board: Ping Racers, Start/Stop, Pause, End Event, line-up tools, sorting, event key.
- **Pause:** hold the next starts, or red flag (every clock stops; racers who keep moving are warned and logged), with a 10 s countdown to continue.
- **Penalties:** the event sets its own penalty types (e.g. 5 / 30 / 60 s), with a −/+ column for each.
- **Verify:** check each run, then confirm it.
- **Disconnected drivers:** drivers racing without Co-Driver are timed from voice calls; race control clicks each checkpoint.
- **Time adjustments** after video review.
- **Feed check (beta):** watches drivers' VDO.Ninja feeds for r_DisplayInfo.

### Transponder mode
- Self-navigated events: Co-Driver shows only STANDBY/GO and the clock, and sends no position.
- Marshals mark each checkpoint and the finish.
- A green / yellow / gray light per driver shows whether r_DisplayInfo is on screen; every yellow and gray is logged with how long it lasted.

### Racers
- **Status reports:** stuck, vehicle destroyed, repairing, swapping vehicle, swapping driver, back racing, retiring. Each is logged with the time and place.
- **Rally Cards:** draw your own pace-note cards (text, pen, marker, rally icons) and flip through them in a small window over the game with hotkeys. Decks stay on your own PC. Events can allow or block them.

### Teams
- **Account ▸ Teams:** make a team and invite people with a key.
- **Team events:** roles (and which may drive), locked roles, allowed vehicles, race classes. The captain enters the team.
- One clock per team. Every member's location is logged; only the current driver's crossings count.
- **I'm driving** swaps the driver, and race control can change the driver from the board too.

### Fixes
- Race Control now reconnects after a restart, whatever the racer mode. Before, it worked once and then stopped connecting.
- Check Server Uplink now says whether port 8883 is blocked or the login was refused.
- Status lines no longer show the server's address.

### Updating
- **Server first:** upgrade it with the Uplink-kit.zip attached to this release (`sudo bash Uplink-kit/deploy/install.sh`).
- **Then the apps:** Settings ▸ Updates ▸ Update now.
- Settings, routes, runs and saved keys are kept.
