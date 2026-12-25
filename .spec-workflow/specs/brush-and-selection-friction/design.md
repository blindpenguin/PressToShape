# Design Document

## Overview

Three small changes to `CanvasInteraction`. No new types, settings, texts, dependencies or Core changes.

## Steering Document Alignment

- tech.md: decision 25 (the brush makes ordinary paths) is unchanged.
- structure.md: the logic stays in `PressToShape.App/Workspace`, testable without a UI.

## Code Reuse Analysis

- `SelectableTargetAt` and `EditorState.ToggleSelected`: what a Shift+click does today.
- `CanvasInteraction.Abort()`: ends a resize or rotation and puts the document back, without an undo step.
- `ClickPixels`: how far the pointer may move and still count as a click.
- `Document.ArtboardWidth` / `ArtboardHeight`: the artboard is the box from (0, 0) to these.

## Components and Interfaces

### R1: brush color (`CanvasInteraction.Brush.cs`)

`BrushFill` becomes `Fill ?? Stroke ?? Appearance.Default.Stroke`. The result and the preview both use it already, so they stay alike. A gradient fill is used as it is, like a gradient stroke today.

### R2: no dot beside the artboard (`CanvasInteraction.Brush.cs`)

A private check: the stroke is still a click (every sample within reach of the first), the mode is filled outline, and the first sample lies outside the artboard.

- `BrushShape` returns no shape then, so there is no path and no undo step.
- `ShowBrush` shows no preview then, so no dot flashes while the button is down. As soon as the pointer moves away, the preview appears as usual.

The press still clears the selection, as every brush press does.

### R3: Shift+click on a handle (`CanvasInteraction.cs`)

- `PressWithSelectTool`: when a handle is hit and Shift is held, remember "Shift press on a handle" together with the ID of the object under the pointer (or none), then start the handle drag as today.
- `PointerMoved`: while that is remembered and the pointer is within `ClickPixels` (on screen) of the press, show no resize or rotation. Once it has been farther away, forget it: from then on it is an ordinary drag, also if the pointer comes back.
- `PointerReleased`: if it is still remembered, call `Abort()` and toggle the object if there is one. Snapping therefore cannot change anything on a mere click.
- `EndDrag` forgets it, so a cancelled drag leaves nothing behind.

```mermaid
graph TD
    P[Shift press on a handle] --> M{moved more than ClickPixels?}
    M -- yes --> R[resize or rotate as today]
    M -- no, released --> T[restore document, toggle the object under the pointer]
```

## Data Models

None.

## Error Handling

1. **A second finger or a tool change during the press:** the existing `Abort` and `EndDrag` paths apply; the selection is not toggled.
2. **The object under the pointer is in a locked or hidden layer:** `SelectableTargetAt` does not return it, so nothing is toggled.

## Testing Strategy

- `CanvasInteractionBrushTests`: fill color, gradient fill, the fallbacks, line mode unchanged, defaults unchanged; click outside (no shape, no step, no preview), on the edge, inside; a drag fully outside.
- `CanvasInteraction` selection tests: Shift+click on a resize and on a rotate handle adds and removes; no object under the pointer; small jitter with snapping on changes nothing; Shift+drag still resizes and rotates; a click without Shift as today.
- Manual: `docs/manual/drawing.md` (selection and brush); the code index is regenerated.
