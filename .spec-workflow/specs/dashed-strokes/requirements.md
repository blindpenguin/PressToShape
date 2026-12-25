# Requirements Document

## Introduction

Strokes can only be solid. Dashed and dotted lines are needed for cut lines, stitches, paths on maps and decoration.

## Alignment with Product Vision

Extends the appearance (fill, stroke, opacity) of product.md, next to stroke cap and join.

## Requirements

### R1: Choosing a style

**User Story:** As a user, I want to pick a dash style, so that I can draw dashed and dotted lines.

#### Acceptance Criteria

1. The Properties panel SHALL have a Dashes button next to cap and join, with a menu: Solid, Dashed, Dotted, Dash-dot, Custom.
2. It SHALL behave as the cap button: show the current choice or that the selection is mixed, change all selected objects in one undo step, reach the same objects, set the style of the next shapes when nothing is selected, and appear in desktop and tablet.
3. New shapes SHALL be Solid until the user chooses otherwise.

### R2: The styles

All lengths are multiples of the stroke width, so the pattern grows with the width.

#### Acceptance Criteria

1. Dashed SHALL be a dash of 4 and a gap of 2.
2. Dotted SHALL be round dots with a visible space of 2 between them, whatever the cap is. The cap setting SHALL NOT change.
3. Dash-dot SHALL be dash 4, gap 2, dot, gap 2. The dot follows the cap: square with a flat or square cap, round with a round cap.
4. In Dashed, Dash-dot and Custom the cap SHALL apply to the ends of every dash, so round and square caps make dashes longer and gaps shorter.
5. A dash pattern SHALL start at the start of the line. A stroke width of 0 SHALL draw no stroke, as today.

### R3: Custom

**User Story:** As a user, I want my own dash and gap, so that the line looks the way I need.

#### Acceptance Criteria

1. WHILE the style is Custom, Dash and Gap fields SHALL show below the cap, join and Dashes buttons.
2. WHEN I choose Custom THEN the fields SHALL start with the dash and gap of the style before; from Solid with those of Dashed.
3. Each field SHALL accept 0.1 to 100. Another input SHALL keep the previous value, as the stroke width field does.
4. WHEN the selected objects have different values THEN the field SHALL show that they are mixed. A typed value SHALL change only that value on each of them, in one undo step.

### R4: Everywhere the stroke goes

#### Acceptance Criteria

1. Canvas and the PNG, JPEG, WebP, SVG and PDF exports SHALL show the same pattern, for shapes, paths, texts and live shapes.
2. The project file SHALL keep it. Files without it SHALL open solid.
3. Operations that keep cap and join (duplicate, paste, copy and paste of appearance, convert to path, expand, generator and mirror copies) SHALL keep the dashes.
4. The space between dashes SHALL NOT change what a click selects: a dashed line is hit like a solid one.

## Non-Goals

- Sequences of more than one dash and gap for Custom, a dash offset, aligning dashes to corners.
- Stroke alignment, arrowheads.

## Non-Functional Requirements

- The dash style is part of the appearance in Core, without UI dependencies. No new dependencies.
- Files saved by earlier versions look unchanged.
- Texts are translated; the manual, screenshots and `docs/feature-gap.md` are updated.
