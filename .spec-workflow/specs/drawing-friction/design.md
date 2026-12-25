# Design Document

## Overview

Four independent changes: numbered objects (R1), checkerboards (R2), a hex box under the desktop color pickers (R3) and "Mirror at Center" (R4). No new packages.

## Steering Document Alignment

- **tech.md**: numbering and the mirror option are UI-free code in `Core`; the views stay thin.
- **structure.md**: new files go into the existing `Core/Documents`, `App/Controls` and `App/Workspace` folders.

## Code Reuse Analysis

- `EditorState.Edit`, `Commit`, `ReplaceDocument`: every document change passes through them, so numbering is applied there.
- `ShapeTree.Reidentify`: used by duplicate, paste and layer duplicate; it resets the number of a copy.
- `LayersViewModel.DefaultName`: already gives the translated type word.
- `ProjectFile.BuildShape`: the one place that reads a shape.
- `ColorFieldViewModel.Choose`, `BeginEdit`/`EndEdit`: apply a typed color and keep one undo step per opening.
- `MirrorOperations.Make`, `MirrorEditor`, `MirrorMenuCommands`: extended for the second command.

## Architecture

### R1: Numbered objects

```mermaid
graph TD
    A[EditorState: Edit / Commit / ReplaceDocument] --> B[ObjectNumbering.Apply before, after]
    B --> C[History, autosave, file]
    C --> D[LayersViewModel: type word + number]
```

- `Shape.Number` (`int`, 0 = none yet, never negative).
- `Core/Documents/ObjectType.cs`: enum `ObjectType` (rectangle, ellipse, path, text, group, live shape, generator, mirror, clipping mask, opacity mask, clip group) and `ObjectTypes.Of(Shape)`. The `switch` now in `LayersViewModel` moves here; the view model maps the result to `ObjectRowType`.
- `Core/Documents/ObjectNumbering.cs`: `Document Apply(Document? before, Document after)`. It walks all layers and containers bottom to top and decides per shape:
  1. In `before` with the same type and a number: it keeps that number, even if an operation rebuilt the object without it.
  2. In `before` with another type: it gets a new number (R1.5).
  3. Not in `before`: it keeps its number if no other object of its type has it, else it gets a new one.
  A new number is the highest of its type plus one. If nothing changes, the same document instance is returned, so "nothing changed" checks keep working.
- `ShapeTree.Reidentify` sets `Number = 0`, so copies always get new numbers (R1.6).
- `EditorState` calls `Apply` in `Edit` (only if the change returned another instance), in `Commit` (against the last recorded document) and in `ReplaceDocument` and the constructor (`before` = null, which numbers old files, R1.10). `Preview` is not numbered: an object being drawn shows the type word alone until the drag ends.
- `DocumentFileService` passes `_state.Document` (not the loaded instance) to the session, so opening does not mark the document as changed.
- File format: an optional `number` per shape. Older app versions ignore unknown fields, so `FormatVersion` stays 2; an older version drops the numbers when it saves. A negative number is rejected as invalid data, like other bad values.
- List text: the name if set, else `"{type word} {number}"`; the type word alone when the number is 0.

### R2: Checkerboard

- `Theme.axaml`: a tiled `DrawingBrush` resource `CheckerboardBrush` in the light and in the dark dictionary.
- XAML swatches (fill, stroke, palette, recent, stop color, generator color): the sized outer `Border` gets the checkerboard, an inner `Border` gets the color. The "Mixed" swatch stays as it is.
- `GradientStopBar`: a styled property `Checker`, drawn under the gradient and under each stop marker.
- `TabletColorSwatchView` is tablet-only and is not changed.

### R3: Hex box (desktop)

- `App/Workspace/HexColor.cs`: `TryParse` (`RRGGBB` or `RRGGBBAA`, optional `#`, any case) and `Format` (`#RRGGBB`, or `#RRGGBBAA` if not opaque).
- `App/Controls/HexColorBox.cs`: a `TextBox` with a two-way `Color` property and a `Chosen` event.
  - A color change from the picker rewrites the text.
  - Enter or lost focus: valid text sets `Color`; invalid text is replaced by the current color.
  - Enter also raises `Chosen`; the views call `ColorFieldViewModel.Choose` (R3.4).
  - Escape puts the current color back before the flyout closes.
- The four `ColorView`s get `IsHexInputVisible="False"` and a `HexColorBox` below, bound to their `Color`. So the existing `ColorChanged` path applies the color unchanged.
- Each flyout's closed handler commits the box before `EndEdit`, so a typed color is applied in the same undo step (R3.6).

### R4: Mirror at Center

- `MirrorOperations.Make(document, ids, newId, double? axisX = null)`: without `axisX` it is as today (right edge).
- `MirrorEditor.MakeCenteredAsync` passes `Document.ArtboardWidth / 2`; same history step `MakeMirror`.
- `EditorShellViewModel.MakeCenteredMirrorCommand` with `CanMakeMirror`; `MirrorMenuCommands.MakeCentered`; the menu item "Mirror at _Center" after "_Mirror" (desktop menu bar only).

## Components and Interfaces

| Component | Interface | Depends on |
|---|---|---|
| `ObjectTypes` | `ObjectType Of(Shape)` | shapes |
| `ObjectNumbering` | `Document Apply(Document? before, Document after)` | `ObjectTypes` |
| `HexColor` | `bool TryParse(string?, out Color)`, `string Format(Color)` | - |
| `HexColorBox` | `Color`, `Commit()`, `Chosen` | `HexColor` |

## Data Models

```
Shape
  + Number: int   // 0 = not numbered yet; unique per object type after numbering
```

## Error Handling

1. **Invalid hex text**: the box shows the current color again; nothing changes.
2. **Negative or non-integer `number` in a file**: the file is reported as invalid, as for other bad values.
3. **Duplicate numbers in a file**: the later object (upper) gets a new number.

## Testing Strategy

- **Core**: `ObjectNumbering` (each rule, copies, nested containers, old files, same instance when unchanged, 10,000 shapes), `Reidentify`, file round trip of `number`, `Make` with `axisX`.
- **App**: `EditorState` numbering with undo and redo, opening is not dirty, Layers row texts in English and German, `HexColor`, `HexColorBox`, `MakeCentered` command and menu item.
- **Headless**: typing a hex color applies it in one undo step, also on a shape without stroke; the box follows the picker.
- **Manual**: update `organizing.md`, `appearance.md`, `mirrors.md`; render the screenshots again; look at the checkerboard in light and dark.
