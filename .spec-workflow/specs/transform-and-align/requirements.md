# Requirements Document

## Introduction
Make the Rotate 90° and Flip entries and the Align and Distribute buttons work. Today they exist as menu items, toolbar buttons and a section of the Properties panel, but do nothing (see `docs/feature-gap.md`, sections 2 and 5). Rotate and flip close the last unfinished MVP item.

## Alignment with Product Vision
`product.md` lists "select, move, scale and rotate objects" as MVP item 1 and names "numeric transform, alignment and snapping" in the principle "Precision when wanted". Alignment is listed after the MVP. All commands are undoable (principle 5) and work in both layouts (principle 2).

## Decisions Taken (confirmed with the owner)
- Rotate, flip, align and distribute are one spec.
- Align targets one of: Selection, Artboard, First selected, Last selected, Largest object, Smallest object, chosen with a dropdown in the Align & Distribute section (changed 2026-12-02, it was a Selection/Artboard toggle). The choice is a remembered user setting. With a key object (First, Last, Largest, Smallest) the key object stays in place and the others align to it. Distribute ignores the target. The order of selection is the order the objects were selected in; a rubber-band or select all gives document order. Largest and smallest are by the area of the visible bounds, ties go to the object lowest in the stack.
- Rotate 90° and flip treat a multi-object selection as one unit around the center of its bounds.
- Flip does not mirror the glyphs of a text. The text box takes the mirrored place and the text stays readable.
- Locked and hidden objects are not selectable and are never touched. A live shape is changed through its children, a group is one unit (as for move and resize).
- Desktop shortcuts: `Ctrl+]` rotate clockwise, `Ctrl+[` rotate counterclockwise, `Ctrl+Shift+H` flip horizontally. Flip vertically, align and distribute have no shortcut.
- The tablet gets Rotate 90° and Flip as buttons in the Transform section of the Properties panel. Align & Distribute is already part of that panel.

## Requirements

### R1: Rotate 90°

**User Story:** As a user, I want to turn the selection by 90°, so that I can change its orientation without typing an angle.

#### Acceptance Criteria

1. WHEN the user runs Rotate 90° Clockwise or Counterclockwise THEN the system SHALL turn the selected objects by 90° around the center of the bounds of the selection (the frame shown around the selection).
2. WHEN several objects are selected THEN they SHALL turn as one unit, keeping their relative layout.
3. WHEN a selected object already has a rotation THEN the system SHALL add 90° to it, so the object looks turned by exactly 90°.
4. WHEN a group is selected THEN it SHALL be treated as one object and its members SHALL follow it. A live shape SHALL be changed through its children.
5. WHEN Rotate 90° is run THEN the result SHALL be one undo step with a named history entry, and the selection SHALL stay the same.
6. IF nothing is selected THEN the commands SHALL be disabled.
7. WHEN four clockwise rotations are run THEN every object SHALL be back at its original place and look.

### R2: Flip

**User Story:** As a user, I want to mirror the selection, so that I can make symmetric drawings quickly.

#### Acceptance Criteria

1. WHEN the user runs Flip Horizontal (Flip Vertical) THEN the system SHALL mirror the selected objects on the vertical (horizontal) axis through the center of the bounds of the selection.
2. WHEN several objects are selected THEN they SHALL be mirrored as one unit.
3. WHEN a rectangle, ellipse or path is flipped THEN its shape SHALL look mirrored, including its rotation, path nodes and handles, per-corner radii, and the direction of fill and stroke geometry that depends on it.
4. WHEN a text is flipped THEN its box SHALL take the mirrored place, the text SHALL stay readable and keep its alignment, and it SHALL NOT be mirrored.
5. WHEN a group is flipped THEN its members SHALL be mirrored with it. A live shape SHALL be changed through its children and its result SHALL stay valid.
6. WHEN Flip is run twice in the same direction THEN every object SHALL be back at its original place and look.
7. WHEN Flip is run THEN the result SHALL be one undo step with a named history entry, and the selection SHALL stay the same.
8. IF nothing is selected THEN the commands SHALL be disabled.

### R3: Align

**User Story:** As a user, I want to line up objects, so that my drawing looks tidy.

#### Acceptance Criteria

1. WHEN the user runs Align Left, Center, Right, Top, Middle or Bottom THEN the system SHALL move the selected objects so that the chosen edge or center of each object lies on the matching edge or center of the target.
2. WHEN the target is Selection THEN the target SHALL be the common bounds of the selected objects.
3. WHEN the target is Artboard THEN the target SHALL be the artboard.
3a. WHEN the target is First selected, Last selected, Largest object or Smallest object THEN the target SHALL be the visible bounds of that object (the key object), which SHALL NOT move.
4. WHEN a rotated object is aligned THEN its edges SHALL be those of its visible bounds (the bounds of the turned box).
5. WHEN a group is selected THEN it SHALL be aligned as one object. A live shape SHALL be moved through its children.
6. IF the target is Selection or a key object and fewer than two objects are selected THEN the Align commands SHALL be disabled.
7. IF the target is Artboard and nothing is selected THEN the Align commands SHALL be disabled.
8. WHEN Align is run THEN only the position of objects SHALL change, in the one axis of the command, and the result SHALL be one undo step with a named history entry.
9. WHEN every object is already aligned THEN the system SHALL leave the document unchanged and SHALL NOT add an undo step.

### R4: Distribute

**User Story:** As a user, I want to space objects evenly, so that rows and columns look regular.

#### Acceptance Criteria

1. WHEN the user runs Distribute Horizontally (Vertically) THEN the system SHALL keep the leftmost and rightmost (topmost and bottommost) object in place and move the others so that the gaps between neighboring objects are equal.
2. WHEN objects overlap so that the total gap is negative THEN the gaps SHALL still be equal, and negative.
3. WHEN the order of the objects is decided THEN it SHALL follow their position on the axis, not their stacking order.
4. IF fewer than three objects are selected THEN the Distribute commands SHALL be disabled, whatever the align target is.
5. WHEN Distribute is run THEN only the position along one axis SHALL change, and the result SHALL be one undo step with a named history entry. If the gaps are already equal THEN the document SHALL stay unchanged and no undo step SHALL be added.
6. WHEN a group is selected THEN it SHALL be distributed as one object, a live shape through its children, and rotated objects by their visible bounds.

### R5: Align target setting

**User Story:** As a user, I want to choose what objects align to, so that I can line them up to each other, to one of them, or to the artboard.

#### Acceptance Criteria

1. WHEN the Align & Distribute section is shown THEN it SHALL contain a dropdown "Align to" with the entries Selection, Artboard, First selected, Last selected, Largest object and Smallest object, with Selection as the first-start default.
2. WHEN the user changes the choice THEN the system SHALL remember it in the user settings and restore it at the next start.
3. WHEN the settings file holds an unknown or missing value THEN the system SHALL use Selection. The values `selection` and `artboard` of the earlier toggle SHALL keep their meaning.
4. WHEN the choice changes THEN the enabled state of the Align commands SHALL follow R3.6 and R3.7 at once.
5. WHEN the toolbar buttons and the Properties buttons are used THEN they SHALL use the same target.
6. WHEN the target is First or Last selected THEN the key object SHALL be the first or last of the objects in the order they were selected in (a group counts as one object).
7. WHEN the target is Largest or Smallest object THEN the key object SHALL be the one with the largest or smallest visible bounds area, and on equal area the one lowest in the stack.
8. WHEN Distribute is run THEN the target SHALL have no effect on it.

### R6: Entry points

**User Story:** As a user, I want to find the commands where I expect them, so that I do not need a manual.

#### Acceptance Criteria

1. WHEN the desktop menu is opened THEN Object > Transform SHALL run Rotate 90° Clockwise, Rotate 90° Counterclockwise, Flip Horizontal and Flip Vertical, and Object SHALL contain an Align submenu with the six align and two distribute commands.
2. WHEN the desktop toolbar is used THEN its Rotate 90°, Flip Horizontal, Align and Distribute buttons SHALL run the matching commands.
3. WHEN the Properties panel shows a selection THEN its Align & Distribute section SHALL contain the six align buttons and the horizontal and vertical distribute buttons, and its Transform section SHALL contain buttons for Rotate 90° in both directions and for both flips, in both layouts.
4. WHEN the shortcuts `Ctrl+]`, `Ctrl+[` and `Ctrl+Shift+H` are pressed with the canvas focused THEN the system SHALL run Rotate Clockwise, Rotate Counterclockwise and Flip Horizontal.
5. WHEN a command cannot run THEN its menu item and buttons SHALL be disabled.
6. WHEN a user-visible text is added THEN it SHALL be translated into German in `de.po`, with unique menu mnemonics.
7. WHEN a user is in the middle of a canvas action (a drag, a text edit, a Pen path) THEN the commands SHALL NOT run.

### R7: File and export

**User Story:** As a user, I want the result to be saved and exported like any drawing.

#### Acceptance Criteria

1. WHEN a transformed or aligned drawing is saved and loaded THEN it SHALL look the same, with no change of the file format version.
2. WHEN a transformed or aligned drawing is exported to SVG THEN the SVG SHALL show the same picture as the canvas.

## Non-Goals
- Rotating or flipping around a chosen origin, a key object for alignment, and distribute by spacing in a given distance.
- Align and distribute of nodes inside a path.
- Align to the entered group or to a layer.
- Flipping the glyphs of a text.
- Shortcuts for Flip Vertical, Align and Distribute.
- Ring context menu entries and tablet toolbar buttons for these commands.
- Rotating by other angles, skew, "transform again".

## Non-Functional Requirements

### Code Architecture and Modularity
- The calculations are pure logic with no Avalonia types and are tested without a UI. The commands follow the existing command and history pattern.
- No new package.

### Performance
- A command on a selection of 1000 objects completes without a noticeable delay.

### Reliability
- A command never produces a document that fails to save or load, and never changes the document when it cannot apply.
- One command is one undo step.

### Usability
- Buttons show a tooltip and an accessible name. Touch sizes apply on the tablet.
