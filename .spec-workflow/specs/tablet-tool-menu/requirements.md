# Requirements Document

## Introduction

On the tablet, tools are picked from a menu that a button in the status bar opens, and up to six favorite tools float over the left side of the canvas. Both tool columns on the left go away, so the canvas uses the full width.

Design reference: the "Tool menu mockup" agreed with the owner (2026-12-28). The desktop layout does not change.

## Alignment with Product Vision

"Touch and stylus are first-class" and "Approachable first": every tool is visible by name in one place, the usual ones are one tap away, and the drawing gets more room. `product.md` describes "one tool column with grouped tools" for the tablet; it is updated together with this spec.

## Requirements

### R1: Tool menu

**User Story:** As a tablet user, I want one menu with all tools, so that I find a tool by its name and the screen is not filled with buttons.

1. THE tablet layout SHALL show a Tools button at the left end of the status bar, with the icon of the active tool and no text.
2. WHEN the Tools button is tapped THEN the system SHALL open a menu above it that lists every tool of the current layer type, with icon and name, and a search field at its bottom.
3. FOR a vector layer the menu SHALL group the tools as: Select (Select, Direct Select); Draw (Pen, Brush, Node / Curve, Width); Shapes and text (Rectangle, Ellipse, Text); Color and view (Eyedropper, Gradient, Hand, Zoom).
4. FOR a sketch layer the menu SHALL group the tools as: Sketch (Pencil, Eraser, Color Fill, Lasso); View (Hand, Zoom).
5. THE menu SHALL mark the active tool.
6. WHEN a tool is tapped outside edit mode THEN the system SHALL select it and close the menu.
7. WHEN the Tools button is tapped again, the user taps outside the menu, or presses Back THEN the menu SHALL close. A tap on the canvas that closes the menu SHALL NOT draw or change the selection.

### R2: Search

1. WHEN the menu opens THEN the search field SHALL NOT take the focus, so no keyboard appears until the field is tapped.
2. WHEN text is entered THEN the menu SHALL list only tools whose name in the current language contains it, ignoring case.
3. IF no tool matches THEN the menu SHALL say so.
4. WHEN the menu opens again THEN the search field SHALL be empty.
5. WHILE the keyboard is open THE search field and the results SHALL stay visible.

### R3: Favorite buttons

**User Story:** As a tablet user, I want my usual tools floating at the edge, so that switching takes one tap.

1. THE system SHALL show the favorites as round icon buttons in one column at the left side of the canvas, in the order they were pinned, and highlight the active tool.
2. WHEN a favorite button is tapped THEN the system SHALL select its tool.
3. THE buttons SHALL stay at the same place on screen whether or not the settings toolbar on top is shown.
4. WHILE a stroke or drag on the canvas is within one button width of a favorite button THE button SHALL fade and not get in the way of the stroke, and it SHALL return when the stroke ends.
5. IF there are no favorites THEN nothing SHALL float.

### R4: Editing favorites

1. THE menu SHALL have an "Edit favorites" button. In edit mode it reads "Done", a hint says to tap a tool to pin or unpin it, and pinned tools are marked with a star.
2. WHEN a tool is tapped in edit mode THEN the system SHALL pin it at the end of the column, or unpin it, without selecting it or closing the menu.
3. IF six favorites are pinned and a seventh is tapped THEN the menu SHALL say that six is the most and change nothing.
4. WHEN the menu closes THEN edit mode SHALL end. Changes made so far stay.
5. Stars SHALL also show outside edit mode.
6. THE system SHALL keep two sets of favorites, one for vector layers and one for sketch layers, and show the set of the active layer's type.
7. ON the first start the vector set SHALL be Select, Pen, Brush, Rectangle and the sketch set Pencil, Eraser, Color Fill, Lasso.
8. THE favorites SHALL be remembered after the app is closed.

### R5: What replaces the columns

1. THE tablet layout SHALL NOT show the tool column or the variants column; the canvas uses the full width.
2. THE fill and stroke color buttons SHALL stand in the status bar right of the Tools button and behave as they do now, including which buttons each tool shows.
3. THE settings toolbar under the app bar SHALL stay as it is.

### R6: No portrait

1. WHILE the tablet layout's window is taller than it is wide THE system SHALL show only the message "Turn your tablet".
2. WHEN the window is wider than tall again THEN the drawing, the tool and open panels SHALL be as before.
3. WHERE Android honors an orientation lock THE app SHALL be locked to landscape, in either direction.

Note: the owner's tablet (Android 17) honors the lock for this app, so R6.3 is what applies there. R6.1 covers devices
and window modes that ignore it.

## Non-Goals

- A tool menu or favorites on the desktop.
- Moving the favorite buttons, or a left-handed mirrored layout (noted for later).
- Reordering favorites by dragging.
- Recently used tools.
- Searching for anything but tools.

## Non-Functional Requirements

- **Architecture**: menu and favorites logic in view models and `Workspace`, testable without UI; the list of tools stays `ToolDefinitions`.
- **Performance**: fading the buttons causes no visible lag while drawing.
- **Usability**: touch targets are at least the current touch size; all texts are translated (English, German); icon-only buttons have accessible names.
- **Reliability**: an unreadable or unknown stored favorite is ignored, without an error.
