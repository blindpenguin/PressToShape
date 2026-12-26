# Requirements Document

## Introduction

Thick-and-thin lines, as in comic inking. The user places **width points** on a line and drags the line thicker or thinner there. The path stays editable, and the width flows smoothly between the points.

## Alignment with Product Vision

Comic and illustration line art is core hobbyist work (`product.md`). The feature is non-destructive (principle 5), works with mouse, finger and pen on both layouts (principles 2 and 3), and needs no manual for the basic drag (principle 1).

## Terms

- **Stroke width**: the object's existing width setting.
- **Width point**: a place on a line with its own width, given as a share of the stroke width (0 % or more; there is no practical upper limit, only a safety bound of 1,000,000 % against absurd values). It is equal on both sides of the line.

## Requirements

### R1: Width points

**User Story:** As a user, I want to say where a line is thick or thin, so that it looks inked.

#### Acceptance Criteria

1. Paths, rectangles and ellipses SHALL be able to have width points.
2. The drawn width SHALL change smoothly between neighbouring width points.
3. An open end without a width point of its own SHALL have the plain stroke width. One point in the middle of an even line SHALL therefore leave both ends unchanged.
4. On a closed line the width SHALL flow across the start point. A single point on a closed line SHALL fade to the plain stroke width away from it.
5. 0 % SHALL give a sharp tip.
6. WHEN the stroke width changes THEN all widths SHALL scale with it.
7. A line without width points SHALL look as it does today.
8. Compound paths SHALL keep width points per sub-path.

### R2: Width tool

**User Story:** As a user, I want to shape the width directly on the canvas, so that it is quick and precise.

#### Acceptance Criteria

1. A **Width** tool SHALL be in the tool column of both layouts, with the key `W`.
2. WHEN I drag away from a place on a line THEN a width point SHALL be created there and follow the drag to set its width.
3. WHEN I drag the width handles of a point THEN its width SHALL change.
4. WHEN I drag the point itself THEN it SHALL move along its line.
5. WHEN a point is selected THEN the Properties panel SHALL show its width in percent as an editable field, and a delete action. `Delete` SHALL also remove it.
6. WHEN I use the tool on a rectangle or ellipse THEN it SHALL become a path with the first width point, as with node editing.
7. Each drag, typed value or deletion SHALL be one undo step. `Escape` during a drag SHALL restore the line.
8. On the tablet, points and handles SHALL have touch-sized grab areas and stay usable with finger and pen.

### R3: Presets

**User Story:** As a user, I want common line shapes in one step, so that I only adjust them.

#### Acceptance Criteria

1. The Properties panel SHALL offer: **Even width** (removes all points), **Taper both ends**, **Taper start**, **Taper end**, **Swell in middle** (ends 100 %, middle 200 %) and **Nib**.
2. **Nib** SHALL ask for an angle and create points that make the line thick across the angle and thin along it.
3. A preset SHALL create ordinary width points, once. Later node edits SHALL NOT recalculate them.
4. A preset SHALL replace the existing points.
5. A preset SHALL apply to all selected paths, rectangles and ellipses in one undo step.

### R4: Brush

**User Story:** As a user with a pen, I want the pressure to become width points, so that I can correct a drawn line afterwards.

#### Acceptance Criteria

1. The Brush SHALL have one mode that creates a stroked path with no fill. The **Filled outline** mode SHALL be removed.
2. The stroke color SHALL be the current Stroke color; if Stroke is None, the current Fill color.
3. The Brush width SHALL become the stroke width.
4. WHILE **Use pressure** is on and a pen reports pressure, the line SHALL get width points that follow it, from 10 % to 100 %. A mouse SHALL draw the full width.
5. **Taper ends** SHALL create width points that give pointed ends.
6. The points SHALL be few enough to edit by hand: no more than are needed to follow the recorded width within 5 % of the stroke width.
7. A single click on the artboard SHALL make a round filled dot of the brush width, in the line color.
8. WHEN a stroke ends near its start AND Taper ends is off THEN the line SHALL close. With Taper ends on it SHALL stay open.
9. Filled shapes drawn with the old mode SHALL stay as they are.

### R5: Editing and reshaping

**User Story:** As a user, I want widths to survive later edits, so that my inking is not lost.

#### Acceptance Criteria

1. A width point SHALL stay with its segment at the same place between its two nodes while nodes or handles move.
2. WHEN a node is added or deleted THEN the points SHALL stay at about the same place on the line.
3. Move, resize, rotate, flip, duplicate, paste, convert to path, reverse direction, combine, break apart, Expand, and mirror and generator copies SHALL keep the points. Reversing and mirroring SHALL keep each width at its place.
4. Resizing SHALL NOT change the widths, as it does not change the stroke width.
5. Boolean operations and live shapes SHALL keep the points on the parts of the line that survive. New edges SHALL have the plain stroke width.
6. **Simplify** SHALL keep the points, moved to the nearest place on the result.
7. **Copy and Paste Appearance** SHALL carry the points, placed on each target by their share of the line's length.

### R6: Everywhere the stroke goes

#### Acceptance Criteria

1. Canvas and the PNG, JPEG, WebP, SVG and PDF exports SHALL show the same widths. SVG has no varying stroke, so it SHALL write the stroke as a filled path.
2. The project file SHALL keep the width points. Files without them SHALL open unchanged.
3. Caps, joins, dashes and gradient strokes SHALL work with varying width. Each dash SHALL be as wide as the line at its place.
4. Selecting by click SHALL use the drawn width.
5. **Stroke to Path** SHALL give the varying outline.
6. A half transparent stroke SHALL NOT look darker where its own parts overlap.

## Non-Goals

- Different widths on the two sides of a line, or an abrupt jump of width at one point.
- Varying width on text.
- Width points on rectangles or ellipses that stay rectangles or ellipses.
- A live nib setting, own saved width presets.
- Wobble, roughness and multiple sketch lines (separate, later).

## Non-Functional Requirements

### Code Architecture and Modularity
- Width data and outline geometry live in Core without UI dependencies. No new dependencies.

### Performance
- Dragging a width point SHALL stay fluid on a line of 100 nodes, on desktop and tablet.
- Lines without width points SHALL draw as fast as today.

### Reliability
- Damaged width data in a file SHALL be reported like other invalid project data, never crash the app.

### Usability
- Texts are translated. The manual, shortcut list, screenshots and `docs/feature-gap.md` are updated.
