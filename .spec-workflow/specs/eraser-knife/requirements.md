# Requirements Document: Eraser, knife and scissors

## Introduction

Shapes on vector layers can only be taken apart by editing nodes or with path operations. This feature adds three tools
that cut directly on the canvas: an eraser that removes area, a knife that splits shapes and scissors that break an
outline, on desktop and tablet.

## Alignment with Product Vision

`product.md` aims at an approachable editor with the core tools where hobbyists expect them, with the same workflow on
desktop and tablet (principles 1 and 2) and undo everywhere (principle 5). `docs/feature-gap.md` lists eraser, knife
and scissors as missing drawing tools.

## Terms

- **Area shape**: a path, rectangle or ellipse with a fill, or an open path with a fill.
- **Line**: a path, rectangle or ellipse with no fill, open or closed. Only its outline is cut.

## Requirements

### R1: The tools

**User Story:** As a user, I want eraser, knife and scissors among my tools, so that I can cut without detours.

#### Acceptance Criteria

1. WHEN the active layer is a vector layer THEN the system SHALL offer Eraser, Knife and Scissors in the desktop tool
   column and the tablet tool menu, where they can be favorites like other tools.
2. THE shortcuts SHALL be E (Eraser), K (Knife) and C (Scissors). On a sketch layer E SHALL stay the sketch eraser.
3. THE tools SHALL NOT be offered on sketch layers.

### R2: What the eraser and knife affect

**User Story:** As a user, I want to decide what gets cut, so that nothing else is damaged.

#### Acceptance Criteria

1. WHEN objects are selected THEN only those SHALL be affected.
2. WHEN nothing is selected THEN every object the drag reaches SHALL be affected.
3. Hidden and locked objects and layers SHALL NOT be affected.
4. Members of groups, masked content and mirror sources SHALL be cut and stay in their container.
5. A mask shape SHALL be cut only when it is selected itself.
6. WHEN the drag runs over the reflected copy of a mirror THEN the source SHALL be cut at the reflected place.
7. IF the drag reaches text, pictures, live shapes or generators THEN they SHALL stay unchanged, and one message per
   drag SHALL name them.

### R3: Eraser

**User Story:** As a user, I want to rub out parts of shapes, so that I can trim them freely.

#### Acceptance Criteria

1. WHEN the eraser is dragged over an area shape THEN exactly the covered area SHALL be removed. A tap removes a circle.
2. WHEN the eraser crosses the center of a line THEN the covered part of the line SHALL be removed and the rest SHALL
   stay a line with its width.
3. WHEN a shape is covered completely THEN it SHALL be deleted.
4. THE tip SHALL be round, with a size in drawing units, shown as a circle at the pointer.
5. THE size SHALL be changed in the tool settings or with `[` and `]`, be separate from the sketch eraser's size, and be
   remembered between starts.

### R4: Knife

**User Story:** As a user, I want to slice shapes, so that I get the pieces to move or color on their own.

#### Acceptance Criteria

1. THE cut SHALL follow the pointer freehand, smoothed, and be shown while dragging.
2. WHEN Shift is held (or, on the tablet, "Straight" is on in the tool settings) THEN the cut SHALL be a straight line
   from press to release.
3. WHEN the cut crosses an area shape completely THEN the shape SHALL be split along it.
4. IF the cut does not cross a shape completely THEN that shape SHALL NOT change.
5. WHEN the cut crosses a line THEN the line SHALL be broken at each crossing.

### R5: Scissors

**User Story:** As a user, I want to open an outline at a point, so that I can rework it from there.

#### Acceptance Criteria

1. WHEN an outline is clicked THEN the topmost outline under the pointer SHALL be broken there, selected or not.
2. A closed path, rectangle or ellipse SHALL become an open path starting and ending at that point.
3. An open path SHALL become two objects.
4. IF the click is on the end of an open path, on empty canvas, or on an object R2.3 or R2.7 excludes THEN nothing SHALL
   change.

### R6: The result

**User Story:** As a user, I want the pieces to look like what I cut, so that cutting never changes my design.

#### Acceptance Criteria

1. Each separate piece SHALL be its own object, at the same place in the stacking order as the original.
2. Each piece SHALL keep fill, outline, opacity and the other appearance of the original.
3. The outline of an area shape SHALL also run along the cut edge.
4. Gradient colors SHALL stay where they were on the canvas.
5. Variable line widths SHALL stay where they were along the line.
6. An object that is not cut SHALL stay as it is; a rectangle or ellipse becomes a path only when it is cut.
7. After an eraser or knife drag on selected objects, the pieces SHALL be selected.
8. One drag or click SHALL be one undo step.

### R7: Stylus eraser end

**User Story:** As a stylus user, I want to flip the pen to erase, so that I don't have to switch tools.

#### Acceptance Criteria

1. WHILE the eraser end of a stylus touches the canvas THEN it SHALL erase, with the eraser of the active layer's type
   (vector or sketch) and its size.
2. WHEN it is lifted THEN the chosen tool SHALL be the same as before.

## Non-Goals

- Cutting text, pictures, live shapes or generators, or converting them automatically.
- Deleting whole objects by touching them.
- Pen pressure or other tip shapes for the eraser.
- Other stylus button actions.

## Non-Functional Requirements

### Code Architecture and Modularity
- Cutting geometry is in `PressToShape.Core`, without UI, and reuses the existing path operations.

### Performance
- Dragging stays fluid; the cut may be computed on release. A large drawing does not freeze the app.

### Reliability
- A cut that cannot be computed or would exceed the limits of a path leaves the drawing unchanged and says so.

### Usability
- All new texts are translated (English, German) and the user manual describes the tools.
- The stylus eraser end can only be checked by hand with a pen that has one.
