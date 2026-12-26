# Requirements Document

## Introduction

Every Brush stroke is a new path. A user who lifts the pen, for example to move the view, cannot carry the line on. With this
spec a stroke that starts at the end of a line extends it, so a long line can be built from short strokes. The Pen can already
continue a selected path and does not change.

## Alignment with Product Vision

product.md asks for comfortable drawing with mouse and stylus. The result is an ordinary path.

This changes two points of `freehand-brush`: its non-goal "adding to or redrawing an existing path" and R1.6 ("each stroke SHALL be
its own object") no longer hold while the switch of R1 is on.

## Terms

- **Simple open path:** a path of one part that is not closed. Lines of the Brush and of the Pen count; shapes and text do not.
- **Target:** the one selected path, if it is a simple open path; with nothing selected, the path the last Brush stroke made or
  extended. A path that is locked or hidden is no target.

## Requirements

### R1: The switch

1. The Brush options SHALL have "Extend strokes", on by default and kept across restarts.
2. WHILE it is off THEN the Brush SHALL behave as today, and no end SHALL be marked.

### R2: Extending from an end

**User Story:** As a user, I want to carry on where I stopped, so that I can draw a long line in several strokes.

1. WHEN a stroke starts at either end of the target (within a short distance on screen) THEN the stroke SHALL extend that path from
   that end.
2. The longer path SHALL keep the target's color, width, cap, join, opacity, fill, layer and place among the objects.
3. Where the new part meets the old one there SHALL be no thin spot or step in width, also when the old end was tapered. With
   "Taper ends" on, only the outer ends of the whole line SHALL narrow.
4. Pressure SHALL shape the new part as on a new stroke; the old part SHALL keep its widths apart from the join.
5. Each extension SHALL be one undo step; undo SHALL give back the path as it was before that stroke.
6. WHILE drawing THEN the path SHALL be shown as it will be, and the line SHALL keep up with the pen as `brush-performance` R1
   requires.
7. The extended path SHALL stay the path of the last stroke, so the next stroke can extend it again.
8. Panning, zooming, and the Hand and Zoom tools SHALL NOT end this. It SHALL end when the path is deleted or its drawing undone,
   another object is selected, a stroke makes another path, or another drawing is opened.

### R3: Redrawing the tail

1. WHEN a stroke starts on the target a short stretch before an end (about 1 cm on screen) and runs towards that end THEN the old
   part from there to the end SHALL be replaced by the stroke.
2. A stroke that crosses the line, starts further back, or runs the other way SHALL make a new path.
3. R2.2 to R2.7 SHALL apply.

### R4: Closing and joining

1. WHEN an extending stroke ends on the other end of the same path THEN the path SHALL be closed, and SHALL be no target any more.
2. WHEN an extending stroke ends on an end of another simple open path in the same layer and group THEN the two SHALL become one
   path with the look of the target, and the other path SHALL be gone. One undo SHALL restore both.
3. A path in another layer or group, locked or hidden SHALL NOT be joined.
4. A stroke that does not extend a path SHALL NOT join any.

### R5: The mark

1. WHILE the Brush is active and there is a target THEN each of its ends SHALL carry a small mark, on desktop and tablet.
2. WHEN the mouse or a hovering pen is close enough to extend from an end or to redraw the tail THEN the app SHALL show that,
   before the stroke starts.

### R6: Other strokes

1. A tap or click without movement SHALL add a dot as today.
2. A stroke that does not start at or just before an end SHALL be a new path as today.

## Non-Goals

- Changing how the Pen continues paths.
- Extending compound paths, closed paths, shapes or text.
- Redrawing the middle of a line.
- Extending with a finger while "Draw with the pen only" is on (a finger does not draw then).

## Non-Functional Requirements

### Code Architecture and Modularity
- Finding ends and combining paths are in Core without Avalonia and unit-tested. No new NuGet packages.

### Reliability
- Any stroke SHALL give a valid drawing, never an error.

### Usability
- New texts are translated (English and German). The desktop manual describes the switch and the mark.
