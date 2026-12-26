# Device report: tablet panel

2026-12-26, the owner's tablet, release build with temporary timing code (not committed). Input was sent with `adb`
(`input tap` and `swipe` as a finger, `input stylus` as a pen), on a scratch drawing that was deleted afterwards.

## Opening and closing (R1)

| Properties, one rectangle selected | Before | After |
|---|---|---|
| Open | about 530 ms | 3 to 6 ms |
| Close | about 110 ms | 2 to 5 ms |

The first opening after the app start was as fast as the later ones, so building ahead works. The times measure layout on
the UI thread, not what the screen shows.

## Presses (R2)

| Check | Result |
|---|---|
| Rectangle tool, panel open, finger drag on the canvas | Panel closes, nothing drawn |
| Same with the pen | Panel closes, nothing drawn |
| The next pen drag | Draws |
| Select tool, panel open, finger tap | Panel stays open |
| Fill color picker, "Pick from canvas", Rectangle tool | Color picked, panel stays open, nothing drawn |
| Field focused, panel closed with its icon | On-screen keyboard closes |
| Tap outside an open color picker | Closes only the picker |

The first device test failed: an old handler in the shell view closed the panel before the canvas saw the press, so the
tool drew. It was removed (design revision), and two headless tests now press on the canvas of the shell view.

## Not checked

- Two-finger pan and zoom with the panel open: `adb` cannot send two fingers. Covered by view model tests only.
- A real hand and pen.
- Whether drawing and dragging feel slower with the panel's views kept.
- The short pause when the Properties view is built ahead, as a user notices it.
