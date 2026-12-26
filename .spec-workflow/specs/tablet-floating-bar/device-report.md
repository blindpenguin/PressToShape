# Device check: floating bar

Date: 2026-12-26. The owner's Android tablet, Release build, driven with adb (`input stylus` as pen, `input` as finger). Tried by
the owner with the pen: "Works well".

## Passed
- Brush bar: width, smoothing and stroke color; the width by slider and by typed value.
- A pen press outside an open popup only closes it; no line is drawn.
- Object bar: fill, stroke, stroke width, opacity; a picked color; one undo takes it back.
- More opens the panel at Appearance and hides the bar.
- Direct Select: node buttons on the bar; Smooth applies.
- Rectangle tool without a selection: fill, stroke and stroke width of the next shape.
- Text: bold, size and text color change the text while it is typed; typing goes on after a button or a popup; one undo takes
  the new text back.

## Found and fixed during the check
- A press on a bar button, or closing a popup, ended the text editing.
- Format and color did not apply to the text being edited (design revised, task 6).
- Color buttons had no swatch and no label.

## Not checked on the device
- Ellipse and Pen next-shape bar, italic and alignment while typing, restyling an existing text (unit tests).
- Scrolling to a section further down with More (headless test).
