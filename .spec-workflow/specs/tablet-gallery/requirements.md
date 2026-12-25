# Requirements Document

## Introduction

On the tablet, the app gets a **gallery** of the user's drawings. It replaces the New document dialog at start and the recovery dialog. The drawings live inside the app and save themselves. When Android ends the app in the background, the user is back in the same drawing on return.

The desktop is unchanged.

## Alignment with Product Vision

- Principle 1 (approachable first): pictures of your drawings instead of file dialogs.
- Principle 3 (touch and stylus are first-class): the start screen works like other tablet drawing apps.
- Principle 5 (safe, no lost work): there is no unsaved state to lose.

This changes approved specs **for the tablet only**: `start-dialog` (no dialog at start, no Open file or recent files), `autosave-recovery` (no recovery dialog, no autosave switch), `tablet-actions-panel` (contents of the File tab) and `tablet-gui-shell` (what Back does last).

## Decisions Taken (confirmed with the owner)

- Drawings are stored inside the app. Uninstalling the app deletes them.
- Drawings save automatically.
- After Android ended the app, the drawing opens again. Otherwise the start shows the gallery.
- A gallery button and Android Back lead from a drawing to the gallery.
- Outside `.p2s` files are imported as copies.
- Tablet only.

## Requirements

All requirements apply to the tablet layout.

### R1: The gallery

**User Story:** As a user, I want to see my drawings when I open the app, so that I can pick one up by its picture.

1. WHEN the app starts AND R6 does not apply THEN the app SHALL show the gallery.
2. The gallery SHALL show every drawing as a tile with a thumbnail, its name and the date of the last change, the last changed first.
3. WHEN there are more tiles than fit THEN the gallery SHALL scroll, with New and Import staying reachable.
4. WHEN there is no drawing THEN the gallery SHALL say so and offer New and Import.
5. WHEN the user taps a tile THEN the app SHALL open that drawing, fitted to the window, with empty selection and fresh undo history.
6. WHEN the user presses Back in the gallery, and no dialog or menu is open THEN the app SHALL leave.

### R2: New drawings

**User Story:** As a user, I want the size dialog only when I ask for a new drawing.

1. WHEN the user chooses New (gallery or actions panel) THEN the app SHALL show the New document dialog with the sizes, custom size and orientation, without "Open file…" and recent files.
2. WHEN the user cancels the dialog THEN the app SHALL return to where New was chosen.
3. WHEN the user confirms THEN a new drawing SHALL open with a name "Untitled", "Untitled 2", and so on.
4. A new drawing SHALL appear in the gallery from its first change. IF it is left without any change THEN no drawing SHALL be kept.

### R3: Automatic saving

**User Story:** As a user, I never want to think about saving.

1. WHEN 10 s pass without a further change THEN the app SHALL save the drawing.
2. WHILE changes keep coming THEN the app SHALL save no later than 30 s after the oldest unsaved change.
3. WHEN the app goes to the background OR the user leaves the drawing THEN the app SHALL save at once.
4. Saving SHALL include text being typed, and SHALL NOT end the text edit or change the undo history.
5. The tablet SHALL NOT show an unsaved mark, ask "Save or Don't save", or offer Save.
6. IF saving fails THEN the app SHALL show a translated error, at most once per drawing opened, keep the last saved version intact and keep trying.
7. IF saving fails WHEN the user leaves the drawing THEN the app SHALL stay in the drawing and ask whether to leave and lose the unsaved changes.

### R4: Leaving a drawing

**User Story:** As a user, I want to get back to my other drawings easily.

1. The top bar SHALL have a gallery button at its left, with an accessible name.
2. WHEN the user taps it THEN the app SHALL save and show the gallery, with this drawing's tile up to date.
3. WHEN the user presses Back in a drawing AND nothing is open over it (dialog, panel, flyout, menu) THEN the app SHALL do the same as in R4.2.

### R5: Actions on a drawing

**User Story:** As a user, I want to tidy up and reuse my drawings.

1. Each tile SHALL have a menu (a "⋮" button, also opened by a long press) with Rename, Duplicate, Save a Copy and Delete.
2. Rename SHALL accept a name that is not empty. Names SHALL be unique: a clashing name gets the next free number ("Logo 2"). This applies to Rename, Duplicate and Import.
3. Duplicate SHALL add a copy of the drawing as the newest tile.
4. Save a Copy SHALL write a `.p2s` file to a place picked by the user. The gallery drawing SHALL stay unchanged and unconnected to that file.
5. Delete SHALL ask for confirmation, then remove the drawing for good.

### R6: Returning after Android ended the app

**User Story:** As a user, I want to find my drawing as I left it, even if Android closed the app meanwhile.

1. WHEN Android ended the app while a drawing was open AND the user returns to it THEN the app SHALL open that drawing again without a dialog, with the same zoom and position.
2. WHEN the user had left to the gallery, or swiped the app away from the recent apps THEN the start SHALL show the gallery.
3. IF the last attempt to reopen did not get through, or the drawing cannot be read THEN the app SHALL show the gallery.
4. Undo history, selection and the active tool need not be restored.

### R7: Import

**User Story:** As a user, I want to bring in drawings from elsewhere, for example from the desktop.

1. The gallery SHALL have an Import button that picks a `.p2s` file.
2. Import SHALL add a copy to the gallery, named after the file. The picked file SHALL never be written.
3. IF the file is damaged, too large, invalid or from a newer version THEN the app SHALL show a translated error and add nothing.

### R8: Changes to the editor

1. The File tab of the actions panel SHALL offer New, Save a Copy, Export and Document Settings, plus Preferences and Language as today. Save, Save As and Open SHALL be gone.
2. The top bar SHALL show the drawing's name.
3. The tablet settings SHALL NOT have the autosave switch.

### R9: Existing and damaged data

1. WHEN the new version starts AND recovery copies exist THEN each readable copy SHALL become a gallery drawing, named after its file or "Untitled", without a dialog.
2. A recovery copy SHALL only be removed once its drawing is stored.
3. IF a stored drawing or an old copy cannot be read THEN the gallery SHALL show it as unreadable, offering Delete only, and the app SHALL NOT crash.

## Non-Goals

- A gallery on the desktop.
- Folders, search, sorting choices, multi-selection.
- A trash, versions, or undo history that survives closing a drawing.
- Android's share sheet, and opening `.p2s` files from a file manager.
- SVG import.
- Cloud, sync or backup.

## Non-Functional Requirements

### Code Architecture and Modularity
- Gallery storage, naming, saving and restore logic SHALL be testable without a UI, a real clock or a real file system.
- Dependency direction stays `Desktop/Android -> App -> Core`. No new packages without approval.

### Performance
- The gallery SHALL appear without reading every drawing in full, and SHALL stay responsive with 200 drawings.

### Security
- Stored and imported files are read as untrusted input, with the existing limits.

### Reliability
- A save that is interrupted SHALL leave the previous version of the drawing intact.

### Usability
- All texts are translated (English, German). Touch targets are at least 48 × 48 dp. Sizes and colors come from the theme.
