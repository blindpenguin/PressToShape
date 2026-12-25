# Device and desktop check

Date: 2026-12-26. Tablet: TB336FU, Android 16, Debug build. Desktop: Linux, on a private virtual X screen. Only own drawings and pictures were used; they were removed afterwards.

## Tablet
| Check | Result |
|---|---|
| A plain JSON drawing (version 2) in the library | Listed with a thumbnail; opens |
| Opening it | The file is not rewritten |
| Changing it | Saved as a ZIP |
| Four 4096 x 3072 photos shared into one drawing | 13.9 MB (before: 18.5 MB) |
| Saving that drawing, seven times | 0.14 to 0.21 s (before: about 0.7 s) |
| Reopening it after a restart | All there |

Autosave still writes the pictures every time. At these times, keeping them as separate files does not seem needed.

## Desktop
| Check | Result |
|---|---|
| Open an old drawing from Recent files, add a rectangle, save | The file is a ZIP with `drawing.json` |
| Restart and open it again | The same drawing |

## Not checked
- A drawing from before this change opened through a file picker, by hand.
- A drawing with a missing or damaged picture, by hand (covered by tests).
- Opening a new file with an older app version.
- Windows.
