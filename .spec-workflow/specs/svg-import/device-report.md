# Device check: SVG import

2026-12-28, TB336FU (2560 x 1600), Release build, driven over `adb` (`am start` intents, taps, screenshots; the
system file picker was read with `uiautomator`, not captured). Test files were made for this check and removed after it.

## Results

| Check | Requirement | Result |
|---|---|---|
| "Open with" on an `.svg`: a new drawing with the file's name, one message listing what was left out | R1 | OK |
| Share to the app: the same, with a free name ("... 2") | R1 | OK |
| Gallery "Import...": a new drawing | R1 | OK |
| "Import..." in an open drawing: the file's layers are added on top with free names, the top one active | R1 | OK |
| One undo removes the whole import from the open drawing | R1 | OK |
| Rounded rectangle, linear and radial gradient, arc path, dashed line, rotated translucent rectangle, bold and two-line text, clip, embedded picture | R1 | OK |
| 10,000 paths (740 KB) through "Open with": shown within 6 s, no crash or ANR | R5 | OK |

## Seen

- The message with the import notes has the title "Error" (it uses the app's error message box).

## Not checked on the device

- An `.svgz` file, and a file that is refused (broken or over a limit): unit tests only.
- The desktop ways (Open, drag and drop, command line, paste of SVG text, the Linux "Open with" switch): unit tests only,
  not tried by hand.
