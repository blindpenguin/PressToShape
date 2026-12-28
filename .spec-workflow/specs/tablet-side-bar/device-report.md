# Device check: tablet side column

2026-12-28, TB336FU (2560 x 1600, Android 16), Release build, driven over `adb` (finger and stylus input, screenshots).
"Pen only" was on.

## Results

| Check | Requirement | Result |
|---|---|---|
| No column when there is nothing to set | R3.1 | OK |
| Column docked between tool column and canvas | R1.1 | OK |
| Artboard stays in place when the column appears and goes (tool switch, select, deselect) | R3.2 | OK |
| Column unchanged in the middle of a stroke: sketch pencil, brush, node pen | R4.1 | OK |
| Column unchanged while dragging a shape | R4.1 | OK |
| Width popup and color picker open beside the column and fit on screen | R2.7 | OK |
| With the keyboard open the column is clipped and scrolls by finger and by pen, pressing nothing | R2.6 | OK |
| Landscape | R1.1 | OK |
| Portrait (forced with `user_rotation 0`): same column, color picker fits | R1.1 | OK |

## Not checked on the device

- The greyed-out column during crop, Simplify and the ring menu (covered by unit tests only).
- How it feels with the real pen and hand.
- Flicker between quick strokes, beyond single screenshots.

## Seen on the way (not part of this spec)

- With the keyboard open the tool column is cut off and does not scroll: the hand tool is hidden.
- After scrolling the column by finger or pen, a tooltip stays on screen for a while.
- With a sketch layer active, the Layers panel has a "Reference" row that moves the layer list down. A scripted tap
  aimed at "Layer 1" opened the system file picker instead. Nothing was imported.

## Color buttons (tasks 7 to 10)

2026-12-28, same tablet, Release build, after the color settings moved from the column to the bottom of the tool column.
This replaces the column's color picker in the rows above.

| Check | Requirement | Result |
|---|---|---|
| Fill (filled square) and stroke (ring) buttons with Select (nothing selected) and the shape tool | R5.1, R5.2 | OK |
| Brush: one ring button | R5.3 | OK |
| Sketch pencil, sketch fill, lasso: one button for the sketch color | R5.3 | OK |
| Text: one fill button | R5.3 | OK |
| Sketch eraser: no button | R5.4 | OK |
| Fill, stroke and sketch pickers open beside their button and fit on screen | R5.1 | OK |
| A picked color applies to the selected shape; the picker moves up to fit the recent colors | R5.1 | OK |
| Buttons unchanged in the middle of a brush stroke and a shape drag | R5.5 | OK |
| Portrait: buttons at the bottom, fill and stroke pickers fit | R5.1 | OK |

Not checked on the device: the brush picker itself, the pen tool, a selection without colors, and the greyed-out
buttons during crop, Simplify and the ring menu.
