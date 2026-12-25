# Requirements Document

## Introduction

Test drawings (landscape, portrait, anime character, still life) showed four things that slow drawing down: objects in the Layers list cannot be told apart, transparent colors look dark, the hex field of the color picker is hidden on its third tab, and a new mirror's axis has to be moved by hand to draw a symmetric pair. This spec removes these four.

## Alignment with Product Vision

PressToShape is a drawing program for hobbyists. All four changes make everyday drawing easier without adding a new concept.

## Requirements

### R1: Numbered objects

**User Story:** As a user, I want each object to have its own number, so that I can tell the rows of the Layers list apart.

#### Acceptance Criteria

1. WHEN an object without a name of its own is listed THEN the system SHALL show its type word and its number, for example "Path 3".
2. This SHALL apply to every object type the list shows: rectangle, ellipse, path, text, group, live shape, generator, mirror, clipping mask, opacity mask and clip group. Layers keep their names.
3. WHEN an object is created THEN it SHALL get the highest number of its type in the document plus one, or 1 if there is none. All layers and the objects inside containers count.
4. An object's number SHALL NOT change when objects are reordered, moved to another layer or container, or deleted.
5. WHEN an object's type changes (for example a rectangle becomes a path, or a mirror is expanded into a group) THEN it SHALL get the next number of its new type.
6. WHEN objects are duplicated or pasted THEN each copy, including the objects inside a copied container, SHALL get a new number. A name the user typed SHALL be copied unchanged.
7. WHEN an object has a name of its own THEN the list SHALL show only that name. WHEN the name is cleared THEN type word and number SHALL show again.
8. The type word SHALL follow the app language. The number SHALL NOT depend on it.
9. The number SHALL be saved in the project file and restored by undo and redo.
10. WHEN a file saved without numbers is opened THEN its objects SHALL be numbered from bottom to top, per type. Opening alone SHALL NOT mark the document as changed.

### R2: Checkerboard behind transparent colors

**User Story:** As a user, I want to see which colors are transparent, so that I do not mistake them for dark ones.

#### Acceptance Criteria

1. WHERE a color or gradient is partly or fully transparent, the system SHALL show a checkerboard behind it in: the gradient stop bar and its stop color button, the fill and stroke swatches, the palette, the recent colors and the generator colors.
2. Opaque colors SHALL look as they do today.
3. The checkerboard colors SHALL come from the theme and work in light and dark.

### R3: Hex field always visible (desktop)

**User Story:** As a user, I want to type a color code right away, without looking for the right tab.

#### Acceptance Criteria

1. WHEN a color picker of the desktop layout opens (fill, stroke, gradient stop, generator color) THEN a hex field SHALL be visible on every tab, and it SHALL be the only hex field in the picker.
2. The field SHALL show the picker's color and follow it while it changes.
3. WHEN the user enters `RRGGBB` or `RRGGBBAA`, with or without `#`, and presses Enter or leaves the field THEN the color SHALL be applied. Six digits mean opaque.
4. WHEN Enter is pressed and the object has no color or mixed colors THEN the shown color SHALL be applied, even if the picker already held it.
5. IF the entry is not a valid color THEN the field SHALL show the previous color again and nothing SHALL change.
6. One opening of the picker SHALL still make at most one undo step.

### R4: Mirror at Center (desktop)

**User Story:** As a user, I want to mirror one eye to the other side of my drawing in one step.

#### Acceptance Criteria

1. The Mirror menu SHALL have a command "Mirror at Center" next to "Mirror".
2. WHEN the user runs it THEN the system SHALL make a mirror like "Mirror" does, but with its vertical axis at the horizontal center of the artboard.
3. It SHALL be enabled exactly when "Mirror" is enabled.
4. "Mirror" and the toolbar button SHALL stay as they are.

## Non-Goals

- Thumbnails or color swatches in the Layers list.
- Showing the real colors in the toolbox swatches, which are placeholders today.
- New commands or a hex field in the tablet layout. Numbers and checkerboards appear there because the panels are shared.
- A horizontal or freely placed "at center" mirror, and a shortcut for Mirror at Center.
- The missing features from the test run (copy of appearance, line caps, star tool, PNG export, brush, blur).

## Non-Functional Requirements

### Code Architecture and Modularity
- Numbering is part of the document model in `Core`, without UI dependencies.
- No new packages.

### Performance
- Numbering a document with 10,000 objects SHALL not noticeably delay opening or editing.

### Reliability
- Files saved by earlier versions SHALL open unchanged apart from the numbers of R1.10.

### Usability
- New texts are translated into German. The user manual is updated, and its screenshots are rendered again.
