# Design Document

## Overview

The heads install two exception handlers that write a plain text report. At the next start the shared shell announces an
unannounced crash in a dialog, shown the same way as the other dialogs of each layout. No new package.

## Steering Document Alignment

- `tech.md`: local files only, no network; untrusted file content is read defensively; atomic writes.
- `structure.md`: logic in `App/Services`, view model in `ViewModels/Editor`, view in `Views/Editor`, window in
  `Views/Desktop`, heads only wire platform things.

## Code Reuse Analysis

- `LocalFileStore.WriteAllBytesAtomic`: writing a report.
- `LocalRecoveryStore.DefaultFolder`: pattern for the data folder (`PressToShape/crashes`).
- `AvaloniaRecoveryDialogs`, `OverlayDialogHost<T>`, `OverlayNewDocumentDialogs`: dialog on desktop and tablet.
- `IUriLauncher`: opens the report folder. `ISystemClipboard`: gets a text method.
- `ICamera` / `PressToShapeApp.TakePhoto`: pattern for the share action the Android head provides.
- Version: the .NET SDK already stamps the git commit into `AssemblyInformationalVersion`; `AppVersion` has the nightly tag.
  R1.3 needs no build change. `AppVersion.Text` gets the commit and shows `development build (<short commit>)` in About when
  there is no nightly tag; without a commit it stays `development build`. The new text goes into `de.po`.

## Architecture

```mermaid
graph TD
    H[Desktop / Android head] --> I[CrashReporting.Install]
    I -->|unhandled| W[CrashReportStore.Write]
    T[unobserved task exception] --> W
    W --> F[(crashes folder)]
    S[shell StartAsync] --> C[CrashReportStore.TakeUnannounced] --> D[CrashReportViewModel dialog]
```

## Components and Interfaces

### `CrashReportText` (`Services`, pure)
- Builds the report from version, OS, .NET version, time and the exception chain (inner and aggregate errors, depth limited).
- Scrubs (R3):
  - home folder becomes `~`
  - in stack traces, a source path keeps only its file name and line
  - in messages: a quoted text holding a path separator or a user file extension (`p2s`, `p2r`, `svg`, `png`, `jpg`, `jpeg`,
    `webp`, `pdf`, `gpl`, `hex`, `json`) becomes `'<file>'`; an unquoted path cuts the rest of its line; a bare file name with
    such an extension becomes `<file>`
- Scrubbing a path with spaces can only remove too much, not too little. A message that quotes other user content (not a path)
  is not recognized; the app's own messages hold ids, not names.

### `ICrashReportStore` / `CrashReportStore` (`Services`)
- `Write(Exception, bool endsApp)`: never throws (R1.4). File name: `<UTC time>-<random>` with `.new.txt` for a crash,
  `.log.txt` for a background error. Then keeps the 5 newest (R4.1). Unique names, so parallel writes cannot collide (R4.2).
- `TakeUnannounced()`: returns the text of the newest `.new.txt` and renames all of them to `.txt`, before the dialog is shown,
  so that a crash in the dialog cannot loop. Unreadable or oversized files (over 1 MB) are skipped. Never throws.
- `Folder`.

### `CrashReporting.Install(ICrashReportStore)` (`Services`, public entry for the heads)
- `AppDomain.CurrentDomain.UnhandledException`: write as crash (covers the UI thread on desktop).
- `TaskScheduler.UnobservedTaskException`: write as background error (R2).
- The same exception object is written once.

### Heads
- Desktop `Program.Main`: install before Avalonia starts.
- Android `Application`: install in the constructor path, and also hook `AndroidEnvironment.UnhandledExceptionRaiser`, where
  managed exceptions on Java callbacks arrive. `MainActivity` sets `PressToShapeApp.ShareText` (an `ACTION_SEND` intent with
  `text/plain`).

### Dialog
- `CrashReportViewModel`: message; commands Copy report, Open log folder (desktop only), Share (only with a sharer), Close.
  A failed action shows an inline text (R5.7).
- `ICrashDialogs`: `AvaloniaCrashDialogs` + `CrashReportWindow` (desktop), `OverlayCrashDialogs` + `CrashReportDialogHost`
  (tablet); shared `CrashReportView`.
- `ISystemClipboard.WriteTextAsync(string)` returning whether it worked.

### Start flow
- `FileServices` gets optional `CrashReports` and `CrashDialogs`; without them nothing happens (tests, tools).
- Desktop `EditorShellViewModel.StartAsync`: recovery, then the announcement, then the new document dialog unless a drawing was
  restored. If the recovery dialog ended the app, nothing is announced and the report waits.
- Tablet `TabletShellViewModel.StartAsync`: after the old copies became drawings and the gallery is refreshed.

## Error Handling

1. **Disk full or folder not writable while crashing:** swallowed; the app ends as today.
2. **Damaged report at start:** skipped; start goes on.
3. **Copy, open or share fails:** the dialog says so and stays open.
4. **Crash before the first window on every start:** reports are written and kept to 5; the message cannot be shown, the files
   are still there. The manual names the folder.

## Testing Strategy

- Unit tests: scrubbing (Linux, Windows and Android paths, quoted and unquoted, spaces, own source files stay), report content,
  keeping 5, take once, damaged files, `Write` not throwing. The store is tested against a temporary folder, as
  `LocalRecoveryStoreTests` does.
- View model and start order tests with fakes on both layouts.
- Manual: a temporary, never committed trigger to crash the desktop app and the tablet app once; check report, message and the
  three actions. Android needs the real tablet.

## Documentation

A manual page section (where reports are, what they hold), screenshots unchanged unless the manual shows the dialog, German
texts in `de.po`, decision 29 in `tech.md` for the local crash report.
