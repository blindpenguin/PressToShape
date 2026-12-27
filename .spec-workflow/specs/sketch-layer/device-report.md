# Device check: sketch layer

Date: 2026-12-28. Device: TB336FU tablet (2560x1600, density 320, 8 GB RAM), release build, driven over `adb` with stylus
events. Drawing: an A3 scratch drawing with one sketch layer. "Pen only" on.

## Measured

| What | Result |
|---|---|
| Fill of an almost empty A3 page | On screen within 0.7 s of the tap |
| Undo depth after 150 page-long pencil strokes | Between 91 and 100 steps; older ones were dropped (history budget) |
| Size of the saved drawing after about 400 long strokes | 1.1 MB |
| Memory (PSS), gallery after a start | 312 MB |
| Memory (PSS), drawing reopened, about 50 strokes | 359 MB |
| Memory (PSS) after 150 strokes in one session | 955 MB |
| Memory (PSS) after 360 more | 921, 971 and 1013 MB at 120, 240 and 360 |
| Touch targets (tool column, Layers panel) | About 48 dp |
| Crashes, ANR, out of memory in the log | None |

## Checked on screen

- Add a sketch layer; sketch tool column; pencil, eraser and fill.
- Color and size bar over the canvas.
- Lasso: selection, handles, move, the Confirm, Cancel and Delete bar.
- Strokes survive closing and starting the app; the gallery preview shows them.
- Reference row in the Layers panel.
- One finger draws nothing with "Pen only" on.

## Findings

1. **Memory.** Heavy sketching takes the app from about 360 MB to about 1 GB (graphics about 400 MB, native heap about
   270 MB). It grew much less after the first 150 strokes and nothing crashed. Likely causes, not verified: every changed
   tile makes a new `SKImage` that lives until its tile is collected, and each one is uploaded to the GPU
   (`Controls/SketchRenderer.cs`).
2. **Fill leaves a light fringe.** A dark fill over pencil lines leaves the faint edge pixels of the grain unfilled, so the
   lines show as pale specks.

## Not checked

- Pen latency, as a number. The owner judges it, and the feel of the pencil.
- Two-finger pan and zoom, and drawing with a finger with "Pen only" off.
- Lasso resize and rotate by hand, paste and import into a sketch, loading a reference picture, the merge question, export
  with sketches. These are covered by tests only.
- The desktop app with a real mouse or pen.
