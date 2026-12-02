# Requirements Document

## Introduction
Add a "New document" dialog. It is shown when the app starts and whenever the user chooses New. The user can create a document of a predefined size, create one of a custom size, open a file, or reopen a recent file. Today the app starts with a blank 1200 x 800 document and New creates the same one.

## Alignment with Product Vision
`product.md` principle 1 (approachable first): a start screen with familiar paper and screen sizes lets hobbyists begin without knowing the artboard settings. Principle 2 and 3: desktop and tablet share the logic, the tablet shows the dialog in the in-layout dialog host with touch sizes. Principle 5 (safe): unsaved changes are still asked about before New replaces the document.

## Decisions Taken (confirmed with the owner)
- **Entry points:** at start-up and for every New command (menu, Ctrl+N, toolbar, tablet overflow menu).
- **Closing without a choice:** a blank document of the default size (1200 x 800 px) is created, so the editor is never empty. When New is chosen from a running editor, closing the dialog changes nothing.
- **Presets shown as lists (changed 2026-12-02):** presets are rows in a list, not buttons. A tab selector chooses the category (Paper, Screen, Square, Device) and only that list is shown. The dialog starts on Paper. Switching category keeps the selection and the fields. A double-click or double-tap on a row creates the document.
- **Presets (px at 96 dpi, portrait where a paper size):** Paper (ISO sizes in mm converted at 96 dpi and rounded; extended 2026-12-02, in this order): A0 3179 x 4494, A1 2245 x 3179, A2 1587 x 2245, A3 1123 x 1587, A4 794 x 1123, A5 559 x 794, A6 397 x 559, A7 280 x 397, A8 197 x 280, B4 945 x 1334, B5 665 x 945, B6 472 x 665, DL 416 x 831, C5 612 x 866, C6 431 x 612, SRA3 1209 x 1701, Letter 816 x 1056 (one scrollable list; Folio was left out because it has no single standard size). Screen: HD 1280 x 720, Full HD 1920 x 1080, 4K 3840 x 2160. Square: 1024 x 1024, 512 x 512, 64 x 64. Device: Phone 1080 x 1920, Tablet 2560 x 1600.
- **Custom size:** width and height, with the units px, mm and in.
- **Orientation:** a portrait / landscape toggle swaps width and height.
- **Limits:** 1 to 16384 px (after conversion to px).
- **Recent files:** the last 10. On desktop they are stored in the settings file. On Android they are kept in memory only while the app runs (picker file references do not survive a restart), so the list is empty after a restart. Persistent Android recent files are noted in `docs/feature-gap.md` as later work (revised 2026-12-02 after the owner's decision).
- **Open:** an "Open file…" button that uses the normal file picker.
- **Not included:** a "show at start" switch, a document name or background color field.

## Requirements

### R1: Show the dialog at start and for New

**User Story:** As a user, I want to choose what to work on when I start or press New, so that I do not begin with a size I did not pick.

#### Acceptance Criteria

1. WHEN the app starts THEN the system SHALL show the new document dialog before the user can edit.
2. WHEN the user chooses New (menu, Ctrl+N, toolbar or tablet overflow menu) AND the current document has no unsaved changes THEN the system SHALL show the dialog.
3. WHEN the user chooses New AND the current document has unsaved changes THEN the system SHALL ask the existing unsaved-changes question first AND SHALL show the dialog only if the user continues.
4. WHEN the dialog is shown while the editor already has a document AND the user cancels it THEN the current document SHALL stay unchanged.
5. WHEN the layout is desktop THEN the dialog SHALL be a modal window owned by the main window. WHEN the layout is tablet THEN it SHALL be shown in the in-layout dialog host.
6. WHILE the dialog is open THEN choosing New again SHALL NOT open a second one.

### R2: Predefined sizes

**User Story:** As a user, I want common sizes to pick from, so that I can start quickly.

#### Acceptance Criteria

1. The dialog SHALL have a category selector (tabs) with the categories Paper, Screen, Square and Device AND SHALL show only the list of the selected category, so that the user is not shown all presets at once.
2. WHEN the dialog opens THEN the category "Paper" SHALL be selected.
3. Each list SHALL show its presets as rows with the name and the size.
4. WHEN the user selects a category THEN the list of that category SHALL replace the list that was shown AND the preset selection and the size fields SHALL stay unchanged.
5. WHEN the user selects the category of the selected preset THEN that row SHALL be shown as selected.
6. WHEN the user selects a preset row (single click or tap) THEN the width and height fields SHALL show its size.
7. WHEN the user confirms with a preset selected THEN the system SHALL create an empty document whose artboard has exactly the preset size in px.
8. WHEN the user double-clicks or double-taps a preset row THEN the system SHALL select it AND create the document like confirming.
9. WHEN the dialog opens THEN no preset SHALL be selected AND the confirm button SHALL be disabled until a preset is selected or a valid custom size is entered.
10. WHEN a category has more rows than fit in the list THEN the list SHALL scroll AND the category selector SHALL stay visible.

### R3: Custom size, units and orientation

**User Story:** As a user, I want to enter my own size, so that I can create a document of any dimensions.

#### Acceptance Criteria

1. The dialog SHALL have a width field, a height field and a unit choice (px, mm, in).
2. WHEN the user edits the width or height THEN the preset selection SHALL be cleared.
3. WHEN the user changes the unit THEN the entered values SHALL be converted to the new unit (96 px = 1 in = 25.4 mm) AND the size SHALL stay the same.
4. WHEN the user confirms THEN the artboard SHALL be the entered size converted to px.
5. WHEN the user toggles portrait / landscape THEN width and height SHALL be swapped AND the toggle SHALL show the current orientation (landscape when width is greater than height, portrait when smaller; neither is marked when equal).
6. IF a value is not a number, or the size in px is below 1 or above 16384, THEN the field SHALL show an error AND the confirm button SHALL be disabled.
7. Numbers SHALL be parsed and shown with the localizer culture.

### R4: Open a file from the dialog

**User Story:** As a user, I want to open an existing document from the start screen, so that I can continue my work.

#### Acceptance Criteria

1. The dialog SHALL have an "Open file…" button.
2. WHEN the user chooses it THEN the system SHALL show the normal file picker.
3. WHEN the user picks a readable document THEN the system SHALL close the dialog AND load the document.
4. WHEN the user cancels the picker THEN the dialog SHALL stay open.
5. IF the file cannot be read THEN the system SHALL show the existing load error message AND the dialog SHALL stay open.

### R5: Recent files

**User Story:** As a user, I want a list of my recent documents, so that I can reopen them in one click.

#### Acceptance Criteria

1. The dialog SHALL list the recent files, most recent first, each with its file name.
2. WHEN a document is opened or saved successfully THEN the system SHALL move its file to the top of the list AND keep at most 10 entries AND (on desktop) save the list in the settings file.
3. WHEN the user chooses an entry THEN the system SHALL load that file like R4.3.
4. IF an entry cannot be opened (file missing, access lost, unreadable) THEN the system SHALL show the load error message AND remove the entry AND keep the dialog open.
5. WHEN there are no recent files THEN the dialog SHALL show an empty-state text instead of the list.
6. WHEN the layout is Android THEN the list SHALL contain the files opened or saved since the app started AND SHALL NOT be written to the settings file AND SHALL be empty after a restart.
7. The "later work" for persistent Android recent files SHALL be recorded in `docs/feature-gap.md`.

### R6: Close without a choice

**User Story:** As a user, I want the app to open an editor even when I close the start dialog, so that I am never left with an empty window.

#### Acceptance Criteria

1. WHEN the dialog was shown at start AND the user closes it (Esc, close button, Android back) THEN the system SHALL create a blank document of 1200 x 800 px.
2. WHEN the dialog was shown by the New command AND the user closes it THEN the current document SHALL stay unchanged (R1.4).

### R7: Localization and accessibility

**User Story:** As a German or English user, I want the dialog in my language and operable by keyboard and touch.

#### Acceptance Criteria

1. All texts, tooltips and accessible names SHALL be translated (English and German), and preset names SHALL be translated while their sizes are plain numbers.
2. The dialog SHALL be operable by keyboard (Tab order, Enter confirms when enabled, Esc closes).
3. WHEN the layout is tablet THEN preset rows, buttons and fields SHALL have touch size AND the dialog SHALL fit a landscape tablet screen with the on-screen keyboard open.

## Non-Goals
- A "show at start" switch, document name, background color, or a template gallery.
- Units other than px, mm and in, or a configurable dpi.
- Thumbnails of recent files.
- Pinning or clearing the recent list (beyond removing unreadable entries).
- Changing the size of an existing document (a separate feature).

## Non-Functional Requirements

### Code Architecture and Modularity
- The preset table, unit conversion, validation and the recent-files list are plain logic in `Workspace/` or Core, testable without a UI. The view model extends `LocalizedViewModel`. The dialog follows the existing settings dialog pattern (window on desktop, overlay on tablet behind an interface).
- No new NuGet packages.

### Performance
- The dialog opens without a noticeable delay. Recent files are not read to build the list, only their names are shown.

### Security
- The settings file stores only file locations (desktop). Nothing about Android recent files is written to disk.

### Reliability
- A missing or corrupt recent-files entry in the settings file is ignored and does not stop the app from starting.

### Usability
- Presets are shown with their size so the user need not guess. The confirm button is disabled, never silently correcting a value.
