# Requirements Document

## Introduction

In the test drawings, hair and beards were tedious: every strand had to be built node by node with the pen. This spec adds a Brush tool that turns a freehand movement with mouse, stylus or finger into a vector object. It has two modes:

- **Filled outline**: a closed filled path in the shape of the stroke, which can taper and follow stylus pressure.
- **Line**: a path along the movement with a normal stroke.

## Alignment with Product Vision

product.md asks for comfortable drawing with mouse and keyboard or with touch and stylus, and for an editor that hobbyists pick up easily. The brush makes ordinary path objects, so it stays within vector drawing (raster image editing is out of scope). Stylus pressure is an open decision in tech.md; this spec decides it for the brush, and tech.md is updated with the design.

## Requirements

### R1: The Brush tool

**User Story:** As a user, I want a brush tool, so that I can draw by hand instead of placing nodes.

#### Acceptance Criteria

1. The desktop tool column SHALL have a "Brush" tool next to the Pen, with the key `B`.
2. The tablet tool column SHALL have the Brush in the group of the Pen.
3. WHEN the user drags with the brush THEN the app SHALL show the stroke while it is drawn, and SHALL add it to the document on release as one undo step.
4. The mode SHALL be "Line" or "Filled outline", chosen in the tool options. The first start SHALL use "Line".
5. A new brush object SHALL NOT be selected, and drawing it SHALL clear the previous selection.
6. Each stroke SHALL be its own object. It SHALL NOT be merged with others.
7. The brush SHALL NOT snap to grid, guides or objects, whatever the snapping settings are.
8. WHEN the drag is interrupted by a second finger or a lost pointer, or the user presses `Escape`, THEN no object SHALL be added and no undo step recorded.
9. The object SHALL be placed in the document, and be reflected while drawn in a mirror, the same way a path drawn with the pen is.

### R2: Line mode

**User Story:** As a user, I want an editable line along my movement, so that I can change its width, color and nodes afterwards.

#### Acceptance Criteria

1. The result SHALL be a path with the current stroke color, stroke width, cap, join and opacity, and no fill.
2. IF there is no current stroke color THEN the line SHALL still be added without one, as the pen does.
3. WHEN a stroke ends close to its start (within a few screen pixels) and has been away from it in between THEN the path SHALL be closed.
4. A click or tap without dragging SHALL add nothing.

### R3: Filled-outline mode

**User Story:** As a user, I want strokes that start and end thin and react to my stylus, so that hair and beards look natural.

#### Acceptance Criteria

1. The result SHALL be a closed filled path filled with the current stroke color and opacity, without a stroke of its own.
2. IF there is no current stroke color THEN the current fill color SHALL be used; IF there is none either THEN the default stroke color.
3. The brush width SHALL be in document pixels.
4. WHEN "Taper ends" is on THEN the stroke SHALL narrow towards both ends.
5. WHEN "Use pressure" is on AND the device reports pressure THEN the width SHALL follow it, from about a tenth of the brush width at a light touch to the brush width at full pressure.
6. WHEN the device reports no pressure (mouse, finger) OR "Use pressure" is off THEN the full brush width SHALL be used.
7. WHEN both switches are off THEN the stroke SHALL be round-ended with one width.
8. A click or tap without dragging SHALL add a round dot of the brush width, affected by pressure as in criterion 5 and not by taper.
9. A stroke that crosses itself SHALL be filled completely, without holes at the crossings. A loop that the movement only goes around SHALL stay open inside.

### R4: Smoothing and the result

**User Story:** As a user, I want a shaky movement to become a clean curve, so that lines look confident and stay easy to edit.

#### Acceptance Criteria

1. A "Smoothing" setting from 0 to 100 % (default 50) SHALL control how closely the result follows the movement.
2. The result SHALL consist of curve segments with far fewer nodes than the recorded pointer positions, editable with the node tools.
3. Sharp turns SHALL stay recognizable at the default smoothing.
4. Canvas, project file, SVG and the other exports SHALL show the result alike, like any other path.

### R5: Settings

**User Story:** As a user, I want the brush to keep my settings.

#### Acceptance Criteria

1. The tool options SHALL show, while the Brush is active: Mode, and in filled-outline mode Width (1 to 200 px, default 8), Taper ends (default on) and Use pressure (default on), and Smoothing. In line mode they SHALL show Smoothing and give access to the stroke width.
2. `[` and `]` SHALL make the brush narrower and wider while the Brush is active (desktop): the brush width in filled-outline mode, the stroke width in line mode.
3. Mode, width, smoothing and both switches SHALL be kept across app restarts.
4. Changing a setting SHALL NOT change the document.

### R6: Pointer

**User Story:** As a user, I want to see how wide I am about to draw.

#### Acceptance Criteria

1. WHILE the pointer is over the canvas with the Brush (desktop) THEN it SHALL be a circle of the stroke's width at the current zoom (in line mode, the stroke width).
2. WHEN the circle would be too small to see THEN a small cross SHALL mark the position.

## Non-Goals

- Adding to or redrawing an existing path with the brush.
- Changing the width of a filled stroke after it was drawn.
- Width by drawing speed, tilt, textured or raster brushes.
- An eraser.
- Palm rejection beyond the existing two-finger rule.

## Non-Functional Requirements

### Code Architecture and Modularity
- Smoothing, curve fitting and outline building are in Core without Avalonia and unit-tested.
- No new NuGet packages.

### Performance
- The stroke on screen follows the pointer without visible lag, also for a drag of several seconds.
- Turning a released stroke into its object takes well under half a second for a stroke of 2,000 pointer positions.

### Security
- No new input from files or network.

### Reliability
- Any movement, including standing still, going back over itself or leaving the canvas, SHALL give a valid object or none, never an error.

### Usability
- All new texts are translated (English and German).
- The desktop user manual describes the tool and its keys.
