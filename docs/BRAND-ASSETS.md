# Brand assets Co-Driver needs

> **v2.0:** the app is now **Interstellar Uplink**, for Windows and Linux. Where this page says Co-Driver for the app, read Uplink; Co-Driver is now Uplink's ground plugin (it makes routes). See `RELEASE-NOTES.md` ▸ v2.0.

Colors: Interstellar Reference palette (teal `#03b4c9` / `#5ce1e6`, orange `#ff7700` / `#ff914d`,
neutral `#e6e4de` / `#faf7ee`). Supply one master; the other sizes are made from it.

## Required

| File | Where it goes | Spec |
|---|---|---|
| **Co-Driver app icon** | `src/Uplink.Panel/app.ico` (the .exe and taskbar) and `src/Uplink.Panel/Assets/uplink.ico` (the window) — same file | Multi-size Windows `.ico`: 16, 20, 24, 32, 40, 48, 64, 256 px. Square, transparent background, still recognisable at 16 px (a bold mark, no fine text). Easiest to supply: one **1024×1024 PNG** with transparency. |

## Website and GitHub (recommended)

| File | Where | Spec |
|---|---|---|
| Co-Driver logo / wordmark | Wix "Connect to Co-Driver" and download pages | SVG preferred, or PNG at least 1200 px wide, transparent background; light version for dark backgrounds |
| Site favicon | Wix site settings | Square PNG, 512×512 |
| Download page banner | Wix | 1920×1080 JPG/PNG (screenshot of the app or a race) |
| Track thumbnails | Wix track and leaderboard pages | 1280×720 JPG per track (Daymar / Eager Flats, Security Post Kareah, later Nyx I) |
| GitHub social preview | Repo Settings → Social preview | 1280×640 PNG |

## Not needed

The app's header ("UPLINK"), HUD, overlay markers and radar are drawn from text and the palette — no
image files. Screenshots of the real app are produced by CI on every Windows build.
