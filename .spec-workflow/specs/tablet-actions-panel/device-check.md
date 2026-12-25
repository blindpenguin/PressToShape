# Device check

Run on 2026-12-25 on the owner's tablet TB336FU (Android 16, 2560 × 1600 px landscape, 320 dpi) with a Debug build, driven over `adb`. No crash or unhandled exception showed in `logcat`. The language was switched to German for the check and back to English afterwards.

| Item | Result | Notes |
|---|---|---|
| R1.1 "..." opens the panel, button highlighted | passed | |
| R1.2 "..." and a tap outside close it | passed | A tap on a tool of the tool column only closed the panel. |
| R1.3 Back closes only the panel | passed | The app stayed open. |
| R1.4 A command closes the panel | passed | Duplicate and Preferences…. |
| R1 Escape | not checked | No hardware keyboard. Covered by a headless test. |
| R2.4 Last tab shown again | passed | |
| R2.5 Tab names whole, English and German | passed | |
| R3 Contents | passed | All six tabs seen in both languages. |
| R4.2 Unavailable commands greyed | passed | With nothing and with one shape selected. |
| R5.3 No scrolling | passed after a fix | First "Shapes & Masks" scrolled: Android's status bar and taskbar leave the app 701 dp of the 800, less than the tests assumed. The spacing was tightened and the test now uses the measured height. |
| R5.6 Light theme | not applicable | The app is set to the dark theme only (`PressToShapeApp.axaml`). |

## For the owner

- Feel of the targets with finger and pen. Rows are 50 dp apart.
- Readability of the greyed buttons.
