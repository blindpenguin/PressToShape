# Requirements Document

## Introduction

A `.p2s` file is one JSON text. Since image import it also holds the pictures, as base64: they are about a third bigger than they need to be, count against the 64 MB limit, and are converted to text on every save. This spec turns `.p2s` into a ZIP container that holds the drawing as JSON and each picture as an ordinary picture file.

## Alignment with Product Vision

"Non-destructive and safe" and "interactive feel" of product.md: smaller files, faster saves, and no lost drawings on the way.

## Requirements

### R1: The container
**User Story:** As a user, I want a drawing with pictures to stay one file without wasting space.

1. WHEN the system writes a `.p2s` file THEN it SHALL write a ZIP container, with or without pictures. This covers Save, Save As, Save a Copy, the tablet library and recovery copies.
2. The container SHALL hold the drawing as JSON and each picture as its own PNG, JPEG or WebP file, with exactly the picture's bytes.
3. A picture used several times SHALL be stored once.
4. A file SHALL still end in `.p2s`.
5. Opening a saved file SHALL give the same drawing that was saved.

### R2: Older files
1. A plain JSON drawing without pictures (format versions 1 and 2) SHALL open as before, everywhere a drawing can be opened or imported, including the tablet library and recovery copies.
2. WHEN such a drawing is next saved THEN it SHALL be written as a container. Opening alone SHALL NOT rewrite a file.
3. A plain JSON drawing with pictures (format version 3) SHALL NOT open. The system SHALL say that this format is no longer supported, and SHALL leave the file unchanged.

### R3: Limits and damaged files
1. A `.p2s` file SHALL be at most 64 MB, as today. IF adding a picture or saving would exceed this THEN the system SHALL behave as today.
2. The unpacked content SHALL also be limited, and the limit SHALL be checked while unpacking, so that a small crafted file cannot exhaust the memory.
3. IF a file is damaged, is some other ZIP, or misses its drawing THEN the system SHALL report that it cannot be read and SHALL NOT crash.
4. IF a picture inside an otherwise readable drawing is missing or damaged THEN the system SHALL behave as today for a damaged picture in a drawing.
5. Entry names in a file SHALL never decide where anything is written on the device.
6. A file of a newer format version SHALL be reported as such, as today.

## Non-Goals

- Keeping the tablet's pictures as separate files so that autosave skips them. The save time is measured here; this is decided afterwards.
- A higher size limit.
- A thumbnail or preview inside the file, for example for file managers.
- Older app versions opening new files. They report them as not being a drawing.
- Changes to export formats, including SVG.

## Non-Functional Requirements

### Code Architecture and Modularity
- The format stays in the UI-independent core. No new package.

### Performance
- Saving the four-photo test drawing (four 4096 x 3072 pictures) on the tablet SHALL not be slower than today (about 0.7 s), and the time SHALL be recorded.
- A drawing without pictures SHALL save and open without a noticeable difference.

### Security
- File content is untrusted: sizes and counts are checked before memory is taken for them.

### Reliability
- A failed save SHALL leave the previous file as today.

### Usability
- New messages in English and German. The manual describes what a `.p2s` file is, without describing its insides beyond that it is a ZIP file.
