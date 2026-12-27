# Design: open drawings from outside the app

## Overview

Three entry points end in code that exists already: the desktop opens a path as File > Open does, and the tablet copies a
file into the gallery as Import does. New is the handing over of the file, and the registration on Linux.

No new packages. All platform access sits behind small interfaces in `App/Services`, so the rules are tested with fakes.

## Code reuse

- `DocumentFileService.OpenFileAsync`: reading, checks, error messages, recent files.
- `EditorShellViewModel.StartAsync` (recovery, crash notice, new document dialog): extended, not replaced.
- `GalleryViewModel.ImportFileAsync`: its drawing half (check, unique name, add to library).
- `TabletShellViewModel` waiting queue (`ReceiveWaiting`, `CanReceive`, `SwitchAsync`) of shared pictures.
- `MainActivity.Receive` and `SharedPictures` (read at once, size limit, only `content:` addresses).
- `SettingsViewModel` / General page.
- `packaging/presstoshape.png` (256 x 256), embedded in the App assembly as the icon to install.

## Desktop: command line (R1, R2)

- `Program.Main` turns each argument into a full path (relative to the start folder) and gives them to
  `PressToShapeApp.StartFiles`. An internal argument `--opened-by-app` is not a path, see below.
- `AppLayout` passes them to the shell in a `StartRequest(Paths, OffersRecovery)`.
- `StartAsync` on the desktop:
  1. recovery offer and crash notice, as today,
  2. if a copy was restored: start a window for each path,
  3. otherwise: open the first path here and start a window for each further one. If nothing was opened here, show the new
     document dialog.
- `IAppLauncher.OpenInNewWindow(path)`: `ProcessAppLauncher` starts the app again with `--opened-by-app <path>`. The
  program is the `APPIMAGE` environment variable if set, else the running executable.
- A window started with `--opened-by-app` skips the recovery offer. Remaining copies are offered at the next start.
- A failed launch shows "Could not open “name”." and the others go on.
- "Already running" (R1.6) needs no code: every start is a process of its own.

## Linux: registration (R3)

`IFileAssociation`: `IsRegistered`, `RegisterAsync()`, `UnregisterAsync()`, `RefreshAsync()`. `LinuxFileAssociation` works
under `$XDG_DATA_HOME` (default `~/.local/share`):

| File | Content |
|---|---|
| `applications/de.limeonfire.presstoshape.desktop` | the entry of `packaging/`, with the full path in `Exec` (quoted), `%F` and `MimeType=application/x-presstoshape` |
| `mime/packages/de.limeonfire.presstoshape.xml` | the type: `*.p2s`, a kind of zip |
| `icons/hicolor/256x256/apps/presstoshape.png` | app icon |
| `icons/hicolor/256x256/mimetypes/application-x-presstoshape.png` | file icon |

- Then it runs `update-mime-database` (required) and `update-desktop-database`, `gtk-update-icon-cache` (used if present).
- As the only app of the new type, it needs no "default app" setting, so removing the files leaves nothing behind.
- `IsRegistered`: the desktop entry exists. `RefreshAsync`: if it exists and its `Exec` path differs from the running
  program, register again. Called at start, off the UI thread.
- File and process access go through `IUserFiles` and `IProcessRunner`.
- If registering fails, what was written is removed again.
- Created only on Linux; `null` elsewhere, which hides the switch.

**Settings:** `SettingsViewModel` gets `OffersFileAssociation` and `OpenDrawingFiles`, read from `IsRegistered` when the
window opens. After OK, the shell registers or removes if the value changed, and shows an error if that fails (the next
opening shows the real state). Restore defaults on General turns it off.

## Tablet: Open with (R4)

**Manifest** (intent filters on `MainActivity`, action `VIEW`, category `DEFAULT`):
- `content:` with type `application/x-presstoshape` or `application/octet-stream`.

**Head:** `MainActivity.Receive` handles `VIEW`: it reads name and content (limit `ProjectFile.MaxBytes`) off the UI thread
and calls `PressToShapeApp.ReceiveDrawings`. The existing rule for "once" (no saved state, not from the recent apps)
covers R4.7.

**Layout:** the queue of `IncomingPictures` becomes a generic `IncomingQueue<T>`, used once for pictures and once for
drawings. `ReceiveWaiting` takes drawings under the same `CanReceive` rule. Inside `SwitchAsync`:
1. commit the text, cancel a crop, close panels; save and close the open drawing,
2. add each file to the library (`GalleryViewModel.AddDrawingAsync`, taken from the import, returns the new id),
3. open the first that was added.

If none was added, the gallery is shown.

## Error handling

| Case | Result |
|---|---|
| Path missing, too large, unreadable, invalid (desktop) | the message of File > Open, then the new document dialog |
| Tablet file unreadable, too large, not a drawing | the message of Import; nothing added |
| Registration fails (folder not writable, `update-mime-database` missing) | message, nothing left half done |
| Refresh at start fails | logged, no message |

## Testing

- Unit tests: start order with and without recovery, several paths, failing path, `--opened-by-app`; launcher arguments
  (with `APPIMAGE`); `LinuxFileAssociation` with fake files and runner (written content, quoting, refresh, removal,
  rollback); settings switch; tablet receive with the gallery open, with a drawing open, with a dialog open, with a bad file.
- On the owner's PC: register, double-click, menu entry, icon, unregister. This changes the owner's user folders, so I ask
  before doing it.
- On the tablet: "Open with" from the Files app, app closed and running (`adb`).
- Manual: new section in `docs/manual/files.md`, screenshots rendered again if the General page is shown in one.

## Files

- New in `App/Services`: `IAppLauncher`, `ProcessAppLauncher`, `IFileAssociation`, `LinuxFileAssociation`, `IUserFiles`,
  `IProcessRunner` (with their implementations).
- Changed: `Program.cs`, `PressToShapeApp.axaml.cs`, `AppLayout.cs`, `FileServices.cs`, shell view models (start,
  settings), `DocumentFileService.cs`, `SettingsViewModel*.cs`, `GeneralSettingsPageView.axaml`, `IncomingPictures.cs`,
  `GalleryViewModel.cs`, `TabletShellViewModel*.cs`, `MainActivity.cs`, `SharedPictures.cs`, `de.po`, the manual, the
  feature gap, `docs/index`.
