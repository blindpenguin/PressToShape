# Device and desktop check (2026-12-27)

## Linux desktop (private display and data folder, debug build)

| Check | Result |
|---|---|
| Relative path on the command line | Opens the drawing |
| Second path that does not exist | Second window with "Could not open …" |
| Switch in Preferences on | Writes launcher, file type and icons; `desktop-file-validate` accepts the launcher |
| File type and default app (`xdg-mime`, `gio mime`) | `application/x-presstoshape`, opens with PressToShape |
| `gio launch` of the entry with a file | Opens the file |
| Switch off | All written files are gone |

## Tablet (release build)

The file was opened by a `VIEW` intent with type `application/octet-stream`, sent over adb.

| Check | Result |
|---|---|
| App offered for that type | Yes |
| App closed | Copy added to the gallery and opened |
| App running | Second copy added |
| Broken file | "Could not open …" message, nothing added |

## Not checked

- Double-click, menu entry and icon in the owner's own desktop session.
- "Open with" chosen by hand in a file app on the tablet.
- Windows.
