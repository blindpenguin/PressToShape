# Design Document

## Overview

The preset already exists: `EditorState.DefaultAppearance` is what new paths and basic shapes get, and `PropertiesViewModel` edits it when nothing is selected. This design opens the stroke width field to it, and gives the toolbox squares a view model and view that work through the same colour fields.

Note on R1.4: the app has no Pencil tool. The criterion applies to Pen, Rectangle and Ellipse.

## Steering Document Alignment

- tech.md / structure.md: view models in `ViewModels/Editor`, views in `Views/Editor`, `Core` gets only two history step types. No new packages.

## Code Reuse Analysis

- `EditorState.DefaultAppearance`: the preset, already used by `CanvasInteraction` and `.Pen`.
- `PropertiesViewModel.Fill` / `Stroke` (`ColorFieldViewModel`): preview, one undo step, "none", mixed, selection or preset.
- `PropertiesViewModel.SetColorNow`: basis for swap and reset. `SelectionEditor.Apply` records no step when nothing changes (R3.5).
- `TabletColorSwatchViewModel`: the pattern of a small view model that reads the Properties fields.
- `PaintBrushConverter`: paints the squares, including gradients.

## Architecture

```mermaid
graph TD
    SwatchesView --> SwatchesViewModel --> PropertiesViewModel
    SwatchesView --> ColorPickerView
    PropertiesView --> ColorPickerView --> PropertiesViewModel
    PropertiesViewModel --> EditorState.DefaultAppearance
```

## Components and Interfaces

### Stroke width preset (R1)
- `PropertiesViewModel`: the `StrokeWidth` field changes the selection, or `DefaultAppearance` when nothing is selected (same shape as `SetColorNow`). `RefreshValues` shows the preset width instead of disabling the field. Opacity stays disabled.

### `ColorPickerView` (new, `Views/Editor`)
- The content of the Fill and Stroke flyouts, moved out of `PropertiesView`: colour view, hex box, add to palette, pick from canvas, recent colours, with their code-behind.
- `DataContext` is `PropertiesViewModel`. A `Target` property (fill or stroke) chooses the field. `ShowNone` adds the "None" button (toolbox only, R2.2).
- `Open()` and `Close()` are called by the flyout of the host (begin and end of the edit). `PickStarted` asks the host to hide the flyout.

### `SwatchesViewModel` (new, `ViewModels/Editor`)
- `Properties`, plus `SwapColorsCommand` and `ResetColorsCommand`, which call new `PropertiesViewModel.SwapColors()` / `ResetColors()`.
- Both commands follow `Properties.ShowFillAndStroke` for their enabled state (R2.5).
- Replaces the two placeholder commands of `ToolboxViewModel`.

### `SwatchesView` (changed)
- The two placeholders become buttons that show `Fill.Paint` / `Stroke.Paint` (empty with outline for none, a "?" for mixed) and open a flyout with `ColorPickerView`.
- The stroke square is a ring (hollow), so it reads as stroke.

### Wiring
- `ToolboxViewModel` gets a `Swatches` property through its constructor. `EditorShellViewModel` creates the toolbox after the inspector. `ToolboxView` sets `DataContext="{Binding Swatches}"` on `SwatchesView`.

### Swap and reset (R3)
- Swap: `appearance with { Fill = appearance.Stroke, Stroke = appearance.Fill }` for each shape, or on the preset.
- Reset: `Fill` and `Stroke` of `Appearance.Default`. Width, cap, join, dashes and opacity are untouched.
- New `HistoryStepType.SwapColors` and `ResetColors`, named in `HistoryStepNames`.

## Data Models

No new data. No file format change.

## Error Handling

- Invalid width or hex text: handled by `NumberFieldViewModel` and `HexColorBox` as today.
- Selection without fill and stroke (images only, generator, mirror, mask group): squares and buttons disabled.

## Testing Strategy

- `PropertiesViewModelTests`: preset width set and shown, no history step, field still edits a selection, opacity disabled.
- `DefaultAppearanceTests`: a drawn rectangle and a pen path get the preset width.
- `SwatchesViewModelTests` (new): swap and reset on selection, preset, gradient, none; one step; no step without change; disabled cases. The placeholder test in `ToolboxViewModelTests` is removed.
- Headless: the toolbox square opens the picker and "None" removes the fill; `PropertiesViewColorTests` keeps passing after the move.
- Manual page about colours updated, screenshots rendered again, German texts added, code index regenerated.
