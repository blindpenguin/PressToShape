# Design Document

## Overview

A new tool `Tool.Brush` records pointer samples (position, pressure) during a drag. On release, pure Core code turns them into a `PathShape`: in line mode a fitted centerline, in filled-outline mode the fitted outline of the swept brush. Nothing else in the document model, project file or export changes, because the result is an ordinary path (R4.4).

## Steering Document Alignment

### Technical Standards (tech.md)
Geometry is in Core without Avalonia; Clipper2 is reused (decision 20); no new package. tech.md gets decision 25 (freehand brush, stylus pressure), and "Input handling" under Open Technical Decisions keeps only tilt and palm rejection.

### Project Structure (structure.md)
`Core/Brush/` (new, geometry), `App/Workspace/` (interaction, preferences), `App/Controls/` (preview and cursor), `App/ViewModels/Editor/` and `App/Views/Editor/` (options). Dependencies stay `App -> Core`.

## Code Reuse Analysis

### Existing Components to Leverage
- **`PathShape.Create`, `DocumentSubPath`**: the result.
- **Clipper2** (`Clipper.Union`): merges the pieces of a filled stroke.
- **`Flattening`, `Bezier`, `PointMath`**: curve math and test measurements.
- **`EditorState.WithDrawnShape`, `CanDraw`**: placement in the layer, mirror or mask group, as the pen does (R1.9).
- **`CanvasInteraction` drags** (`BeginDrag`, `EndDrag`, `Cancel`, `Abort`): interruption (R1.8). `Escape` is added to the drags that `CanvasAreaViewModel.KeyPressed` aborts.
- **`SnapPreferences` pattern, `ISettingsStore`**: `BrushPreferences`.
- **`PropertiesSections`, `NumberFieldViewModel`, `CollapsibleSection`**: the tool options.
- **`ToolDefinitions`, `ToolGroups`**: desktop column (Pen, Brush, Node) and the tablet Pen group, key `B` (R1.1, R1.2).

### Integration Points
- **Pointer input** (`CanvasAreaView`): passes pressure for pen pointers only, and every intermediate point of a move event.
- **Settings file**: new entries `brushMode`, `brushWidth`, `brushSmoothing`, `brushTaper`, `brushPressure`, read as untrusted input.
- **History**: new `HistoryStepType.DrawBrush` ("Brush Stroke").

## Architecture

```mermaid
graph TD
    V[CanvasAreaView: position, pressure] --> VM[CanvasAreaViewModel]
    VM --> I[CanvasInteraction.Brush]
    I -->|samples, preview| S[EditorState.BrushStroke] --> C[Canvas draws the preview]
    I -->|release| B[BrushStrokes in Core] --> P[PathShape] --> D[document, one step]
```

## Components and Interfaces

### Core: `Brush/BrushStrokes`
- **Purpose:** samples to sub-paths.
- **Interfaces:** `Line(samples, smoothing, pixelSize, closeDistance)` returns one `DocumentSubPath?`; `Filled(samples, options, smoothing, pixelSize)` returns closed sub-paths (empty if nothing). `pixelSize` is document units per screen pixel; `options` holds width, taper, pressure.
- **Steps, line mode:** drop repeated points; smooth; split at sharp corners; fit cubics; close if the end is within 8 screen px of the start and the stroke was farther than 16 px from it in between (R2.3).
- **Steps, filled mode:** smooth; resample; give each point a radius; for each pair of neighbours take the convex hull of their two circles; union all with the non-zero rule; fit each resulting contour. The union fills self-crossings and keeps real loops open (R3.9).

### Core: `Brush/StrokeSmoothing`
- Weighted average along the arc length, ends kept fixed. The window is `smoothing % × 24` screen px. Points where the direction turns by more than 60° over that distance are corners: smoothing does not cross them and the fit keeps a corner node (R4.3).

### Core: `Brush/CubicFitter`
- Least-squares cubic fitting with recursive splitting (Schneider, Graphics Gems 1990). Error limit: `0.5 + smoothing % × 3` screen px for a line. The contours of a filled stroke are always fitted within 0.5 screen px, so that smoothing (applied to the centerline) never changes the width. Joints are smooth nodes, corners are corner nodes (R4.2). Closed contours are fitted as closed.

### Radius rules (filled mode)
- Base radius = width / 2.
- Pressure on and reported: × `0.1 + 0.9 × pressure` (R3.5, R3.6).
- Taper on: each end narrows to 0.25 px of width over `4 × width`, at most half the stroke length (R3.4).
- A single point gives a circle of four cubic nodes, without taper (R3.8).

### App: `Workspace/CanvasInteraction.Brush.cs`
- `DragType.Brushing`. A press starts if `CanDraw`; moves append samples; nothing snaps (R1.7). The press clears the selection (R1.5).
- Release: a drag under 2 screen px is a click (dot in filled mode, nothing in line mode). Otherwise build the shape, then `Edit(DrawBrush, WithDrawnShape)` without selecting it.
- Appearance, line mode: `DefaultAppearance` with `Fill = null` (R2.1). Filled mode: the stroke paint, else the fill, else the default stroke color, as the fill; no stroke; the default opacity (R3.1, R3.2). A gradient paint is carried over.
- `Cancel` and `Abort` drop the samples, because nothing is added before the release.

### App: preview
- `EditorState.BrushStroke`: the samples and settings while dragging, or null.
- Filled mode draws the same hulls (without union and fitting) as one non-zero geometry; line mode draws the smoothed polyline with the stroke. Reflections of an entered mirror are drawn too. The preview may differ from the result by the fitting tolerance.

### App: `Workspace/BrushPreferences`
- `Mode` (default Line), `Width` (1–200, default 8), `Smoothing` (0–100, default 50), `TaperEnds`, `UsePressure` (default on). Saved on change (R5.3). `WidenStep(width, direction)`: 1 px up to 10, 2 px up to 30, 5 px up to 80, then 10 px.

### App: tool options
- New section "Brush" in the Properties panel (desktop and tablet): Mode (two choice buttons), Width, Taper ends, Use pressure (filled mode), Stroke width (line mode), Smoothing (number field, %). The Appearance section is shown for the brush too.
- The line-mode Stroke width field edits `DefaultAppearance.StrokeWidth`, because the Appearance field is empty without a selection.

### App: keys `[` and `]`
- Handled by the typed character (`KeySymbol`), not the physical key, so keyboards where they need AltGr (German) work. Only without a selection edit in a text field, and only while the Brush is active (R5.2). In line mode the same steps change the stroke width, from 1 px up.

### App: pointer (desktop)
- `CanvasCursorType.None` hides the pointer and the canvas draws a ring of the stroke width at the zoom, in a light and a dark line so it shows on any color. Under 6 screen px of diameter the crosshair cursor is used instead (R6). New theme brushes, no hardcoded colors. The ring is hidden when the pointer leaves the canvas.

## Data Models

```
BrushSample   { double X, Y; double? Pressure }        // document units; null when not reported
BrushOptions  { double Width; bool TaperEnds; bool UsePressure }
BrushModeType { Line, Filled }
```

## Error Handling

1. **Degenerate movement** (standing still, back and forth, a straight line): handled as a click, a zero-width or zero-height path, or a normal outline; never an exception.
2. **Non-finite positions**: the sample is skipped.
3. **Very long strokes**: resampling limits the pieces to 5,000 points; the spacing grows for longer strokes.
4. **Layer hidden or locked**: the drag does not start, as for the other drawing tools.
5. **Damaged settings values**: each falls back to its default.

## Testing Strategy

### Unit Testing
- Core: line follows the samples within the tolerance; node count far below sample count; corners kept; closing rule; filled outline width, taper, pressure, dot, self-crossing filled, loop open; degenerate input; 2,000 samples under 500 ms.
- App: preferences (defaults, limits, persistence, damaged values), interaction (one step, not selected, appearance per mode, interrupted drag, mirror, no snapping), keys and step sizes, Properties section visibility, `PropertiesSections` covers the tool.

### Integration Testing
- Headless: pen pressure reaches the sample; `[` typed as a character changes the width; the preview and ring render.

### End-to-End Testing
- Desktop run with the mouse. Stylus pressure and finger drawing are checked by the owner on the tablet. The manual gets a Brush page or section, shortcuts and new screenshots.
