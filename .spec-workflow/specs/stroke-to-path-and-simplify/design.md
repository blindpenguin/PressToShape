# Design Document

## Overview

Both operations are plain geometry in Core, offered as document operations next to the other path operations. Stroke to Path runs at once. Simplify has a session with a floating bar that shows its result without changing the document until Apply.

## Code Reuse Analysis

- `PathShapeOperations`: affected leaves (groups, masks, hidden and locked), `ReplaceInPlace`, `ShapeConversion.ToPath`.
- `BooleanEngine` (the only user of Clipper2): union of the stroke pieces and the difference for the cut fill.
- `CubicFitter` and `Flattening`: polylines back to curves, as the brush does.
- `GradientGeometry`: keeps gradients in place when the box of a shape changes.
- `PathEditor` with `CommandRunner` (background work above a node limit), `PathMenuCommands`, the `floatingBar` style and the canvas overlay of `CanvasAreaView`.

## Architecture

```mermaid
graph LR
  Menu --> PathEditor
  PathEditor --> StrokeToPath[PathShapeOperations.StrokeToPath]
  StrokeToPath --> StrokeOutliner --> BooleanEngine
  Menu --> Session[SimplifySession]
  Session --> PathSimplifier --> CubicFitter
  Session --> Preview[canvas preview] 
  Session -->|Apply| State[EditorState.Edit]
```

## Components

### Core `PathOperations/StrokeOutliner`
Sub-paths, width, cap, join and dash in, closed outline sub-paths out.
- The curves are flattened; a dash pattern cuts the polylines into dash pieces (length 0 is a dot).
- The stroke is built from convex pieces: a quad for each segment, the node's join (miter with `Appearance.MiterLimit`, then bevel, as canvas and SVG do; round; bevel), a round wedge at the inner points of curves, and the caps. They are united with the non-zero rule. Clipper2's own offsetting is not used, because it squares off long miters and would not match the drawn stroke.
- Curves are fitted to the united polygons with `CubicFitter`, with points where the outline turns sharply as corners and long edges filled with extra points. Straight stretches become lines without handles. Flattening and fitting together stay within 0.1 px.

### Core `PathShapeOperations.StrokeToPath(document, ids, newId)`
- Takes visible, unlocked rectangles, ellipses and paths with a stroke and width above 0.
- The outline is computed in the frame before rotation and keeps the object's rotation; it is moved so that it stays in place.
- Fill of the result: the stroke paint. Its gradient is recalculated for the new box, so the colors stay where they were.
- Without fill: the result takes the object's place, name and flags. With fill: a group takes its place and name, holding the object without stroke and the outline. Below 100% opacity the outline is cut out of the lower object (`BooleanEngine` difference), which then is a path; if nothing is left of it, only the outline remains.
- A stroke that covers no area (for example a dot-less zero-length path) leaves the object unchanged.

### Core `PathOperations/PathSimplifier`
`Simplify(PathShape, strength)` returns the path with fewer nodes, or the same instance.
- The allowed distance is the larger side of the path times `0.0005 * 40^strength` (strength 0 to 1, so 0.05% to 2%).
- Corners are nodes where the direction turns by more than 30 degrees; they and the open ends stay. Each sub-path is sampled densely and refitted with `CubicFitter`.
- A sub-path whose refit has as many nodes or more stays as it was. Name, appearance, rotation and fill rule stay.

### App `Workspace/SimplifySession` and `ViewModels/Editor/SimplifyBarViewModel`, `Views/Editor/SimplifyBarView`
- Start: remembers the document and the affected paths, strength 0.15.
- Each slider change computes the new paths (off the UI thread above the node limit; only the latest result counts) and sets a preview on `EditorState` that `CanvasScene` draws instead of the originals. The document, history and autosave see nothing.
- Apply records one step `SimplifyPath` if a node was removed. Cancel, Escape, Android Back, or a change of document, selection or tool closes it.
- The bar sits at the bottom centre of the canvas, the same view in both layouts: slider, "Nodes: 214 → 37", Apply, Cancel. Sizes come from the theme.

### Menus
`PathMenuCommands` gets `StrokeToPath` and `Simplify`; desktop menu and tablet overflow list them. History steps `StrokeToPath` and `SimplifyPath`.

## Error Handling

- Failures of the geometry go through `CommandRunner` and its message; nothing changes.
- A result with more sub-paths than `PathShape.MaxSubPaths` (very fine dashes on a long path) is refused with a message.

## Testing Strategy

- Core: outline distance to the source line equals half the width within 0.1 px; every cap, join and dash type; group, cut fill and gradient position; simplify keeps corners and ends, stays within the allowed distance, never adds nodes.
- App: command enabled states, one undo step, session preview, apply, cancel and closing on changes; menu lists; translations.
