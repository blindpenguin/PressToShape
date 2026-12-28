# Design Document: Knife gap

## Overview

The knife already removes a strip (0.01 units wide) from filled shapes. This design lets that strip have the chosen width,
removes a stretch of the same length from open lines, and treats closed outlines as areas while a gap is set. A gap of 0
takes exactly today's code path.

## Steering Document Alignment

- **tech.md**: no new dependencies. Boolean work stays on the existing engine.
- **structure.md**: geometry in `Core/Cutting`, the setting and drag in `App/Workspace`, the fields in the existing view models.

## Code Reuse Analysis

- `AreaCut.Strips` and `AreaCut.Cut`: build and subtract the strip; crossing detection is unchanged.
- `LineCut.Cut` and `Kept`: already remove stretches of a line by arc length.
- `CutPreferences`, `AppSettings`, `NumberFieldViewModel`, `BarNumberViewModel`, `SliderTargetType`: as for the eraser width.
- `CutTool.SmoothSlice`: gives the preview the same line as the cut.
- `CanvasAreaViewModel.StepBrushWidth`: the `[` and `]` keys.

## Components and Interfaces

### Core: `CutTool`
- New property `Gap` (document units, 0 by default, not negative). `Slice(line, gap = 0)` and
  `SmoothSlice(samples, smoothing, pixelSize, gap = 0)`. `With` keeps it, so mirror reflections get the same gap.

### Core: `AreaCut.Knife.cs` (R3)
- Strip width is `Gap`, or the current 0.01 when the gap is 0.
- **Ends.** A wide strip with flat ends, stopping just past the outline, leaves a sliver where the knife meets an edge at
  an angle. With a gap, each end is lengthened outwards in small steps until both of its corners are outside the area,
  at most ten half-gaps (enough down to about 6 degrees; below that a small sliver can remain).
- Lengthening only as far as needed keeps the strip from notching a nearby part of a concave shape. A part closer than the
  gap to the crossing can still be touched, which is what a strip of that width does there.
- A shape the line does not cross from outside to outside is still not cut, whatever the gap (R3.4).

### Core: `LineCut` (R4.3)
- `Crossed` widens each crossing to `Gap / 2` on both sides along the line.
- The rule that ignores crossings at the ends of an open line looks at the crossing itself, before widening.
- Overlapping stretches merge and crumbs drop as today; a line removed completely is deleted.

### Core: `CutOperations` (R4.1, R4.2)
- For a knife with a gap on a shape without a fill, the path is split into its closed and its open sub-paths. The closed
  ones go through `AreaCut.Cut` (they have no fill afterwards either; holes and variable widths work as for filled
  shapes), the open ones through `Lines`. The two results are joined: the first object of each stays the original object,
  the rest are new pieces.
- The new method lives in a new file `CutOperations.Frames.cs`, since `CutOperations` is already long.

### App: setting (R1)
- `CutPreferences.KnifeGap` (0 to 200, default 0), stored as `AppSettings.KnifeGap`; an invalid stored value gives 0.
- `PropertiesSection.Knife` for `Tool.Knife`; desktop Properties gets a "Knife" section with a "Gap" field.
- Tablet top bar: `BarContentType.Knife` with a "Gap" `BarNumberView` and the More button; `SliderTargetType.KnifeGap`.
- `[` and `]` step the gap with the brush's step sizes, going down from 1 to 0.

### App: preview (R2)
- With a gap, `CanvasInteraction` shows the line `SmoothSlice` would cut (or the straight line with Shift) instead of the
  raw trail. Without a gap the preview is as now.
- `CutTrail` gets `IsStrip`. `BrushStrokeControl` draws a strip at the gap width with flat ends in the existing
  `EraserTrailBrush`, with the thin knife line on top so a narrow gap stays visible.
- The lengthened ends are not previewed. Mirror reflections are not previewed, as today.

## Data Models

```
CutTool    { Type, Lines, Radius, Gap }
CutTrail   { Points, Width, IsStrip = false }
AppSettings.KnifeGap : JsonElement?
```

## Error Handling

- A result that passes the limits of a path, or a number outside the finite range: the drawing stays unchanged with the
  existing message (`CutResult.IsFailed`).
- A shape covered completely by the strip is deleted (R3.5); undo brings it back.

## Testing Strategy

- **Core**: gap between the pieces' edges (straight, curved, slanted crossing with no sliver); incomplete crossing; piece
  covered completely; frame into two closed frames, with a hole, with variable widths; open line stretch; open and closed
  sub-paths together; mirror source; gap 0 gives the same result as before.
- **App**: preference range and storage; keys; sections and bar content; preview line and strip; released cut uses the gap.
- **Device**: a gap cut across a filled shape and an empty frame on the tablet, freehand and with Shift.

## Documentation

Knife text in `docs/manual/drawing.md`, the `[` `]` row in `shortcuts.md`, desktop screenshots re-rendered, German texts.
