# Requirements Document

## Introduction

On the tablet, canvas handles can cover what the user wants to drag, or each other. Found on the device (TB336FU, 2026-12-25):

- A selected rectangle about 64 dp wide cannot be moved: its four radius handles cover its middle.
- On a radial generator the spiral handle and the two arc-end handles lie on each other.
- A mirror axis handle lies on the rotate handle of the selection and wins the press.

With very round corners the four radius handles also meet in the middle (follows from the code, not tried on the device).

This spec changes where these handles are drawn and grabbed in the **tablet layout**.

Sizes called "px" are screen pixels (device-independent), as elsewhere in the specs. "Finger size" means 36 px, the area that already grabs a radius, generator or mirror handle by finger.

## Alignment with Product Vision

`product.md`: touch and stylus are first-class (principle 3), and the two layouts may differ (principle 2). Precision stays available through the number fields and the generator bar (principle 4).

## Requirements

### R1: Small rectangles can be moved

**User Story:** As a tablet user, I want to drag a small rectangle, so that I can place it without zooming in.

#### Acceptance Criteria

1. IF the layout is the tablet layout AND the shorter side of the selected rectangle is less than 100 px on screen THEN the canvas SHALL not show or grab radius handles.
2. WHEN a rectangle is selected in the tablet layout AND the user drags it from its center THEN the rectangle SHALL move, at any size and zoom and with any corner radius.
3. WHEN radius handles are hidden by R1.1 THEN the radius fields in Properties SHALL still work.

### R2: Very round corners keep a free middle

**User Story:** As a tablet user, I want to move a rectangle with very round corners, so that rounding it does not stop me from placing it.

#### Acceptance Criteria

1. IF the layout is the tablet layout THEN a radius handle SHALL stop before the middle of the rectangle, so that a press at the center never grabs a radius handle.
2. WHILE the handles stop short THEN every radius from 0 to the largest radius SHALL still be reachable by dragging a handle.
3. The drawn handle MAY move less far than the pointer. The rounded outline and the Properties fields SHALL follow the radius as before.

### R3: Radial generator handles are separate

**User Story:** As a tablet user, I want to hit the spiral and arc handles of a radial generator one at a time, so that I change what I mean to change.

#### Acceptance Criteria

1. IF the layout is the tablet layout THEN the centers of the layout handles of a radial generator SHALL be at least finger size apart, with the spiral and arc-end handles spread along the circle.
2. IF the circle is too small on screen to keep them that far apart THEN the canvas SHALL hide the spiral and arc-end handles and keep the radius handle.
3. WHEN handles are hidden by R3.2 AND the user zooms in far enough THEN they SHALL appear again.
4. Dragging a spread handle SHALL change its value without a jump when pressed.

### R4: Mirror axis handles clear the rotate handle

**User Story:** As a tablet user, I want to rotate a mirror, so that the axis handles do not take the press.

#### Acceptance Criteria

1. IF the layout is the tablet layout THEN every mirror axis handle center SHALL be at least finger size from the center of the selection's rotate handle, at any axis angle, by running the axis further past the object.
2. WHEN the user presses the rotate handle of a selected mirror THEN the selection SHALL rotate, not the axis.

### R5: The desktop layout does not change

#### Acceptance Criteria

1. IF the layout is the desktop layout THEN handle positions, visibility and grab sizes SHALL be as before, for every input type.
2. In the tablet layout the new positions and visibility SHALL apply for finger, stylus and mouse alike.

## Non-Goals

- Grid and scatter generator handles, gradient handles, node handles.
- Changing how handles look or how large their grab areas are.
- Overlaps between generator layout handles and the selection's resize or rotate handles.
- Small text and other shapes without radius handles: their resize handles already leave the middle free.
- The other device findings (on-screen keyboard, button text alignment, small menu rows).

## Non-Functional Requirements

### Code Architecture and Modularity

- Handle positions stay pure functions in `Workspace/`, testable without a UI. Drawing and hit testing use the same positions.

### Performance

- Dragging redraws as smoothly as before. No numeric target.

### Usability

- A handle that is shown can be grabbed. A handle that cannot be grabbed is not shown.

## Verification

Unit tests for positions, visibility and hits; a run on the owner's tablet for R1 to R4. The feel with a real finger and stylus is for the owner.
