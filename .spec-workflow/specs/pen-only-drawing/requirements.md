# Requirements Document

## Introduction

A hand resting on the screen can make the drawing tools react. Recognizing a palm reliably is not possible with what the
app is told (see [palm-detection.md](../../../docs/palm-detection.md)). This spec adds a setting, "Draw with the pen
only": while it is on, fingers move the view and pick things, and only the pen (or the mouse) changes the drawing. It is
item 3 of [tablet-usability.md](../../../docs/tablet-usability.md).

## Alignment with Product Vision

`product.md`: touch and stylus are first-class (principle 3), and no lost or spoiled work (principle 5).

## Requirements

### R1: The setting

**User Story:** As a pen user, I want to say that only my pen draws, so that my hand can rest on the screen.

#### Acceptance Criteria

1. The app SHALL have the setting "Draw with the pen only", off by default, on tablet and desktop, saved as a user setting.
2. It SHALL be switchable under Canvas in the settings and with a button in the status bar, on both layouts, and also
   with an item in the View menu on desktop. All of them SHALL show the same state.
3. IF the setting is off THEN fingers, pen and mouse SHALL behave as today.

### R2: Asking at the first pen touch

**User Story:** As a user with a new pen, I want the app to offer this, so that I do not have to find it.

#### Acceptance Criteria

1. WHEN a pen touches the canvas AND the question was never answered AND the setting was never changed by the user THEN
   the app SHALL ask whether only the pen shall draw. This applies on tablet and desktop.
2. That pen touch, including its drag and release, SHALL NOT change the drawing or the selection.
3. WHEN the user answers yes THEN the setting SHALL be on; WHEN no THEN off. The app SHALL NOT ask again.
4. IF the question is closed with Back or Escape THEN the setting SHALL stay off, and the app SHALL ask again at the first
   pen touch after the next start, not before.
5. The question SHALL name where the setting can be changed later.

### R3: Fingers while the setting is on

**User Story:** As a pen user, I want my fingers to move around and pick things, so that they stay useful.

#### Acceptance Criteria

1. Two fingers SHALL move and zoom the view as today.
2. WHEN one finger is dragged on the canvas with any tool except Hand THEN nothing SHALL happen.
3. No finger action on the canvas SHALL draw, move, resize, rotate or otherwise reshape anything, including handles,
   nodes, guides, crop and generator or mirror handles, and typed text SHALL NOT be committed by it.
4. WHEN a finger taps with Select, Direct Select or Node THEN the app SHALL select as a click does, without moving
   anything. A double-tap with Select SHALL enter or leave a group as today; a double-tap with Node SHALL NOT change a
   node's type.
5. WHEN a finger is held with the Select tool THEN the ring menu SHALL open and its slots SHALL work as today.
6. With the Hand tool one finger SHALL move the view. With the Zoom tool a tap SHALL zoom.
7. With the Eyedropper, and during "Pick from canvas", a tap SHALL pick the color and a long press SHALL take the whole
   gradient, as today.
8. IF a finger tap would draw with the active tool THEN nothing SHALL be drawn.
9. A drag from a ruler with a finger SHALL NOT make a guide.

### R4: Pen, mouse and the panel

#### Acceptance Criteria

1. Pen and mouse SHALL behave the same whether the setting is on or off.
2. IF the tablet panel is open AND the active tool is one that closes it on a press (spec `tablet-panel`, R2.1) WHEN a
   finger taps the canvas THEN the panel SHALL close. A one-finger drag SHALL leave it open.
3. Buttons, panels, menus and bars SHALL work by finger as today.

## Out of scope

- Recognizing a palm, for example by the size of a contact.
- A finger held as a modifier key while the pen draws.
- Pen buttons, eraser end, tilt.

## Non-Functional Requirements

### Code Architecture and Modularity
What a finger may do is decided in view models, testable without a UI.

### Performance
No noticeable change in drawing or gesture speed.

### Security
No new data, network access or packages.

### Reliability
A pen that lands while a finger is already down SHALL draw normally.

### Usability
All texts are translated (English and German). The desktop user manual describes the setting.
