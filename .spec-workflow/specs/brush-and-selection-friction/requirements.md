# Requirements Document

## Introduction

The second round of test drawings showed three things that get in the way: a filled brush stroke takes the stroke color, so choosing it gives later shapes an outline; a click beside the artboard with the filled brush leaves a dot that is easy to miss; and Shift+click to add an object can be taken by a handle of the selection.

R1 and R2 replace parts of the spec `freehand-brush` (its R3.1, R3.2 and R3.8).

## Alignment with Product Vision

PressToShape is an editor that is easy to pick up. These changes remove surprises without adding a setting or a command.

## Requirements

### R1: The filled brush uses the fill color

**User Story:** As a user, I want to choose the color of a filled stroke without turning outlines on, so that my next shapes look as before.

#### Acceptance Criteria

1. A filled-outline stroke SHALL be filled with the current fill (color or gradient) and opacity, without a stroke of its own.
2. IF the current fill is "None" THEN the current stroke color SHALL be used; IF there is none either THEN the default stroke color.
3. The preview while drawing SHALL show the same color as the result.
4. Line mode SHALL stay as it is: stroke color, stroke width, no fill.
5. Drawing a stroke SHALL NOT change the current fill or stroke.

### R2: No dot beside the artboard

**User Story:** As a user, I want a click beside my drawing to leave nothing behind.

#### Acceptance Criteria

1. WHEN I click or tap without dragging outside the artboard with the filled brush THEN nothing SHALL be added and no undo step SHALL be made.
2. WHEN I click or tap inside the artboard or on its edge THEN a dot SHALL be added as today.
3. A dragged stroke SHALL be added wherever it starts, runs and ends, also fully outside the artboard.

### R3: Shift+click beats a handle

**User Story:** As a user, I want to add an object to my selection even where a handle of the selection lies on it.

#### Acceptance Criteria

1. WHEN I Shift+click without dragging on a resize or rotate handle AND an object lies under the pointer THEN the topmost such object SHALL be added to the selection, or removed if it is selected, as a Shift+click elsewhere does. The document SHALL NOT change.
2. IF no object lies under the pointer THEN the selection SHALL stay as it is.
3. WHEN I Shift+drag a handle THEN it SHALL resize or rotate as today.
4. A click on a handle without Shift SHALL behave as today.

## Non-goals

- A separate color for the brush.
- Changes to the handles of generators, mirrors, gradients, corners and path nodes.
- A touch replacement for Shift on the tablet.

## Non-Functional Requirements

- No new settings, texts or dependencies.
- The user manual SHALL describe the new behavior of the brush and of Shift+click.
