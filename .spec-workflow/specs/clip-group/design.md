# Design Document

## Overview
A clip group is a mask group with a third type, `MaskType.Base`: a `GroupShape` whose **first** child is the clipping object, which is also drawn. Everything that treats mask groups as one object, enters them or protects the mask applies to it. What differs is where the clipping object sits, how it is drawn, and a few removal rules.

## Steering Document Alignment
- Model, rules, hit testing, file and export in `PressToShape.Core` without Avalonia types; canvas and UI in `PressToShape.App` (`structure.md`).
- No new package (`tech.md`).

## Code Reuse Analysis
- **`MaskOperations`**: Make, Add, Remove, Release work for the new type.
- **Canvas composing** (`DocumentCanvasControl.Mask`, `MaskPixels`): a clip group composes its content as a clipping mask.
- **SVG** (`SvgExport.Mask`): the clip is written as for a clipping mask.
- **UI**: `MaskEditor`, `MaskMenuCommands`, object list rows.
- Not used: `MaskPanelViewModel` (hidden for clip groups), mask outlines.

## Architecture
```mermaid
graph TD
    G[GroupShape.Mask.Type = Base] --> M[MaskChild / ContentChildren]
    M --> R[Tree rules and hit testing]
    M --> S[CanvasScene: under, clipped content, over]
    M --> X[SvgExport]
```

The alternative, a separate `IsClipGroup` property beside `Mask`, would need every mask rule (protection, refusal, drawing into, snapping) a second time.

## Components

### Model (`Core/Masking`, `Core/Shapes`)
- `MaskType` gets `Base`. For it, `Invert` is false and `IsLinked` is true.
- `GroupShape.MaskChild` (first child for `Base`, else last) and `ContentChildren` (the others). All places that now use `Children[^1]` or `Children[..^1]` for masks use these, among them `ShapeTree.IsMaskObject`.
- The box is the base's box (R3.1).
- `MaskGeometry.Covers`: the base's area; nothing if the base is hidden.

### Tree rules (`Core/Documents`)
- `AddShapes` adds on top of a clip group.
- Arrange reorders the content only and keeps the base first. Moving *above* the base is allowed, moving the base is not (R4.2). The same in `ObjectEditor.CanMoveAbove`.
- `ShapeTree.RemoveIn`: without the base the content stays (dissolve); without content the base stays (R4.6, R4.7).
- `MaskOperations`: `Remove` of the last content leaves base and shape; `SetSettings` refuses changing from or to `Base`.
- Hit testing: content hits inside the base's area, then the base. A hidden base hits nothing (R2.6).

### Canvas (`App/Workspace`, `App/Controls`)
- `ScreenMask` gets `Under` and `Over` lists (empty for masks).
- `CanvasScene.Mask` for a clip group: `Under` = the base without strokes, mask list = the base painted solid, content = `ContentChildren`, `Over` = the base without fills. For group, mirror and generator bases the same split is applied to every part, also inside nested mask groups, whose own mask keeps its paint. A hidden base gives no entry.
- `DocumentCanvasControl.Mask` draws `Under`, the composed content, `Over`, all inside the group's opacity, so it fades as one image (R2.4). `Under` and `Over` are drawn also when the composed area is empty.
- `LiveChildOutlines` and the outline click in `CanvasInteraction.Groups` skip clip groups: the base is visible.

**Consequence of the split:** a half-transparent base shows its fill through the inner half of its stroke as before, but the content lies between them. With no content over the edge it looks like the same object alone.

### Generator (`Core/Generators/GeneratorCopies`)
The color list paints the base and not the content, the reverse of a mask group (R3.4).

### File and export (`Core/IO`)
- `"mask": {"type": "base"}`. The reader rejects `invert: true` or `linked: false` with it. Old files are unchanged; older app versions cannot open files with clip groups.
- SVG: `<g opacity>` with the base without stroke, a clipped `<g>` with the content, then the base without fill. The clip is a `<clipPath>`, or a `<mask>` if the base holds a mask group. Two new paint modes beside the existing mask paint: fill only and stroke only. A hidden base writes nothing.

### UI
- Command **Clip to Bottom Shape** in `MaskMenuCommands`, `EditorShellViewModel.Masks`, both menus; history step `MakeClipGroup`. Add, Remove and Release keep their step names.
- Object list: `ObjectRowType.ClipGroup` with its own icon and default name; the base row has a marker named "Base".
- Properties: no Mask section; fill and stroke stay hidden, opacity stays (R6.3).
- German: "Auf unterste Form beschneiden", "Schnittgruppe", "Basis", "Schnittgruppe erstellen".

## Error Handling
1. **Corrupt clip group in a file:** loading fails with the existing message.
2. **Command cannot run or fails:** disabled, or a message and no change, as for masks.
3. **Offscreen bitmap fails:** logged; the content is left out, the base is still drawn.

## Testing Strategy
- **Core:** child roles, box, hit testing, arrange and removal rules, operations, generator colors, file round trip and corrupt input, SVG.
- **App:** scene entries, transforms, drawing inside, commands and can-run rules, object list, menus.
- **Headless pixels:** shadow clipped, outline on top, group opacity, hidden base, group as base.
- **Benchmark:** add the type to `MaskBenchmarks`.
- **Manual:** desktop run, SVG in other viewers, tablet if connected.
