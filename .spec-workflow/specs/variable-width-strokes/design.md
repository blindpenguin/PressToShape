# Design Document

## Overview

Each sub-path of a `PathShape` gets a list of **width points**. Core turns path plus width points into the area of the stroke. The canvas, the raster and PDF exports, SVG export, hit testing and Stroke to Path all use that one geometry. Lines without width points keep today's code paths.

## Steering Document Alignment

### Technical Standards (tech.md)
No new dependency. Clipper2 stays behind `BooleanEngine`.

### Project Structure (structure.md)
Data and geometry in `Core` (`Shapes/`, `PathOperations/`), tool logic in `App/Workspace`, drawing in `App/Controls`, panel in `App/ViewModels/Editor`.

## Code Reuse Analysis

- **`StrokeOutliner` / `PieceBuilder`**: already builds segment pieces, joins, caps and dashes. It gets a half width **per vertex** instead of one for the line. This gives R6.3 and R6.5 without a second outliner.
- **`CanvasScene` / `DocumentCanvasControl`**: PNG, JPEG, WebP and PDF are drawn from the same scene (`PictureControl`), so one canvas change covers them.
- **`CubicFitter`, `StrokeSmoothing`, `BrushStrokes.Center`**: the Brush keeps its smoothing and fitting. `BrushStrokes.Dot` is kept; the rest of `BrushStrokes.Filled.cs` goes.
- **`CanvasInteraction.Gradient.cs`**: model for a tool with its own canvas handles.
- **`ConditionalWeakTable` memo** as in `LiveShapeGeometry`: outline cached per immutable shape instance.

## Architecture

```mermaid
graph TD
    W[SubPath.Widths] --> P[WidthProfile: width at any length]
    P --> O[StrokeOutliner pieces]
    O --> C[Canvas, PNG, JPEG, WebP, PDF]
    O --> U[union and fit] --> S[SVG, Stroke to Path]
    O --> H[hit test]
    T[WidthTransfer] --> W
```

### Where the data lives
On the sub-path, not in `Appearance`: a point belongs to a place on one line, and reverse, combine, break apart and mirror work on sub-paths. A position is `segment index + share of that segment's arc length` (R5.1), so moving other segments changes nothing.

## Components and Interfaces

### Core
| Component | Purpose |
|---|---|
| `Shapes/WidthPoint.cs` | `readonly record struct WidthPoint(double Position, double Factor)`, Factor 0 to 10,000 (1,000,000 %: a safety bound, not a design limit) |
| `SubPath.Widths`, `DocumentSubPath.Widths` | init-only, default empty, sorted by position. `Create`, `Rebuilt`, `PathBuffer`, `WithRotationApplied` pass them through |
| `Shapes/WidthProfile.cs` | factor at any arc length. Monotone cubic interpolation (no overshoot, never below 0). Virtual 100 % points at open ends without a point; a single point on a closed line gets a virtual 100 % point half a lap away |
| `Shapes/WidthEditing.cs` | add, set, move, delete, clear |
| `Shapes/WidthPresets.cs` | the presets of R3 |
| `Shapes/WidthReduction.cs` | reduces samples to few points: add the worst point until the error is below 0.05 (Brush, Nib) |
| `Shapes/WidthTransfer.cs` | carries points from old geometry to new geometry by nearest place |
| `PathOperations/StrokeOutliner` | `Pieces(...)` (new, unmerged) and `Outline(...)` (union and fit, as now) |

### Operations
| Operation | How points survive |
|---|---|
| move, rotate, resize, duplicate, paste, combine, break apart, expand, generator and mirror copies | carried with the sub-path |
| reverse, mirror | position is turned round |
| insert node | split at the arc length |
| delete node | merged segment, in proportion to the two old lengths |
| mirror join, boolean, live shape, Simplify | `WidthTransfer`. For booleans and live shapes a 100 % point is placed one stroke width into each new stretch, so the width fades back quickly (R5.5) |

### App
| Component | Purpose |
|---|---|
| `Tool.Width` | key `W`, in the tablet group of Pen, Brush, Node |
| `CanvasInteraction.Width.cs` | press on handle: change width. On point: move it. On line: create a point when the drag starts; a click only selects. Escape restores |
| `Workspace/WidthHandles.cs`, `CanvasScene.Width.cs`, `DocumentCanvasControl.Width.cs` | points and the two width handles of the selected lines, touch sizes on the tablet |
| `EditorState.Width.cs` | the selected width point |
| Properties panel "Width" section (`PropertiesViewModel.Width.cs`) | percent field, delete, preset buttons, nib angle (default 45°) |
| `ScreenShape.StrokePieces` | when set, the stroke is one non-zero geometry filled with the stroke paint, so overlaps do not darken (R6.6) |

A width drag is relative: the factor changes by the pointer's movement across the line. Handles are never drawn closer to the point than a minimum distance, so a 0 % tip can still be grabbed.

### Where the Width section shows
With the Width, Select and Direct Select tools, while a path, rectangle or ellipse is selected. The percent field and delete show only with the Width tool and a selected point.

### Presets (values)
- **Taper both ends**: 0 % at the ends, 100 % at 25 % and 75 % of the length. **Taper start / end**: one half of that.
- **Swell in middle**: 100 % at the ends, 200 % in the middle.
- **Nib**: `0.2 + 0.8 · |sin(line direction − angle)|`, reduced to points.
- On a closed line the taper presets treat the start node as both ends.

### Brush
One mode. The fitted line gets widths from pressure (`0.1 + 0.9 · pressure`) times the taper (4 brush widths, at most half the line, as today), sampled along the line and reduced. `BrushModeType` and its setting are removed. The preview while drawing uses `StrokeOutliner.Pieces`.

### Copy and Paste Appearance
The clipboard also holds the profile of the source's first sub-path by share of length. Pasting applies it to every sub-path of each path, rectangle or ellipse target (converting these). A source path without points removes the target's points. A source that cannot have points (rectangle, ellipse, text) leaves them alone.

### Shape without a stroke
The first width drag or a preset adds a stroke in the current stroke color (black if none) with the shape's stored stroke width, in the same undo step. A stroke width of 0 becomes 1.

## Data Models

Project file: `SubPathDto` gets an optional `widths: [[position, factor], …]`. The format version stays 4, as with dashes. An older build opens such a file and draws even lines, and drops the points if it saves.

SVG: a path with width points is written as its fill element plus a filled outline path for the stroke, in a group that holds the opacity. A gradient stroke keeps `userSpaceOnUse` with the **shape's** box.

## Error Handling

1. **Invalid widths in a file** (not finite, factor outside 0 to 10,000, position outside the segments, not sorted): reported as invalid project data.
2. **Outline fails or covers nothing**: canvas and export show no stroke for that sub-path, never crash.
3. **Too many points**: at most 1,000 per sub-path; more in a file is invalid.

## Performance

Pieces are cached per shape instance in document units and scaled to the screen, so zoom and pan do not recompute them. Union and fit run only for SVG and Stroke to Path (background for large input, as today). A benchmark test covers a drag on 100 nodes.

## Testing Strategy

- **Unit (Core)**: profile interpolation, each operation in the table, outline area and hit test, project file round trip and invalid data, SVG output, brush reduction error.
- **Unit (App)**: tool press, drag, escape, undo; presets on a selection; paste appearance.
- **Headless**: Properties section on both layouts.
- **Manual**: real tablet over `adb` for touch sizes; pen feel is for the owner.
