# Device report: touch handles

TB336FU tablet over `adb`, debug build, 2026-12-25. Input was scripted finger input.

## Passed

- R1: a square of about 77 px showed no radius handles and moved by its middle, size unchanged.
- R2: a square of about 190 px rounded fully; the handles stopped before the middle, a drag from the middle moved it, and the radius dragged back to zero.
- R3: on a full circle the arc and spiral knobs were apart; dragging an arc knob changed the arc's start, dragging the spiral knob made a spiral. On a tiny circle (10 % zoom) no spiral knob was shown.
- R4: the axis handle was 36 px from the rotate handle, and dragging the rotate handle rotated the mirror.

## Found and fixed during the run

- On a tiny circle the spiral knob stayed and covered the layout (R3.2). Fixed with a test.

## Observed, outside this spec

- The markers of the first and last copy of a generator still sit close to the arc and spiral knobs and are partly covered.
- On a circle of about 50 px radius all handles are separate, but the drawn knobs fill most of the circle.
- One crash (SIGBUS in the Mono runtime) happened when Android restarted the app by itself while the reinstall was still running. Later starts were normal.

## Not checked

- Stylus and real finger feel (owner).
- A mirror with two axes and other axis angles on the device (covered by unit tests).
