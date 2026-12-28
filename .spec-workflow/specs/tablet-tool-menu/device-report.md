# Device check: tablet tool menu

2026-12-28, TB336FU (2560 x 1600, Android 17), Release build, driven over `adb` (finger and stylus input,
screenshots). "Pen only" was on.

## Results

| Check | Requirement | Result |
|---|---|---|
| Launcher and color buttons in the status bar, canvas over the full width | R1.1, R5 | OK |
| Menu lists the four vector groups with stars, search at the bottom, no keyboard on opening | R1, R2 | OK |
| Search with the keyboard open: the field stays visible; picking a result selects it and closes menu and keyboard | R2 | OK |
| Edit mode: pin, unpin, "Done"; a seventh pin shows the message | R4 | OK |
| A canvas touch and Back close the menu, nothing is drawn | R1 | OK |
| Favorite buttons at the left in pin order; a tap selects the tool and highlights the button | R3 | OK |
| Favorites stay in place when the settings toolbar is shown | R3 | OK |
| Favorites fade near a held brush stroke and return after it | R3 | OK after a fix, see below |
| The app stays in landscape when the tablet is set to portrait | R6.3 | OK: the home screen turned to portrait, the app did not |

## Found and fixed

- The favorites did not fade while drawing with the Brush: its positions reach the view model by another path, which did
  not update the press position. Fixed, with a test.

## Not checked on the device

- The "Turn your tablet" message (covered by a headless test only).
- A sketch layer: its groups and its own set of favorites (covered by unit tests only).
- Whether the favorites survive a restart of the app after pinning (covered by unit tests only).
- How it feels with the real pen and hand.

## Seen on the way

- With the keyboard open the favorite buttons reach down behind the open menu, and one shows below it.
