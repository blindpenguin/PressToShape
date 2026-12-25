# Device check

Date: 2026-12-25. Device: TB336FU (Android 16, 2560×1600, 320 dpi), debug build, app language English. Driven with `adb`.
The tablet had no stored drawings and no recovery copies before the check. The test drawings and the test file were removed afterwards.

## Checked
| Item | Result |
|---|---|
| Start without drawings | Gallery, "No drawings yet", New and Import |
| New | Size dialog only (no Open, no recent files), then a drawing "Untitled" |
| Autosave | Stored about 10 s after drawing |
| End by the system (`am kill`) and return | Same drawing, same zoom (100 %) and position, no dialog |
| Force stop and start | Gallery |
| Back in a drawing | Gallery, tile with thumbnail, name and date |
| Back in the gallery | App left |
| Long press and "⋮" | Menu; the long press does not open the drawing |
| Duplicate, Rename | "Untitled 2"; renamed with the dialog above the keyboard |
| Save a Copy | `.p2s` written to Downloads |
| Import | Copy added under the next free name |
| Old recovery copy (planted) | Drawing named after its file, copy removed |
| Damaged copy (planted) | "Cannot be read" tile with only Delete enabled; Delete asks and removes the copy |

## Findings
- New and Import measure 47 dp in height on the device, 1 dp under the 48 dp target. The headless layout measures 48 dp. Not changed.

## Not checked
- For the owner: touch and stylus feel.
- German texts on the device (the translation tests pass).
- Return after Android ended the app after a long time in the background (only `am kill`).
- Swipe away from the recent apps (only force stop).
- A failing save.
