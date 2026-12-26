# Device check: palette library

## Tablet (TB336FU, Android 16), 2026-12-26, debug build, English UI

| Check | Result |
|---|---|
| New drawing gets the default palette | OK |
| Menu: Load palette submenu, Save palette…, Import, Export | OK |
| Save palette… stores the swatches; the keyboard's ✓ confirms | OK |
| Load with a filled palette: question, Replace | OK |
| Preferences > Palettes page, touch sizes | OK |
| Change color: editor fits on screen, the color is taken with OK | OK |
| Set as default, OK: the next new drawing has that palette, also after a reinstall | OK |
| Rename dialog and name-taken message above the preferences | OK |
| Import file… through the system picker, palette named after the file | OK |
| Cancel in the preferences drops the changes | OK |
| Swatch tab of the Fill picker shows the drawing's palette | OK |

Fixed during the check: the question after Load palette had the title "Import palette", and the name field's text was
not centred. The title was checked again on the device.

Observed, not changed:

- The keyboard covers the OK and Cancel buttons of the name dialog. ✓ on the keyboard still confirms.
- Button texts in the message dialogs sit above the middle. The other dialogs look the same.
- The Fill picker reaches the lower screen edge at "Recent colors"; with recent colors there, check that they are reachable.

Not checked on the device: Add on load, the name clash question (Replace, Keep both), delete, remove color, add color,
touch feel, German texts. Unit tests cover the actions.

## Linux (KDE), 2026-12-26

Run on a private virtual display with its own session bus and settings folder.

| Check | Result |
|---|---|
| New drawing has the built-in palette; after a new default, that one | OK |
| Preferences > Palettes: duplicate, rename, set default, OK writes `palettes.json` | OK |
| Import file… dialog and rename dialog open above the preferences window | OK |
| Add color editor opens from the preferences | OK |
| Load palette submenu lists the stored palettes | OK |

Not checked: Windows.
