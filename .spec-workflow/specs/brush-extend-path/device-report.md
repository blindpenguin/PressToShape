# Device report: brush-extend-path

Owner's tablet, Release build, 2026-12-26.

## Checked with adb (`input stylus`, straight strokes, scratch drawing deleted afterwards)

- Marks on both ends of the target, the near one larger.
- Extending from an end; redrawing a tail; joining two lines; closing (marks gone); one undo opens the closed line again.
- The "Extend strokes" check box is in the Brush section and on.

## Found and fixed

A press beside an end left a small jog at the join. The new part now eases from the cut over to the pen
(`Stroke_FromBesideAnEnd_LeavesNoJog`). The fix is covered by tests and installed; the adb strokes were not repeated.

## Checked by the owner with the pen

Extend, redraw, close and join: "Works well".

## Not checked on the device

Mirror groups, switch off, other layers and locked lines (covered by tests), the desktop with a mouse.
