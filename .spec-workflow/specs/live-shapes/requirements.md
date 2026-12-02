# Requirements Document

## Introduction
Add live shapes: a shape made of several child shapes that are joined and cut out of each other, where the result is recomputed whenever a child changes. The children stay editable. This is the non-destructive counterpart of the Union, Difference, Intersection and Exclusion commands of spec `boolean-operations`, which bake the result into one path. A live shape can be turned into a plain path (Expand) or back into its separate children (Release).

## Alignment with Product Vision
`product.md` names "non-destructive and safe" as a principle and lists boolean path operations as the way to build logos and icons from simple shapes. A live shape lets a hobbyist change a hole, a notch or a cut after the fact instead of redrawing. The logic is in Core and both layouts reach the commands ("one core, two layouts"). `BooleanEngine` was written so a later live composite shape can reuse it (decision 20 in `tech.md`), and this spec does that. No new package is needed.

## Decisions Taken (confirmed with the owner, 2026-12-02)
- The feature is called **live shape** (code: `LiveShape`).
- Each child has its own mode: Add, Subtract, Intersect or Exclude (like SDF modelling), not one operation for the whole shape.
- The children are applied from the bottom up, each to the result of everything below it. The bottom child is always the start and has no effective mode.
- The live shape has its own fill, stroke and opacity. The appearance of the children is ignored. A new live shape starts with the appearance of its bottom child.
- Children are rectangles, ellipses and closed paths. No text, no groups, no other live shapes, no open paths.
- A live shape behaves like a group for transforms: the children keep their document coordinates and the live shape has no transform of its own. Its box is the union of the bounds of its children, like a group's (decided 2026-12-02 while writing the design; this replaced "bounds of the result" in R1.6).
- The result is recomputed on every move while dragging. Above the background limit of `BooleanEngine` the old result stays visible until the new one is ready.
- If the result is empty the live shape is kept, draws nothing and shows the outlines of its children.
- The existing Path menu commands (Union, Difference, Intersection, Exclusion, Combine, Break Apart) stay as they are.
- Commands: Make Live Shape (with the four operations), Add to Live Shape, Remove from Live Shape, Expand Live Shape, Release Live Shape.
- A child's mode is set in the Properties panel.
- A live shape may keep one child. With no child left it is removed.
- A child removed from a live shape goes directly above the live shape in the same parent.

## Requirements

### R1: Live shape in the document model

**User Story:** As a user, I want one object that is made of several shapes, so that I can move, style and arrange the result as a whole.

#### Acceptance Criteria

1. WHEN a live shape is in the document THEN it SHALL have children in stacking order (bottom first), each with a mode, and its own fill, stroke and opacity.
2. WHEN a live shape is selected, moved, resized, rotated, arranged, locked, hidden, grouped or named THEN it SHALL behave as a group does, and move, resize and rotate SHALL change its children (decision on transforms).
3. WHEN a child is a rectangle, an ellipse or a closed path THEN it SHALL be accepted. A group, text, an open path or another live shape SHALL be refused.
4. WHEN a live shape is put in a group THEN the group SHALL accept it as a child, and the other way round a live shape SHALL not hold a group.
5. WHEN a child is the bottom child THEN its mode SHALL have no effect and SHALL be shown as the start.
6. WHEN the box of a live shape is computed THEN it SHALL be the union of the rotated bounds of all its children (hidden ones included), as for a group, so it does not depend on the result.
7. WHEN a child is hidden THEN it SHALL be left out of the result and keep its place and mode.
8. WHEN a point is tested for a hit THEN the system SHALL hit the live shape where its result is, and not where only a subtracted child was.

### R2: Result of a live shape

**User Story:** As a user, I want the combined shape to follow my edits at once, so that I can see what I am making.

#### Acceptance Criteria

1. WHEN the result is computed THEN the system SHALL start with the bottom visible child and apply every visible child above it in stacking order, using its mode: Add as union, Subtract as difference, Intersect as intersection, Exclude as exclusion.
2. WHEN a rectangle or an ellipse is a child THEN its outline with rotation and rounded corners applied SHALL be used, as for the destructive operations.
3. WHEN a child changes (moved, resized, rotated, edited, mode changed, shown or hidden, reordered, added or removed) THEN the result SHALL be recomputed.
4. WHEN a child is dragged or edited THEN the result SHALL follow on every pointer move.
5. WHEN the total node count of the children is above the background limit of the boolean engine THEN the system SHALL compute in the background, keep showing the last result until the new one is ready, and show "Working…" in the status bar until it ends.
6. WHEN a newer change arrives while a background computation runs THEN the older computation SHALL be cancelled and its result SHALL NOT be shown.
7. WHEN the result is empty THEN the live shape SHALL stay in the document and stay selectable, SHALL draw no fill or stroke, and SHALL show the outlines of its children (R4), and the user SHALL see that the result is empty.
8. IF a number is not finite or the result cannot be computed THEN the last good result SHALL stay, the document SHALL not be damaged and the user SHALL see a message.
9. WHEN the same children are given twice THEN the result SHALL be the same, and the curves SHALL deviate from the exact outline by no more than the tolerance of the boolean engine.

### R3: Appearance

**User Story:** As a user, I want to style the live shape like any other shape, so that its look does not depend on a hidden child.

#### Acceptance Criteria

1. WHEN a live shape is selected THEN the Properties panel SHALL show and change its fill, stroke and opacity as for other shapes, and these SHALL apply to the result.
2. WHEN a child inside a live shape is selected THEN its own fill, stroke and opacity SHALL stay stored but SHALL NOT be drawn, and the Properties panel SHALL not offer them for editing.
3. WHEN a live shape is drawn THEN the result SHALL use the fill rule of the boolean engine and the stroke SHALL follow the outline of the result.

### R4: Showing the children

**User Story:** As a user, I want to see which shape cuts what, so that I can grab and move the right child.

#### Acceptance Criteria

1. WHEN a live shape is selected, or the user has entered it, THEN the canvas SHALL show every visible child as a thin outline, with a different style for children that do not add (Subtract, Intersect, Exclude) and for the bottom child.
2. WHEN no live shape is selected or entered THEN the canvas SHALL show only the result and no child outlines.
3. WHEN the user enters a live shape THEN the children SHALL be selectable and editable like children of a group (move, resize, rotate, node editing for paths, delete), and the way to enter it SHALL be the same as for a group.
4. WHEN the outline styles are drawn THEN their colors and sizes SHALL come from `Styles/Theme.axaml` in light and dark, and the outlines SHALL also be told apart by line style and not by color alone.
5. WHEN a live shape is exported or printed THEN the child outlines SHALL NOT appear.

### R5: Make a live shape

**User Story:** As a user, I want to turn selected shapes into a live shape, so that I can start cutting and joining them.

#### Acceptance Criteria

1. WHEN two or more eligible objects are selected and the user runs Make Live Shape with Union, Difference, Intersection or Exclusion THEN the system SHALL replace them with one live shape, with the bottom object as the bottom child and every other object a child with the mode Add, Subtract, Intersect or Exclude that matches the chosen operation.
2. WHEN the live shape is made THEN it SHALL sit in the place of the bottom object (same parent, same position in the stacking order), SHALL start with the fill, stroke and opacity of the bottom object, and SHALL be selected.
3. WHEN the live shape is made THEN the children SHALL keep their own appearance, so that Release gives the same shapes back.
4. WHEN the live shape is made THEN it SHALL be one undo step with a name in the history panel, and Undo SHALL restore the objects, their order and the previous selection.
5. IF fewer than two objects are selected, or a selected object is a group, text, an open path, a live shape, a locked object or a hidden object THEN Make Live Shape SHALL be disabled.
6. WHEN the selected objects are in different layers or groups THEN the same rule SHALL apply as for the destructive operations.

### R6: Add and remove children

**User Story:** As a user, I want to put another shape into a live shape or take one out, so that I can change what it is made of.

#### Acceptance Criteria

1. WHEN a live shape and one or more eligible objects are selected and the user runs Add to Live Shape with one of the four operations THEN the system SHALL move the objects into the live shape as the top children, in their stacking order, each with the mode of the chosen operation, and select the live shape.
2. WHEN a child inside a live shape is selected and the user runs Remove from Live Shape THEN the system SHALL move it out to the same parent as the live shape, directly above it, with its own appearance and position unchanged, and select it.
3. WHEN a child is removed or deleted and no child is left THEN the live shape SHALL be removed.
4. WHEN a child is removed or deleted and one or more children are left THEN the live shape SHALL stay, and IF the removed one was the bottom child THEN the next one SHALL become the bottom child.
5. WHEN Add, Remove or Delete is run THEN it SHALL be one undo step with a name in the history panel.
6. IF the selection does not match (for example no live shape, or a group in the selection) THEN the commands SHALL be disabled.

### R7: Modes and order

**User Story:** As a user, I want to change what a child does and in which order, so that I can try other results.

#### Acceptance Criteria

1. WHEN a child inside a live shape is selected THEN the Properties panel SHALL show its mode (Add, Subtract, Intersect, Exclude) and SHALL change it.
2. WHEN the child is the bottom child THEN the mode control SHALL be shown as disabled.
3. WHEN children are reordered with the arrange commands or in the Layers panel THEN the result SHALL change with the new order, and a child that becomes the bottom child SHALL keep its stored mode.
4. WHEN the mode or the order is changed THEN it SHALL be one undo step with a name in the history panel.

### R8: Expand and Release

**User Story:** As a user, I want to turn a live shape into a plain path, or back into separate shapes, so that I can stop being live or start over.

#### Acceptance Criteria

1. WHEN a live shape is selected and the user runs Expand Live Shape THEN the system SHALL replace it with one path that has the result as its sub-paths and the fill, stroke and opacity of the live shape, in the same place in the stacking order, and select it.
2. IF the result is empty THEN Expand SHALL leave the document unchanged and the user SHALL see a message.
3. WHEN a live shape is selected and the user runs Release Live Shape THEN the system SHALL replace it with its children as ordinary shapes, in their stacking order at the same place, each with its own appearance, and select them.
4. WHEN Expand or Release is run THEN it SHALL be one undo step with a name in the history panel.

### R9: File and export

**User Story:** As a user, I want to save and reopen my document without losing the live shapes, and export them as plain shapes.

#### Acceptance Criteria

1. WHEN a document with live shapes is saved and loaded THEN every child with its type, mode, order and appearance, and the appearance of the live shape SHALL be the same, and the result SHALL be the same as before saving.
2. WHEN a file written before this feature is loaded THEN it SHALL load without changes.
3. WHEN a file with a live shape is loaded THEN it SHALL be validated like other input, and a corrupt one (a child that is not allowed, a mode that does not exist, non-finite numbers, too many children or nodes) SHALL fail safely.
4. WHEN a document is exported as SVG THEN a live shape SHALL be exported as one `path` element with the result, the appearance of the live shape and nothing of the children, and an empty result SHALL write no element.

### R10: Availability of the commands

**User Story:** As a user on desktop or tablet, I want to find the commands and see when they cannot run.

#### Acceptance Criteria

1. WHEN the desktop layout is used THEN the Path menu SHALL show Make Live Shape (Union, Difference, Intersection, Exclusion), Add to Live Shape (the same four), Remove from Live Shape, Expand Live Shape and Release Live Shape, enabled as the selection allows, with Alt-key mnemonics that are unique within each menu.
2. WHEN the tablet layout is used THEN the same commands SHALL be reachable with touch-sized targets, and the mode control in the Properties panel SHALL have a touch-sized target.
3. IF nothing is selected, or a drag is in progress, THEN every command of this spec SHALL be disabled.
4. WHEN a text is shown THEN it SHALL be translatable, and the English and German texts SHALL be added in the same change.

## Non-Goals
- Text, groups, open paths and other live shapes as children.
- A mode per child other than the four listed, and any mode that is a function of the result of other children than "everything below".
- Keeping the existing Path menu commands live (they stay destructive).
- Children with an appearance of their own that shows in the result (for example different colors per child).
- Strokes as part of the geometry (Stroke to Path, Offset).
- Smooth blending or distance-field rendering. The result is always plain vector curves.
- Keyboard shortcuts for the commands.
- Dragging shapes into and out of a live shape in the Layers panel (the Add and Remove commands do this).

## Non-Functional Requirements

### Code Architecture and Modularity
- The model, the result computation and the commands live in `PressToShape.Core` without Avalonia types, and use `BooleanEngine` through its plain geometry interface. View models only call them and show the outcome.
- Clipper2 types stay inside `BooleanEngine`. No new package.
- Every change goes through the history, as other document commands do.

### Performance
- A result with two children of 200 nodes each SHALL be computed in under 200 ms on the development machine, as for the destructive operations.
- Dragging a child of a live shape with a few small shapes SHALL stay smooth (no visible stall). The design SHALL say how the result is cached and when it is recomputed, and how large inputs are handled (R2.5).

### Security
- Live shapes in files are untrusted input. They are validated on load (R9.3), with a limit on the number of children and nodes so a hostile file cannot exhaust memory.

### Reliability
- A failed computation leaves the document and the last good result as they were (R2.8).
- A file saved by this version loads again without loss (R9.1).

### Usability
- The state "result is empty" and a failed computation are explained in the user's language.
- Disabled commands are disabled and not hidden, as for the other path entries.
