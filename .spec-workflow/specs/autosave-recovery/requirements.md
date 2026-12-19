# Requirements Document

## Introduction
Protect unsaved work against a crash, a power loss or Android ending the app. While a drawing has unsaved changes, the app keeps a private **recovery copy** of it. At the next start the app offers that copy. The user's own `.p2s` file is only written by Save.

## Alignment with Product Vision
`product.md` principle 5 is "non-destructive and safe: undo and redo everywhere, and no lost work". `tech.md` asks that no work is lost and that file contents are treated as untrusted. This changes the non-goals of the specs `save-load-and-svg-export` and `tablet-gui-shell`, which left autosave and restore out.

## Decisions Taken (confirmed with the owner)
- Autosave writes a recovery copy only, never the user's file.
- The app asks before restoring. The dialog forces a choice.
- One recovery copy per running instance; several waiting copies are shown as a list.
- A write 10 s after editing stops, at least every 30 s, and at once when the Android app goes to the background or the desktop system shuts down.
- An on/off switch in General settings, on by default. No interval setting.
- Only the drawing is restored, not undo history, selection or view.

## Requirements

### R1: Writing the recovery copy
**User Story:** As a user, I want my unsaved work copied automatically, so that I can get it back after a crash.

#### Acceptance Criteria
1. WHILE autosave is on and the document has unsaved changes, WHEN 10 s pass without a further change THEN the app SHALL write a recovery copy.
2. WHILE changes keep coming THEN the app SHALL write a recovery copy no later than 30 s after the oldest change that is not yet in it.
3. WHEN the Android app goes to the background, or the desktop system shuts down or logs off, AND there are changes that are not yet in the recovery copy THEN the app SHALL write it at once.
4. The recovery copy SHALL contain the artboard, layers and shapes, the path of the document's file (if it has one), and the time it was written.
5. WHILE the user is typing text on the canvas THEN the recovery copy SHALL include the text typed so far, without ending the text edit or adding a history step.
6. A drag in progress and a path still being drawn with the Pen SHALL NOT be included until they are finished.
7. WHEN the document has no unsaved changes THEN the app SHALL NOT write a recovery copy.
8. Writing a recovery copy SHALL NOT change the document, its file, its unsaved mark, the undo history or the recent files.

### R2: Removing the recovery copy
**User Story:** As a user, I want "Don't save" to mean discard, so that old drafts do not come back.

#### Acceptance Criteria
1. WHEN the document is saved successfully and has no further unsaved changes THEN the app SHALL delete this instance's recovery copy.
2. WHEN the user chooses "Don't save" before New, Open, Open Recent, Quit, closing the window or leaving with the Android Back button THEN the app SHALL delete this instance's recovery copy once the action goes ahead.
3. IF the user chooses Cancel, or the action fails and the drawing stays open, THEN the recovery copy SHALL stay.
4. WHEN the app ends without unsaved changes THEN no recovery copy of this instance SHALL remain.

### R3: Offering recovery at start
**User Story:** As a user, I want to be told at start that unsaved work exists, so that I can decide what to do with it.

#### Acceptance Criteria
1. WHEN the app starts AND recovery copies of instances that are no longer running exist THEN the app SHALL show a recovery dialog before the new document dialog, on desktop and tablet.
2. The app SHALL NOT offer the copy of an instance that is still running.
3. The dialog SHALL list every waiting copy with the file name (or "Untitled") and the date and time, newest first, formatted with the chosen language.
4. Each entry SHALL offer Restore and Discard. Discard SHALL delete that copy only.
5. The dialog SHALL NOT be closable while a readable copy is listed, other than by restoring one.
6. WHEN the user restores a copy THEN the dialog SHALL close, the other copies SHALL stay for the next start, and the new document dialog SHALL NOT be shown.
7. WHEN the user has discarded every entry THEN the dialog SHALL close and the start SHALL continue as usual.
8. WHEN the user presses the Android Back button in this dialog THEN the app SHALL leave and keep all copies.

### R4: The restored drawing
**User Story:** As a user, I want to continue where I was without harming my saved file.

#### Acceptance Criteria
1. WHEN a copy is restored THEN the drawing SHALL open marked as unsaved, fitted to the window, with empty selection and fresh undo history.
2. The restored work SHALL stay recoverable until it is saved or discarded, also if the app crashes again right after restoring.
3. IF the copy names a file THEN that file SHALL be the document's file and Save SHALL write to it.
4. IF that file has changed since the recovery copy was written THEN the first Save SHALL ask: Overwrite, Save As, or Cancel. Cancel SHALL write nothing and keep the drawing unsaved.
5. IF that file no longer exists THEN Save SHALL write it again without this question.
6. On Android, where references to picked files do not survive a restart, a restored drawing SHALL have no file, so Save asks for one. The dialog SHALL still show the old name.

### R5: Damaged copies
**User Story:** As a user, I want to know about a copy that cannot be read, so that nothing disappears silently.

#### Acceptance Criteria
1. IF a recovery copy is damaged, too large, invalid or from a newer version THEN the dialog SHALL list it as unreadable, with Discard only, and the app SHALL NOT crash.
2. WHEN only unreadable entries are listed THEN the dialog SHALL offer Close. Those entries SHALL be listed again at the next start.

### R6: Settings switch
**User Story:** As a user, I want to turn autosave off, so that the app writes no copies if I do not want them.

#### Acceptance Criteria
1. General settings SHALL have a switch for autosave, on by default, saved with the other settings and applied like them.
2. WHEN autosave is turned off THEN the app SHALL delete this instance's copy and write no new ones.
3. WHILE autosave is off THEN copies left by earlier instances SHALL still be offered at start.
4. WHEN autosave is turned on AND there are unsaved changes THEN R1 SHALL apply to them.

### R7: Write failures
**User Story:** As a user, I want to know when my work is not protected.

#### Acceptance Criteria
1. IF writing a recovery copy fails THEN the app SHALL show one translated error dialog, at most once per run, and SHALL keep trying as in R1.
2. A failed write SHALL leave the previous recovery copy intact.

## Non-Goals
- Saving into the user's file automatically, versions, or backups of saved files.
- A crash log or crash handler (audit R1, a separate spec later).
- Restoring undo history, selection, zoom or the active layer.
- Keeping discarded drafts.
- A configurable interval.
- Cloud or sync.

## Non-Functional Requirements

### Code Architecture and Modularity
- The timing and recovery logic SHALL be testable without a UI, a real clock or a real file system.
- Dependency direction stays `Desktop/Android -> App -> Core`. No new packages without approval.

### Performance
- Serializing and writing SHALL NOT block the UI thread.

### Security
- Recovery copies SHALL be in the app's per-user data folder and stay on the device.
- They SHALL be read as untrusted input, with the same limits as project files.

### Reliability
- A process killed during a write SHALL leave the previous copy or the new one, never a partial one.
- A failure in autosave or recovery SHALL NOT end the app or stop it from starting.

### Usability
- All texts SHALL be translated (English and German). The dialog SHALL be usable by touch on the tablet.
