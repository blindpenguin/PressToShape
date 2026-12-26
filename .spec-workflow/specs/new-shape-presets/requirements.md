# Requirements Document

## Introduction

Let the user set how the next shape looks before drawing it. Fill and stroke colour can already be preset in the Properties panel with nothing selected, but stroke width cannot, so it has to be set on each shape afterwards. The two colour squares under the desktop toolbox are placeholders. This spec adds the width preset and makes the squares work.

## Alignment with Product Vision

Fill and stroke belong to the core tools "where they expect them" (product.md, hobbyists), and "approachable first": the colour squares under a tool column are a familiar control.

## Requirements

### R1: Preset the stroke width

**User Story:** As a user, I want to set the stroke width before I draw, so that I do not set it on every shape afterwards.

#### Acceptance Criteria

1. WHEN nothing is selected THEN the "Stroke width" field of the Properties panel SHALL be enabled and show the preset width, on desktop and tablet.
2. WHEN the user enters a width with nothing selected THEN it SHALL become the preset, with no change to the document and no undo step.
3. The field SHALL accept the same values as for a selection.
4. WHEN a path (pen or pencil) or a basic shape is drawn THEN it SHALL get the preset width.
5. The brush SHALL keep using its own width, and new text SHALL keep having no stroke.
6. The preset SHALL start at the width new shapes have today, stay when another document is opened, and be forgotten when the app closes, like the preset colours.
7. Opacity SHALL stay disabled with nothing selected.

### R2: Toolbox colour squares (desktop)

**User Story:** As a user, I want to see and set fill and stroke next to the tools, so that I can choose colours while drawing.

#### Acceptance Criteria

1. The squares SHALL show the fill and stroke of the selection, or of the preset when nothing is selected, in the same cases as the Properties panel, including "none", gradient and mixed.
2. WHEN the user clicks a square THEN a colour picker SHALL open with the same functions as the one in the Properties panel, plus a "None" choice.
3. A colour or "None" chosen there SHALL change the same things as in the Properties panel: the selected objects only, or the preset when nothing is selected, with the same preview and undo steps.
4. The squares and the Properties panel SHALL always agree.
5. WHEN the selection has no fill and stroke to edit THEN the squares SHALL be disabled.

### R3: Swap and reset (desktop)

**User Story:** As a user, I want to swap and reset the colours with one click.

#### Acceptance Criteria

1. WHEN the user presses "Swap fill and stroke" THEN each selected object SHALL exchange its own fill and stroke paint (colour, gradient or none), in one undo step.
2. WHEN nothing is selected THEN swap SHALL exchange the preset fill and stroke.
3. WHEN the user presses "Reset colors" THEN fill and stroke of the selection, or of the preset, SHALL become the start colours of the app, in one undo step for a selection.
4. Swap and reset SHALL NOT change stroke width, cap, join, dashes or opacity.
5. IF nothing would change THEN no undo step SHALL be recorded.

## Non-Goals

- Preset opacity.
- Saving presets across app starts.
- Keyboard shortcuts for swap and reset.
- Changes to the tablet colour swatch.
- Changing the preset from a selection.

## Non-Functional Requirements

### Code Architecture and Modularity
- Reuse the existing preset appearance, colour fields and picker. No second copy of the colour logic.
- No new packages.

### Performance
- The squares SHALL not make selecting many objects noticeably slower.

### Reliability
- No change to the file format.

### Usability
- New texts are translated into German. The squares and buttons have tooltips and accessible names, and colours and sizes come from the theme. The manual and its screenshots are updated.
