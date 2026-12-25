# Design Document

## Overview

Two parts: cap and join become two more values of `Appearance` (R1), and the editor keeps one copied `Appearance` that can be written onto the selection (R2, R3). No new packages.

## Steering Document Alignment

- **tech.md**: the data is in `Core` without UI dependencies; views stay thin.
- **structure.md**: new files go into the existing `Core/Shapes`, `App/Workspace` and `App/ViewModels/Editor` folders.

## Code Reuse Analysis

- `Appearance`: already copied by duplicate, paste, path operations, generator and mirror copies and expand, so cap and join travel with it (R1.9).
- `SelectionEditor.Apply` and `SelectionQueries.SelectedLeaves`: how a color reaches shapes; used for cap, join and paste.
- `PropertiesViewModel.SetColorNow`: the pattern "selection, else `DefaultAppearance`".
- `SelectionValues`: gives one value or "mixed".
- `EditMenuCommands`, `EditShortcut` in `DesktopShellView`: where Edit commands and shortcuts are added.
- `MaskGeometry.StrokeReach`: already assumes the canvas miter limit of 10, which also covers square caps.

## Architecture

### R1: Caps and joins

- `Core/Shapes/StrokeCapType.cs` (`Flat`, `Round`, `Square`) and `StrokeJoinType.cs` (`Sharp`, `Round`, `Bevel`); `Appearance.StrokeCap` and `StrokeJoin`, defaults `Flat` and `Sharp`, undefined values rejected.
- File format: optional `strokeCap` (`"round"`, `"square"`) and `strokeJoin` (`"round"`, `"bevel"`), written only when not the default. Another text is invalid data. `FormatVersion` stays 2; an older version ignores them and drops them on save.
- SVG: `stroke-linecap` and `stroke-linejoin` when not the default. With a sharp join, `stroke-miterlimit="10"` is written, because the canvas uses 10 and SVG would use 4. This also changes the export of existing drawings: very sharp corners then look in SVG as they already do on the canvas.
- Canvas: one helper creates the `ImmutablePen` with width, cap, join and miter limit 10; used for shapes, paths, text and lines without area. `ScreenShape` carries the two values as it carries `StrokeWidth`. A dot keeps being drawn round.
- Properties panel: the two disabled buttons become enabled and open a `MenuFlyout` with three checked items. The button shows a small drawn icon of the current choice, a dash when mixed, and names the value in its tooltip. They are hidden with the fill and stroke fields and are usable without a selection (they set `DefaultAppearance`).

### R2, R3: Copy and Paste Appearance

```mermaid
graph TD
    A[Edit menu / Ctrl+Alt+C, V] --> B[AppearanceEditor]
    B -->|copy| C[EditorState.CopiedAppearance]
    C -->|paste: one history step| D[Document]
```

- `EditorState.CopiedAppearance` (`Appearance?`): editor state like `Clipboard`, so it survives New and Open.
- `Workspace/AppearanceEditor.cs`:
  - `CanCopy`: one selected object that is no group, or is a live group. No drag or text edit running.
  - `Copy()`: stores its `Appearance`.
  - `CanPaste`: something is stored and a target exists.
  - `Paste()`: replaces `Appearance` of every target in one step `PasteAppearance`.
- Targets: `SelectedLeaves`, but walking the selection so that a hidden or locked shape and everything below it is left out (R3.5). A selected generator or mirror gives its sources through the same walk.
- Gradients are stored relative to the shape's box, so they fit every target without extra work (R3.6).
- `EditorShellViewModel`: `CopyAppearanceCommand`, `PasteAppearanceCommand`; `EditMenuCommands` gets both. Menu items "Cop_y Appearance" and "Paste Appearanc_e" after "Paste in Place" (the letters are checked against the menu's other mnemonics). The tablet overflow menu does not list them.

## Components and Interfaces

| Component | Interface | Depends on |
|---|---|---|
| `Appearance` | `StrokeCap`, `StrokeJoin` | - |
| `AppearanceEditor` | `CanCopy`, `Copy()`, `CanPaste`, `Paste()` | `EditorState` |
| `StrokeOptionViewModel<T>` | current value or mixed, `Choose(T)` | `PropertiesViewModel` |

## Data Models

```
Appearance
  + StrokeCap:  Flat | Round | Square   // default Flat
  + StrokeJoin: Sharp | Round | Bevel   // default Sharp
```

## Error Handling

1. **Unknown cap or join in a file**: the file is reported as invalid, as for other bad values.
2. **Nothing to change on paste**: no history step.

## Testing Strategy

- **Core**: `Appearance` defaults and validation, file round trip and bad values, SVG attributes, cap and join kept by path conversion, generator and mirror expand.
- **App**: the panel values (single, mixed, defaults), `AppearanceEditor` (enabled states, groups, mirror, generator, live shape, locked and hidden, no-op), menu items and shortcuts, `ScreenShape` values.
- **Visual**: the three caps and joins on the canvas and in the exported SVG.
- **Manual**: update `appearance.md` and `shortcuts.md`; render the screenshots again.
