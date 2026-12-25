# Requirements Document

## Introduction

In the test drawings, two missing things got in the way most: a look had to be rebuilt by hand on every object, and lines (lashes, stems, birds) could only end bluntly. This spec adds Copy and Paste Appearance, and makes the stroke cap and join buttons work.

## Alignment with Product Vision

Appearance (fill, stroke, opacity) is a core feature of product.md. Both additions extend it without a new concept such as styles or effects.

## Requirements

### R1: Stroke caps and joins

**User Story:** As a user, I want round or square line ends and round or beveled corners, so that drawn lines look finished.

#### Acceptance Criteria

1. Every shape and text SHALL have a stroke cap (flat, round, square) and a stroke join (sharp, round, beveled).
2. The disabled "Stroke cap" and "Stroke join" buttons of the Properties panel SHALL offer these choices and show the current one.
3. WHEN the selected objects differ THEN the button SHALL show that they are mixed. WHEN the user chooses a value THEN all of them SHALL get it, in one undo step.
4. The buttons SHALL reach the same objects as the stroke color does.
5. WHEN nothing is selected THEN the choice SHALL apply to the next shapes that are drawn, like the colors.
6. New shapes SHALL start with flat caps and sharp joins until the user chooses otherwise.
7. Canvas and SVG export SHALL show the chosen cap and join alike.
8. The project file SHALL keep them. Files without them SHALL open with flat caps and sharp joins and look as before on the canvas.
9. Operations that keep an object's stroke (duplicate, paste, convert to path, expand, generator and mirror copies) SHALL keep cap and join.

### R2: Copy Appearance (desktop)

**User Story:** As a user, I want to take the look of one object, so that I can give it to others.

#### Acceptance Criteria

1. The Edit menu SHALL have "Copy Appearance" with `Ctrl+Alt+C`.
2. It SHALL be enabled when exactly one object with an appearance of its own is selected: a shape, a text or a live shape. A group, mirror, generator or mask group SHALL disable it.
3. It SHALL keep fill and stroke (flat color, gradient or none), stroke width, cap, join and opacity.
4. The kept appearance SHALL stay until another one is copied or the app closes, also across documents. Copying objects SHALL NOT replace it, and it SHALL NOT replace copied objects.
5. Copying SHALL NOT change the document.

### R3: Paste Appearance (desktop)

**User Story:** As a user, I want to give the copied look to other objects in one step.

#### Acceptance Criteria

1. The Edit menu SHALL have "Paste Appearance" with `Ctrl+Alt+V`, enabled when an appearance was copied and at least one object that can take it is selected.
2. WHEN the user runs it THEN every selected shape, text and live shape SHALL get all copied values, in one undo step.
3. WHEN a group, mirror, mask group or clip group is selected THEN every shape inside that a fill change reaches today SHALL get the values. For a mirror these are its sources.
4. WHEN a generator is selected THEN its source shapes SHALL get the values.
5. Locked and hidden objects SHALL NOT change.
6. A pasted gradient SHALL fit the box of each target, as it did on its source.
7. IF nothing would change THEN no undo step SHALL be recorded.

## Non-Goals

- Dashes and stroke alignment; their buttons stay disabled.
- Copy and Paste Appearance in the tablet layout. Cap and join appear there because the Properties panel is shared.
- Saved named styles, or pasting only parts of an appearance.
- The system clipboard.
- Star and polygon tools, PNG export, freehand brush, blur.

## Non-Functional Requirements

### Code Architecture and Modularity
- Cap and join are part of the appearance in `Core`, without UI dependencies.
- No new packages.

### Performance
- Pasting onto 10,000 shapes SHALL not noticeably block the app.

### Reliability
- Files saved by earlier versions SHALL open unchanged.

### Usability
- New texts are translated into German. The shortcuts page, the manual and its screenshots are updated.
