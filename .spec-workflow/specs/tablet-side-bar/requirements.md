# Requirements Document

## Introduction

The floating bar of the tablet layout (spec `tablet-floating-bar`) hides during every stroke and drag and comes back after it.
This flashing is very distracting, and the bar can be in the way at the top of the canvas (`docs/tablet-usability.md`, item 7).
It becomes a docked, icon-only column on the left, a trimmed-down version of the desktop's left Properties panel.

## Alignment with Product Vision

"Touch and stylus are first-class" and "Approachable first" (`product.md`): the settings stay at hand, and nothing moves while
the user draws.

## Terms

- **Column**: the new side column of settings.
- **Bar**: today's floating bar, which the column replaces.

This spec replaces R1.1, R1.3 (only "be hidden when none does"), R1.4, R7.1 (only where the button is) and the out-of-scope
item "moving the bar" of `tablet-floating-bar`. Its other requirements stay.

R5 also replaces the swatch at the bottom of the tool column (`tablet-gui-shell`), which opened the Properties panel.
The owner asked for it after trying the column (2026-12-28).

## Requirements

### R1. Docked column

**User story:** As a tablet user, I want the settings at the side, so that they never cover my drawing.

1. The tablet layout SHALL show the column between the tool column and the canvas, in landscape and portrait.
2. The column SHALL not lie over the canvas. The canvas takes the width that is left.
3. The column SHALL replace the bar. Nothing of the bar stays at the top of the canvas.

### R2. Content

**User story:** As a tablet user, I want the settings I know, in the new place.

1. The column SHALL offer the same settings in the same situations as the bar, except the colors (R5): node, brush, text,
   object, next shape, and the sketch pencil and eraser.
2. The settings SHALL be arranged from top to bottom, as icons without text labels. Each keeps its accessible name.
3. A number setting SHALL show its current value in small text below its icon.
4. The column SHALL have no color setting.
5. The last button SHALL be "More", which opens the panel at the matching section as today.
6. Popups (sliders, color editor, merge choices) SHALL open beside the column, over the canvas.
7. IF the settings do not fit the height THEN the column SHALL scroll.

### R3. Showing and hiding

**User story:** As a tablet user, I want the column only when it has something for me.

1. IF no setting applies, so that the column would hold nothing or only "More", THEN the column SHALL be hidden and the
   canvas SHALL take its width.
2. WHEN the column appears or disappears THEN the drawing SHALL stay at the same place and size on the screen.
3. IF keeping its place would leave less of the drawing in view than panning allows (it was panned almost completely off to the
   left) THEN the drawing SHALL move right only as far as needed.

### R4. Calm while working

**User story:** As a tablet user, I want nothing to blink while I draw.

1. WHILE a stroke or a drag is going on, the column SHALL stay as it was when it began: it does not hide, appear, dim or change
   its content.
2. WHEN the stroke or drag ends THEN the column SHALL show what applies then.
3. WHILE the Properties, Layers or History panel is open, the column SHALL stay.
4. WHILE an image is cropped, a path is simplified or the ring menu is open, a shown column SHALL stay, with its buttons greyed
   out until the task ends.

### R5. Color buttons in the tool column

**User story:** As a tablet user, I want the color at the bottom of the tools to open the color, so that I change it in one
place.

1. The bottom of the tool column SHALL have color buttons that show their color. A tap SHALL open the color editor of that
   color beside the button, not the Properties panel.
2. WHERE fill and stroke apply (a selection of shapes, the shape tools, the pen, or nothing selected) THEN there SHALL be
   two separate buttons, one for the fill and one for the stroke, which can be told apart.
3. WHERE only one color applies THEN only that button SHALL be shown: the brush color with the brush, the sketch color with
   the sketch pencil and sketch fill, and the fill with text. On a sketch layer the lasso and the hand tool SHALL show the
   sketch color too.
4. IF no color applies (the sketch eraser, or a selection without colors) THEN no color button SHALL be shown.
5. R4 SHALL apply to the color buttons too: they do not change during a stroke or drag, and are greyed out during crop,
   Simplify and the ring menu.

## Out of scope

- The desktop layout.
- The other floating bars (Confirm/Cancel/Delete of a sketch selection, crop, Simplify, generators).
- New settings, and choosing or ordering what is in the column.
- A setting to move the column to the right, or to hide it.

## Non-Functional Requirements

- **Performance:** showing and hiding the column is not noticeably slow and does not slow drawing.
- **Usability:** touch-sized targets; all texts and accessible names translated; colors and sizes from the theme.
- **Code:** no new packages; the values and rules of the bar and the panel are reused, not copied.
