# Requirements Document

## Introduction
Add **clipping masks** and **opacity masks**. A mask group holds one mask object and one or more content objects. A clipping mask shows the content only inside the mask's outline. An opacity mask uses the mask's brightness to decide how opaque the content is. The objects stay editable and can be released at any time.

The disabled items under Object > Clipping Mask are replaced.

## Alignment with Product Vision
Masks and clipping are listed under "After the MVP" in `product.md`. They serve "non-destructive and safe" (nothing is cut away), "approachable first" (the familiar group workflow of other editors), "open formats" (standard SVG) and "one core, two layouts".

## Decisions Taken (confirmed with the owner, 2026-12-24)
- A mask is a group. The topmost selected object becomes the mask.
- Opacity masks use luminance. Masks ship before gradients, so fills are flat for now.
- Any object can be the mask and any object can be content.
- A clipping mask's own fill and stroke are not drawn.
- The group is edited by entering it. The mask keeps its role when content is reordered.
- Options: Invert, a Link switch, Add and Remove content, switching the type. No Expand.
- The box is the visible area. Hit testing follows the visible content.
- The group has its own opacity.
- Mask groups can be nested, but are not inputs of boolean operations, Combine or live shapes.

## Terms
- **Mask group:** the object made by Make Mask.
- **Mask:** the one object in the group that defines what is visible.
- **Content:** the other objects in the group.
- **Type:** Clipping or Opacity.

## Requirements

### R1: Make a mask
**User Story:** As a user, I want to limit where objects show, so that I can compose artwork without cutting it.

1. WHEN two or more eligible objects are selected and the user runs Make Clipping Mask or Make Opacity Mask THEN the system SHALL replace them with one mask group, with the topmost object as mask and the others as content in their stacking order, select it and record one undo step.
2. The mask group SHALL be placed where the topmost object was, also when the objects came from different layers or groups. Objects in different layers or groups SHALL otherwise follow the same rule as for Make Mirror.
3. IF fewer than two objects are selected, or one is locked or hidden, THEN Make SHALL be disabled.
4. Every object type SHALL be eligible, as mask and as content: shapes, paths, text, groups, live shapes, generators, mirrors and mask groups, within the existing nesting limit. IF the result would exceed that limit THEN Make SHALL be refused.
5. A new mask group SHALL have Invert off, Link on and an opacity of 100 %.
6. Every object SHALL keep its own geometry and appearance.

### R2: Clipping mask
1. The system SHALL draw the content only inside the area of the mask. The mask itself SHALL NOT be drawn.
2. The area of the mask SHALL be: the filled outline of a shape or path by its fill rule (an open sub-path is closed by a straight line), the glyph outlines of text, the result of a live shape, and for a group, mirror or generator the union of the areas of its visible parts. For a nested mask group it SHALL be its visible area.
3. The mask's fill, stroke, stroke width and opacity SHALL NOT change the area.
4. The edge of the clipped content SHALL be anti-aliased and follow curves exactly at every zoom level.

### R3: Opacity mask
**User Story:** As a user, I want to fade parts of my artwork with a second object.

1. The system SHALL multiply the opacity of the content at each point by the mask's value there: the luminance of the mask as rendered (fill and stroke) times its alpha. White opaque is fully visible, black or nothing is invisible.
2. The luminance SHALL be computed as SVG does it, so that canvas and exported SVG look the same.
3. The content SHALL be composed as one image before the mask is applied.
4. The mask itself SHALL NOT be drawn into the picture.

### R4: Invert, Link and type
1. WITH Invert on, a clipping mask SHALL show the content outside the mask's area, and an opacity mask SHALL use one minus the mask's value (so content outside the mask is fully visible).
2. WITH Link on, moving, resizing, rotating and flipping the mask group SHALL transform mask and content together.
3. WITH Link off, those transforms of the selected mask group SHALL transform only the content and leave the mask in place. Switching Link SHALL NOT move anything.
4. Link SHALL only affect transforms of the mask group itself. Transforms of an enclosing object SHALL always transform mask and content together.
5. The type SHALL be switchable between Clipping and Opacity on an existing mask group.
6. Each switch SHALL be one undo step.

### R5: Box, hit testing and selection
1. The box of a mask group, used for handles, snapping, align and distribute and the numeric fields, SHALL be the visible area:
   - clipping: the intersection of the mask's bounds and the content's bounds;
   - opacity: the same intersection;
   - inverted, either type: the content's bounds.
2. IF the intersection is empty THEN the box SHALL be the mask's bounds, and the group SHALL remain selectable through its box and the object list.
3. A clipping mask SHALL be hit where a visible content object is hit and the point is inside the mask's area (inverted: outside it).
4. An opacity mask SHALL be hit by the same geometric rule. Brightness and alpha SHALL NOT affect hit testing. Inverted, it is hit wherever visible content is hit.
5. A selected, not entered mask group SHALL show the outline of its mask.
6. For hit testing only, text in a mask SHALL count as its whole box, as text is hit today, so a click between its letters counts as inside the area. The picture and the export SHALL still follow the glyph outlines.

### R6: Editing inside the mask group
1. WHEN the user enters a mask group, the same way as a group, THEN the mask and the content SHALL be selectable and editable like group children. The masked result SHALL stay visible and update while dragging.
2. WHILE entered, the mask SHALL be drawn as an outline that can be selected on the canvas and in the object list, where it is marked as the mask.
3. The mask SHALL stay the topmost child. Arrange and dragging in the object list SHALL NOT move it or place content above it.
4. Newly drawn objects SHALL become the topmost content.
5. WHEN a mask group and other eligible objects are selected and the user runs Add to Mask THEN the objects SHALL become its topmost content.
6. WHEN content is selected and the user runs Remove from Mask THEN it SHALL move directly above the mask group. Remove from Mask SHALL be disabled for the mask itself.
7. WHEN the mask is removed, deleted or cut THEN the mask group SHALL be dissolved and the content SHALL stay as ordinary objects in its place.
8. WHEN the last content object is removed or deleted THEN the mask group SHALL be removed, mask included. A removed content object SHALL take the group's place.
9. Each SHALL be one undo step.

### R7: Release
1. WHEN the user runs Release Mask THEN the mask group SHALL be replaced by its content and, on top, its mask, all unchanged and selected, as one undo step.
2. Ungroup SHALL be disabled for a mask group.

### R8: Behavior as one object
1. Arrange, lock, hide, group, name, copy, paste, duplicate and layer moves SHALL work as for a group.
2. The mask group SHALL have its own opacity and no fill or stroke.
3. Boolean operations, Combine and live shapes SHALL refuse a mask group, or a group containing one.
4. A generator or mirror SHALL accept a mask group, or a group containing one, as a source.
5. A mirror SHALL reflect a mask group as a whole, never cut or joined.
6. A generator's color list SHALL apply to the content only. The mask SHALL keep its own paint.
7. Convert Object to Path and Reverse Direction SHALL treat a mask group like a group, its mask included.

### R9: File and export
1. WHEN a document is saved and loaded THEN the mask, the content, type, Invert, Link and opacity SHALL be kept and the result SHALL look the same.
2. WHEN a file written before this feature is loaded THEN it SHALL load unchanged.
3. IF a file has a corrupt mask group (missing mask or content, unknown type, too deep) THEN loading SHALL fail safely.
4. SVG export SHALL use `<clipPath>` for a clipping mask that is not inverted and `<mask>` for opacity masks and inverted masks, so that browsers and Inkscape show what the canvas shows.
5. IF a mask's area cannot be expressed in a `<clipPath>` (for example a nested mask) THEN the export SHALL use `<mask>`.
6. Export IDs SHALL be unique within the file.

### R10: Availability
1. The desktop layout SHALL have an Object > **Mask** submenu with Make Clipping Mask, Make Opacity Mask, Add to Mask, Remove from Mask and Release Mask, enabled as the selection allows, with unique Alt mnemonics.
2. WHEN a single mask group is selected THEN the Properties panel SHALL show type, Invert and Link.
3. The tablet layout SHALL offer the same commands in its overflow menu and the same settings, with touch-sized targets.
4. Every change SHALL be one undo step with a name in the history panel.
5. All texts SHALL be translatable, with English and German added together.

### R11: Documents
1. WHEN this change is done THEN `docs/feature-gap.md` SHALL describe the masks, and the code index SHALL be regenerated and pass `check`.

## Non-Goals
- Gradients, and therefore soft fades (flat levels only for now).
- Alpha-only mask mode, feathering.
- Expand (flattening a mask to paths).
- Layer masks.
- Toolbar button, ring menu entries and keyboard shortcuts.
- SVG import.

## Non-Functional Requirements

### Code Architecture and Modularity
- The model, box, hit testing, file handling and export live in `PressToShape.Core` without Avalonia types. No new package.

### Performance
- Moving or editing objects in a mask group with up to 500 nodes in total SHALL stay smooth (at least 30 updates per second on the development machine), for both types.

### Security
- Mask groups in files are untrusted input, under the existing nesting and node limits.

### Reliability
- A failed computation leaves the document unchanged, and the user sees a message.

### Usability
- A mask group and its mask are recognizable in the object list by icon and default name.
