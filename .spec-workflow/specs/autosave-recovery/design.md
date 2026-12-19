# Design Document

## Overview
An `AutosaveController` in the App writes a recovery copy of the unsaved drawing into a per-instance slot in a private folder. A lock file tells whether the owner of a slot still runs. At start, slots without a running owner are offered in a recovery dialog. Core and the `.p2s` format do not change.

## Steering Document Alignment
- **tech.md:** local files only, atomic writes, untrusted input, no new packages.
- **structure.md:** pure logic in `Workspace/`, services behind interfaces in `Services/`, view models and views in the `Editor` folders, heads unchanged.

## Code Reuse Analysis
- `ProjectFile.Write/Read`: the drawing inside a copy, with its limits and validation.
- `LocalFileStore.WriteAllBytesAtomic`: made `internal static` and reused, so there is no third atomic write routine.
- `DocumentSession` (unsaved state), `DocumentFileService` (open and save flows), `EditorShellViewModel` (start, close, guard).
- `INewDocumentDialogs` with its window and overlay implementations: pattern for the recovery dialog.
- `LongPressTracker` (pure, fed with timestamps; the view runs a `DispatcherTimer`): pattern for the timing.
- `AlignPreferences`: pattern for the setting. `ManualTimeProvider` in the tests.

## Architecture

```mermaid
graph TD
    Views[MainWindow / TabletShellView: timer, background, shutdown] --> Shell[EditorShellViewModel]
    Shell --> Ctl[AutosaveController]
    Ctl --> Sched[AutosaveSchedule]
    Ctl --> Snap[EditorState snapshot]
    Ctl --> Store[IRecoveryStore]
    Shell --> Dlg[RecoveryViewModel] --> Store
    Shell --> Files[DocumentFileService.RestoreAsync]
    Store --> Disk[(recovery folder)]
```

### What goes into a copy
- The document is `State.History.Current`, the last recorded step. This leaves out drags and previews (R1.6). The Pen records a path only when it is finished, so an unfinished one is left out too.
- A running text edit is applied on top of it (R1.5). The "create, update or delete" part of `CommitTextEdit` moves into one pure function that both use, so the copy and the real commit cannot differ. The edit itself continues and no history step is made.
- "Unsaved" for autosave means: the snapshot differs from the saved document, or a text edit would change it. So a new text typed into an untouched drawing is protected as well.

### When it is written
- The shell exposes `AutosaveTick()`, called by a 1 s timer in both shell views. There are no change subscriptions: a tick compares the snapshot (document instance and typed text) with the previous tick.
- `AutosaveSchedule` (pure) decides: due after 10 s without a change, or 30 s after the oldest unwritten change (R1.1, R1.2).
- Serializing and writing run on a pool thread. Writes and deletes are queued one after another, so a late write cannot bring back a deleted copy.
- `FlushNow()` writes synchronously: desktop on `WindowCloseReason.OSShutdown`, Android on the background event of `IActivatableLifetime` (R1.3).

### When it is deleted
- On a tick or a `DocumentSession` change that finds nothing unsaved: after Save, New, Open (R2.1, R2.2). New and Open only replace the document once they succeed, so a cancelled or failed one keeps the copy (R2.3).
- Close, Quit and Android Back: `ConfirmCloseAsync` returning true stops the controller and deletes the copy (R2.2, R2.4).
- Never on any other way out, so a shutdown or a kill keeps it.
- When the setting is turned off (R6.2).

## Components and Interfaces

### `IRecoveryStore` / `LocalRecoveryStore` (Services)
- `IRecoverySlot CreateSlot()`: `Write(bytes)`, `Delete()`, `Dispose()`. The slot holds `<id>.lock` open with `FileShare.None` while it lives.
- `IReadOnlyList<IOrphanedCopy> ClaimOrphans()`: every `<id>.p2r` whose lock can be opened. The claim holds the lock, so a second instance starting meanwhile does not offer the same copy (R3.2). `Read()`, `Delete()`, `Dispose()`.
- Leftover temporary files and lock files without a copy are removed while claiming.
- Folder: `LocalApplicationData/PressToShape/recovery` (app-private on Android). Passed to the constructor.
- The tablet keeps one store per app object and releases the previous shell's slot when Android builds a new shell in the same process, so that copy is offered.

### `RecoveryFile` (Workspace, pure)
Writes and parses the copy format below. A parse gives the header and document, or "unreadable". It never throws on bad content.

### `AutosaveSchedule` and `AutosaveController` (Workspace)
The controller takes the state, the session, the slot, `AutosavePreferences`, the text measurer, a `TimeProvider` and `IMessageDialogs`. It reports the first write failure of a run with one dialog (not during a drag) and keeps trying (R7).

### `RecoveryViewModel`, `RecoveryView`, dialog services (Editor, Services)
- Rows: name, local date and time in `ILocalizer.Culture`, Restore, Discard; unreadable rows have Discard only. Newest first.
- `CanClose` is true when no readable row is left (R3.5, R5.2). Outcome: a chosen copy, or nothing.
- `IRecoveryDialogs`: `AvaloniaRecoveryDialogs` (modal window, refuses to close unless `CanClose` or the system shuts down) and `OverlayRecoveryDialogs` with a `RecoveryDialogHost`.
- Tablet Back while it is open leaves the app at once; claims are released and copies stay (R3.8).

### Start and restore
`TryStartAsync`: claim orphans, show the dialog if there are any, then either restore or show the new document dialog (R3.1, R3.6, R3.7). A failure in this part never blocks the start.

Restore order, so the work is never without a copy (R4.2): load the document, write it into this instance's own slot, only then delete the orphan.

### Changes to existing files
- `DocumentSession`: `Restore(path)` sets the file with no saved document, so it is dirty. It also keeps the SHA-256 of the file as last read or written.
- `DocumentFileService`: records that hash; adds `Restore(...)`; the first Save of a restored drawing compares the file on disk with it and asks Overwrite, Save As or Cancel if they differ (R4.4). A missing file is written without asking (R4.5).
- `IMessageDialogs` (window and overlay): that three-way question.
- `FileServices`: optional `Recovery` and `RecoveryDialogs`; `null` turns the feature off, as in most existing tests.
- `AppSettings.Autosave` (raw JSON, missing means on), `AutosavePreferences`, `SettingsViewModel` and General page: the switch (R6).
- `de.po`, `docs/feature-gap.md`, `docs/index/`.

## Data Models

### Recovery copy `<id>.p2r`
One line of JSON, a newline, then the exact bytes of a project file:
```
{"format":"PressToShape.Recovery","version":1,"writtenAt":"2026-12-19T15:00:00Z","path":"/…/logo.p2s","name":"logo.p2s","fileHash":"…"}
{ …project file… }
```
`path`, `name` and `fileHash` are absent for an untitled drawing. On Android `path` is left out and only `name` is kept (R4.6). Limits: header 64 KiB, project part `ProjectFile.MaxBytes`.

### Decision: header line versus one JSON object
A header line reuses `ProjectFile.Read` unchanged and lets the header be read even if the drawing is damaged, so an unreadable entry can still show name and time. Embedding the project as base64 or nested JSON would need a second parse path.

## Error Handling
| Case | Handling | User sees |
|---|---|---|
| Write fails | Old copy stays (atomic), retry on schedule | One dialog per run |
| Copy damaged, too large, newer | Unreadable row | Discard or Close |
| Recovery folder unreadable | Start continues without offering | New document dialog |
| Delete fails | Ignored; offered again next start | The entry again |
| Autosave tick throws | Caught in the shell guard, app keeps running | Same dialog as a failed write |

## Testing Strategy
- **Pure:** `AutosaveSchedule` (10 s, 30 s), `RecoveryFile` (round trip, every damaged form), the snapshot function (drag, text create, update, delete).
- **View model and service:** controller with a fake store and `ManualTimeProvider`; delete rules; restore; the changed-file question; recovery view model; settings switch.
- **File system:** `LocalRecoveryStore` against a temporary folder, as `LocalFileStoreTests` do, including a held lock.
- **Headless:** forced close of the desktop window, tablet Back.
- **Manual, desktop:** kill the process and restart; two instances; log out.
- **Manual, tablet (deferred, no device at the moment):** background then kill, restart, touch use of the dialog, Back.

## Risks
- Linux may not report logout or shutdown to the window. The manual log-out check shows it; if it does not, the choice of a signal handler comes back to you.
- A restored drawing also gets the overwrite question if the file was changed by another program between loading and the crash. This is slightly wider than "since the copy was written" (R4.4) and protects the same thing.
