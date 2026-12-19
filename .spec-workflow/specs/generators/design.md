# Design Document

## Overview
A generator is a `GroupShape` that carries `GeneratorSettings`. Its children are the sources. The copies are never stored: a pure Core function turns the settings into a list of **placements** (which source, where, how big, turned, colored), and canvas, hit test, SVG export and Expand turn placements into shapes. This follows the live shape pattern.

## Decisions Taken (confirmed with the owner)
All of `requirements.md`.

## Decisions made in this design (change on request)
- **A generator is a `GroupShape` with `Generator != null`, not a new shape type.** Enter/leave, selection, layers, arrange and copy/paste keep working. `IsLive` and `Generator` exclude each other.
- **The box is the union of the placement boxes.** The `Children` and `Generator` setters both recompute it, so their order does not matter.
- **Layout has its own frame:** `OriginX`, `OriginY`, `Angle`, `Mirrored`. Move, rotate, flip and resize change the sources as for a group and this frame with them. Resizing multiplies all length settings (spacing, radius, area, position jitter) by the factor, so the panel shows true values and no scale is stored.
- **Own random function** (SplitMix64 hash of seed, copy index and channel), not `System.Random`: the same on every platform, and each property has its own channel (R4.9).
- **A live shape used as a source is copied as its result path.**
- **A group source with a rotated shape inside ignores width/height stretch**, as resizing such a selection scales uniformly today.
- **No background computation.** Placements are at most 2000 small records. A large live source still uses `LiveShapeResults`; its copies appear when its result is ready.
- **Hit test and the eyedropper see the copy** that was clicked, with its own color.

## Steering Document Alignment
- **tech.md:** Core stays free of Avalonia, no new package, every change goes through the history, files are validated. A new decision entry for generators (task, through steering approval).
- **structure.md:** model and computation in `Core/Shapes` and `Core/Generators` (new folder), commands in `Core/Documents` and `App/Workspace`, view models and views in `Editor/`.

## Code Reuse Analysis
- `GroupShape`, `ShapeTree`: tree, enter/leave, removal of the last source.
- `LiveShapeGeometry`: memo pattern; result of live sources.
- `LiveShapeOperations` / `LiveShapeEditor` / `LiveShapeMenuCommands`: patterns for commands, can-run rules and menus, including the operand eligibility rules.
- `ShapeMirroring`: random flip. `SelectionTransforms`: move, rotate, resize of sources.
- `RadiusHandles`, `CanvasInteraction.Radius`: pattern for on-canvas handles (preview during drag, one step on release).
- `NumberFieldViewModel`, `ColorFieldViewModel`, document palette.
- `CanvasScene`, `ProjectFile`, `DocumentValidation`, `SvgExport`: extended.

## Architecture
```mermaid
graph TD
    Menu[Generator menu / tablet overflow] --> Ed[GeneratorEditor]
    Panel[GeneratorPanelViewModel] --> Ed
    Handles[CanvasInteraction.Generator] --> Ed
    Ed --> Ops[GeneratorOperations: document in, document out]
    Scene[CanvasScene, HitTest, SvgExport, Expand] --> Copies[GeneratorCopies: placement to shapes]
    Copies --> Layout[GeneratorLayout: settings to placements, memoized]
    Layout --> Rnd[GeneratorRandom]
```

## Components and Interfaces

### Core
- **`GroupShape.Generator`** (`GeneratorSettings?`). `Appearance.Opacity` is the only used part of its appearance.
- **`Generators/GeneratorLayout`**: `Place(GroupShape)` returns the placements in drawing order, memoized per instance.
  - Only visible children count as sources. None: no placements, and the box stays that of the children.
  - Grid is centered on the origin, row by row. Circle: angle `start + sweep * i / n` for a full turn, `i / (n - 1)` for an arc; radius from start to end value. Scatter: uniform in rectangle or ellipse.
  - Progression `t` runs 0 to 1 by copy number, or by distance from the origin divided by the largest distance.
  - Each property: `lerp(start, end, t) + random(-1..1) * amount`, clamped to its range.
  - Enforces both limits (R3.7, R3.8) and reports that it did.
- **`Generators/GeneratorCopies`**: `Shapes(GroupShape, placement)` returns the plain shapes of one copy. Rectangles, ellipses and paths change box, rotation, corner radii and appearance with `with`; paths share their sub-paths. Text scales its font size (within its limits). A group gives its leaves, placed about the group center.
- **`Generators/GeneratorColors`**: Random, In order, Gradient (linear blend of RGBA between neighbors); replaces fill, stroke or both only where the source has one.
- **`Documents/GeneratorOperations`**: `Make`, `Add`, `Remove`, `Expand`, `Release`, `SetSettings`, `Shuffle`. Each checks its input and returns a new document or a failure, like `LiveShapeOperations`. `Make` sets spacing to 1.2 times the largest source.
  - `Expand` makes a normal group (same id): one shape per copy, or a subgroup for a group source, new ids, opacity multiplied in.
- **`ShapeTree`**: a generator is one leaf; `Translate` also moves the origin; hit test tries the copies from the top and, on a hit, returns the lowest source so it maps to the generator. Entered, the sources are hit as in a group. Without visible sources the box is hit.

### App
- **`GeneratorEditor`** (`Workspace`): can-run properties, one history step per command, selection afterwards, messages (limit reached). Keeps a new seed source injectable for tests.
- **`SelectionTransforms`**: a generator is transformed as one unit (sources plus frame) and forces uniform scale, like point text.
- **`ArrangeOperations`** flip: mirrors the sources and toggles `Mirrored`.
- **`CanvasScene`**: draws the copies of a generator. Screen geometry of equal paths is built once per frame and reused. When entered: copies dimmed, then the sources.
- **Opacity:** the canvas draws the copies of a generator with opacity below 1 into one composited layer, so it fades as a whole (R1.8). A headless render test checks that `PushOpacity` does this; if it applies per shape, a custom draw operation with a Skia layer is used. Hit testing and export are unaffected.
- **`GeneratorHandles`** (pure) and **`CanvasInteraction.Generator`**: handles with the Select tool, in the layout frame, tested before resize handles. Grid: spacing (at the position of the second column and row) and count (beyond the last copy). Circle: start radius, end radius. Scatter: area corner. A drag previews and commits one step. Touch grab area as for radius handles; colors and sizes from `Theme.axaml`.
- **`GeneratorPanelViewModel` / `GeneratorPanelView`** (`Editor/`, hosted in the Properties panel): sections Layout, Sources, Variation, Colors, and the Shuffle button. Only settings of the chosen layout are shown. A value drag is one step.
- **`GeneratorMenuCommands`**: new top-level `_Generator` menu on desktop, a "Generator" submenu in the tablet overflow.
- **Layers panel:** row "Generator" with its own icon; dropping into it is refused (use Add); Ungroup disabled.
- **History:** `MakeGenerator`, `AddToGenerator`, `RemoveFromGenerator`, `ChangeGenerator`, `ShuffleGenerator`, `ExpandGenerator`, `ReleaseGenerator`.

### File and export
- Project file: `{"type":"group", "generator":{...}, "opacity":..., "children":[...]}`. Only settings that differ from the default are written. Old files are unchanged.
- Load checks: known enum values, finite numbers in range, counts at most 2000, at most 64 colors, 1,000 sources and 100,000 source nodes, no generator or live shape around a generator's sources that is not allowed (no generator inside a generator, none inside a live shape).
- SVG: `<g opacity>` with one plain element per copy shape. No `<use>`, for compatibility.

## Data Models
```
GeneratorSettings (record, all validated)
  Layout : Grid | Circle | Scatter
  OriginX, OriginY, Angle, Mirrored
  Grid    : Columns, Rows, SpacingX, SpacingY
  Circle  : Count, StartRadius, EndRadius, StartAngle, SweepAngle, TurnToCenter
  Scatter : Count, Area (Rectangle|Ellipse), Width, Height
  SourcePick : InOrder | Random
  ProgressBy : CopyNumber | Distance
  Size, Width, Height, Rotation, Opacity, StrokeWidth : Variation { Start, End, Random }
  PositionJitter, FlipShare, Seed
  Colors : list of Color, ColorTarget : Fill | Stroke | Both, ColorMode : Random | InOrder | Gradient

Placement
  SourceIndex, CenterX, CenterY, ScaleX, ScaleY, Rotation, Opacity, StrokeFactor, Flipped, Color?
```

## Error Handling
1. **Limit reached:** count reduced, message once (R3.7, R3.8).
2. **A number overflows or is not finite:** the change is refused, the document stays, message.
3. **All sources hidden:** nothing drawn, box stays selectable.
4. **Wrong selection:** command disabled; Core checks again.
5. **Corrupt file:** fails on load with the usual open-file error.

## Deviations from the project rules
- The placement memo is static state, for the same reason as in `LiveShapeGeometry`: static Core code (hit test, export, the box) must reach it.

## Testing Strategy
- **Core:** placements per layout, progression, limits, determinism with fixed expected values, independence of random channels; copies per source type; colors; each operation; transforms; file round trip and corrupt cases; SVG.
- **App:** editor can-run rules and one step per command; handles (position, drag); panel view model; scene order and entered view; menus, mnemonics, translations.
- **Headless:** canvas draws a generator; opacity compositing.
- **Benchmark:** `GeneratorBenchmarks` for 500 and 2000 copies and 10,000 shapes against the performance requirements. **Risk:** drawing 10,000 shapes may not meet 200 ms, above all on the tablet. If so, we come back to the limit or add bitmap caching.
- **Manual:** desktop run; tablet check by the owner.
