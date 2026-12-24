# Design Document

## Overview
A mask group is a `GroupShape` that carries `MaskSettings`. Its **last child is the mask**, the others are the content. Nothing is computed or stored beyond that: the canvas composes content and mask as images, and SVG export writes `<clipPath>` or `<mask>`. This follows the generator and mirror pattern.

## Decisions Taken (confirmed with the owner, 2026-12-24)
All of `requirements.md`, and:
- Hiding the mask object turns masking off: the content shows unmasked until the mask is shown again. This applies to canvas, hit test and export.

## Steering Document Alignment
- **tech.md:** Core stays free of Avalonia, no new package, every change goes through the history, files are validated.
- **structure.md:** model in `Core/Shapes`, computation in `Core/Masking` (new folder), commands in `Core/Documents` and `App/Workspace`, view models and views in `Editor/`.

## Code Reuse Analysis
- `GroupShape`, `ShapeTree`: tree, enter and leave, removal.
- `GeneratorOperations.Sources`, `PathShapeOperations.ReplaceInPlace`, `MirrorOperations`: command pattern.
- `SelectionQueries.SelectedTransformLeaves`: already gives a live group's children to move, resize and rotate. Mask groups use the same route, so `SelectionTransforms` needs no new cases.
- `CanvasScene`, `LiveChildOutlines`, `SvgExport`, `ProjectFile`, `DocumentValidation`, `ShapeReflection`, `GeneratorCopies`: extended.

## Architecture
```mermaid
graph TD
    Menu[Object > Mask / tablet overflow] --> Ed[MaskEditor]
    Panel[MaskPanelViewModel] --> Ed
    Ed --> Ops[MaskOperations: document in, document out]
    Scene[CanvasScene] --> Comp[DocumentCanvasControl.Mask: offscreen compose]
    Comp --> Px[MaskPixels: pure pixel rules]
    Hit[HitTest, box] --> Area[Core/Masking/MaskGeometry]
    Svg[SvgExport.Mask]
```

## Components and Interfaces

### Core
- **`GroupShape.Mask`** (`MaskSettings?`). Excludes live, generator and mirror; `IsPlain` excludes it, so `Leaves()` treats a mask group as one leaf.
- **Box** (R5.1, R5.2): visible content bounds intersected with the mask's bounds; content bounds if inverted or the mask is hidden; the mask's bounds if the result is empty.
- **`Masking/MaskGeometry`**:
  - `Covers(shape, x, y)`: whether a drawn shape covers a point: live result, generator copies, mirror result, nested mask rule, any visible child of a group, else `Shape.Contains` (text is its box, R5.6).
  - A mask group covers a point if visible content does and the mask does (clipping), does not (inverted clipping), or for opacity if the mask does (inverted opacity: content alone). `GroupShape.ContainsLocal` uses it, so copies and reflections are hit correctly.
- **Hit test:** not entered, nothing outside `Covers`, else the hit content leaves. Entered, every visible child under the point, also a clipped one, as for live shapes.
- **Removal** (`ShapeTree.Remove`, the one path for delete, cut and moving out): a mask group that loses its mask is replaced by its content; one that loses all content is removed (R6.7, R6.8).
- **The mask object is protected** (one helper, `IsMaskObject`):
  - Arrange and Move Above never move it or place anything above it.
  - Group, Make (mask, mirror, generator, live shape), boolean operations, Combine, Break Apart and Remove from Mask refuse it.
  - Duplicate puts its copy directly below it, as content.
- **Containers:** commands that accept shapes inside plain groups (`GeneratorOperations.Sources` and the like) accept them inside mask groups too.
- **`Documents/MaskOperations`**: `Make(ids, type)`, `Add`, `Remove`, `SetSettings`, `Release`. Make places the group at the topmost object and checks the depth limit.
- **Path commands** (R8.7): `AffectedLeaves` walks into mask groups.
- **Mirrors:** a mask group is one result entry, reflected child by child and never joined (R8.5).
- **Generators:** a mask group is one part; a copy transforms its leaves and keeps the structure. The color list skips the mask (R8.6).
- Because mirror and generator results can now contain groups, every consumer of those lists (canvas, export, expand, snapping) handles a mask group entry. Expand gives all nested shapes new ids.

### App
- **`SelectionQueries.SelectedTransformLeaves`**: a mask group gives the leaves of all children, so they transform together. A **directly selected** mask group with Link off gives the content leaves only (R4.2 to R4.4). The frame stays the group's visible box.
- **Snapping** uses a mask group's box only, not its clipped parts.
- **`CanvasScene`**: a new `ScreenShapeType.Masked` entry carries the content list, the mask list, type, invert and group opacity. For clipping the mask list is painted white, without stroke or opacity (R2.3). A hidden mask gives the content as a normal entry.
- **`DocumentCanvasControl.Mask`**:
  1. Area: the content's drawn bounds (stroke and miter included), intersected with the mask's unless inverted, then with the control.
  2. Draw content and mask into two `RenderTargetBitmap`s of that area at the screen's render scaling.
  3. `MaskPixels` turns the mask into alpha: clipping keeps the alpha; opacity uses `0.2126 R + 0.7152 G + 0.0722 B` of the premultiplied pixel, which is luminance times alpha as in SVG (R3.2); invert gives `255 - a`.
  4. Combine with `BitmapBlendingMode.DestinationIn` and draw with the group opacity.
  - Nested masks recurse. An empty area draws nothing.
- **Entered or selected:** the mask is drawn as a thin outline (`LiveChildOutlines`). A shape still being drawn is not masked until it is committed.
- **Drawing inside** (R6.4): `EditorState.WithDrawnShape` and `CanDraw` also cover an entered mask group (insert directly below the mask) and groups inside one. `EnterGeneratorAround` includes mask groups.
- **`MaskEditor`** (`Workspace`): can-run properties, one history step per command, selection afterwards, messages.
- **UI:** `MaskMenuCommands` (Object > Mask, replacing "Clipping Mask"; tablet overflow submenu), `MaskPanelViewModel`/`MaskPanelView` (type, Invert, Link), object list rows with their own icons and default names "Clipping Mask" and "Opacity Mask" and a marker on the mask object.
- **History:** `MakeMask`, `AddToMask`, `RemoveFromMask`, `ChangeMask`, `ReleaseMask`.

### File and export
- Project file: `{"type":"group", "mask":{"type":"clipping","invert":false,"linked":true}, "opacity":..., "children":[...]}`. Old files are unchanged.
- Load checks: known type, both flags, opacity, at least two children, not also live, generator or mirror; depth as today.
- **`SvgExport.Mask`**, inside a `<g opacity>`, definitions with a running id (`mask-1`, ...):
  - Clipping, not inverted: `<clipPath>` with the mask's leaf shapes as direct children (`clip-rule` for even-odd; `<text>` is allowed).
  - Opacity, inverted, or a mask that holds a mask group: `<mask maskUnits="userSpaceOnUse">` covering the content.
  - Inverted: a white rectangle below the mask shapes. Clipping paints them black; opacity paints them in their **inverted colors**, which gives exactly `1 - luminance x alpha` without filters.
  - Hidden mask: a normal group of the content.

## Data Models
```
MaskSettings (record, validated)
  Type     : Clipping | Opacity      (MaskType)
  Invert   : bool
  IsLinked : bool
GroupShape: Children[^1] is the mask, Children[..^1] the content
```

## Error Handling
1. **Wrong selection or depth limit:** command disabled or refused with a message; Core checks again.
2. **Empty visible area:** nothing drawn, the box (R5.2) and the object list keep it selectable.
3. **Offscreen bitmap cannot be created:** the group is not drawn and the error is logged; the document is unchanged.
4. **Corrupt file:** loading fails with the usual open-file error.

## Testing Strategy
- **Core:** box cases; `Covers` and hit test; removal rules; protection of the mask object; operations; transforms of linked, unlinked and enclosed groups; in mirrors and generators; file round trip and corrupt cases; SVG for every export variant.
- **App:** `MaskPixels`; scene entries; can-run rules and one step per command; drawing into an entered mask; panel, object list, menus, translations.
- **Headless:** pixel tests for clipping, opacity, inverted and nested masks, with a stroke at the edge.
- **Benchmark:** `MaskBenchmarks`, 500 nodes at 1920x1200 for both types (limit 33 ms). A spike measured about 21 ms for a screen-filling opacity mask. If the limit is missed, I report it and ask before adding a faster path.
- **Manual:** desktop run, the exported SVG in a browser and Inkscape, and a tablet check on the device.
