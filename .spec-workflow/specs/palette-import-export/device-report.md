# Device check: palette import and export

## Tablet (TB336FU, Android 16), 2026-12-26, debug build, English UI

| Check | Result |
|---|---|
| Menu button in the floating Properties panel, both items | OK |
| Export disabled with an empty palette | OK |
| Import GPL into an empty palette, without a question | OK |
| Import HEX into a filled palette: question, then Add (duplicate skipped, alpha kept) | OK |
| Bad line: message names the line, palette unchanged | OK |
| Export with the suggested name `Untitled 2.gpl` writes GPL | OK |
| Export renamed to `.hex` writes HEX with 8 digits for the transparent color | OK |
| One Undo removes a whole import | OK |

Not checked on the device: Replace and Cancel (unit tests cover them), touch feel.

Observed: Back with the palette menu open closes the menu and the Properties panel together. The Fill color flyout does
the same, so this is existing behavior and was not changed.

## Linux (KDE file dialog), 2026-12-26

Run on a private virtual display (Xvfb) with its own session bus, settings folder and KDE portal.

| Check | Result |
|---|---|
| Import dialog opens with the filter "Palette files", a GPL file is imported | OK |
| Export offers "GIMP palette" (preselected) and "HEX color list" | OK |
| HEX chosen in the list, name untouched: `Untitled.hex` with hex lines | OK |
| `.hex` name typed while GIMP palette is selected: the dialog switches to HEX, the file is HEX | OK |
| Default export: `Untitled.gpl` in GPL format | OK |

Not checked: Windows.
