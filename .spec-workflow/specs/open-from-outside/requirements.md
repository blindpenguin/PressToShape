# Requirements: open drawings from outside the app

## Introduction

A drawing (`.p2s`) can only be opened from inside the app. This spec lets it be opened from the command line, by
double-click in the file manager on Linux, and with "Open with" on the Android tablet.

It serves the project file of `product.md` (File I/O) on the desktop and the tablet.

## Requirements

### R1: Command line (Linux and Windows)

**User story:** As a user, I want to start the app with a drawing's path, so that I can work on it at once.

1. WHEN the app is started with the path of a `.p2s` file THEN it SHALL open that drawing, connected to that file as with
   File > Open, and add it to the recent files.
2. The path MAY be relative to the folder the app is started from.
3. WHEN a file was opened this way THEN the new document dialog SHALL NOT be shown.
4. WHEN several paths are given THEN each SHALL open in its own window.
5. IF a file is missing, too large, unreadable or not a valid drawing THEN the app SHALL show the same message as File >
   Open and then start as without a path.
6. WHEN the app already runs and is started again with a path THEN the file SHALL open in a new window; the running
   window SHALL stay unchanged.

### R2: Recovery and crash notices

**User story:** As a user, I want waiting recovery copies to stay safe when I open a file, so that no work is lost.

1. WHEN the app is started with a path AND recovery copies are waiting THEN the recovery offer SHALL come first.
2. IF a copy is restored THEN it SHALL stay in this window and the requested files SHALL open in further windows.
3. IF no copy is restored THEN the first requested file SHALL open in this window.
4. A crash notice SHALL appear as it does today.

### R3: Registration on Linux

**User story:** As a Linux user, I want to turn on double-click opening, so that my drawings open from the file manager.

1. The General page of Preferences SHALL have a switch "Open .p2s files with PressToShape", off by default.
2. WHEN it is turned on and confirmed THEN, for the current user only and without administrator rights:
   - double-clicking a `.p2s` file SHALL open it in PressToShape,
   - `.p2s` files SHALL show the app icon,
   - PressToShape SHALL appear in the application menu.
3. WHEN it is turned off and confirmed THEN everything R3.2 added SHALL be removed.
4. The switch SHALL follow OK, Cancel and Restore defaults like the other settings.
5. WHILE the switch is on, WHEN the app starts from another place or file name than the registered one (moved, or a newer
   AppImage) THEN the registration SHALL be updated to it.
6. IF registering or removing fails THEN the app SHALL say so, and the switch SHALL show what is really registered.
7. Nothing SHALL be registered or changed on the system unless the user turned the switch on.
8. The switch SHALL NOT be shown on Windows or on the tablet.

### R4: Open with on the tablet

**User story:** As a tablet user, I want to open a drawing from the Files app or a download, so that I can get to my work
from where the file is.

1. The app SHALL be offered under "Open with" for `.p2s` files.
2. WHEN a file is opened this way THEN a copy SHALL become a new gallery drawing, as with Import, and SHALL open. The
   original file SHALL stay unchanged.
3. This SHALL work whether the app was closed or already running. A drawing that is open SHALL be saved first, as when
   going back to the gallery.
4. WHILE a dialog is open or something is being dragged, the file SHALL wait, as shared pictures do.
5. WHEN several files are opened at once THEN each SHALL become a gallery copy and the first SHALL open.
6. IF a file cannot be read or is not a valid drawing THEN the app SHALL show the message of Import and add nothing for
   it.
7. A file SHALL be taken once: not again when Android restarts the app or it is opened from the recent apps.

## Non-functional requirements

- All new texts are translated (English, German).
- Opening and registration logic is testable without a UI, a real file system or a real desktop environment.
- No new packages.
- The user manual describes the command line and the Linux switch.
- Verification: Linux on the owner's desktop PC, Android on the owner's tablet. The command line on Windows is covered by
  unit tests only and is not checked on a Windows machine.

## Non-goals

- Double-click registration on Windows (stays on the feature gap list). "Open with" set by hand still works through R1.
- Handing a file over to a running desktop window.
- Opening pictures or other file types this way.
- Saving back into the original file on the tablet.
- A document icon of its own.
- Preventing the same file from being open in two windows (the existing "file has changed" question protects a save).
- A system-wide installer.
