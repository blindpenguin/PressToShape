# Requirements Document

## Introduction
Add a live **Mirror** object: one object that holds source shapes and draws them together with their reflection across an axis placed on the canvas. With **Join halves** on, each shape and its reflection become one seamless shape. With it off, the reflection is a copy. The sources stay editable and the reflection follows. **Expand** turns the result into ordinary shapes.

The existing Flip commands stay as they are: they mirror in place and are not live.

## Alignment with Product Vision
"Non-destructive and safe" (the sources stay, every change can be undone), "approachable first" (symmetric drawing without reflect, move and join by hand), "precision when wanted" (axis position and angle as numbers) and "one core, two layouts". It helps with logos, icons, faces and ornaments.

## Decisions Taken (confirmed with the owner, 2026-12-24)
- Mirroring is live, with Expand for ordinary shapes.
- "Connected" means both: the halves merge into one shape, and editing one half updates the other.
- Free axis angle, snapping to 0° and 90°, object edges and centers, and guides.
- Text in a reflection stays readable.
- Sources as for generators; no generators or mirrors inside a mirror.
- One axis, or two at 90° to each other.
- A shape crossing the axis (closed or open) is cut; one side is kept, with a switch to swap it.
- Each shape joins only with its own reflection.
- Sources are edited by entering the mirror like a group. The reflection is not edited directly.
- Nodes snap to the axis; only ends lying on the axis are joined.
- New top-level **Mirror** menu and a toolbar button.
- A new mirror has a vertical axis on the right edge of the selection and Join halves on.
- A mirror can be a source of a generator (added during design).
- Only live shapes used as sources are computed in the background (changed during design).

## Terms
- **Source:** an object inside the mirror.
- **Reflection:** the mirrored image of a source.
- **Kept side:** the side of an axis whose part of a crossing shape is kept.

## Requirements

### R1: Mirror object
**User Story:** As a user, I want one object that shows my shapes and their reflection, so that I can handle the symmetric result as a whole.

1. WHEN one or more eligible objects are selected and the user runs Mirror THEN the system SHALL replace them with one mirror at the place of the bottom object, with the objects as its sources in their stacking order, select it and record one undo step.
2. Eligible sources SHALL be rectangles, ellipses, open and closed paths, text, groups and live shapes. A generator, a mirror, or a group containing one, SHALL be refused.
3. IF the selection holds an object that is not eligible, locked or hidden THEN Mirror SHALL be disabled. Objects in different layers or groups SHALL follow the same rule as for Make Generator.
4. A new mirror SHALL have one vertical axis on the right edge of the selection's bounds, with Join halves on.
5. WHEN a mirror is selected, moved, resized, rotated, flipped, arranged, locked, hidden, grouped or named THEN it SHALL behave as a group does. Sources and axes SHALL transform together, and resizing SHALL be proportional. Its box SHALL enclose the whole drawn result.
6. WHEN a point is tested for a hit THEN the mirror SHALL be hit where its result is drawn, on either side.
7. The mirror SHALL have its own opacity and no fill or stroke of its own. Every shape SHALL keep the appearance of its source.
8. Both the source side and the reflection SHALL be drawn. A reflection SHALL be drawn directly above its source.
9. A mirror, or a group containing one, SHALL be an eligible source of a generator. The generator SHALL copy the mirror's result.

### R2: Axes
**User Story:** As a user, I want to put the mirror line where I need it, at any angle.

1. A mirror SHALL have one axis, or two axes that cross at 90°. The second axis SHALL be off by default and SHALL be switchable.
2. WITH two axes the result SHALL have four-way symmetry.
3. WHEN a single mirror is selected or entered THEN each axis SHALL be drawn as a dashed line with a handle to move it and a handle to turn it. Axes SHALL not be drawn otherwise, nor exported.
4. WHEN an axis is moved THEN it SHALL snap to edges and centers of objects (including the sources), and to guides, following the existing snapping switches.
5. WHEN an axis is turned THEN it SHALL snap to 0°, 45°, 90° and 135° when close. Holding Shift SHALL restrict it to steps of 15°.
6. The position and angle of the axes SHALL be editable as numbers in the Properties panel.
7. WHILE a handle is dragged THEN the result SHALL follow, and the whole drag SHALL be one undo step. Escape SHALL cancel the drag.
8. WHEN a source is edited or moved THEN the axes SHALL stay where they are.

### R3: Copy (Join halves off)
1. The system SHALL draw every source unchanged and add its reflection across the axis, for sources on either side.
2. A reflected rectangle SHALL swap its corner radii accordingly, and a reflected rotated shape SHALL have the mirrored rotation, for any axis angle.
3. A reflected text SHALL stay readable: its box takes the mirrored place and its rotation is mirrored.
4. A group or live shape SHALL be reflected as a whole.

### R4: Join halves
**User Story:** As a user, I want the two halves to become one shape without a seam, so that I only have to draw one side.

1. WHEN an open path has one end on the axis THEN the system SHALL connect it to its reflection there into one open path, with no duplicate node.
2. WHEN an open sub-path has both ends on the axis THEN the system SHALL connect it with its reflection into one closed sub-path, so that it can be filled.
3. WHEN a closed shape or an open path crosses the axis THEN the system SHALL cut it at the axis, keep the kept side and join that part with its reflection.
4. WHEN a closed shape lies on one side and touches the axis along an edge THEN the result SHALL be one outline without a line or sliver along the axis.
5. IF a shape neither crosses nor touches the axis THEN it SHALL be copied as in R3.
6. WHEN a shape is first joined THEN the kept side SHALL be the one with the larger area (for open paths: the longer part). A **Swap side** control SHALL change it. The choice SHALL be stored per axis for the whole mirror and SHALL not change while sources are edited.
7. Every shape SHALL join only with its own reflection. Shapes SHALL NOT be united with each other.
8. The leaves of a group SHALL each be joined by these rules. A live shape SHALL join its result. Text SHALL never be cut or joined and is copied as in R3.3.
9. The joined result SHALL keep the curves of the source: unchanged pieces SHALL keep their nodes and handles.
10. An end counts as on the axis only if it lies on it (within a numeric rounding tolerance, not a visible gap).
11. WHEN Join halves is switched THEN it SHALL be one undo step and SHALL not change the sources.

### R5: Editing the sources
**User Story:** As a user, I want to draw on one side and see the other side follow.

1. WHEN the user enters a mirror, the same way as a group THEN the sources SHALL be selectable and editable like group children, and the result SHALL stay visible with the reflection distinguishable from the sources by not being selectable.
2. WHEN a source changes THEN the result SHALL update, also while dragging.
3. WHILE the user is inside a mirror THEN newly drawn shapes, including Pen paths, SHALL become its sources.
4. WHEN a node or an end point is placed or dragged inside a mirror and comes close to an axis on screen THEN it SHALL snap onto the axis, using the existing snap distance.
5. WHEN a source is hidden THEN neither it nor its reflection SHALL be drawn. IF no source is visible THEN the mirror SHALL stay, draw nothing and remain selectable through its box.
6. WHEN a mirror and eligible objects are selected and the user runs Add to Mirror THEN the objects SHALL become its top sources.
7. WHEN a source is selected and the user runs Remove from Mirror THEN it SHALL move directly above the mirror. WHEN the last source is removed or deleted THEN the mirror SHALL be removed.

### R6: Expand and Release
1. WHEN the user runs Expand Mirror THEN the mirror SHALL be replaced, at the same place in the stacking order, by one group of ordinary shapes that looks the same. Joined shapes SHALL be paths. The mirror's opacity SHALL be multiplied into the shapes.
2. WHEN the user runs Release Mirror THEN the mirror SHALL be replaced by its sources, unchanged.
3. Each SHALL be one undo step.

### R7: File and export
1. WHEN a document is saved and loaded THEN the sources and all mirror settings SHALL be kept and the result SHALL look the same.
2. WHEN a file written before this feature is loaded THEN it SHALL load unchanged.
3. IF a file has a corrupt mirror (ineligible source, non-finite number, too many nodes) THEN loading SHALL fail safely.
4. WHEN a document is exported as SVG THEN the result SHALL be written so that the SVG looks like the canvas, without axes or extra source objects.

### R8: Availability
1. The desktop layout SHALL have a top-level **Mirror** menu with Mirror, Add to Mirror, Remove from Mirror, Swap Side, Expand Mirror and Release Mirror, enabled as the selection allows, with unique Alt mnemonics, and a Mirror button in the toolbar.
2. WHEN a single mirror is selected THEN the Properties panel SHALL show Join halves, the second axis, Swap side, and position and angle of each axis.
3. The tablet layout SHALL offer the same commands, settings and handles with touch-sized targets.
4. Every change SHALL be one undo step with a name in the history panel.
5. All texts SHALL be translatable, with English and German added together.

### R9: Documents
1. WHEN this change is done THEN `docs/feature-gap.md` SHALL describe the Mirror object, and the code index SHALL be regenerated and pass `check`.

## Non-Goals
- Editing the reflection directly.
- Radial symmetry with more than two axes.
- Generators or mirrors as sources.
- Joining across a visible gap, or an adjustable merge distance.
- Uniting different sources with each other (use Expand and the Path menu).
- Mirrored (unreadable) text.
- A keyboard shortcut for Mirror.
- Changing the Flip commands.

## Non-Functional Requirements

### Code Architecture and Modularity
- Model, reflection, cutting, joining and file handling live in `PressToShape.Core` without Avalonia types. No new package. Clipper2 types stay inside `BooleanEngine`.

### Performance
- Dragging a node or an axis with sources of up to 500 nodes in total SHALL stay smooth (at least 30 updates per second on the development machine).
- A live shape used as a source SHALL be computed as live shapes are today (in the background above the boolean engine's limit, showing the last result). Reflecting, cutting and joining run directly, and a benchmark SHALL check them with 100,000 source nodes.

### Security
- Mirrors in files are untrusted input, with limits on sources and nodes.

### Reliability
- A failed computation leaves the document and the last result as they were, and the user sees a message.

### Usability
- Axis handles are distinct from resize, rotate and generator handles, show their name on hover and have touch-sized targets on the tablet.
