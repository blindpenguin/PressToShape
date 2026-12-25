# Requirements Document

## Introduction

Some controls can be seen but do nothing. This gives a bad impression to users who click them. This spec makes every visible control work or takes it out of view. It is the first of four specs; the later ones build Document Settings (artboard size), dashed strokes, and Stroke to Path with Simplify.

## Alignment with Product Vision

"Approachable first": a hobbyist should not meet dead ends. `product.md` is changed with this spec, because it lists an Assets tab in the desktop layout.

## Requirements

### R1: The Mask button works

**User Story:** As a user, I want the Mask button under Quick Actions to offer the mask commands, so that I can mask without going to the menu.

#### Acceptance Criteria

1. WHEN I click or tap the Mask button THEN a menu SHALL open with "Make Clipping Mask", "Make Opacity Mask", "Clip to Bottom Shape" and "Release Mask".
2. Each entry SHALL do what the same command in Object > Mask does, including the undo step.
3. Each entry SHALL be enabled exactly when that command can run.
4. This SHALL work in the tablet layout, the only one that shows Quick Actions. The desktop layout SHALL stay without them; its mask commands are in Object > Mask.

### R2: Controls without a function are not shown

**User Story:** As a user, I want to see only controls that do something.

#### Acceptance Criteria

1. The system SHALL NOT show: Path > Stroke to Path, Path > Simplify, File > Document Settings, the Dashes button and the Stroke alignment button.
2. The system SHALL NOT show the Assets tab, or a menu entry that opens it.
3. Menus SHALL NOT show a doubled, leading or trailing separator because of the removed entries.
4. Stroke caps, joins and all other controls SHALL stay as they are.
5. A test SHALL fail if a menu item without a function and without sub-items is added to the desktop menu bar or the tablet overflow menu.

## Non-goals

- Building Document Settings, dashes, Stroke to Path or Simplify (later specs).
- Stroke alignment: removed, not planned.
- An assets panel.
- Commands that are greyed out only because nothing suitable is selected.

## Non-Functional Requirements

- No new dependencies.
- The user manual and its screenshots SHALL match the changed UI, and `docs/feature-gap.md` SHALL be updated.
