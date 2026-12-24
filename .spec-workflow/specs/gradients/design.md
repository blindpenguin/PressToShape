# Design Document

## Overview

`Appearance.Fill` and `Appearance.Stroke` change from `Color?` to `Paint?`. A paint is a flat color or a gradient. Gradient geometry is stored relative to the shape's box, so every existing transform carries it along. Core holds the model and the math, the canvas draws it with Avalonia gradient brushes, SVG export writes `linearGradient` and `radialGradient`, and a Gradient tool edits it with canvas handles.

## Steering Document Alignment

- `tech.md`: Core stays without Avalonia, no new package. A decision 23 (gradients as a paint type) is added.
- `structure.md`: model in `Core/Shapes`, logic in `App/Workspace`, view models in `ViewModels/Editor`, the stop bar in `App/Controls`.

## Code Reuse Analysis

- **`ShapeMirroring.MirrorX`**: the one place flip, mirror and generator mirroring go through; it also mirrors the gradient.
- **`Appearance` on `GroupShape` (live shapes), `EditorState.DefaultAppearance`, `PropertiesViewModel` preview and commit**: gradients pass through unchanged (R6 follows from defaults being relative to the box).
- **`RadiusHandles` / `CanvasInteraction.Radius`**: the pattern for handle hit testing, drag from the start state, one history step.
- **`ColorFieldViewModel`**: recolors the selected stop through the same color picker flow.
- **`LongPressTracker`**: whole-gradient pick on the tablet.
- **`SvgExport.Writing`**: its counter for unique ids in `<defs>`.

## Components and Interfaces

### Core model (`Core/Shapes/Paint*.cs`)
- `abstract record Paint`, with an implicit conversion from `Color`, so `Fill = color` keeps working.
- `SolidPaint(Color Color)`.
- `abstract record GradientPaint(ImmutableArray<GradientStop> Stops)`: 2 to 256 stops, sorted by position, equality by content.
  - `LinearGradientPaint`: `Start`, `End`, as fractions of the box.
  - `RadialGradientPaint`: `Center`, `AxisX`, `AxisY` (fractions of the box), `Focal` (in the unit circle, at most 0.99 from the center, so all renderers agree).
- `GradientStop(double Position, Color Color)`.
- `Paint.FlatColor`: the color, or the first stop's color (R3.4).

### Core geometry (`Core/Shapes/GradientGeometry.cs`)
- `Resolve(paint, box)`: document coordinates in the unrotated frame of the box. A box side under 1 unit counts as 1, which covers straight lines (R2.5).
- `ToFraction(point, box)`: the reverse, for drags.
- `ColorAt(paint, box, rotation, x, y)`: the color at a point, for the eyedropper. Pads with the end colors, interpolates like SVG.
- `Default(type, color, box)`: stops color → same color transparent; linear top to bottom (along the longer side if the box has no height or width), radial centered with half the box as radii.

**Bands square to the line:** `Start` and `End` are points; the bands are always perpendicular to the line between them in document units. No shear is stored.

### Existing Core code
- `ShapeMirroring.MirrorX`: mirrors `Start`, `End`, `Center`, axes and focal. Text stays unmirrored.
- `GeneratorCopies.Painted`: a list color replaces the paint (R2.4).
- `ProjectFile`: new optional entries `fillGradient` and `strokeGradient` next to `fill` and `stroke`; a gradient writes no color string. Files without gradients are byte for byte as before. Version stays 2. Rejected: both a color and a gradient, unknown type, bad stop count, positions outside 0..1, non-finite or huge geometry.
- `SvgExport`: one `<defs>` gradient per painted shape, `gradientUnits="userSpaceOnUse"` with resolved coordinates (inside the element's rotate transform). Radial: unit circle with `gradientTransform`, `fx`, `fy`. Alpha as `stop-opacity`. Clip paths need no gradient; opacity-mask export inverts each stop.

### Canvas
- `ScreenShape.Fill`/`Stroke` become `Paint?`; `CanvasScene` passes them on.
- `Controls/PaintBrushes.cs`: paint and screen box → immutable brush with absolute points. Used by shapes, paths, straight lines, live outlines and text.
- Text: `TextLayout` draws relative to each line's origin, so the brush is shifted by that origin per line (checked with a test drawing: without it every line gets the first color only).
- Mask and clip-group code needs no change in logic: solid paints replace gradients for clip areas.

### Gradient tool
- `Tool.Gradient`, shortcut `G`, icon `GradientHorizontal`; on the tablet in one group with the Eyedropper.
- `Workspace/GradientHandles.cs`: positions, hit testing, touch sizes. Linear: start, end, stop dots. Radial: center, two axis ends, focal, stop dots on the first axis.
- `Workspace/CanvasInteraction.Gradient.cs`: drags (handles, stop, new line), snapping to the box's 9 points, Shift = 45°, Ctrl suspends snapping, Escape cancels, one history step. A new drag sets every selected shape (R4.3); a handle drag changes one shape. Dragging an axis end turns both axes and keeps them square.
- Click on the line adds a stop; Delete removes the selected stop (also a button in the stop bar, for the tablet).
- `EditorState` holds the target (fill or stroke) and the selected stop index.

### Properties
- `GradientViewModel`: paint type per fill and stroke (None, Flat, Linear, Radial), tool target, stops, selected stop, position, angle. Shown with the stop bar under the row of the target.
- `Controls/GradientStopBar.cs`: add, drag, select, delete; keyboard and touch; accessible name.
- `ColorFieldViewModel`: with a gradient paint the swatch previews the gradient (desktop, tablet and toolbox swatches). Picking a flat color or palette swatch replaces the gradient (R3.8).
- History: new step "Change gradient"; switching type uses the existing "Change fill"/"Change stroke".

### Eyedropper
- Click: `ColorAt` on the hit shape (or generator/mirror copy).
- Ctrl+click, or long press by touch, takes the paint of the slot under the point (fill, else stroke); Shift applies it to the stroke. A touch press therefore picks on release.

## Live shapes (amendment)

A live shape's gradient is relative to the box of its computed result, which is what is drawn. A group has no rotation, so rotating or flipping a whole live shape turns its children but not its box frame. To keep R2.1:

- `Core/Shapes/LiveShapeGradients.cs` takes the live group before and after the transform and the turn or flip that was applied. It maps the gradient's points from the old result box into document units, applies the same rigid change, and stores them relative to the new result box.
- `SelectionTransforms` (rotate, quarter turns, flip) calls it for every live group whose children are all transformed. Move and resize need nothing.
- The result is computed right away (`LiveShapeGeometry.ComputeNow`), only for live shapes that have a gradient. A very complex one may lag while it is dragged.

## Data flow

```mermaid
graph LR
  Tool[Gradient tool / Properties] --> State[EditorState preview] --> Doc[Appearance.Paint]
  Doc --> Geo[GradientGeometry] --> Canvas[PaintBrushes]
  Geo --> Svg[SvgExport]
  Geo --> Drop[Eyedropper]
  Doc --> File[ProjectFile]
```

## Error Handling

1. **Invalid gradient in a file:** loading fails with the existing message, the open document is unchanged.
2. **Start equals end or zero radius:** drawn as the last stop's flat color, as SVG does.
3. **Brush creation fails:** logged, the shape is drawn with the flat color.

## Testing Strategy

- **Core:** paint equality, stop validation, geometry and `ColorAt` (including lines and rotation), mirroring, generator colors, file round trip and corrupt files, SVG markup.
- **App:** view model, handle hit testing, drags and history steps, eyedropper with modifiers, new-shape defaults, translations.
- **Headless pixel tests:** linear, turned radial with focal, stroke, rotated shape, two-line text, inside clip group and opacity mask.
- **Performance:** benchmark redrawing and dragging with 500 gradient shapes (30 fps).
- **Manual:** desktop run, SVG in librsvg, Inkscape and Firefox, tablet if connected.
- Changing the paint type breaks compile in existing tests that compare colors; they are updated, not loosened.
