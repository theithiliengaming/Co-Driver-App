# Co-Driver performance: keeping the game's CPU for the game

> **v2.0:** the app is now **Interstellar Uplink**, for Windows and Linux. Where this page says Co-Driver for the app, read Uplink; Co-Driver is now Uplink's ground plugin (it makes routes). See `RELEASE-NOTES.md` ▸ v2.0.

Testers measured the original app at 7–10% of an AMD 9800X3D (16 threads), which is about 1–1.5 cores.
Almost all of that is the text reader (OCR): it reads three lines of Star Citizen's `r_DisplayInfo` text
30 times a second. This build cuts that cost several times over without changing what it reads.

## What changed

| Change | Effect |
|---|---|
| **Sub-pixel lock.** Each line used to be decoded at 5 sub-pixel offsets on every frame and the best kept. The HUD text never moves, so Co-Driver now remembers the best offset and decodes once; the 5-way search runs again once a second, whenever the read gets worse, and when the layout changes. | ~3–4× less OCR work |
| **Vectorised glyph matching.** The inner loop that compares each glyph against the screen now runs 8 (AVX2) or 16 (AVX-512, on Zen 4/5 such as the 9800X3D) values per instruction. | ~1.5× more on top |
| **Unchanged frames skipped.** If the HUD pixels are identical to the last frame (parked at the start line, waiting in a lobby, menus), the last reading is reused with the new time. | Near zero OCR while standing still |
| **Camera line less often.** Camera direction / FOV are read every 3rd frame (10 times a second) instead of every frame; position lines still every frame. | One line in three skipped |
| **Root check every 15 frames** instead of every frame (the check that notices you moved between planet and space frames). | One full line decode saved per frame |
| **Game lookup cached.** The panel checked "is the game running?" about 20 times a second by listing every process on the PC, and the capture looked up the game's process name on every frame. Both are now remembered; when the game is not running, it is looked for twice a second. | Removes ~20 full process listings per second |
| **Lower thread priority.** The OCR thread was *above normal* priority, so it could push game threads aside. It is now *below normal*: the game always comes first; at worst a sample is dropped. The capture thread is normal (it mostly sleeps). | Game frame times protected |
| **Lighter garbage collector** (no background GC thread). | Fewer background wake-ups |

Measured on the same synthetic HUD frames (slower build machine than a 9800X3D; ratios matter, not the
absolute numbers), with outputs checked identical to the old decoder:

| | Before | After |
|---|---|---|
| OCR while moving | 22.4 ms per frame | 4.6 ms per frame |
| OCR while standing still | 22.4 ms per frame | ~0 ms per frame |

At 30 samples a second that is roughly **two-thirds of a core → about one-seventh of a core** while driving,
on this machine. On a 9800X3D expect well under 2% of total CPU while driving and close to nothing while waiting.

## Settings racers can use

* **OCR sample rate** (SETTINGS): 30, 24 or 20 per second. **20** cuts the OCR cost by another third. Gate
  timing is interpolated between samples, so 20 is fine for racing; 30 gives the smoothest live radar.
* **Capture method**: keep **Windows Graphics Capture** (the default). The GDI fallback copies the screen
  on the CPU and checks for covering windows every frame.
* **3D viewer**: close the browser tab when you are not using it (it draws continuously).

## Possible next steps

* Ask Windows to deliver captured frames only at the sample rate (`GraphicsCaptureSession.MinUpdateInterval`,
  Windows 11 24H2 and later). Today Windows copies every game frame into the capture buffer, which costs
  GPU/compositor time rather than Co-Driver CPU time.
* Lower the sample rate automatically between races (for example 10 per second in the lobby, 30 from the
  ready check to the finish).
* An in-app "CPU used by Co-Driver" readout in SETTINGS, so testers can report numbers per version.
