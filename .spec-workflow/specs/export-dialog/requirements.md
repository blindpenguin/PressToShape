# Requirements Document

## Introduction

Export grows from two menu entries to one "Export…" dialog that offers PNG, JPEG, WebP, SVG and PDF with a preview. It builds on the spec `png-export` and replaces its R2 and R3; R1 (what the picture shows) and R4 (failures) stay and apply to every format.

## Alignment with Product Vision

product.md (decided 2026-12-25): the artboard can be exported as PNG, JPEG, WebP, SVG or PDF.

## Requirements

### R1: One place to export

**User Story:** As a user, I want one Export command, so that I find every format in one place.

#### Acceptance Criteria

1. Desktop: File SHALL have "Export…" with `Ctrl+E`. "Export as PNG…", "Export as SVG…" and `Ctrl+Shift+E` SHALL be gone.
2. The toolbar's Export button SHALL open the same dialog.
3. Tablet: the overflow menu SHALL have "Export…" in place of the two entries, and the dialog SHALL be usable by touch.
4. The dialog SHALL offer PNG, JPEG, WebP, SVG and PDF and end with Export or Cancel.
5. Export SHALL ask for a file with the document's name and the format's ending (`.png`, `.jpg`, `.webp`, `.svg`, `.pdf`).
6. Cancelling the dialog or the file selection SHALL write nothing. Exporting SHALL not change the document, its file or its unsaved state.

### R2: Options

**User Story:** As a user, I want to set what matters for the chosen format.

#### Acceptance Criteria

1. The dialog SHALL show only the options of the chosen format:

| Format | Size | Transparent background | Quality |
|---|---|---|---|
| PNG | yes | yes | no |
| JPEG | yes | no, always white | yes |
| WebP | yes | yes | yes |
| SVG | no | yes | no |
| PDF | no | yes | no |

2. Size SHALL work as today: width and height in proportion, 1x, 2x and 4x, at most 8192 pixels a side.
3. "Transparent background" SHALL be off by default. When off, the file SHALL have a white background, also SVG and PDF.
4. Quality SHALL be a slider from 1 to 100, 90 by default.
5. The dialog SHALL remember the format, size factor, background and quality, also after a restart. Only Export changes them.

### R3: Preview

**User Story:** As a user, I want to see the result before I save it.

#### Acceptance Criteria

1. The dialog SHALL show the artboard fitted into a preview area, with a checkerboard where it is transparent.
2. For JPEG and WebP the preview SHALL show the effect of the chosen quality.
3. It SHALL show the size of the file that would be written.
4. Preview and file size SHALL follow each change of an option shortly after the user stops changing it, and the dialog SHALL stay usable meanwhile.
5. WHILE a new preview is being made THEN the dialog SHALL say so instead of showing an outdated file size.
6. IF the preview cannot be made THEN the dialog SHALL say so, and Export SHALL still be possible.

### R4: The formats

#### Acceptance Criteria

1. PNG, JPEG and WebP SHALL be pictures of the chosen pixel size.
2. SVG SHALL be written as today, plus the white background if chosen.
3. PDF SHALL be one page as large as the artboard (96 units per inch). Shapes and text SHALL stay sharp at any zoom, except where an effect can only be stored as a picture, such as a mask group, which is stored at 300 dpi.
4. Every format SHALL show what the canvas shows within the artboard, as defined in `png-export` R1. For SVG this is as far as SVG can express it, as today.

### R5: Failures

#### Acceptance Criteria

1. IF the file cannot be made or written THEN a message SHALL say that the export failed, the app SHALL keep running, and an existing file SHALL not be left partly written.

## Non-Goals

- AI, EPS, TIFF, GIF and other formats.
- Paper sizes, margins or several pages for PDF.
- Exporting only the selection, the clipboard or a share button.
- A background color of the user's choice.
- Zooming or panning in the preview.

## Non-Functional Requirements

### Code Architecture and Modularity
- No new packages in the shipped app. The App project may reference Avalonia.Skia, which the desktop and Android apps already ship (decided 2026-12-25).

### Performance
- For a drawing of 1,000 shapes at 2000 x 2000 pixels, a new preview SHALL appear within 2 seconds on the desktop.

### Usability
- New texts are translated into German. The shortcuts page, the manual and its screenshots are updated.
