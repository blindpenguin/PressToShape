# Requirements Document

## Introduction

The artboard size is set when a document is made and cannot be changed afterwards. Document Settings changes it for the open document.

## Alignment with Product Vision

An everyday editing need of a vector drawing app. It uses the units and limits of the New Document dialog.

## Requirements

### R1: Opening the dialog

**User Story:** As a user, I want to open the settings of my document, so that I can change its size.

#### Acceptance Criteria

1. The desktop File menu and the tablet overflow menu SHALL have a "Document Settings…" entry.
2. WHEN I choose it THEN a dialog SHALL open with the current width and height of the artboard.
3. WHILE a shape is being drawn or dragged, the entry SHALL be disabled.

### R2: Entering the size

**User Story:** As a user, I want to enter the new size in a unit I know, so that I can prepare a print size.

#### Acceptance Criteria

1. The dialog SHALL have width, height, a unit (px, mm, in) and a portrait and a landscape button.
2. Unit conversion, orientation, number format, size limits and error texts SHALL behave as in the New Document dialog.
3. The dialog SHALL open with the unit of the last time it was applied, px the first time. The New Document dialog SHALL stay unchanged.
4. WHILE a value is invalid, Apply SHALL be disabled.
5. WHEN I do not change a value THEN its stored size SHALL stay exactly as it was, without rounding by the unit.

### R3: Anchor

**User Story:** As a user, I want to choose which side of the artboard stays put, so that my drawing ends up where I need it.

#### Acceptance Criteria

1. The dialog SHALL have a 3×3 anchor grid. It SHALL start on the center every time.
2. WHEN I apply THEN the artboard SHALL grow or shrink around the chosen anchor, so that the content keeps its distance to that corner, side or center.
3. All content SHALL move together, including hidden and locked objects and the guides. Nothing SHALL be scaled, clipped or deleted.

### R4: Applying

**User Story:** As a user, I want to take back a size change, so that I can try sizes.

#### Acceptance Criteria

1. WHEN I apply a different size THEN the change SHALL be one undo step with its own name in the History tab, and the document SHALL count as changed.
2. WHEN I apply an unchanged size, or cancel, THEN the document and the history SHALL stay as they were.
3. WHEN the size has changed THEN the view SHALL fit the new artboard.
4. The new size SHALL be saved, loaded and exported like the size of a new document.

## Non-Goals

- Scaling the drawing to the new size.
- Presets in this dialog, units other than px in the editor, color mode, resolution, background color, more than one artboard.

## Non-Functional Requirements

- **Architecture**: the move and resize of the document is UI-independent and unit-tested in Core.
- **Usability**: all texts are translated (English, German); the anchor buttons have accessible names; Enter applies and Escape cancels.
- **Documentation**: the manual and `docs/feature-gap.md` are updated.
- No new dependencies.
