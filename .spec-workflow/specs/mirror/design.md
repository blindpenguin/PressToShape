# Design Document

## Overview
A mirror is a `GroupShape` that carries `MirrorSettings`. Its children are the sources. The result is never stored: a pure Core function turns sources and settings into ordinary shapes, which canvas, hit test, box, SVG export, Expand and generators use. This follows the generator and live shape pattern.

Joining splits the Bézier curves exactly at the axis and reflects the kept pieces. It does **not** use `BooleanEngine`, so there is no flattening, curve refitting or sliver (R4.4, R4.9).

## Decisions Taken (confirmed with the owner, 2026-12-24)
All of `requirements.md`, and:
- Entered: the result stays at full strength, sources are drawn as thin outlines on top.
- Axis snapping inside a mirror works with the snapping switches off too.
- Moving a whole source shape also snaps to the axis.
- The menu has **Swap Side (Axis 1)** and **Swap Side (Axis 2)**; the panel has one swap button per axis (details R8.1).

## Steering Document Alignment
- **tech.md:** Core stays free of Avalonia, no new package, every change goes through the history, files are validated. A new decision entry for mirrors (through steering approval).
- **structure.md:** model in `Core/Shapes`, computation in `Core/Mirroring` (new folder), commands in `Core/Documents` and `App/Workspace`, view models and views in `Editor/`.

## Code Reuse Analysis
- `GroupShape`, `ShapeTree`: tree, enter/leave, removal of the last source.
- `ShapeMirroring.MirrorX`: a reflection across an axis is `MirrorX`, the reflected center and rotation `2 * angle - rotation`.
- `Bezier.Split`, `ShapeConversion.ToPath`, `PathShape.WithRotationApplied`, `ToDocumentSubPaths`, `PathShape.Create`: cutting and joining.
- `GeneratorOperations`, `GeneratorEditor`, `GeneratorTransforms`: patterns for commands, can-run rules and transforms.
- `LiveShapeGeometry`, `LiveShapeResults`: memo pattern, live sources.
- `CanvasScene` (`ScreenLayer`), `LiveChildOutlines`, `SvgExport`, `ProjectFile`, `DocumentValidation`: extended.

## Architecture
```mermaid
graph TD
    Menu[Mirror menu / toolbar / tablet overflow] --> Ed[MirrorEditor]
    Panel[MirrorPanelViewModel] --> Ed
    Handles[CanvasInteraction.Mirror] --> Ed
    Ed --> Ops[MirrorOperations: document in, document out]
    Draw[CanvasScene, HitTest, SvgExport, Expand, GeneratorCopies] --> Geo[MirrorGeometry: memoized result]
    Geo --> Refl[ShapeReflection]
    Geo --> Cut[AxisJoin]
```

## Components and Interfaces

### Core
- **`GroupShape.Mirror`** (`MirrorSettings?`). Excludes `IsLive` and `Generator`; `IsPlain` excludes it. Only `Appearance.Opacity` is used. The box is the bounds of the result (the sources if the result is empty).
- **`Mirroring/MirrorAxis`**: point and direction; signed distance, reflect point, project point. Angle 0 is vertical, clockwise positive. The positive side is the side of the normal (cos a, sin a).
- **`Mirroring/ShapeReflection`**: the reflection of one shape across an axis. Text keeps readable: rotation `2a - r`, brought into -90..90 degrees.
- **`Mirroring/AxisJoin`**: `Join(PathShape, axis, keepSide)`.
  1. Apply the shape's rotation; work in axis coordinates.
  2. Split every segment where it crosses the axis (roots of the cubic's distance to the axis). Points within 1e-4 are put exactly on it.
  3. The shape **crosses** if it has parts on both sides. Then only parts on the kept side stay. A shape on one side only stays as it is, whatever the kept side, so drawing on either side works.
  4. Pieces lying along the axis are dropped. The rest form chains between axis points.
  5. Chain with both ends on the axis: chain plus reversed reflection, closed (R4.2, R4.3). One end: chain and reflection as one open sub-path (R4.1). A closed chain that starts and ends in the same point: two closed sub-paths.
  6. A sub-path that never touches the axis: itself and its reflection as two sub-paths.
  7. A seam node is smooth if the mirrored handles are in line, otherwise a corner.
  - Returns "not touching" if nothing is on or across the axis; the caller then copies (R4.5). Reflected pieces are reversed, so the winding and the fill rule stay right for holes.
- **`Mirroring/MirrorGeometry`**: `Of(GroupShape)` returns the shapes in drawing order, memoized per instance, and whether it is complete.
  - Visible leaves, through plain groups. A live source is its result path.
  - Join on: each shape is joined on axis 1, then the result on axis 2. A joined rectangle or ellipse becomes a path; a shape that does not touch stays its own type, followed by its reflection. Text is always copied.
  - Join off: source, then reflection; with two axes the same again for both.
  - `LargerSide(sources, axis)`: the side with more area (open paths: length) of the crossing shapes (R4.6). If none crosses, the side with more of the sources; positive if neither has more.
  - A changed axis that nothing crossed before takes `LargerSide` at its new place (`MirrorEditor.WithSides`), so a shape that later crosses keeps the half that was drawn.
- **`Mirroring/MirrorTransforms`**: move, turn, scale and flip sources and axis together. A flip also swaps the first kept side. Used by `ShapeTree.Translate`, `SelectionTransforms` (uniform scale forced) and `GeneratorTransforms`.
- **`Documents/MirrorOperations`**: `Make`, `Add`, `Remove`, `Expand`, `Release`, `SetSettings`. Each returns a new document or a failure. `Expand` makes a normal group (same id) with new ids and the opacity multiplied in.
- **Generator sources:** `GeneratorCopies` treats a mirror as its result shapes; it is stretched only if none is rotated.
- **Eligibility:** a source may not hold a generator or mirror. A mirror may be in plain groups and generators, not in live shapes.

### App
- **`MirrorEditor`** (`Workspace`): can-run properties, one history step per command, selection afterwards, messages.
- **Drawing inside (R5.3):** new `EditorState.WithDrawnShape`, used by the shape tools, Pen and Text. If the entered group is a mirror or inside one, the shape is added to the entered group, otherwise to the active layer as today. The "can draw" check follows the same target.
- **`MirrorHandles`** (pure) and **`CanvasInteraction.Mirror`**: per axis a move handle and a turn handle, Select tool only, mirror selected or entered. A drag previews and commits one step; Escape cancels. Turning snaps to 45° multiples, Shift restricts to 15°. Moving uses the existing snap targets.
- **Axis snapping:** a last step after the other snaps, when the point is being placed inside a mirror: within the snap distance on screen it is projected onto the axis (onto the crossing point if near both axes). Used for Pen points, node drags and shape drawing. A moved source shifts by the smallest offset that puts one of its nodes or box corners on an axis.
- **`CanvasScene`**: draws the result, in one `ScreenLayer` if the opacity is below 1. The Pen preview inside a mirror is drawn with its reflection. Axes are part of the selection overlay.
- **Outlines when entered:** `LiveChildOutlines` also gives thin outlines of a mirror's sources.
- **`MirrorPanelViewModel` / `MirrorPanelView`** (`Editor/`, in the Properties panel): Join halves, Second axis, X, Y, Angle (one point where the axes cross), one Swap side button per axis. Turning on the second axis sets its kept side with `LargerSide`.
- **`MirrorMenuCommands`**: top-level Mirror menu on desktop with a unique mnemonic, a toolbar button, a submenu in the tablet overflow.
- **Layers panel:** row "Mirror" with its own icon; dropping into it is refused; Ungroup disabled. Path operations refuse a mirror.
- **History:** `MakeMirror`, `AddToMirror`, `RemoveFromMirror`, `ChangeMirror`, `ExpandMirror`, `ReleaseMirror`.

### File and export
- Project file: `{"type":"group", "mirror":{...}, "opacity":..., "children":[...]}`. Old files are unchanged.
- Load checks: finite numbers, known sides, at most 1,000 sources and 100,000 source nodes, no forbidden nesting.
- SVG: `<g opacity>` with one plain element per result shape.

## Data Models
```
MirrorSettings (record, validated)
  X, Y          : point of axis 1, where axis 2 crosses
  Angle         : degrees of axis 1; axis 2 is Angle + 90
  SecondAxis    : bool
  JoinHalves    : bool
  Keep1, Keep2  : Positive | Negative
```

## Error Handling
1. **Result has too many sub-paths or a non-finite number:** the shape is copied instead of joined; a change that would produce a non-finite setting is refused with a message.
2. **All sources hidden:** nothing drawn, the box stays selectable.
3. **Kept side empty** (a shape only touches the other side): not crossing, so this cannot happen.
4. **Wrong selection:** command disabled; Core checks again.
5. **Corrupt file:** fails on load with the usual open-file error.

## Deviations from the project rules
- The result memo is static state, for the same reason as in `LiveShapeGeometry`.

## Testing Strategy
- **Core:** reflection at several angles; `AxisJoin` cases (open one/both ends, crossing closed, compound with hole, edge on the axis, touching in one point, not touching, rotated, rounded rectangle, unchanged nodes kept); two axes; transforms keep the look; operations; file round trip and corrupt cases; SVG; mirror in generator.
- **App:** can-run rules and one step per command; drawing into an entered mirror; axis snapping; handles; panel; scene and outlines; menus and translations.
- **Headless:** canvas draws a mirror with opacity.
- **Benchmark:** `MirrorBenchmarks` for 500 nodes (30 updates per second) and 100,000 nodes.
- **Manual:** desktop run; tablet check on the device.
