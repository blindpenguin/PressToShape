# Tablet check (2026-12-27)

Owner's tablet (TB336FU, Android 16), release build, driven over adb. Scratch drawing only.

The tablet gallery spec replaced the recovery dialog and the autosave switch on the tablet, so this checks what took
their place: nothing is lost when Android ends the app.

## Passed

| Check | Result |
|---|---|
| Move a shape, go to the home screen, `am kill` (process gone), start again | The same drawing opens with the move |

Undo history starts empty after the restart.

## Not checked

- A crash or a forced stop while the app is in front.
- The desktop checks of task 15.
