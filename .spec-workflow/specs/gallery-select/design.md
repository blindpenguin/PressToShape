# Design Document: Select mode in the gallery

## Overview

The gallery view model gets a mode and a delete of the ticked tiles; the view shows one of two header rows and a tick on
each tile. The library is unchanged: ticked drawings are deleted one after the other with `IDrawingLibrary.Delete`.

## Steering Document Alignment

- **tech.md**: no new dependencies.
- **structure.md**: state and commands in `ViewModels/Tablet`, markup in `Views/Tablet`, colors and sizes in the theme.

## Code Reuse Analysis

- `GalleryViewModel.ChangeLibraryAsync`: runs the deletes off the UI thread, lists again and reports a failure once.
- `MessageDialogViewModel.ForDeleteDrawing`: used as it is for one drawing; a sibling `ForDeleteDrawings(count)` for more.
- `DeleteCopyAsync`: the same steps remove a ticked unreadable copy.
- `TabletShellViewModel.RequestBackAsync`: the existing order of things Back closes.

## Components and Interfaces

### `GalleryViewModel.Select.cs` (new partial)
- `IsSelecting`, `SelectedCount`, `SelectionText` ("{0} selected"), `CanSelect` (tiles exist and not selecting).
- Commands: `Select`, `SelectAll`, `CancelSelection`, `DeleteSelected` (enabled when something is ticked).
- Setting `IsOpen` leaves the mode (R1.8).
- A listing that happens while selecting (a drawing arriving from another app) keeps the ticks by id. Unreadable copies
  get one id each when they are added, so their ticks stay too.
- Deleting: each drawing is tried on its own; if one fails the others still go, then the failure is thrown so that
  `ChangeLibraryAsync` reports it once (R2.5).

### `GalleryItemViewModel`
- `IsSelected`, `IsSelecting` (set by the gallery), and `AccessibleName`: the name, with ", selected" when ticked.

### `GalleryView`
- Header: New, Import, Select; in the mode the count, Select all, Delete, Cancel.
- Tile click: toggles `IsSelected` in the mode, opens otherwise.
- In the mode the ⋮ button is hidden and the tile has no context menu.
- A ticked tile shows a check mark icon in its corner and an accent border.

### `TabletShellViewModel`
- Back leaves select mode before it would leave the app, after the dialogs.

## Data Models

No stored data changes.

## Error Handling

- A delete that fails: the existing "The operation could not be done." message; the drawing stays listed.

## Testing Strategy

- View model: entering, ticking, select all, cancel, one and many deletes, refused confirmation, a failing delete, an
  unreadable copy, a listing while selecting, reopening.
- Shell: Back leaves the mode and the app stays.
- Headless view: header rows, tap ticks instead of opening, no menu in the mode.
- Device: tick two test drawings and delete them on the tablet.
