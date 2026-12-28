# Design Document: Eraser, knife and scissors

## Overview

The cutting is pure geometry in a new folder `PressToShape.Core/Cutting/`. The app records a trail, shows it while
dragging and on release asks Core for the new document, which it commits as one history step.

## Steering Document Alignment

- **Technical Standards:** no new package. Clipper2 stays behind `BooleanEngine` (decision 20). All changes go through
  history steps.
- **Project Structure:** geometry and document changes in Core, pointer handling in `App/Workspace`, settings views in
  `App/Views`. Colors of the trail are in `Styles/Theme.axaml`.

## Code Reuse Analysis

- `BooleanEngine.Compute(Difference, ...)`: the area cut. It keeps unchanged curve pieces.
- `StrokeOutliner.Pieces` with round caps and `BooleanEngine.Union`: the area under the eraser trail.
- `ShapeConversion.ToPath`, `PathShape.WithRotationApplied`: every cut shape is first a path in document coordinates.
- `Bezier.Split`, `ArcLengths`, `WidthRemap`, `WidthTransfer`: splitting lines and keeping widths.
- `GradientGeometry`: moving gradients to the box of a piece.
- `MirrorAxis`, `ShapeTree`: mirrors, groups and masks.
- Brush code: trail samples (`BrushMoved`, intermediate points), pointer ring, `[` `]` stepping (`BrushPreferences.Step`).
- Node tool segment hit test (`NodeHits`): the scissors' click.

## Architecture

```mermaid
graph LR
    V[CanvasAreaView] --> I[CanvasInteraction.Cut]
    I --> O[CutOperations: document]
    O --> A[AreaCut]
    O --> L[LineCut]
    O --> M[MirrorFold]
    A --> B[BooleanEngine]
```

## Components and Interfaces

### Core: `Cutting/CutTool`
- **Purpose:** what cuts, in document units: `Erase(trail, radius)`, `Slice(line)`, `Break(point)`.

### Core: `Cutting/CutOperations`
- **Purpose:** applies a `CutTool` to a document.
- **Interface:** `Apply(document, tool, selectedIds, newId, ct)` returns `CutResult(Document, PieceIds, Skipped, Failed)`.
- Walks the layers and containers; takes the selection (with the members of selected containers) or everything;
  leaves out hidden, locked, unselected mask shapes; collects skipped types (R2.7); prefilters by bounds.
- Each new piece is put next to its original in the same parent, keeps name, flags and appearance. Empty groups and
  mirrors are removed. A mask shape that is cut apart stays one object, because a group has only one mask (revised). A
  fully erased mask releases its content; a mask group whose content is erased is removed (a clip group keeps its base).
- A shape the tool does not really reach stays the same instance (R6.6).

### Core: `Cutting/AreaCut`
- For shapes with a fill. The sub-paths are grouped into **parts** (an outline with its holes and whatever overlaps it).
  Only parts the tool reaches are cut; the others keep their nodes.
- **Eraser:** difference of the part and the trail area.
- **Knife:** the line is first trimmed to stretches that start and end outside the filled area (R4.4); each stretch is
  then subtracted as a strip 0.01 units wide, which cannot be seen. So a single crossing of a ring opens it.
- The result rings are grouped into pieces (outline with holes). The largest piece of a cut part stays in the original
  object, every further piece becomes a new object; untouched parts stay in the original.
- Open path with fill and outline: the pieces are opened again along the old closing side, so no outline appears there.
  A piece with several stretches of the closing side gets one open sub-path per outlined stretch.
- Variable widths: `WidthTransfer`, so new edges have the plain width.

### Core: `Cutting/LineCut`
- For shapes without a fill (R3.2, R4.5, R5). Works on the center line, per sub-path.
- **Eraser:** finds where the distance to the trail equals the radius and keeps the stretches outside.
- **Knife:** breaks at the crossings. **Scissors:** breaks at the nearest point; also used for filled outlines, which
  keep their fill.
- A closed sub-path broken once opens; broken more often it becomes several pieces, joined over the old start.
- Curves are split exactly; widths are moved by length (`WidthRemap.Slice`, new).
- Dashed lines: the dash pattern starts again on each piece (there is no dash offset).

### Core: `Cutting/MirrorFold`
- Turns a tool into the tool for the sources of a mirror. Without joined halves: the trail together with its reflections.
- With joined halves, for a source that crosses the axis: what was dragged over the hidden half is reflected to the kept
  half, and the result is applied **to both halves alike**. So a knife across the whole shape splits the source into two
  objects. The hidden half changes too, which cannot be seen (revised: leaving it untouched would leave one object with a
  slit).

### Core: `Cutting/GradientRebase`
- Moves linear and radial gradients from the old box and rotation to the new box without rotation (R6.4).

### App: `Workspace/CanvasInteraction.Cut`
- Records the trail, shows it in `EditorState`, commits on release, sets the selection to the pieces (R6.7), raises one
  event for skipped types or a failure, shown like the other canvas messages.
- Knife: the trail is smoothed as the brush does; Shift or "Straight" keeps only the two ends.
- Above `BooleanEngine.BackgroundNodeLimit` the computation runs off the UI thread and is applied only if the document
  did not change meanwhile.
- **Eraser end:** the view passes `IsEraser` of the pointer. The press then uses the eraser of the layer type without
  changing `ActiveTool` (the sketch stroke gets this as a parameter too); hovering shows the eraser ring.

### App: tools and settings
- `Tool.Eraser`, `Knife`, `Scissors`; `ToolDefinitions` (E, K, C), a tool menu group "Cut", icons from Material.Icons.
- `CutPreferences` (settings file): eraser size 1 to 200, default 30; knife straight, default off.
- Desktop Properties panel: eraser size. Tablet settings bar: eraser size; knife "Straight".
- `HistoryStepType.Erase`, `Cut`, `BreakPath`.

## Data Models

No change to the document or the file format. New settings entries `eraserWidth` and `knifeStraight`.

## Error Handling

1. **Too many sub-paths, nodes or objects, or a failed computation:** nothing changes, a message says so.
2. **Skipped types:** one message per drag names them; the rest is cut.
3. **Slivers:** pieces under 1 square unit, or lines under 1 unit long, are dropped.
4. **Drag cancelled** (Escape, second finger): nothing changes.

## Testing Strategy

- **Core unit tests:** area and line cuts (holes, compound parts, open filled path, rotation, gradients, widths,
  dashes), mirrors, containers, skipped types, slivers, limits.
- **App tests:** tool selection and shortcuts, one undo step, selection after a cut, preferences, eraser end.
- **Device check:** all three tools on the tablet; the eraser end only by hand with a suitable pen.
- **Manual and screenshots:** a new section on cutting, the shortcuts page, limitations.
