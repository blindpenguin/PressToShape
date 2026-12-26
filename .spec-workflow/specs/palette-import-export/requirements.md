# Requirements Document

## Introduction

Import a color palette from a file into the drawing's swatches, and export the swatches to a file. This lets a user bring in palettes downloaded from sites such as Lospec and share palettes with programs such as GIMP, Inkscape and Krita.

This is a normal built-in feature. Plugins are a later topic.

## Alignment with Product Vision

Supports MVP feature 3 (appearance) and the principle "Open formats". It builds on the document palette of the `colors-and-palette` spec. No network access is added: the user downloads palette files themselves.

## Terms

- **Palette**: the swatches saved with the drawing.
- **GPL**: the GIMP palette text format (`.gpl`): a `GIMP Palette` first line, optional `Name:`, `Columns:` and `#` comment lines, then one `R G B [name]` line per color.
- **HEX**: a text file (`.hex`) with one color per line as `RRGGBB` or `RRGGBBAA`.

## Requirements

### R1: Palette commands

**User Story:** As a user, I want import and export next to the palette, so that I find them where I work with swatches.

#### Acceptance Criteria

1. WHEN the Palette row of the Appearance section is shown THEN the system SHALL offer a menu button there with "Import palette…" and "Export palette…".
2. The system SHALL offer both commands in the desktop layout and in the tablet layout.
3. IF the palette is empty THEN the system SHALL disable "Export palette…".

### R2: Read a palette file

**User Story:** As a user, I want to open a GPL or HEX file, so that I can use a palette made elsewhere.

#### Acceptance Criteria

1. WHEN I choose "Import palette…" THEN the system SHALL show the system file dialog for `.gpl` and `.hex` files.
2. WHEN the file is GPL THEN the system SHALL read its colors in file order as opaque colors and SHALL ignore color names, the palette name, columns and comments.
3. WHEN the file is HEX THEN the system SHALL read 6 digits as an opaque color and 8 digits as a color with alpha, in upper or lower case, with or without a leading `#`.
4. The system SHALL ignore empty lines and SHALL accept both LF and CRLF line ends and a UTF-8 byte order mark.
5. IF a line is not valid THEN the system SHALL change nothing and show a message that names the line number.
6. IF the file has no colors, has more than 256 colors, or cannot be read THEN the system SHALL change nothing and show a message that says why.
7. WHEN a color appears more than once in the file THEN the system SHALL keep its first occurrence only, and the 256 limit SHALL count distinct colors.

### R3: Put the colors into the palette

**User Story:** As a user, I want to choose whether an import adds to my swatches or replaces them, so that I do not lose colors by accident.

#### Acceptance Criteria

1. IF the palette is empty THEN the system SHALL set it to the imported colors without asking.
2. IF the palette is not empty THEN the system SHALL ask: Add, Replace or Cancel.
3. WHEN I choose Add THEN the system SHALL append, in file order, the colors the palette does not have yet. The result MAY exceed 256 colors.
4. WHEN I choose Replace THEN the system SHALL make the imported colors the palette.
5. WHEN I choose Cancel THEN the system SHALL change nothing.
6. WHEN an import changes the palette THEN the system SHALL record exactly one undo step.
7. WHEN an import would not change the palette THEN the system SHALL record no undo step.

### R4: Export the palette

**User Story:** As a user, I want to save my swatches as a file, so that I can reuse them in other drawings and programs.

#### Acceptance Criteria

1. WHEN I choose "Export palette…" THEN the system SHALL show one save dialog with the file types GPL (default) and HEX, and SHALL write the format of the chosen type or extension.
2. The system SHALL suggest the drawing's name as the file name.
3. WHEN exporting GPL THEN the system SHALL write the colors in palette order without alpha, with the file name as the palette name.
4. WHEN exporting HEX THEN the system SHALL write one color per line in palette order, `RRGGBB` for opaque colors and `RRGGBBAA` for transparent ones.
5. IF writing fails THEN the system SHALL show a message and leave the drawing unchanged.
6. WHEN I export THEN the system SHALL NOT change the drawing or its unsaved state.

## Non-Goals

- Plugins.
- Downloading from Lospec or any other network access.
- Other formats (PAL, paint.net TXT, ASE, PNG).
- Color names, palette names inside the app, several palettes per drawing, or an app-wide palette.
- Reordering swatches or clearing the whole palette with one command.

## Non-Functional Requirements

### Code Architecture and Modularity
- Reading and writing the formats lives in Core, without Avalonia, and is unit tested.
- File picking and messages go through the existing service interfaces.

### Security
- Palette files are untrusted input: a file over 1 MB is refused without being parsed, and no file content can crash the app.

### Usability
- All new text is translated (English and German), and new controls have automation names.
- The user manual describes the two commands.

### Verification
- The tablet behavior, including both file dialogs, is checked on the real device.
