# Requirements Document: Modifier buttons on the tablet

## Introduction

On a tablet without a keyboard there is no `Shift` or `Alt`, so squares, centered shapes, level lines and straight cuts
are hard or impossible. This feature adds two buttons that stand in for the keys, held with one hand while the pen draws
with the other, and gives the drawing tools a straight line with `Shift`.

## Alignment with Product Vision

`product.md` wants touch and stylus to be first-class (principle 3), the same tools on desktop and tablet (principle 2)
and precision when wanted (principle 4). `docs/feature-gap.md` lists on-screen modifier keys as missing.

## Terms

- **Modifier button**: the on-screen **Shift** or **Alt** button.
- **Held**: a finger rests on the button.
- **Locked**: the button stays on after a short tap, without a finger.
- **On**: held or locked, or the keyboard key is pressed.
- **Canvas action**: one stroke, drag or tap on the canvas with the pen.
- **Cut-off hold**: some tablets report a resting finger as lifted the moment the pen touches down, and report no finger
  while the pen is on the screen. The owner's TB336FU does (see `device-report.md`).

## Requirements

### R1: The buttons

**User Story:** As a tablet user, I want Shift and Alt on screen, so that I can use them without a keyboard.

#### Acceptance Criteria

1. WHILE the tablet layout is shown and "Draw with the pen only" is on THEN the system SHALL show a Shift and an Alt
   button at the bottom left of the canvas.
2. WHILE "Draw with the pen only" is off, and in the desktop layout, the buttons SHALL NOT be shown.
3. THE buttons SHALL NOT cover the favorite tool buttons, the tool menu button or the status bar.
4. A button that is on SHALL be highlighted.
5. WHEN a finger touches a button THEN nothing SHALL happen on the canvas: no stroke, no view movement, no menu.
6. WHERE the tablet reports a finger while the pen is drawing, a button SHALL work during the stroke, and pressing or
   releasing it SHALL NOT end the stroke.

### R2: Hold and lock

**User Story:** As a user, I want to hold a button or tap it once, so that I can also work with one hand.

#### Acceptance Criteria

1. WHILE a finger rests on a button THEN its modifier SHALL be on.
2. WHEN a button is tapped THEN it SHALL be locked.
3. WHEN the next canvas action ends THEN a locked button SHALL unlock. Moving or zooming the view SHALL NOT unlock it.
4. WHEN a locked button is tapped again THEN it SHALL unlock.
5. WHEN a button is held during canvas actions and then released THEN it SHALL NOT be locked.
6. Shift and Alt SHALL be usable together.
7. WHEN the buttons disappear (R1.2) THEN nothing SHALL stay locked.
8. WHEN a held button's finger is reported as lifted or cancelled at most 100 ms before the pen touches the canvas THEN
   its modifier SHALL stay on for that whole canvas action, and go off when the action ends.
9. On a tablet with the cut-off hold, pressing or releasing a button in the middle of a stroke (R3.2, R4.3) is not
   possible. The keyboard is not affected.

### R3: Same effect as the keys

**User Story:** As a user, I want the buttons to do what the keys do, so that there is one thing to learn.

#### Acceptance Criteria

1. WHILE a modifier button is on THEN a canvas action SHALL behave as with that keyboard key pressed, for every behavior
   that key has on the canvas, including taps (for example adding to the selection).
2. WHEN a button is pressed or released during a drag THEN the preview SHALL follow at once, without the pen moving.

### R4: Straight strokes

**User Story:** As a user, I want straight lines and cuts from my drawing tools, so that I can draw frames and edges.

#### Acceptance Criteria

1. WHILE Shift is on during a stroke of the Brush, the pencil, either eraser or the knife THEN the stroke SHALL be a
   straight line from its start to the pen.
2. WHEN that line is within 3 degrees of a multiple of 45 degrees THEN it SHALL snap to that angle.
3. WHEN Shift is pressed in the middle of a stroke THEN the whole stroke SHALL become straight. WHEN it is released
   before the pen lifts THEN the freehand stroke SHALL come back.
4. A straight Brush stroke SHALL have the set width along its whole length, without pen pressure. Tapered ends SHALL
   still apply when switched on.
5. R4.1 to R4.4 SHALL also hold on the desktop with the `Shift` key.
6. A stroke of the eraser end of a stylus SHALL follow these rules as the eraser does.

### R5: The knife's "Straight" switch

**User Story:** As a user, I want one way to make a straight cut, so that the bar stays simple.

#### Acceptance Criteria

1. The "Straight" switch of the knife SHALL be removed, together with its stored setting.

## Non-Goals

- A Ctrl button. Snapping stays switchable in the status bar.
- Buttons while drawing with a finger.
- A finger anywhere on the screen as a modifier.
- Draw-and-hold gestures that straighten a line.
- A gap width for the knife (comic panels), which is a later spec.

## Non-Functional Requirements

### Code Architecture and Modularity
- Buttons and keyboard feed the same modifier state; tools do not tell them apart.

### Performance
- Holding a button does not slow down drawing.

### Reliability
- WHEN a touch on a button is cancelled by the system or the app loses focus THEN the modifier SHALL go off, except as
  in R2.8.

### Usability
- The buttons have the touch size of the other floating buttons and accessible names. All new texts are translated
  (English, German), and the user manual describes straight strokes.
