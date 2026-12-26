# Requirements Document

## Introduction

On the tablet the Properties panel opens slowly, and with the panel open a press meant to get back to the drawing starts a
shape. This spec makes the panel open at once and makes such a press only close the panel. It is the first of three specs
from [tablet-usability.md](../../../docs/tablet-usability.md) (items 1 and 2).

Measured on the owner's tablet (release build, one rectangle selected): Properties takes about 530 ms to open and 110 ms
to close, because its view is built again at every opening.

## Alignment with Product Vision

`product.md`: touch and stylus are first-class (principle 3), and panels float over the canvas only while asked for.

## Requirements

### R1: Open and close at once

**User Story:** As a tablet user, I want the panel to appear and disappear without a wait, so that changing a setting is
not a chore.

#### Acceptance Criteria

1. WHEN a tab of the panel is opened again THEN the app SHALL show it without building its view again.
2. WHEN a drawing is open THEN the app SHALL build the Properties view shortly after, without showing the panel, so that
   the first opening does not build it.
3. WHEN the panel is closed, or another tab is shown, THEN a hidden tab SHALL still show the current state when it is
   opened again (selection, tool, language, theme).
4. WHEN a tab is opened again THEN it SHALL show the scroll position it had when it was hidden.
5. WHEN the panel is closed THEN a value still being typed SHALL be applied, as today.

### R2: A press on the canvas closes the panel

**User Story:** As a tablet user, I want my first press outside the panel to only close it, so that nothing is drawn by
accident.

#### Acceptance Criteria

1. IF the panel is open (Properties, Layers or History) AND the active tool is Pen, Brush, Rectangle, Ellipse or Text WHEN
   one finger, a pen or a mouse presses on the canvas THEN the app SHALL close the panel.
2. That press, including its drag and release, SHALL NOT change the drawing, the selection or a path in progress, and SHALL
   NOT open the ring menu.
3. WHEN the next press starts THEN the tool SHALL work as usual.
4. IF the active tool is Select, Direct Select, Node, Width, Gradient, Eyedropper, Hand or Zoom THEN a press SHALL work as
   today and the panel SHALL stay open.
5. WHEN two fingers move or zoom the view THEN the panel SHALL stay open and nothing SHALL be drawn, also when the first
   finger lands before the second.
6. The panel icons, the toolbar, the tool column and the status bar SHALL work as today.
7. IF a color pick from the canvas is in progress WHEN the canvas is pressed THEN the app SHALL pick the color as today and
   the panel SHALL stay open, whatever the active tool is. This takes precedence over R2.1.

## Out of scope

- A pin that keeps the panel open while drawing (decided: not wanted).
- Palm handling and a pen-only mode (next spec).
- A floating bar or new ring menu slots (third spec).
- The desktop layout, which has no floating panel.

## Non-Functional Requirements

### Code Architecture and Modularity
The rule for which press closes the panel is logic in a view model, testable without a UI.

### Performance
- Building the Properties view ahead (R1.2) SHALL NOT delay showing the drawing.
- The opening and closing times are measured again on the tablet, in a release build, and reported.

### Security
No new data, network access or packages.

### Reliability
Kept views SHALL NOT keep reacting in a way that slows drawing noticeably; this is checked on the tablet.

### Usability
No new setting. The user manual is for the desktop app, so it does not change.
