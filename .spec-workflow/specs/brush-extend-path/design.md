# Design Document

## Overview

A Brush stroke that starts at, or shortly before, an end of the target is built as today and then combined with the target in
Core. While it is drawn, the old part is shown once as a draft and only the new part moves, so `brush-performance` stays met.

## Steering Document Alignment

Geometry in Core without Avalonia, interaction in App (`structure.md`). The result is an ordinary `PathShape` (decision 25 in
`tech.md`). No new packages.

## Code Reuse Analysis

- `PathReversal`, `WidthRemap`, `Bezier.Split`, `ArcLengths`: turning, cutting and re-measuring the old path.
- `BrushStrokes.Line`, `BrushPreview`: the new part.
- `EditablePath.AsOnScreen`: bakes rotation, as the Pen does when it continues a path.
- `PenContinuedId` and `HiddenShapeId`: the pattern for hiding the original while a draft stands for it.

## Architecture

```mermaid
graph TD
    P[Press] --> T[BrushTarget: selected, else last stroke]
    T --> H[PathExtension.Find: end, tail or nothing]
    H -->|end| S[start new part at the end]
    H -->|tail| M[wait for the direction]
    S --> D[Draft = old part, stroke layer = new part]
    D -->|release| C[PathExtension.Combine: extend, close or join]
```

## Components and Interfaces

### PathExtension (new, `Core/Brush/PathExtension.cs`)
- `IsSimpleOpen(PathShape)`.
- `Find(path, x, y, endReach, grab, backReach)`: an end within `endReach`; else a point within `grab` of the line and at most
  `backReach` of line length before an end (a tail candidate, with the direction towards that end); else nothing.
- `Trim(path, hit)`: the path turned so that the working end is last, cut at the hit point.
- `Combine(base, part)`: appends the new sub-path; the node at the join keeps the old incoming and the new outgoing handle.
- `Close(path)` and `Join(path, other, otherEnd)`.
- **Widths:** the join takes the width the old line has `4 x stroke width` before its end. The old line keeps that width up to the
  join, so a taper is filled. The new part starts with it and changes to its own width over the same length, so a light touch of
  the pen leaves no thin spot. Factors of another path are scaled by the two stroke widths, and its joined end changes the same
  way. More width points than a sub-path allows are reduced (`WidthReduction`).

### BrushStrokes
- `BrushOptions` gets `StartFactor` (default none). With it, the stroke starts at that width, changes to its own over the first
  `4 x width` and tapers only its far end. `BrushPreview` honors it too, so the line looks the same before and after the lift.
- The new part uses the target's stroke width as brush width, so pressure and taper stay relative to the line.

### CanvasInteraction (new part `CanvasInteraction.BrushExtend.cs`)
- On press: resolve the target **before** the selection is cleared, then `Find`.
- **End:** start the new part exactly at that end.
- **Tail:** until the pen is 12 px from the press, nothing is decided. Moving towards the end (within 60 degrees) makes it a
  redraw; anything else is a new stroke. The positions so far are kept either way.
- Once extending: `Draft` = the trimmed, join-ready old path (set once), `PenContinuedId`-like `BrushContinuedId` hides the
  original.
- On release: `Combine`; then `Close` when the pen is within the closing distance of the other end, else `Join` when it is at an
  end of another simple open path that is visible, unlocked and has the same parent. One `Edit` (`DrawBrush`), so one undo step.
- A click without movement adds a dot as today.
- Cancel and abort clear the draft and the hiding; the document is untouched.

### EditorState
- `BrushTargetId`: set after every brush stroke. Cleared when another object is selected, the document is replaced, or the id is
  no longer in the document. Tools do not clear it.

### ToolSelection
- The Brush keeps a selection of exactly one simple open path (as the Pen keeps a path), so a selected path can be the target.
  Any other selection is cleared as today.

### Marks, switch and view
- `CanvasAreaViewModel.BrushEnds`: the two ends of the target on screen and which one the hovering pointer would extend
  (`CanvasAreaViewModel.BrushExtend.cs`). `BrushStrokeControl` draws them with the handle colors and size from `Theme.axaml`.
- `BrushPreferences.ExtendStrokes` (saved), a check box "Extend strokes" in the Brush section of the Properties panel.
- Screen distances: end 8 px (mouse) or 16 px (pen and finger), tail grab the same, back reach 40 px.

## Data Models

```
BrushExtendHit(bool AtStart, double Position, bool IsTail, (double X, double Y) Point, (double X, double Y) Direction)
AppSettings.BrushExtend : JsonElement?
```

The project file does not change.

## Error Handling

1. **Target gone or locked during the stroke** (undo by key): the release adds the stroke as a new path.
2. **Degenerate path or a new part without length:** nothing is changed.

## Testing Strategy

- **Core:** find (both ends, tail, crossing, too far back); trim and combine at both ends, with and without widths and rotation;
  no width dip at the join; close; join; width point limit.
- **App:** target rules of R2.8; switch off equals today; one undo step; cancel; mirror; other layer not joined; selection kept
  on choosing the Brush; marks.
- **Headless:** marks and preview render; the check box is bound.
- **Device:** the owner extends, redraws, closes and joins with the pen.

## Trade-off

While a stroke extends a line, that line is drawn on top of the other objects, as with the Pen. On release it returns to its
place.
