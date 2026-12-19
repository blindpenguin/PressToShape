# Requirements Document

## Introduction
Add generators: one object that holds source shapes and draws many varied copies of them, placed by a layout (grid, circle or scatter). Variation, seeded randomness and a color list make it a tool for abstract art, and it also covers ornaments and organic arrangements. The sources stay editable and the copies follow. Expand turns the result into ordinary shapes.

## Alignment with Product Vision
It follows "non-destructive and safe" (sources stay editable, every change can be undone) and "approachable first" (a new generator is a plain grid; results come from a few controls). It works in both layouts. `product.md` gets generators as an after-MVP feature. A generator is not a parametric shape: the excluded star and spiral tools stay excluded, and the spiral radius here (R3.4) only places copies.

## Decisions Taken (confirmed with the owner, 2026-12-19)
- Name **generator**.
- Sources move inside the generator, as children of a live shape do.
- Layouts: grid, circle, scatter. Scatter area: rectangle or ellipse.
- A new generator is a 3 x 3 grid without variation.
- At most 2000 copies.
- The generator has its own opacity only.

Added during design (2026-12-19):
- Canvas and size fields resize a generator proportionally only.
- Width/height variation and Random flip are ignored for text.
- At most 10,000 drawn shapes per generator.
- Expand multiplies the generator opacity into the shapes.

## Requirements

### R1: Generator object
**User Story:** As a user, I want one object that makes copies of my shapes, so that I can handle the whole arrangement at once.

1. WHEN one or more eligible objects are selected and the user runs Make Generator THEN the system SHALL replace them with one generator at the place of the bottom object, with the objects as its sources in their stacking order, select it, and record one undo step.
2. Eligible sources SHALL be rectangles, ellipses, open and closed paths, text, groups and live shapes. A generator, or a group containing one, SHALL be refused.
3. IF the selection holds an object that is not eligible, locked or hidden THEN Make Generator SHALL be disabled. Objects in different layers or groups SHALL follow the same rule as for Make Live Shape.
4. WHEN a generator is created THEN it SHALL use a 3 x 3 grid with no variation, no randomness and no color list, centered where the selection was, with spacing that keeps the copies from overlapping.
5. WHEN a generator is selected, moved, resized, rotated, arranged, locked, hidden, grouped or named THEN it SHALL behave as a group does. Its box SHALL enclose all copies.
6. WHEN the generator is moved, resized or rotated THEN the whole result, including sources and layout, SHALL transform together and look the same apart from that transform. Resizing SHALL always be proportional.
7. WHEN a point is tested for a hit THEN the generator SHALL be hit where a copy is drawn.
8. WHEN the generator opacity is changed in the Properties panel THEN it SHALL fade the result as a whole. The generator SHALL have no fill or stroke of its own.

### R2: Sources
**User Story:** As a user, I want to edit and exchange the sources, so that all copies change with them.

1. WHEN the user enters a generator, the same way as a group, THEN the sources SHALL be shown at their own positions over a faded preview of the copies, and SHALL be editable like group children.
2. WHEN a source changes THEN the copies SHALL update, also while dragging.
3. WHEN a source is edited or moved THEN the position of the layout SHALL not change. Each copy SHALL place the center of its source at its layout position.
4. WHEN a source is hidden THEN no copy SHALL use it. IF no source is visible THEN the generator SHALL stay, draw nothing and remain selectable through its box.
5. WHEN a generator and eligible objects are selected and the user runs Add to Generator THEN the objects SHALL become its top sources.
6. WHEN a source is selected and the user runs Remove from Generator THEN it SHALL move directly above the generator. WHEN the last source is removed or deleted THEN the generator SHALL be removed.
7. WHEN there are several sources THEN a setting SHALL choose how copies pick one: **In order** (cycling in stacking order, the default) or **Random**.

### R3: Layouts
**User Story:** As a user, I want to choose how copies are placed, so that I can make regular or loose compositions.

1. The layout SHALL be one of Grid, Circle and Scatter, changeable at any time without losing sources, variation or colors. Each layout SHALL keep its own settings.
2. Grid SHALL have columns, rows, horizontal spacing and vertical spacing.
3. Circle SHALL have count, radius, start angle, sweep angle (a full or partial arc) and a **Turn to center** switch that rotates each copy with its angle on the circle.
4. Circle SHALL have a start radius and an end radius. Equal values give a circle, different values a spiral.
5. Scatter SHALL have count, area form (rectangle or ellipse), width and height, and place copy centers randomly inside the area.
6. WHEN copies overlap THEN later copies SHALL be drawn above earlier ones.
7. IF a setting would give more than 2000 copies THEN the system SHALL limit it to 2000 and tell the user.
8. IF copies times shapes per source (a group counts each of its shapes) would exceed 10,000 drawn shapes THEN the system SHALL reduce the copy count to fit and tell the user.

### R4: Variation and randomness
**User Story:** As a user, I want copies to differ step by step and by chance, so that the result looks alive.

1. Size, rotation and opacity SHALL each have a start and an end value, spread from the first to the last copy.
2. Width, height and stroke width SHALL be variable as well: width and height scale separately on top of size, stroke width as a percentage of the source stroke. Each SHALL have a start and an end value as in R4.1.
3. A setting **Progress by** SHALL choose the order of first to last: copy number (default) or distance from the layout center.
4. Size, width, height, rotation, opacity, stroke width and position SHALL each have a randomness amount. At 0 the property SHALL not be random. Position jitter applies to grid and circle.
5. A **Random flip** amount SHALL set the share of copies that are mirrored.
6. Randomness SHALL come from a seed stored with the generator: the same settings and seed SHALL give the same result after saving, loading, undo and on every platform.
7. WHEN the user presses **Shuffle** THEN a new seed SHALL be used, as one undo step.
8. Width and height variation and Random flip SHALL be ignored for text, also text inside a group.
9. WHEN one setting changes THEN the random values of the other properties SHALL stay as they were.

### R5: Colors
**User Story:** As an artist, I want copies colored from my chosen colors, so that random results still look coherent.

1. Each generator SHALL have its own color list. The user SHALL be able to add, change, remove and reorder colors, and to copy the swatches of the document palette into it.
2. A setting SHALL choose what the list replaces: fill, stroke or both. A copy whose source has no fill or stroke SHALL stay without it.
3. A setting SHALL choose how a copy gets its color: **Random**, **In order** (cycling) or **Gradient** (blended through the list along R4.3).
4. IF the color list is empty THEN copies SHALL keep the source colors.
5. Changes to the document palette SHALL NOT change a generator.

### R6: Editing on canvas and in the panel
**User Story:** As a user, I want to shape the layout by dragging, so that I can play until it looks right.

1. WHEN a single generator is selected THEN the Properties panel SHALL show all its settings, grouped by layout, sources, variation and colors.
2. WHEN a single generator is selected THEN the canvas SHALL show handles for grid spacing, grid columns and rows, circle radius and scatter area size.
3. WHILE a handle or a value is dragged THEN the result SHALL follow, and the whole drag SHALL be one undo step.
4. Every handle value SHALL also be editable as a number.
5. Every change of a setting SHALL be one undo step with a name in the history panel.

### R7: Expand and Release
1. WHEN the user runs Expand Generator THEN the generator SHALL be replaced by one group of ordinary shapes that looks the same, in the same place in the stacking order. IF the generator opacity is below 100% THEN it SHALL be multiplied into each shape, so overlaps may look denser.
2. WHEN the user runs Release Generator THEN the generator SHALL be replaced by its sources, unchanged.
3. Each SHALL be one undo step.

### R8: File and export
1. WHEN a document is saved and loaded THEN the sources, all settings, the seed and the colors SHALL be kept and the result SHALL look the same.
2. WHEN a file written before this feature is loaded THEN it SHALL load unchanged.
3. IF a file has a corrupt generator (ineligible source, unknown value, non-finite number, too many copies or nodes) THEN loading SHALL fail safely.
4. WHEN a document is exported as SVG THEN the copies SHALL be written so that the SVG looks like the canvas, without the generator's sources as extra objects.

### R9: Availability
1. The desktop layout SHALL have a new top-level **Generator** menu with Make Generator, Add to Generator, Remove from Generator, Shuffle, Expand Generator and Release Generator, enabled as the selection allows, with unique Alt mnemonics.
2. The tablet layout SHALL offer the same commands, settings and handles with touch-sized targets.
3. All texts SHALL be translatable, with English and German added together.

## Non-Goals
Planned for later specs: layout along a path, recursion, generators inside generators, flow fields, blend between shapes.

Not planned here: weights per source, a free closed shape as scatter area, linking the color list to the document palette, amount-per-step variation, animation, a node graph, star and spiral shape tools.

## Non-Functional Requirements

### Code Architecture and Modularity
- Model, layout, variation, randomness and file handling live in `PressToShape.Core` without Avalonia types. No new package.

### Performance
- Dragging a handle with 500 copies of a simple shape SHALL stay smooth (at least 30 updates per second on the development machine).
- With 2000 copies the app SHALL stay usable: a change SHALL not block input for more than 200 ms.
- A generator with few sources SHALL not store or save its copies individually.

### Security
- Generators in files are untrusted input. Loading limits the number of copies, sources, colors and nodes.

### Reliability
- A failed computation leaves the document and the last result as they were, and the user sees a message.

### Usability
- Settings that do not apply to the current layout are not shown.
