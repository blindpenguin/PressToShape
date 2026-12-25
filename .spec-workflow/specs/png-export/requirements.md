# Requirements Document

## Introduction

To share a drawing online, users need a picture file. PressToShape only exports SVG, which many sites do not accept. This spec adds export of the artboard as a PNG.

## Alignment with Product Vision

product.md (decided 2026-12-25): PNG is for sharing finished work; the app exports the artboard as a PNG picture.

## Requirements

### R1: The picture

**User Story:** As a user, I want a PNG that looks like my drawing, so that others see what I made.

#### Acceptance Criteria

1. The picture SHALL show exactly the artboard. Whatever sticks out of it SHALL be cut off.
2. It SHALL look as the canvas does: fills, gradients, strokes, opacity, text, groups, live shapes, generators, mirrors and masks.
3. Hidden objects and layers SHALL be left out. Locked ones SHALL be included.
4. It SHALL contain nothing of the editor: no selection, handles, grid, guides, rulers or dimming of an entered group.
5. The zoom, the scroll position, the theme and the screen's scaling SHALL not change the result.
6. Generators, mirrors and live shapes SHALL be complete, also if the canvas is still computing them or shows only a part.
7. The background SHALL be white, or transparent if the user chooses so.

### R2: The export dialog

**User Story:** As a user, I want to choose the picture's size and background, so that it fits where I post it.

#### Acceptance Criteria

1. Before the file is chosen, a dialog SHALL ask for width and height in pixels and offer a "Transparent background" checkbox.
2. Width and height SHALL keep the artboard's proportions: changing one SHALL set the other, rounded to whole pixels, at least 1.
3. Buttons "1x", "2x" and "4x" SHALL set the size to that multiple of the artboard's size.
4. No side SHALL be larger than 8192 pixels. A larger value SHALL be brought down to fit, keeping the proportions. A button whose size would be larger SHALL be disabled.
5. The first time, the dialog SHALL offer 1x (or the largest size that fits) with a white background.
6. It SHALL remember the last used size, as a multiple of the artboard size, and the background choice, also after a restart. Only an export with the dialog confirmed changes them.
7. Cancelling the dialog or the file selection SHALL write nothing.

### R3: Reaching it

#### Acceptance Criteria

1. Desktop: File SHALL have "Export as PNG…" with `Ctrl+E`, above "Export as SVG…".
2. Desktop: the toolbar's Export button SHALL open a list with "PNG…" and "SVG…".
3. Tablet: the overflow menu SHALL have "Export as PNG…", and the dialog SHALL be usable by touch.
4. The suggested file name SHALL be the document's name with `.png`.
5. Exporting SHALL not change the document, its file or its unsaved state.

### R4: Failures

#### Acceptance Criteria

1. IF the picture cannot be made or written (no space, no permission, not enough memory) THEN a message SHALL say that the export failed, and the app SHALL keep running.

## Non-Goals

- Exporting only the selection.
- Other picture formats (JPEG, WebP), PDF.
- Copying the picture to the clipboard, or a share button on the tablet.
- A background color of the user's choice.
- A preview in the dialog.

## Non-Functional Requirements

### Code Architecture and Modularity
- No new packages.

### Performance
- A drawing of 1,000 shapes at 2000 x 2000 pixels SHALL export within 5 seconds on the desktop.

### Reliability
- A failed export SHALL not leave a partly written file in place of an existing one.

### Usability
- New texts are translated into German. The shortcuts page, the manual and its screenshots are updated.
