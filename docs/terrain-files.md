# Terrain files: getting Co-Driver's ground into Rhino, CAD and your own pipelines

> **v2.0:** the app is now **Interstellar Uplink**, for Windows and Linux. Where this page says Co-Driver for the app, read Uplink; Co-Driver is now Uplink's ground plugin (it makes routes). See `RELEASE-NOTES.md` ▸ v2.0.

Co-Driver keeps everything it learns about the ground **on your PC**. This page says what the files are and how to use
them in other tools. Nothing here is uploaded anywhere.

## Where the files are

In the `terrain` folder beside the app:

| File | What it is |
|---|---|
| `*.terrain.json` | One terrain capture (Maps ▸ 3D (Terrain) ▸ Record): its ground points and what was found in them (peaks, valleys, edges, perimeter). |
| `ground-map/<body>.ground.json` | The ground map of a moon or planet: every 10 m cell you've driven (and captured), with the sum of its readings. Co-Driver rebuilds the mesh and topo lines from this. |
| `live/<body>.xyz` | With **Live points file while I map** on: every new ground point, appended as you drive. |

## Exports (Maps ▸ 3D (Terrain) ▸ Ground map ▸ For Rhino, CAD and your own pipelines)

| Button | Format | Opens in |
|---|---|---|
| **Mesh (.obj)** | Wavefront OBJ: one vertex per mesh node, one quad face per square of ground with all four corners known. | Rhino (Import), Blender, MeshLab, most 3D tools |
| **Points (.xyz)** | Plain text: `east north up` per line, one point per mapped cell (the mean of its readings). | Rhino (Import), CloudCompare, Grasshopper *Read File* |
| **Topo lines (.dxf)** | DXF R12 `LINE` entities at their heights. Minor lines on layer `TOPO_MINOR`, every tenth (each 10 m with 1 m lines) on `TOPO_MAJOR`. | Rhino, AutoCAD, QGIS |

**Leave out flown ground** keeps only cells that came from driving. Flown ground comes from the game's telemetry, which
CIG's terms say stays on your PC: tick this before you give files to anyone.

## The frame (so everything lines up)

All exports and the live file use **one fixed frame per moon or planet**:

- **Units:** metres.
- **X** = east, **Y** = north, **Z** = up.
- **Origin:** the first ground point you ever mapped on that body. It's saved in the ground map file, so it never moves.

Every file starts with a header saying where that origin is (body-local km) and the east, north and up directions.
To put a point back on the body: `body_local_km = origin_km + (X·east + Y·north + Z·up) / 1000`.

The frame is flat (a plane touching the body at the origin). Far from the origin the real ground curves away below it
(about 1.7 m at 1 km and 170 m at 10 km on Daymar), so keep pipelines to a few kilometres around the origin, or correct
for the curve yourself.

## Rhino recipes

- **Mesh:** `Import` the `.obj`. Units: metres. Done.
- **Your own mesh from points:** `Import` the `.xyz` (Rhino reads `x y z` text), then `MeshPatch` or `Drape` over
  the points, or `Patch` for a NURBS surface.
- **Topo:** `Import` the `.dxf`; turn layers on and off to see majors only.
- **Live, in Grasshopper:** *File Path* → *Read File* (right-click: *Update on file change*) → *Text Split* by space →
  *Construct Point* → *Delaunay Mesh*. Leave **Live points file while I map** on and drive: the mesh grows as you go.

## The ground map's rules

- Cells are about 10 m across, on a cube wrapped round the body (so they stay the same size at the poles).
- A cell refines with every reading until it's **settled** (20 readings within 1.5 m). After that, matching readings
  are ignored; only a run of 5 readings more than 3 m off replaces it (the ground changed). One odd reading never
  moves a settled cell.
- Ground never driven stays empty: the mesh has a hole there, nothing is invented.
