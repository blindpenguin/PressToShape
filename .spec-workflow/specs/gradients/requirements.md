# Requirements Document

## Introduction

Fill and stroke can be painted with a linear or radial gradient instead of a flat color. A gradient belongs to the shape and follows it. It is set up with a new Gradient tool on the canvas and in the Properties tab, saved in the project file and exported to SVG.

## Alignment with Product Vision

Gradients are on the "After the MVP" list of `product.md`. They give hobbyists soft shading, which also makes clip groups useful for soft shadows and opacity masks useful for real fades. SVG stays the interchange format.

## Terms

- **Paint**: what fills or strokes a shape: none, a flat color, or a gradient.
- **Stop**: a color with transparency at a position from 0% to 100%.

## Requirements

### R1: Gradient paint

**User Story:** As a user, I want to paint a fill or stroke with a gradient, so that I can shade my drawings.

#### Acceptance Criteria

1. The system SHALL allow a linear or radial gradient as the fill and, independently, as the stroke of rectangles, ellipses, paths, texts and live shapes.
2. A gradient SHALL have at least 2 and at most 256 stops, each with its own color, transparency and position.
3. A linear gradient SHALL be defined by a start point and an end point.
4. A radial gradient SHALL be defined by a center, two radii that can be turned (circle or ellipse) and a focal point. The focal point SHALL stay inside the ellipse.
5. Beyond the first and last stop, and beyond the ends of the gradient, the end colors SHALL continue.
6. The object's opacity SHALL apply on top of the stops' transparency.
7. A text SHALL have one gradient across its whole box, not one per glyph.

### R2: Following the shape

**User Story:** As a user, I want a gradient to stay on its shape, so that I can transform shapes without fixing their shading.

#### Acceptance Criteria

1. WHEN a shape is moved, resized, rotated or flipped THEN its gradient SHALL move, scale, turn and flip with it. A text is not mirrored, as today.
2. WHEN a shape's nodes are edited THEN the gradient SHALL keep its place relative to the shape's box.
3. WHEN a shape is duplicated, copied, pasted, mirrored, repeated by a generator or expanded THEN the result SHALL keep the gradient.
4. WHEN a generator's color list colors a copy THEN the list color SHALL replace the gradient with that flat color. Without a list color the gradient SHALL be kept. The list holds flat colors only.
5. IF a shape's box has no width or no height (a straight line) THEN a gradient stroke SHALL still be visible along the line.

### R3: Choosing a gradient in Properties

**User Story:** As a user, I want to switch a paint between flat and gradient, so that gradients are easy to find.

#### Acceptance Criteria

1. The Properties tab SHALL offer for fill and for stroke: none, flat color, linear gradient, radial gradient.
2. WHEN a flat paint becomes a gradient THEN its stops SHALL be the current color and the same color fully transparent.
3. WHEN a linear gradient becomes radial or back THEN the stops SHALL be kept.
4. WHEN a gradient becomes a flat color THEN the color of the first stop SHALL be used.
5. The tab SHALL show a stop bar in which stops can be added, moved, deleted and recolored. Deleting SHALL be disabled with 2 stops and adding with 256.
6. The tab SHALL show the angle of a linear gradient and the position in percent of the selected stop as numbers that can be typed.
7. WHEN several shapes are selected and a gradient is applied or changed THEN each SHALL get it, fitted to its own box. Differing paints SHALL show "Mixed", as for colors.
8. WHEN a palette swatch or a flat color is applied to a gradient paint THEN the paint SHALL become that flat color. Editing a stop's color is done on the stop.

### R4: Gradient tool

**User Story:** As a user, I want to set direction and size on the canvas, so that I can see the shading while I shape it.

#### Acceptance Criteria

1. The toolbox SHALL have a Gradient tool on desktop and tablet. While it is active, selected shapes show gradient handles and no move, resize or rotate handles.
2. A switch in Properties SHALL choose whether the tool works on the fill (default) or the stroke.
3. WHEN I drag across the canvas with shapes selected THEN the gradient of every selected shape SHALL be set from that drag, each stored relative to its own box. A flat or empty paint SHALL become a linear gradient (R3.2).
4. WHEN I drag with nothing selected on a shape THEN that shape SHALL be selected and set from the drag.
5. For a linear gradient I SHALL be able to drag the start and end points; for a radial gradient the center, both radius handles (which also turn it) and the focal point.
6. Stops SHALL show as dots on the gradient line. I SHALL be able to add one on the line, move it along the line, select it to change its color, and delete it.
7. WHEN several shapes are selected THEN each SHALL show its handles, and dragging a handle SHALL change only that shape.
8. Dragged points SHALL snap to the corners, edge middles and center of the shape's box. Holding Shift SHALL lock the line to steps of 45 degrees.
9. WHILE a handle is dragged the canvas SHALL show the result, and one drag SHALL be one undo step. Escape SHALL cancel a drag.
10. On the tablet the handles SHALL have touch sizes.

### R5: Eyedropper

**User Story:** As a user, I want to pick colors and whole gradients from shapes.

#### Acceptance Criteria

1. WHEN I click a gradient shape with the eyedropper THEN the system SHALL take the single color painted at that point.
2. WHEN I hold Ctrl on the desktop, or long press on the tablet, THEN the system SHALL take the whole gradient and apply it to the selection (fitted to each box), or to the default paint with nothing selected.
3. Shift SHALL keep applying to the stroke, also together with Ctrl.
4. A color picked for a stop from the canvas SHALL follow R5.1.

### R6: New shapes

#### Acceptance Criteria

1. WHEN a gradient is set with nothing selected THEN it SHALL become the default paint, and each newly drawn shape SHALL get it, fitted to its box.
2. WHEN gradients are changed with a selection THEN the defaults SHALL NOT change.

### R7: File and SVG

#### Acceptance Criteria

1. WHEN a document is saved and reopened THEN all gradients SHALL be restored exactly.
2. Files without gradients SHALL load unchanged, and documents without gradients SHALL be saved as today.
3. IF a file holds an invalid gradient (wrong stop count, position outside 0 to 100%, non-finite or out-of-range numbers) THEN loading SHALL fail safely with the existing error message.
4. SVG export SHALL write linear and radial gradients that look like the canvas in Inkscape and web browsers, also inside masks, clip groups, mirrors, generators and live shapes.

### R8: Texts, history and documentation

#### Acceptance Criteria

1. Every change SHALL be undoable and have an understandable name in the History tab.
2. All new texts SHALL be translated into German.
3. `docs/feature-gap.md`, `tech.md` (decision) and the code index SHALL be updated.

## Non-Goals

- Conic gradients, mesh gradients and patterns.
- Saved gradient swatches in the palette.
- Mirror or repeat beyond the ends.
- One gradient spanning several shapes.
- A gradient along a stroke's path.
- Gradients on the artboard background.
- SVG import.

## Non-Functional Requirements

### Code Architecture and Modularity
- The gradient model and its geometry live in Core without Avalonia. Logic is testable without a UI.

### Performance
- Dragging a handle SHALL stay at least 30 frames per second on a document with 500 shapes that have gradients.

### Security
- File contents are untrusted and validated on load (R7.3).

### Reliability
- A gradient that cannot be drawn SHALL NOT stop the rest of the drawing from being drawn.

### Usability
- Stop bar and handles work with mouse, touch and stylus, and have accessible names.
