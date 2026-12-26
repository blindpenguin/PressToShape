# Device check: pen-only drawing

Date: 2026-12-26. The owner's Android tablet, Debug build, driven with adb (`input stylus` as pen, `input` as finger).

## Passed
- First pen touch asks; nothing is drawn.
- Back closes the question without storing a choice; the pen then draws; the next start asks again.
- Yes stores the setting and lights the status bar button.
- Setting on: a finger drag neither draws nor moves a shape; the pen draws.
- Setting on: a finger tap selects and deselects; a long press with Select opens the ring menu.
- Setting on, panel open with the Rectangle tool: a finger drag leaves it open, a finger tap closes it, neither draws.
- The Hand tool pans with one finger.
- The status bar button switches the setting.

## Not checked on the device
- Two fingers (adb cannot send them; covered by unit tests).
- A real palm.
- Eyedropper, "Pick from canvas", Node double tap, typed text, rulers (unit tests, except rulers).
- The switch on the Canvas settings page.
- Desktop pen screen: not tested; the owner will test on a hybrid device.

## Noticed, not part of this spec
- The Back button does not close an open ring menu; without an open panel it leaves the editor.
