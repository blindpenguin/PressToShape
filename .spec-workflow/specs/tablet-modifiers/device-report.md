# Device report: modifier buttons

Tablet TB336FU, Android 17, Release build, 2026-12-28.

## Task 5: a finger on a button while the pen draws

**Failed.** Touch log of the owner's test:

- A finger on Shift is reported as lifted 10 to 25 ms before the pen touches down, so Shift goes off as the stroke starts.
- A finger that goes down while the pen is on the screen is not reported at all.
- A tap to lock works: the next rectangle is a square and the button switches off.

Raw input (`getevent`) shows that the touchscreen itself lifts the finger 19 ms before the pen's `BTN_TOUCH`, below
Android, so the app cannot prevent it. Switching off Lenovo's palm rejection (`pen_dynamic_palm_rejection=0`) changes
nothing.

## Task 6: keeping a cut-off hold

The owner held Shift and tapped it on the tablet: it works. Once a shape came out as a rectangle instead of a square,
cause unknown. A likely one: a finger that stays on the button after a stroke is not reported again, so it has to be
lifted and put down anew.

## Task 14: straight strokes (injected pen input, Shift tapped)

| Check | Result |
|---|---|
| Brush, a slightly tilted stroke | level line, tapered ends; Shift switched off |
| Brush, a bent path | one level line |
| Knife, a bent path | recorded as "Knife cut"; the nick in a line shows a straight cut from start to end |

Still open, needs the owner's hand: the pencil and sketch eraser on a sketch layer, the vector eraser, hold with each, and a
resting palm.

The owner then tried the build, said it looks ok so far and asked to close the task. Which of the open checks above they made
is not known, so those count as not confirmed.
