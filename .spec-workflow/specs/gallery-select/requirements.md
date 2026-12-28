# Requirements Document: Select mode in the gallery

## Introduction

The tablet gallery deletes one drawing at a time, through each tile's menu. Test drawings pile up. A select mode, as in
Procreate, lets the user tick several drawings, or all of them, and delete them in one step.

## Alignment with Product Vision

`product.md` aims at large targets and a touch-first tablet layout (principle 3) and no lost work (principle 5).

## Requirements

### R1: Select mode

**User Story:** As a tablet user, I want to tick several drawings, so that I can act on them together.

#### Acceptance Criteria

1. WHILE the gallery holds drawings THEN it SHALL offer a "Select" button next to New and Import.
2. WHEN "Select" is tapped THEN the gallery SHALL switch to select mode, with nothing selected, and show the number of
   selected drawings, "Select all", "Delete" and "Cancel" in place of New, Import and Select.
3. WHILE in select mode THEN a tap on a tile SHALL tick or untick it and SHALL NOT open the drawing.
4. WHILE in select mode THEN the tiles SHALL NOT offer their menu (long press or ⋮).
5. A ticked tile SHALL be recognizable by more than its color, and its ticked state SHALL be read by screen readers.
6. WHEN "Select all" is tapped THEN every tile SHALL be ticked, also the unreadable ones.
7. WHEN "Cancel" is tapped THEN the gallery SHALL leave select mode and change nothing.
8. WHEN the gallery is closed or opened again THEN it SHALL not be in select mode.

### R2: Delete the selection

**User Story:** As a tablet user, I want to delete the ticked drawings at once, so that clearing out is quick.

#### Acceptance Criteria

1. WHILE nothing is ticked THEN "Delete" SHALL be disabled.
2. WHEN "Delete" is tapped THEN the system SHALL ask once, naming the number of drawings (for one, its name).
3. WHEN confirmed THEN every ticked drawing SHALL be deleted for good and the gallery SHALL leave select mode.
4. IF not confirmed THEN nothing SHALL be deleted and the ticks SHALL stay.
5. IF a drawing cannot be deleted THEN the others SHALL still be deleted, and one message SHALL say that the operation
   failed.

## Non-Goals

- Duplicating, saving or sharing several drawings (may come later).
- Folders ("Stacks"), full-screen preview, dragging to reorder or to select.
- Restoring deleted drawings.
- The desktop, which has no gallery.

## Non-Functional Requirements

### Code Architecture and Modularity
- The mode and the ticks are in the view models; the view only shows them.

### Performance
- Ticking stays immediate with hundreds of drawings; deleting does not block the screen.

### Usability
- New texts are translated (English, German).
