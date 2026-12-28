# Device report: eraser, knife and scissors

Tablet TB336FU, Android Release build, 2026-12-28. Input was sent over `adb` as stylus events on a new drawing with two
rectangles ("Untitled 9"). "Draw with the pen only" was on.

| Check | Result |
|---|---|
| Tool menu has a "Cut" group with Eraser, Knife, Scissors | OK |
| Eraser: the bar shows the width; a drag across a rectangle leaves two shapes; the ring shows the size | OK |
| Knife: a drag across a rectangle splits it, with the outline along both cut edges | OK |
| Knife: the "Straight" switch turns on and off | OK (switch only; no freehand or bent drag was compared) |
| Scissors: a tap on an outline records "Break path" | OK |
| History: Erase, Knife cut, Break path are one step each; three undos restore both rectangles | OK |

## Not checked on the device

- The eraser end of a stylus (needs a pen that has one). It is covered by app tests only.
- The trail while the pointer is still down (the screen is captured after the drag).
- Hand-drawn feel of the freehand knife with a real pen.
- The message for text, pictures, live shapes and generators, mirrors, masks and lines without fill (app and Core tests).
- A large drawing (background computation; app test only).
