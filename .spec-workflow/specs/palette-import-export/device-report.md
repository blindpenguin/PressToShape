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

## Linux

Not checked yet. The KDE file dialog cannot be driven by automation. Open points:

1. Import: the dialog lists `.gpl` and `.hex` files.
2. Export: the type list offers GIMP palette and HEX color list.
3. Export with HEX chosen in the list, name untouched: the written file is HEX and ends in `.hex`.
4. Export with a typed `.hex` name while GIMP palette is chosen: the file is HEX.
