# Requirements Document: Tablet chapter of the manual

## Introduction

The user manual describes the desktop app, with a few remarks about the tablet. The tablet layout has since grown its own
gallery, tool menu, favorite buttons, top bar, Shift and Alt buttons and more. This spec adds a tablet chapter with
screenshots, and renews all pictures.

This widens the `user-manual` spec: R1 and R3.2 there limit the manual and its pictures to the desktop.

## Alignment with Product Vision

`product.md` names touch and stylus as first-class (principle 3) and one core with two layouts (principle 2).

## Requirements

### R1: Tablet pages

**User Story:** As a tablet user, I want pages about my layout, so that I can find how to do things without a keyboard.

#### Acceptance Criteria

1. The navigation SHALL have a "Tablet" section with these pages:
   - **Getting started on a tablet**: installing the Android app, the gallery (new, open, import, rename, duplicate,
     save a copy, delete, select mode) and a first drawing.
   - **The tablet screen**: top toolbar, favorite buttons and tool menu, color buttons, the bar over the canvas, status
     bar, the actions panel, the panels (Properties, Layers, History) and the settings.
   - **Pen and touch**: drawing with the pen only, pan and zoom with fingers, long press and the ring menu, Shift and
     Alt, straight lines.
2. The install part SHALL warn that installing a newer nightly build needs the old one to be removed, which deletes the
   drawings in the gallery unless copies were saved first.
3. Desktop pages SHALL stay desktop pages. Where a tablet page covers something in full, a desktop page links to it
   instead of repeating it. Features that work the same (masks, mirrors, generators and so on) SHALL NOT be described
   twice.
4. The home page SHALL say that the manual covers desktop and tablet.
5. The limitations page SHALL list the known limits of the tablet version.
6. Every statement SHALL be checked against the code; pages SHALL describe only what works and use the app's English
   texts.

### R2: Tablet screenshots

**User Story:** As a reader, I want pictures of the tablet layout, so that I recognize what the text describes.

#### Acceptance Criteria

1. The screenshot tool SHALL render the tablet layout from committed sample drawings, in the size of a 2560x1600 tablet
   screen (1280x800 layout units), dark and in English.
2. There SHALL be at least these pictures: the gallery, the gallery in select mode, the whole screen with a drawing, the
   tool menu, the actions panel, a panel over the canvas, and the knife with a gap.
3. The gallery pictures SHALL show drawings made from the samples, with fixed names and dates. The user's own drawings,
   settings and files SHALL NOT be read.
4. All desktop pictures SHALL be rendered again with the current app.
5. Two runs on the same commit and machine SHALL give the same images.

### R3: Keeping it current

#### Acceptance Criteria

1. The project rule for the manual SHALL cover the tablet pages and pictures, so that a change of the tablet UI updates
   them too.

## Non-Goals

- Screenshots taken from a real device.
- A German manual, or the light theme.
- A Help entry that opens the manual on the tablet.
- Changes to the app's behavior.

## Non-Functional Requirements

### Code Architecture and Modularity
- The screenshot tool stays separate from the shipped app.

### Usability
- The manual builds without broken links or missing images.
