# Design Document

## Overview

The dash style becomes part of `Appearance`, next to cap and join, and follows the same route through the panel, the canvas, the project file and SVG. No new dependencies.

## Steering Document Alignment

The style and its pattern are in Core; App draws and edits it.

## Code Reuse Analysis

- `PropertiesViewModel.StrokeStyle.cs` (`ChangeStrokeStyle`, `SelectionValues`): the cap and join route.
- `NumberFieldViewModel`: the Dash and Gap fields, with its handling of invalid input and mixed values.
- `DocumentCanvasControl.DocumentPen`: canvas, PNG, JPEG, WebP and PDF draw through it. Avalonia's dash values are multiples of the pen width, as the requirements' lengths are.
- `SvgExport.WriteCapAndJoin`, `ProjectFile`.
- Copy and paste, convert, expand and the copies of generators and mirrors copy the whole `Appearance`, so they keep the dashes.

## Components and Interfaces

### Core
- `StrokeDash`: an immutable value with a type (`Solid`, `Dashed`, `Dotted`, `DashDot`, `Custom`), and a dash and gap for Custom only (0.1 to 100), so equal styles compare equal.
- `Pattern(cap)` gives the lengths and `CapFor(cap)` the cap to draw with:

| Type | Pattern | Cap |
|---|---|---|
| Solid | none | chosen |
| Dashed | 4, 2 | chosen |
| Dotted | 0, 3 (space of 2 between round dots) | round |
| Dash-dot | 4, 2, 1 (flat) or 0 (round, square), 2 | chosen |
| Custom | dash, gap | chosen |

- `ToCustom()` gives the start values of R3.2: 4 and 2; from Dotted a dash of 1 and a gap of 2.
- `Appearance.Dash`, `Solid` by default. `HistoryStepType.ChangeStrokeDash`.

### Project file
- Optional `strokeDash` (`dashed`, `dotted`, `dashDot`, `custom`) and, for custom, `dashLength` and `gapLength`. Missing means solid.

### Drawing and export
- `ScreenShape` carries the `StrokeDash`; `DocumentPen` sets the pen's dash style and cap from it.
- SVG writes `stroke-dasharray` (pattern × width) and the cap from `CapFor`.
- Hit testing and mask bounds do not change.

### Properties panel
- A third icon button with a `MenuFlyout` of radio entries; `StrokeStyleIcon` also pictures the dash types and "mixed".
- Below it Dash and Gap fields, visible while the shown type is Custom. A typed value changes only that length on each selected shape.

## Data Models

As above. Older versions of the app ignore the new entries.

## Error Handling

An unknown type, a custom style without lengths or a length outside 0.1 to 100 makes the file invalid, like a wrong cap.

## Testing Strategy

- Core: patterns and caps per type, value equality, limits, project file round trip and invalid values, SVG attributes.
- View model: mixed selection, one undo step, defaults for new shapes, fields.
- Pixel test on an exported picture: dashes have gaps; Dotted and Dash-dot show their dots, so the renderer does not drop zero-length dashes. If it does, the pen uses a tiny length instead.
- Manual, screenshots, `limitations.md`, `feature-gap.md`, code index.
