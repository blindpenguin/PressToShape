# Requirements Document: Knife gap

## Introduction

The knife splits shapes along a line that has no width, so the pieces touch. This feature gives the knife a gap: it removes
a strip of a chosen width along the cut, so the pieces are apart right away. Uses are comic panels, tiles, stencils,
stained-glass pictures and other layouts with even spacing.

## Alignment with Product Vision

`product.md` aims at approachable tools with precision when wanted (principles 1 and 4) and the same workflow on desktop
and tablet (principle 2). The gap extends the existing knife instead of adding a tool.

## Terms

- **Gap**: the width of the strip the knife removes, in drawing units.
- **Area shape**: a shape with a fill (as in the eraser-knife spec).
- **Closed outline**: a closed outline of a path, rectangle or ellipse with no fill.
- **Open line**: an open outline of a shape with no fill.

This spec extends R4 of `eraser-knife`. What that spec says about which objects are cut, the appearance of the pieces,
selection and undo stays valid.

## Requirements

### R1: Setting the gap

**User Story:** As a user, I want to set how wide the cut is, so that all my cuts have the spacing I need.

#### Acceptance Criteria

1. WHILE the knife is active THEN the system SHALL show a "Gap" field in the tool settings, on desktop and tablet.
2. THE gap SHALL be from 0 to 200 drawing units (the eraser's upper limit) and 0 at first.
3. THE keys `[` and `]` SHALL make the gap smaller and larger while the knife is active.
4. THE gap SHALL be remembered between starts.
5. WHEN the gap is 0 THEN the knife SHALL behave exactly as before this feature.

### R2: Preview

**User Story:** As a user, I want to see the strip while I drag, so that I can place it before cutting.

#### Acceptance Criteria

1. WHILE the knife is dragged with a gap above 0 THEN the system SHALL show the strip that will be removed, at its width.
2. THE preview SHALL follow the cut as it will be made, freehand or straight (Shift).

### R3: Cutting area shapes with a gap

**User Story:** As a user, I want the pieces of a shape to be evenly apart, so that I don't have to move them.

#### Acceptance Criteria

1. WHEN the cut crosses an area shape completely THEN the strip SHALL be removed and the shape split into its pieces.
2. THE gap SHALL be measured between the edges of the pieces. Outlines are drawn around those edges as usual, so a thick
   outline narrows the visible space.
3. THE strip SHALL have the same width along the whole cut, freehand or straight.
4. IF the cut does not cross a shape completely THEN that shape SHALL NOT change.
5. WHEN a piece is covered completely by the strip THEN it SHALL be deleted.

### R4: Cutting shapes without a fill with a gap

**User Story:** As a user, I want an empty frame to become two frames, so that I can split panels I have only outlined.

#### Acceptance Criteria

1. WHEN the cut crosses a closed outline completely with a gap above 0 THEN the result SHALL be closed frames, each with
   its outline along its side of the gap, and still without a fill.
2. IF the cut does not cross a closed outline completely THEN, with a gap above 0, it SHALL NOT change.
3. WHEN the cut crosses an open line with a gap above 0 THEN a part as long as the gap SHALL be removed at each
   crossing, and the rest SHALL stay open lines. The gap is measured between the new ends; round line ends reach into it.

## Non-Goals

- A comic page or panel layout feature (rows, columns, fixed margins, guides).
- Different gap widths for horizontal and vertical cuts.
- Notches or slots from a cut that does not go through.
- A gap for the scissors. The eraser stays as it is.
- Changing the gap of a cut after it was made (use undo and cut again).

## Non-Functional Requirements

### Code Architecture and Modularity
- Cutting geometry stays in `PressToShape.Core` and reuses the knife and eraser operations.

### Performance
- Drawing the preview stays fluid on the tablet; the cut may be computed on release.

### Reliability
- A cut that cannot be computed or would exceed the limits of a path leaves the drawing unchanged and says so.

### Usability
- New texts are translated (English, German), and the user manual describes the gap.
