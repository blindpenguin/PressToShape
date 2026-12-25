# Design Document

## Overview

The tablet keeps one shell and one editor. The gallery is a full-screen view over it, like the dialogs the tablet already shows inside the layout. A **drawing library** stores the drawings in the app's data folder, and a **drawing saver** keeps the open one up to date. The desktop keeps its current start, save and recovery paths. Requirement IDs refer to `requirements.md`.

## Steering Document Alignment

- `tech.md`: local files only, no database, stored content is untrusted, Android verified on the real tablet. No new packages.
- `structure.md`: logic in `Workspace/`, platform access behind interfaces in `Services/`, view models in `ViewModels/Tablet/`, views in `Views/Tablet/`, the Android head only passes values through.
- After implementation, `tech.md` gets one decision for the drawing library (through the approval flow).

## Code Reuse Analysis

- `ProjectFile`: stored drawings are plain `.p2s` files (read and write, limits, validation).
- `AutosaveSchedule` (10 s / 30 s) and `TextEditResult.Snapshot` (text being typed): used by the saver.
- `RecoveryFile`, `IRecoveryStore`: read old copies once for the migration (R9).
- `DocumentExporter`: renders thumbnails as PNG.
- `OverlayDialogHost`: rename dialog. `MessageDialogHost`: delete question and errors.
- `NewDocumentViewModel`, `TabletNewDocumentView`: the size dialog, with the open and recent part hidden.
- `IFileDialogs`, `IFileStore`: Import and Save a Copy.
- `EditorState.ReplaceDocument`, `ZoomPercent`, `PanX`, `PanY`: open a drawing and restore its view.

## Architecture

```mermaid
graph TD
    MainActivity -- resume state --> App[PressToShapeApp]
    App --> Shell[TabletShellViewModel]
    Shell --> Gallery[GalleryViewModel]
    Shell --> Saver[DrawingSaver]
    Gallery --> Library[IDrawingLibrary]
    Saver --> Library
    Library --> Disk[(drawings folder)]
```

The gallery is open or closed; while it is closed, the editor shows the open drawing.

- **Open a tile:** read from the library, `ReplaceDocument`, start the saver on that id, fit, close the gallery.
- **Leave (button or Back):** save now, render the thumbnail, stop the saver, open the gallery. If the save fails, ask (R3.7).
- **New:** size dialog; on confirm, leave the current drawing as above, then start an empty document with a name and no id.

## Components and Interfaces

### IDrawingLibrary, LocalDrawingLibrary (`Services/`)
- **Purpose:** store drawings, one folder each: `drawings/<id>/drawing.p2s`, `info.json`, `thumb.png`.
- **Interfaces:** `List()`, `Read(id)`, `Create(name, bytes)`, `Write(id, bytes)`, `SetName(id, name)`, `Duplicate(id, name)`, `Delete(id)`, `ReadThumbnail(id)`, `WriteThumbnail(id, png)`.
- Every file is written to a temporary file and then moved over the old one (reliability NFR). `List()` reads only `info.json` (performance NFR).

### DrawingNames (`Workspace/`)
- Pure rules: the next "Untitled" name, and the next free number for a clashing name (R2.3, R5.2).

### DrawingSaver (`Workspace/`)
- **Purpose:** save the open drawing (R3). Ticked once a second, like autosave.
- **Interfaces:** `Start(id or null, name)`, `TickAsync()`, `SaveNowAsync()`, `FlushNow()`, `Stop()`, `Id`, `Name`.
- Without an id, the first change creates the library entry (R2.4). Writes are ordered as in `AutosaveController`. One error message per opened drawing (R3.6).
- `AutosaveController` stays as it is for the desktop. A shared base is not worth it: the recovery copy is removed when nothing is unsaved, a drawing never is.

### GalleryViewModel, GalleryItemViewModel (`ViewModels/Tablet/`)
- Tiles newest first, empty state, New, Import, and per tile Rename, Duplicate, Save a Copy, Delete (R1, R5, R7). An unreadable drawing offers Delete only (R9.3).
- Missing or outdated thumbnails are rendered one after the other in the background after the list is shown.

### GalleryView, RenameView (`Views/Tablet/`)
- A scrolling grid with New and Import fixed above it. Each tile has a "⋮" button; a long press opens the same menu. Sizes in `Theme.axaml`.

### RecoveryMigration (`Workspace/`)
- At start: each readable claimed copy is created in the library, then deleted. An unreadable one becomes an unreadable tile; deleting the tile deletes the copy (R9).

### ResumeState (`Workspace/`) and the Android head
- A short text: drawing id, zoom, pan. `PressToShapeApp` gets `ResumeState` (in) and `CaptureResumeState` (out).
- `MainActivity` writes it in `OnSaveInstanceState` and reads it in `OnCreate`. Android keeps this only when it ends the app itself; after swiping the app away or leaving with Back there is none, which gives R6.1 and R6.2 without own bookkeeping.
- **Guard (R6.3):** before reopening, a marker file is written; it is removed after the first successful tick of the reopened drawing. If it is still there at start, the gallery is shown and the marker removed.
- The view is applied after the canvas has its size, instead of the first fit.

### Changes to existing parts
- `TabletShellViewModel`: gallery state, start flow, leave flow, Back order (dialogs, actions panel, flyouts, side panel, then leave the drawing; in the gallery, leave the app). No recovery dialog and no unsaved question on the tablet.
- `EditorShellViewModel`: the tablet starts without recovery store and autosave controller; New and the document name can be overridden.
- `DocumentFileService`: show the size dialog without the unsaved question, and report the chosen size to the caller.
- `ActionsPanelViewModel`: File tab with New, Save a Copy, Export, Document Settings (R8.1).
- `TabletToolbarViewModel` / view: gallery button, drawing name without star (R4.1, R8.2).
- Tablet settings: no autosave switch (R8.3).
- `AppLayout`: creates the library for the tablet. Removed on the tablet: `RecoveryDialogHost` and `OverlayRecoveryDialogs`.

## Data Models

### DrawingInfo (`info.json`)
```
format: "PressToShape.Drawing", version: 1
name: string
changedAt: time
thumbnailAt: time or absent    // older than changedAt: render again
```
The folder name is the id (a GUID). `.p2s` content is unchanged.

## Error Handling

1. **Save fails:** previous version stays, one message, retry on the usual times; on leaving, ask whether to lose the changes (R3.6, R3.7).
2. **Drawing or info unreadable:** tile marked unreadable, Delete only. A missing `info.json` with a good `.p2s` gets the next "Untitled" name instead.
3. **Import of a bad file:** the existing open-error reasons, nothing added (R7.3).
4. **Thumbnail fails:** a neutral placeholder; the drawing still opens.
5. **Migration fails for a copy:** the copy stays and is tried again at the next start (R9.2).
6. **Library cannot be listed:** error message and an empty gallery; New still works.

## Testing Strategy

- **Unit:** `DrawingNames`, `DrawingSaver` with a fake library and clock, `GalleryViewModel`, `RecoveryMigration`, `ResumeState`, the shell's start, leave and Back flows. `LocalDrawingLibrary` against an in-memory or temporary folder as the existing local store tests do.
- **Headless:** gallery grid, tile menu, empty state, top-bar button.
- **Device:** start, open, autosave, Back chain, Import, Save a Copy, and return after ending the process with `adb shell am kill`.
