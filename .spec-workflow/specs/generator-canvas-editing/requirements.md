# Requirements Document

## Introduction
Generators are powerful but feel technical: nearly every setting is a number field, and the canvas shows one or two unlabeled diamonds. This spec makes a generator editable where it is drawn: handles that explain themselves, direct editing of the first and last copy, a small floating bar with one-click looks, and a simpler settings panel. It adds no new generator abilities and does not change the file format.

## Alignment with Product Vision
"Approachable first" (no manual needed), "touch and stylus are first-class" (same controls on the tablet), "precision when wanted" (every value stays editable as a number) and "non-destructive and safe" (every change is one undo step).

## Decisions Taken (confirmed with the owner, 2026-12-24)
- Grid spacing is edited by dragging gaps. Columns and rows are changed with count steppers outside the resize handles.
- First/last copy editing: size, rotation, opacity, width and height. Handles appear after a click on a marker.
- With distance progression the markers sit on an innermost and an outermost copy.
- Circle: the ring and a radius handle on it change both radii; a separate knob on the ring makes a spiral and snaps back to a circle.
- All counts use a stepper (a number with two arrow buttons), not a drag (changed after trying the drag knob).
- Floating bar under the pattern with layout, looks, colors and Shuffle; it can be switched off.
- Looks stack per property and toggle off.
- Desktop and tablet.

## Terms
- **Layout handle:** a canvas control that changes where copies go.
- **Count stepper:** the number of copies, columns or rows with an arrow button on each side.
- **Copy marker:** the control on the first or last copy that opens its **copy handles**.

## Requirements

### R1: Handles that explain themselves
**User Story:** As a user, I want to see what each control does, so that I can try things without reading a manual.

1. Each handle SHALL have an icon or shape that matches its action and differs from resize, rotate and corner radius handles.
2. WHEN the mouse or a hovering pen is over a handle THEN the system SHALL show its name, and the cursor SHALL show the drag direction.
3. WHILE a handle is dragged THEN the system SHALL show its value next to the pointer, and SHALL draw what it controls (gap, ring, arc or area).
4. WHILE a handle is dragged THEN the result SHALL follow, and the whole drag SHALL be one undo step. WHEN the user presses Escape THEN the drag SHALL be cancelled.
5. Handles and the floating bar SHALL show only with the Select tool and exactly one selected generator that is neither locked nor hidden.

### R2: Grid
1. The grid SHALL have a column stepper below its box and a row stepper at the right of its box (R9). Changing columns or rows SHALL keep the first copy in place.
2. WHEN the user drags a gap between neighboring columns or rows THEN the horizontal or vertical spacing SHALL change, and the other one SHALL stay.
3. The resize handles of the generator SHALL stay as today.

### R3: Circle
1. A radius handle (a double arrow) SHALL sit on the ring, in a gap between two copies, the one nearest to the bottom left. WHEN the user drags it or the ring THEN start and end radius SHALL change by the same amount, so a circle stays a circle and a spiral keeps its difference.
2. A spiral knob, a round knob with a small spiral drawn on it, SHALL sit on the ring just after the last copy and SHALL change only the end radius. WHEN it is dragged close to the start radius THEN it SHALL snap to it, giving a plain circle again. WHILE the two radii differ THEN a faint mark SHALL show the place to drag it back to.
3. The covered range SHALL be drawn as a thin solid arc just inside the copies, with a round knob on each end of it: the start filled, the end hollow. A knob SHALL change the start angle or the sweep angle and lie exactly on the arc. WHEN the two ends meet THEN they SHALL stop there, at a full circle or at nothing, and SHALL not jump; the knobs of a full circle SHALL sit side by side.
4. A count stepper (R9) SHALL change the number of copies.

### R4: Scatter
1. The area SHALL have handles for width and height, and its outline SHALL be drawn.
2. A count stepper (R9) SHALL change the number of copies.

### R5: First and last copy
**User Story:** As a user, I want to change the first or last copy directly, so that the others blend between them.

1. WHEN a generator is selected THEN the first and the last copy SHALL each carry a marker. With Progress by distance, one innermost and one outermost copy SHALL carry them.
2. WHEN the user clicks or taps a marker THEN that copy SHALL show handles for size, rotation, opacity, width and height. Clicking elsewhere on the canvas or pressing Escape SHALL close them.
3. WHEN a copy handle is dragged THEN it SHALL change only the start value (first copy) or end value (last copy) of that property, and all copies SHALL update.
4. Randomness SHALL stay as set and apply on top of the edited value.
5. IF the source of the copy is text, or a group with text only, THEN the width and height handles SHALL not show.
6. WHEN there is only one copy THEN it SHALL carry only the first marker.

### R6: Floating bar
**User Story:** As a user, I want the most used choices next to my pattern, so that I don't have to search the panel.

1. The bar SHALL offer: layout (grid, circle, scatter), the looks and Reset, colors (Use palette, Clear) and Shuffle. It SHALL have no text fields.
2. The bar SHALL sit below the generator and follow it. IF there is no room below THEN it SHALL sit above; IF neither fits THEN it SHALL stay inside the canvas at the bottom edge. It SHALL not cover a count stepper.
3. WHILE anything is dragged, the canvas is panned or zoomed by gesture, or a copy marker's handles are open THEN the bar SHALL be hidden.
4. A checkable menu item "Generator Bar" (View menu; tablet menu) SHALL switch it off and on. The setting SHALL be remembered. Default: on.
5. Use palette SHALL replace the color list with the document palette, and SHALL be disabled when the palette is empty. Clear SHALL empty the list.

### R7: Looks
1. The looks SHALL set these values:

| Look | Sets |
|---|---|
| Fade out | Opacity from 100% to 15% |
| Shrink | Size from 100% to 30% |
| Twist | Rotation from 0° to 180° |
| Jumble | Random rotation 30°, random size 20%, position jitter a quarter of the distance between neighboring copies |

2. A look SHALL change only the values it sets, so several looks combine. Fade out, Shrink and Twist SHALL keep the randomness of their property.
3. A look SHALL show as active WHILE its values are unchanged. Clicking an active look SHALL set those values back to their defaults.
4. Reset SHALL set all variation, randomness, jitter and random flip back to defaults. Layout settings and colors SHALL stay.
5. Jumble SHALL set no position jitter for scatter, which has none.
6. Each click SHALL be one undo step with a name in the history.

### R8: Simpler panel
1. Randomness amounts, Random flip, Progress by and Source order SHALL be folded away by default under "Advanced". All stay available.
2. Labels SHALL use plain words (for example "Arc" for sweep angle, "First copy" and "Last copy" for start and end). The design SHALL list every label change.
3. WHEN a value is changed on the canvas or in the bar THEN the panel SHALL show it, and the other way round.

### R9: Count steppers
**User Story:** As a user, I want to see how many copies there are and change the number with buttons, so that I don't have to find out how to drag something.

1. A count stepper SHALL show the current number between two arrow buttons.
2. Circle and scatter SHALL have one stepper, centered below the generator's box: the left arrow removes a copy, the right arrow adds one.
3. Grid SHALL have the column stepper centered below the box (left removes, right adds) and the row stepper centered at the right of the box, with the arrows above and below the number (up adds, down removes).
4. The steppers SHALL keep their size on screen and stay upright, also for a rotated or mirrored generator. They SHALL move only when the box, the view or the zoom changes.
5. WHEN an arrow is clicked or tapped THEN the number SHALL change by 1, with Shift held by 10. It SHALL stay between 1 and the limit of the generator.
6. WHILE an arrow is held THEN the number SHALL keep changing, faster after a moment. One press, however long, SHALL be one undo step. Escape while holding SHALL restore the number.
7. An arrow that cannot change the number further SHALL look disabled.
8. A press on a stepper SHALL never select, move or deselect anything.

## Non-Goals
The push/pull point (planned as a later spec), moving single copies by hand, custom or saved looks, new layouts, new generator settings, on-canvas editing of single colors.

## Non-Functional Requirements

### Code Architecture and Modularity
Handle positions, drag math and looks SHALL be pure logic testable without a UI. No new package.

### Performance
Dragging any handle with 500 copies of a simple shape SHALL stay smooth (at least 30 updates per second on the development machine).

### Security
No new input from files.

### Reliability
A refused or failed change SHALL leave the document as it was.

### Usability
On the tablet all handles and bar buttons SHALL have touch-sized targets. All new texts SHALL be translatable, with English and German. Every handle value SHALL also be editable as a number in the panel.
