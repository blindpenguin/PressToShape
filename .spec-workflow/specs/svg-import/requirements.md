# Requirements Document: SVG import

## Introduction

PressToShape exports SVG but cannot read it. This feature brings SVG files and SVG text into drawings as editable
objects, so that work from other apps and icon sets can be used, on desktop and tablet.

## Alignment with Product Vision

`product.md` lists SVG import after the MVP and names SVG as the interchange format (principle 6). Principle 5
("no lost work") is why the source file is never overwritten.

## Requirements

### R1: Open an SVG as a new drawing

**User Story:** As a hobbyist, I want to open an SVG file, so that I can go on working on it.

#### Acceptance Criteria

1. WHEN an `.svg` or `.svgz` file is opened with Open (desktop), from the command line (Linux, Windows), with Import in
   the gallery or with "Open with" (tablet) THEN the system SHALL make a new drawing from it.
2. THE artboard SHALL have the file's page size in pixels, taken from its width, height and viewBox at 96 px per inch.
3. IF the file gives no page size THEN the artboard SHALL be the box around all of its content.
4. THE system SHALL turn layers marked as Inkscape layers into layers, and put everything else into one layer.
5. THE system SHALL NOT write to the SVG file. Save SHALL ask for a `.p2s` file on desktop; on the tablet the drawing
   is kept in the gallery.

### R2: Import into the open drawing

**User Story:** As a user, I want to add an SVG to my drawing, so that I can reuse parts made elsewhere.

#### Acceptance Criteria

1. WHEN an SVG file is chosen with Import inside a drawing THEN the system SHALL add the file's layers as new layers
   above the active one, at the file's coordinates.
2. WHEN an SVG file is dropped on the desktop canvas THEN the system SHALL do the same as Import.
3. THE artboard size SHALL NOT change.
4. THE whole import SHALL be one undo step.

### R3: Paste SVG text

**User Story:** As a user, I want to paste SVG markup, so that I can take shapes from an editor or a web page.

#### Acceptance Criteria

1. WHEN Paste is used and the clipboard holds SVG markup THEN the system SHALL add its objects to the active layer,
   centered in the view and selected, as one undo step.
2. IF the clipboard text is not an SVG document THEN Paste SHALL behave as it does now.

### R4: What is read

**User Story:** As a user, I want an imported file to look like the original and stay editable.

#### Acceptance Criteria

1. THE system SHALL read rectangles (with rounded corners), circles, ellipses, lines, polylines, polygons, paths and
   groups, with their transforms, and `use` of elements in the same file.
2. THE system SHALL read fill, stroke, stroke width, cap, join, dashes, opacity and linear and radial gradients,
   given as attributes, `style` attributes or `<style>` rules.
3. THE system SHALL read text as editable text and embedded pictures as pictures.
4. IF one text mixes styles THEN it SHALL become one text object in the first style.
5. THE system SHALL read clip paths and masks as masks.
6. Hidden objects and layers SHALL be imported as hidden.
7. IF a rectangle, ellipse, text or picture is slanted THEN the slant SHALL be dropped. Paths, lines and polygons
   SHALL keep their exact outline.
8. WHEN a drawing is exported as SVG by PressToShape and imported again THEN it SHALL look the same. Live shapes,
   generators and mirrors come back as the plain shapes the export holds.

### R5: What cannot be read

**User Story:** As a user, I want to know what was lost, so that I am not surprised later.

#### Acceptance Criteria

1. IF the file uses something the system cannot show or keep as it is (for example filters, patterns, markers, mixed
   text styles, a dropped slant) THEN the system SHALL import the rest and then show one message that names each type
   of thing left out or changed.
2. IF nothing was left out or changed THEN no message SHALL be shown.
3. IF a picture is linked instead of contained THEN it SHALL be left out and the message SHALL name it.
4. IF the file is not readable SVG THEN nothing SHALL change and a message SHALL say why.
5. IF the file is over a size, object or node limit THEN nothing SHALL be imported and a message SHALL say which.

### R6: "Open with" on Linux

**User Story:** As a Linux user, I want PressToShape to be offered for SVG files.

#### Acceptance Criteria

1. THE Preferences SHALL have a switch for SVG files, separate from the one for `.p2s`, off by default.
2. WHEN it is turned on THEN the desktop SHALL offer PressToShape to open `.svg` and `.svgz` files without becoming
   their default app.
3. WHEN it is turned off THEN that offer SHALL be removed. The `.p2s` setup SHALL not change either way.

## Non-Goals

- Saving back into an SVG file.
- Reading picture files that an SVG links to, or anything from the network.
- Filters, patterns, markers, mesh gradients, animation and scripts (they are reported, R5.1).
- Bringing live shapes, generators or mirrors of an export back as editable ones.
- File association for SVG on Windows.

## Non-Functional Requirements

### Code Architecture and Modularity
- Reading SVG is in `PressToShape.Core`, without UI, next to the SVG export.

### Performance
- Reading a large file does not block the UI.

### Security
- Reading a file SHALL NOT run scripts, open other files or use the network, whatever the file says.
- Hostile files (very deep nesting, self-referencing `use`, huge compressed content) end with a message, not a crash.

### Reliability
- A failed or refused import leaves the open drawing as it was.

### Usability
- All new texts are translated (English, German). The user manual describes the desktop behavior.
