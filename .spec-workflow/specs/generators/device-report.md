# Tablet check (2026-12-27)

Owner's tablet (TB336FU, Android 16), release build, driven over adb with `input tap`, `input stylus` and `screenrecord`.
"Draw with the pen only" was on. Scratch drawing only.

## Passed

| Check | Result |
|---|---|
| Menu (R9.2) | "Patterns" tab offers all six commands and "Generator Bar", enabled as the selection allows |
| Make Generator | Grid of 3 by 3, with handles, count buttons and the generator bar |
| Grid, circular and scatter from the generator bar | All three switch |
| Handles by pen | Horizontal spacing and circle radius drag as expected, with a label and guide |
| Count buttons by finger | Columns and rows step |
| Shuffle, palette colors from the bar | Work |
| Properties panel | Layout, variation, colors and shuffle settings present; count takes typed input |
| Expand Generator, undo, Release Generator | Work |
| 1000 copies | Dragged with the pen at about 27 screen updates per second, no "not responding" |

## Noted, not changed

- With the Properties panel open, the generator bar runs under it and Shuffle is hidden.
- In Properties the label "Color applies to" is cut off.
- With many handles near each other (circular, small radius) they overlap.
- A finger swipe that starts on a number field of Properties gave it the focus and opened the keyboard instead of scrolling
  (seen with adb, to be confirmed by hand).
- After Expand, the fill button shows "Mix" (cut off).

## Not checked

- How the handles feel under a real finger or pen (owner).
