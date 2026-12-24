# Requirements Document

## Introduction
Add **clip groups**: the bottom object stays visible and clips everything above it. A user can put a shadow or highlight on a shape, such as the eye of a character, without making a copy of the shape. When the shape is changed, the clipping follows.

It builds on the mask groups of the `masks` spec.

## Alignment with Product Vision
Clipping is listed under "After the MVP" in `product.md`. Clip groups serve "non-destructive and safe" (nothing is cut away), "approachable first" (one command instead of copy, paste in place and mask) and "open formats" (standard SVG).

## Decisions Taken (confirmed with the owner, 2026-12-24)
- A group, not a per-object "clip to below" switch.
- Two or more objects are selected. The bottom one becomes the base. Any object can be the base.
- The base's outline is drawn over the clipped content, for group bases too.
- The content keeps its own opacity. The command changes no object's look.
- No Invert, no Link, no switching to or from the mask types.
- Hiding the base hides the whole group. Deleting the base dissolves the group.
- Add to Mask, Remove from Mask and Release Mask also work on clip groups.
- A generator's color list colors the base only.

## Terms
- **Clip group:** the object made by Clip to Bottom Shape.
- **Base:** the bottom object of a clip group. It is drawn and clips the others.
- **Content:** the other objects in the group.

## Requirements

### R1: Make a clip group
**User Story:** As a user, I want to shade a shape with one command, so that the shading stays inside it.

1. WHEN two or more eligible objects are selected and the user runs Clip to Bottom Shape THEN the system SHALL replace them with one clip group, with the bottommost object as base and the others as content in their stacking order, select it and record one undo step.
2. The clip group SHALL be placed where the topmost selected object was. Eligibility, mixed layers or groups and the nesting limit SHALL follow the rules of Make Clipping Mask.
3. IF fewer than two objects are selected, or one is locked or hidden, THEN the command SHALL be disabled.
4. Every object type SHALL be eligible, as base and as content.
5. Every object SHALL keep its own geometry and appearance. The new group SHALL have an opacity of 100 %.

### R2: Appearance
1. The system SHALL draw, in this order: the base's fill, the content clipped to the base's area, the base's stroke.
2. The base's area SHALL be the same as the area of a clipping mask (`masks` R2.2 and R2.3): its filled outline, also when it has no fill.
3. IF the base is a group, mirror or generator THEN all fills of its visible parts SHALL be drawn first, then the content, then all their strokes.
4. The base's opacity SHALL affect the base only. The group's opacity SHALL fade base and content together as one image.
5. The clipped edge SHALL be anti-aliased and follow curves exactly at every zoom level.
6. IF the base is hidden THEN the group SHALL draw nothing and SHALL NOT be hit on the canvas.
7. WHEN the base is changed (shape, position, size, rotation, stroke) THEN the clipping SHALL follow at once, also while dragging.

### R3: Behavior as one object
1. The box of a clip group SHALL be the base's box. Moving, resizing, rotating and flipping the group SHALL transform base and content together.
2. A clip group SHALL be hit where its base is hit. A click outside the base SHALL NOT hit clipped content.
3. A clip group SHALL follow `masks` R8.1 to R8.5 and R8.7 (arrange, lock, hide, copy, opacity, no fill or stroke, refused by boolean operations, Combine and live shapes, accepted by generators and mirrors).
4. A generator's color list SHALL color the base only. The content SHALL keep its own paint.

### R4: Editing inside the clip group
1. WHEN the user enters a clip group THEN base and content SHALL be selectable and editable like group children, on the canvas and in the object list, where the base is marked.
2. The base SHALL stay the bottom child. Arrange and dragging in the object list SHALL NOT move it or place content below it.
3. Newly drawn objects SHALL become the topmost content.
4. WHEN a clip group and other eligible objects are selected and the user runs Add to Mask THEN the objects SHALL become its topmost content.
5. WHEN content is selected and the user runs Remove from Mask THEN it SHALL move directly above the clip group. It SHALL be disabled for the base.
6. WHEN the base is removed, deleted or cut THEN the group SHALL be dissolved and the content SHALL stay as ordinary objects in its place.
7. WHEN the last content object is removed or deleted THEN the group SHALL be dissolved and the base SHALL stay as an ordinary object in its place.
8. WHEN the user runs Release Mask THEN the group SHALL be replaced by base and content in their order, all unchanged and selected. Ungroup SHALL be disabled for a clip group.
9. Each SHALL be one undo step.

### R5: File and export
1. WHEN a document is saved and loaded THEN the clip group SHALL be kept and the result SHALL look the same. Existing files SHALL load unchanged.
2. IF a file has a corrupt clip group (missing base or content, too deep) THEN loading SHALL fail safely.
3. SVG export SHALL look like the canvas in browsers and Inkscape, with unique ids.

### R6: Availability
1. Object > Mask SHALL offer **Clip to Bottom Shape** (German: "Auf unterste Form beschneiden"), and the tablet overflow menu SHALL offer it in its Mask submenu, with unique Alt mnemonics.
2. A clip group SHALL appear in the object list as **Clip Group** (German: "Schnittgruppe") with its own icon.
3. A selected clip group SHALL show only its opacity in the Appearance section, and no Mask section.
4. All texts SHALL be translatable, and every change SHALL have a name in the history panel.

### R7: Documents
1. WHEN this change is done THEN `docs/feature-gap.md` SHALL describe clip groups, and the code index SHALL be regenerated and pass `check`.

## Non-Goals
- A per-object "clip to below" switch.
- Invert, Link, and switching between clip group and mask types.
- Opacity or blend presets, a one-click "add shadow", blend modes, gradients.
- Toolbar button, ring menu entries and keyboard shortcuts.
- SVG import.

## Non-Functional Requirements

### Code Architecture and Modularity
- Model, box, hit testing, file handling and export live in `PressToShape.Core`. Mask group code is reused. No new package.

### Performance
- Moving or editing objects in a clip group with up to 500 nodes in total SHALL stay smooth (at least 30 updates per second on the development machine).

### Security
- Clip groups in files are untrusted input, under the existing nesting and node limits.

### Reliability
- A failed command leaves the document unchanged, and the user sees a message.

### Usability
- A clip group and its base are recognizable in the object list by icon and marker.
