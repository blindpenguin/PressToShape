# Requirements Document

## Introduction

Two path operations: **Stroke to Path** turns a stroke into a filled shape that can be edited and combined; **Simplify** reduces the nodes of a path, for example one drawn with the brush.

## Alignment with Product Vision

Path operations of a vector drawing app, listed as missing in `docs/feature-gap.md`.

## Requirements

### R1: Commands

#### Acceptance Criteria

1. The Path menu (desktop) and the Path submenu of the overflow menu (tablet) SHALL have "Stroke to Path" and "Simplify".
2. Each SHALL be enabled only when at least one selected object can take it. Other selected objects SHALL stay as they are.
3. Both SHALL reach the objects inside selected groups and skip hidden and locked ones, as Convert Object to Path does.
4. Each use SHALL be one undo step with its own name.

### R2: Stroke to Path

**User Story:** As a user, I want a stroke as a shape, so that I can edit its outline or use it in boolean operations.

#### Acceptance Criteria

1. It SHALL work on rectangles, ellipses and paths that have a stroke with a width above 0.
2. The outline SHALL follow the drawn stroke, with its width, cap, join and dashes, within 0.1 px. Parts of the outline that overlap SHALL be merged.
3. A dashed or dotted stroke SHALL give one compound path with every dash and dot.
4. The outline SHALL have the stroke's color or gradient as its fill, no stroke, and the object's opacity.
5. WHEN the object has no fill THEN the outline SHALL replace it, at the same place in the stacking order.
6. WHEN the object has a fill THEN a group SHALL replace it: the object without its stroke below, the outline on top.
7. WHEN that object is below 100% opacity THEN the area of the outline SHALL be cut out of the lower shape, so that it looks as before.
8. The result SHALL be selected.

### R3: Simplify

**User Story:** As a user, I want fewer nodes, so that a path is easy to edit.

#### Acceptance Criteria

1. It SHALL work on all selected paths at once.
2. A bar floating over the canvas SHALL show a strength slider, the node count before and after, Apply and Cancel.
3. The strength SHALL start low every time. It SHALL allow the line to move at most from 0.05% (gentlest) to 2% (strongest) of the path's larger side.
4. WHILE the bar is open, the canvas SHALL show the result of the current strength, and the drawing SHALL not be changed yet.
5. Sharp corners and the ends of open paths SHALL stay in place at any strength. A closed path SHALL stay closed, and every part of a compound path SHALL remain.
6. A path SHALL never get more nodes than it had.
7. WHEN I apply THEN the shown result SHALL become the drawing in one undo step; if nothing is removed, no step SHALL be recorded.
8. WHEN I cancel, press Escape or use Back, or the selection, tool or document changes THEN the bar SHALL close without a change.

## Non-Goals

- Stroke to Path of texts, live shapes and generators without expanding them first.
- Offset path, inset and outset.
- Removing single chosen nodes; a remembered Simplify strength.

## Non-Functional Requirements

- The geometry is UI-independent in Core and unit-tested. No new dependencies.
- The app SHALL stay responsive with large inputs, as with the boolean operations.
- Texts are translated; the manual, screenshots and `docs/feature-gap.md` are updated.
