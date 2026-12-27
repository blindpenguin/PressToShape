# Tablet check (2026-12-27)

Owner's tablet (TB336FU, Android 16), release build, driven over adb with `input tap`, `input stylus` and `input text`. "Draw with
the pen only" was on. Scratch drawing only.

## Passed

| Check | Result |
|---|---|
| Text tool in the tool column (R8.2) | Present, the floating bar shows the text settings |
| Point text with a pen tap, soft keyboard shown (R8.2) | Keyboard opens, typing works |
| Area text by dragging a box | The box appears and takes the typing |
| Leaving the edit (tool change) hides the keyboard (R8.2) | Hidden |
| "More" in the floating bar | Opens Properties with the Text section (font, size, style, alignment, spacing) |

## Found and fixed

- A text low on the page was hidden behind the keyboard while typing (R8.3). On the tablet the view now moves up to keep it visible.
- A pen or finger tap on an existing text closed the edit at once, without keyboard (R2.5): lifting gives the canvas the focus.
  The editor now takes it back.

## Noted, not changed

- While an existing text is edited, the outline of its old size stays on top of the growing editor.
- A tap on empty canvas during an edit ends it and starts a new, empty point text (R2.1); R3.3 says the old text stays selected.
- At low zoom the Select tool's handles cover a small text completely.
- In Properties the "Letter spacing" label touches its field.

## Not checked

- Double-tap with Select to start editing (R3.4): adb did not produce a double tap that started it.
- Typing on the soft keyboard by hand, two fingers, how it feels (owner).
