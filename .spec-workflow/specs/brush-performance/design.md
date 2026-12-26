# Design Document

## Overview

Measured cause (see `measurements.md`): for **every pen position** (about 300 a second) the app reprocesses the whole stroke,
builds the outline of the whole stroke and refreshes every canvas overlay. The cost grows with the stroke, so the app falls
behind and Android reports that it stopped responding.

Three changes, none of which touches the finished result:

1. Update once per pointer event, not once per position.
2. Keep the finished part of the preview and process only its end.
3. Draw the stroke being made in a control of its own, so nothing else is refreshed.

## Steering Document Alignment

Processing in Core without Avalonia, state and interaction in App, no new packages (`tech.md`, `structure.md`). The result stays
an ordinary `PathShape` (decision 25).

## Code Reuse Analysis

- `StrokeSmoothing` (distinct, resample, corners, smooth): applied to the end of the stroke only.
- `BrushStrokes.Line` and `LineShape`: unchanged, run once on release.
- `PaintBrushes`, `DocumentPen`: the preview is painted like a path today.
- The mirror transforms behind `WithReflections`: applied to the preview pieces.

## Architecture

```mermaid
graph TD
    E[Pointer event: all positions] --> V[CanvasAreaViewModel.BrushMoved]
    V --> I[CanvasInteraction: record samples, one update]
    I --> P[BrushPreview in Core: freeze old part, rebuild end]
    P --> S[EditorState.BrushStroke]
    S --> C[BrushStrokeControl: cached frozen pieces + end + ring]
    I -->|release| L[BrushStrokes.Line as today]
```

## Components and Interfaces

### BrushPreview (new, `Core/Brush/BrushPreview.cs`)
- **Purpose:** turns samples into preview pieces with a bounded cost per call.
- **Interfaces:** created per stroke with the options, smoothing and pixel size; `Add(samples)`; `Frozen` (a list that only grows)
  and `End` (rebuilt each time). A piece is a smoothed polyline, with a width factor per point when pressure or taper applies.
- **Freezing:** a point is final when it is further from the pen than the smoothing window, the corner reach and, with taper on,
  the taper length. All three depend on the settings, not on the stroke length. Pieces share their joining point.
- **Start taper:** its length is `min(4 x width, half the length)`, so nothing is frozen before the stroke is 8 widths long.
- **Reuses:** `StrokeSmoothing`.

### BrushRibbon (new, `Core/Brush/BrushRibbon.cs`)
- **Purpose:** for a piece with widths, one polygon (both sides of the line, round caps) instead of a shape per pair of points.
  Far less to draw than today's thousands of pieces. It may differ slightly from the finished outline (R2.1).

### CanvasInteraction (brush part)
- `MoveBrush` takes all positions of an event. A tap dot stays as today.
- The "is it still a click" test remembers that the pen has left the start, instead of checking every sample each time.
- Sets `EditorState.BrushStroke` (new) instead of `Draft`. Reflections are part of that value.

### CanvasAreaViewModel and CanvasAreaView
- `BrushMoved(positions)`: records them, then moves the brush ring and ruler marker once, to the last one.
- A change of `BrushStroke` raises only the stroke property, not `NotifyOverlayChanged`.

### BrushStrokeControl (new, `App/Controls/BrushStrokeControl.cs`)
- **Purpose:** draws the stroke being made and the brush ring, above `DocumentCanvasControl`, which then does not redraw while
  the pen moves (needed for drawings with many strokes, R1.5).
- Geometry of a frozen piece is built once and kept until the stroke ends. All pieces go into one geometry group with the non-zero
  rule, so opacity and gradients look as on a finished path.
- The ring moves here from `DocumentCanvasControl.Brush.cs`.

## Data Models

```
BrushPreviewPiece(IReadOnlyList<(double X, double Y)> Points, IReadOnlyList<double>? Widths, bool Closed)
BrushStrokeState(IReadOnlyList<BrushPreviewPiece> Frozen, BrushPreviewPiece End, Appearance, mirror transforms)
```

Nothing is saved or changed in files.

## Error Handling

1. **Non-finite or identical positions:** dropped as today; a stroke of one point shows the dot.
2. **Cancelled stroke:** `BrushStroke` is cleared; nothing reaches the document.
3. **Closing a line:** only decided on release; the preview closes the gap when the pen is near the start, as today.

## Testing Strategy

- **Core:** frozen pieces never change; frozen plus end covers every sample up to the pen (R2.2, R2.3); the number of points
  processed per `Add` does not grow with the stroke length (counted, not timed); ribbon of straight, curved and reversing lines.
- **App:** one stroke update per event; no overlay property is raised while drawing; the released path equals today's for the
  same samples (R3.1); cancel, dot, closing, mirror.
- **Headless:** the new control renders the stroke and the ring.
- **Benchmark:** release of a 30 s stroke stays under 0.5 s (R3.2).
- **Device:** temporary timing lines; the owner draws 30 s with the pen; numbers go to `measurements.md`, then the lines are
  removed.

## Risk

Drawing the frozen part still costs the tablet's graphics chip a little more as the stroke grows; only the CPU side was timed. If
the device test still shows lag, the frozen part would be kept as a bitmap. That would be a change of this design, to approve
again.
