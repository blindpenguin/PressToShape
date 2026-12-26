# Requirements Document

## Introduction

Today a palette lives only in its drawing. This spec adds **stored palettes** that are available in every drawing, a
built-in **default palette**, a **Palettes** page in the settings to manage them, and shows the drawing's swatches in the
color picker. It applies to desktop and tablet.

Terms: the **drawing palette** is the swatch list saved in a project file (existing). A **stored palette** is a named
palette kept by the app on the device.

## Alignment with Product Vision

Supports MVP feature 3 (fill, stroke) and "approachable first": hobbyists start with usable colors and reuse their own.
No network access is added.

## Requirements

### R1: Built-in default palette

**User Story:** As a user, I want good colors from the start, so that I can draw without setting up a palette.

1. The system SHALL provide a built-in stored palette of 32 colors made for this app: greys, and light and dark shades of the main hues.
2. The built-in palette SHALL NOT be renamed, edited or deleted, but SHALL be duplicable.
3. Until the user picks another, the built-in palette SHALL be the default palette.

### R2: Default palette of new drawings

**User Story:** As a user, I want new drawings to start with my chosen palette.

1. WHEN a new drawing is created THEN its drawing palette SHALL be a copy of the default palette.
2. WHEN a file is opened THEN its drawing palette SHALL be exactly what the file holds, also when empty.
3. Changing or deleting a stored palette SHALL NOT change any drawing.
4. IF the default palette is deleted THEN the built-in palette SHALL become the default.

### R3: Load a stored palette into a drawing

**User Story:** As a user, I want to choose a stored palette while drawing.

1. The **Palette options** menu SHALL have a **Load palette** submenu listing the stored palettes by name.
2. WHEN I choose one AND the drawing palette is empty THEN its colors SHALL be copied into the drawing palette.
3. WHEN I choose one AND the drawing palette has swatches THEN the system SHALL ask Add, Replace or Cancel, with the same behavior as palette import.
4. One load SHALL be one undo step.

### R4: Save the drawing palette

**User Story:** As a user, I want to keep a drawing's colors for other drawings.

1. The menu SHALL have **Save palette…**, which asks for a name and stores all swatches under it.
2. IF the drawing palette is empty THEN the command SHALL be disabled.
3. IF the name is empty THEN the system SHALL NOT allow saving.
4. **Import palette…** in the menu SHALL keep filling only the drawing and SHALL NOT store anything.

### R5: Name clashes

**User Story:** As a user, I want to decide what happens to a palette with the same name.

1. WHEN a palette is saved or imported under a name that is already stored THEN the system SHALL ask Replace, Keep both or Cancel.
2. **Keep both** SHALL add the first free number to the name (for example `Autumn 2`).
3. IF the name is that of the built-in palette THEN only Keep both and Cancel SHALL be offered.
4. WHEN a palette is renamed to a name that is already stored THEN the system SHALL refuse and say so.

### R6: Palettes settings page

**User Story:** As a user, I want to manage my stored palettes in one place.

1. The settings SHALL have a **Palettes** page listing the stored palettes with their colors.
2. I SHALL be able to **import** a GPL or HEX file as a stored palette, named after the GPL name, else the file name. The limits and error messages of palette import apply.
3. I SHALL be able to **delete**, **rename** and **duplicate** palettes (delete and rename not for the built-in one).
4. I SHALL be able to **add**, **change** and **remove** single colors of a stored palette, not of the built-in one. No color appears twice in a palette.
5. I SHALL be able to **pick the default** palette.
6. Changes on the page SHALL take effect or be discarded with the settings' OK and Cancel, like other settings.

### R7: Swatches in the color picker

**User Story:** As a user, I want my palette where I choose colors.

1. The picker's swatch tab SHALL show the drawing palette in place of the fixed Windows color grid.
2. WHEN I click a swatch there THEN its color SHALL be applied to the field the picker edits.
3. IF the drawing palette is empty THEN the tab SHALL say that there are no swatches.
4. This SHALL be the same from the tool column, the Properties panel and the tablet.

### R8: Keeping stored palettes

**User Story:** As a user, I want my stored palettes to survive restarts and updates.

1. Stored palettes and the default choice SHALL be kept on the device across restarts.
2. IF the stored data is damaged THEN the app SHALL start, offer the built-in palette, and SHALL NOT overwrite the damaged data before the user changes the palettes.
3. IF saving fails THEN the system SHALL tell the user.

## Non-goals

- Downloading palettes, for example from Lospec, and plugins.
- Syncing palettes between devices.
- Creating an empty palette in the settings, reordering colors, and exporting from the settings page.
- Changes to the palette file formats or the project file format.

## Non-Functional Requirements

- **Architecture**: palette logic is testable without a UI; file formats reuse the existing palette reader and writer.
- **Usability**: translated to German; touch-sized targets on the tablet; accessible names on swatches and buttons.
- **Security**: stored data and imported files are treated as untrusted input.
