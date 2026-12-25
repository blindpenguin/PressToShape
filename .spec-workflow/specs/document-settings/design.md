# Design Document

## Overview

A Core method resizes the artboard around an anchor. A small dialog, built like the Export dialog, collects the size and anchor. No new dependencies.

## Steering Document Alignment

The document change is in Core, the view models and dialog services in App. Dependencies keep pointing `App -> Core`.

## Code Reuse Analysis

- `ShapeTree.Translate`: moves shapes, groups, mirrors and generators. Gradients are relative to their box and need nothing.
- `DocumentSize` (units, limits) and `NumberParsing`, as in `NewDocumentViewModel`.
- `IExportDialogs` with `AvaloniaExportDialogs`, `OverlayExportDialogs` and `ExportDialogHost`: the pattern for window and overlay.
- `EditorState.Edit` (one undo step), `FitToWindow`.

## Components and Interfaces

### Core: `Document.ResizeArtboard(width, height, anchorX, anchorY)`
- The anchors are 0, 0.5 or 1. Offset = (new size − old size) × anchor, per axis.
- Translates every shape of every layer (also hidden and locked) and moves vertical guides by the x offset, horizontal ones by the y offset.
- Returns the same document if the size is unchanged. `HistoryStepType.ChangeArtboardSize` names the step.

### App: `Workspace/SizeText`
- The parsing, formatting, unit conversion and error text now private in `NewDocumentViewModel` move here, so both dialogs behave the same (R2.2).

### App: `DocumentSettingsViewModel`
- Width and height texts, unit, orientation, anchor (center at the start), errors, `ApplyCommand`, `CancelCommand`, `CloseRequested`.
- Each field keeps the exact px of the document until the user types in it, so an untouched value is applied unrounded. Orientation swaps them with the texts.
- The last unit is read from and, on Apply, written to `AppSettings.DocumentSettingsUnit`.

### Dialog
- `DocumentSettingsView` (shared), `DocumentSettingsWindow` (desktop), `DocumentSettingsDialogHost` (tablet overlay, also closed by Back).
- `IDocumentSettingsDialogs` with an Avalonia and an overlay implementation, passed in `FileServices`, wired in `AppLayout`.
- The anchor grid is nine radio buttons with accessible names ("Top left" … "Bottom right"), styled in `Theme.axaml`. Apply is the default button, Cancel closes on Escape.

### Command
- `EditorShellViewModel.DocumentSettingsCommand`, added to `FileMenuCommands`; entries in `MenuBarViewModel` (File) and `OverflowMenuViewModel`.
- Disabled while `IsDragInProgress` and without dialogs.
- Before opening it commits a text edit and finishes an unfinished pen path, which would otherwise keep its old position.
- On Apply: `State.Edit(...)`, then `FitToWindow()` if the document changed.

## Data Models

The project file already stores the artboard size; the format does not change. One new optional setting for the unit.

## Error Handling

- Invalid sizes show the New Document error texts and disable Apply.
- A missing or unreadable unit setting means px.

## Testing Strategy

- Core: each anchor; grow and shrink; groups, mirrors, generators, hidden and locked shapes, guides; unchanged size.
- `DocumentSettingsViewModel`: start values, units, orientation, untouched values stay exact, validation, remembered unit, cancel.
- Shell: one undo step, unchanged size adds none, view fits, pen path and text edit are finished, menu entries and enabled state.
- Headless: the view's anchor buttons and default/cancel keys.
- Manual page, screenshots, `limitations.md`, `feature-gap.md`, code index.
