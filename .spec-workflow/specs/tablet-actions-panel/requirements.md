# Requirements Document

## Introduction

The "..." menu of the tablet toolbar holds about 70 commands in one scrolling list. Its top level has 29 rows, about 10 fit on the screen, and some commands are three levels deep. This spec replaces it with an **actions panel**: six tabs, each showing all its commands at once, without submenus.

Mockup (owner approved on 2026-12-25): https://claude.ai/artifact/UsQyAZrmiVoTKwX3F2nqZq. Where the mockup and this document differ (tab names, language choice, three added commands), this document wins.

## Alignment with Product Vision

`product.md` principle 3 (touch and stylus are first-class): large targets and no nested menus. Principle 2 (one core, two layouts): the panel runs the same commands as the desktop menus. The desktop layout does not change.

This spec replaces the overflow **menu** of `tablet-gui-shell` R4. Where other specs say "tablet overflow menu", they now mean the actions panel.

## Requirements

### R1: Opening and closing

**User Story:** As a tablet user, I want to open all actions from one button and dismiss them easily.

#### Acceptance Criteria

1. WHEN the user taps the "..." button of the toolbar THEN the system SHALL open the actions panel below the toolbar at the right edge, over the canvas and any open side panel.
2. WHEN the panel is open AND the user taps outside it or taps the "..." button again THEN the system SHALL close it without running a command and without any other effect on the canvas or the toolbar.
3. WHEN the panel is open AND the user uses the Android Back button THEN the system SHALL close the panel and do nothing else.
4. WHEN a command or a language button of the panel is tapped THEN the system SHALL close the panel.

### R2: Tabs

**User Story:** As a user, I want the commands grouped by topic, so that I find one without scrolling through all of them.

#### Acceptance Criteria

1. The panel SHALL show these tabs in this order: File, Edit, Object, Path, Shapes & Masks, Patterns (German: Datei, Bearbeiten, Objekt, Pfad, Formen & Masken, Muster).
2. WHEN a tab is tapped THEN the panel SHALL show that tab's commands and mark the tab as current.
3. WHEN the panel is opened for the first time after the app started THEN it SHALL show the File tab.
4. WHEN the panel is opened again THEN it SHALL show the tab used last, scrolled to its top. The tab is not saved across app restarts.
5. Every tab label SHALL be shown in full in English and German (it may use two lines).

### R3: Contents

**User Story:** As a user, I want every command of the old menu in a fixed place.

#### Acceptance Criteria

The panel SHALL show these headings and commands, in this order. **New** marks commands the tablet menu did not have.

| Tab | Heading | Commands |
|---|---|---|
| File | Document | New, Open…, Save, Save As…, Export…, Document Settings… |
| | App | Preferences… |
| | Language | one button per language of the app |
| Edit | Clipboard | Cut, Copy, Paste, Paste in Place, **Copy Appearance**, **Paste Appearance**, Duplicate, Delete |
| | Selection | Select All, Deselect |
| Object | Group | Group, Ungroup |
| | Arrange | Bring to Front, Bring Forward, Send Backward, Send to Back |
| | Move to layer | **To Layer Above**, **To Layer Below** |
| | Lock and hide | Lock, Unlock All, Hide, Show All |
| Path | Convert | Convert Object to Path, Convert Text to Path, Stroke to Path |
| | Boolean | Union, Difference, Intersection, Exclusion |
| | Combine | Combine, Break Apart |
| | Edit path | Reverse Direction, Simplify |
| Shapes & Masks | Live Shape: Make | Union, Difference, Intersection, Exclusion |
| | Live Shape: Add to | Union, Difference, Intersection, Exclusion |
| | Live Shape | Remove, Expand, Release |
| | Mask | Make Clipping Mask, Make Opacity Mask, Clip to Bottom Shape, Add to Mask, Remove from Mask, Release Mask |
| Patterns | Generator | Make Generator, Add to Generator, Remove from Generator, Shuffle, Expand Generator, Release Generator, Generator Bar |
| | Mirror | Mirror, **Mirror at Center**, Add to Mirror, Remove from Mirror, Swap Side (Axis 1), Swap Side (Axis 2), Expand Mirror, Release Mirror |

### R4: Command behavior

**User Story:** As a user, I want the commands to work as before.

#### Acceptance Criteria

1. WHEN a command is tapped THEN the system SHALL run the same action as the desktop menu entry of the same name, with the same history entry.
2. IF a command is not available THEN its button SHALL stay in place, be shown as unavailable and do nothing when tapped. A tap on it SHALL NOT close the panel.
3. WHEN the availability of a command changes while the panel is open THEN its button SHALL follow.
4. The Generator Bar button SHALL show whether the bar is switched on.
5. The button of the current language SHALL be marked. WHEN another language is chosen THEN all texts SHALL change without a restart and the choice SHALL be remembered, as today.

### R5: Size, touch and accessibility

**User Story:** As a finger or pen user, I want large, readable targets.

#### Acceptance Criteria

1. Every tab and command button SHALL have a tappable area of at least 48 × 48 dp.
2. Commands SHALL be shown in two columns of text buttons. A long text SHALL wrap, not be cut off.
3. On a 1280 × 800 dp screen in landscape, every tab SHALL fit without scrolling, in English and German.
4. IF a tab does not fit the available height THEN its content SHALL scroll with a finger, with the tabs staying visible.
5. Every tab and button SHALL have an accessible name. Where two buttons have the same text (Union and the other boolean names), the accessible name SHALL include the heading.
6. The panel SHALL follow the light and dark theme.

## Non-Functional Requirements

### Code Architecture and Modularity
- The contents are defined as data (tabs, headings, commands) in a view model that is testable without a UI; the view stays thin.
- Commands and translations are shared with the desktop menus. No new NuGet packages.

### Performance
- Opening the panel and switching tabs SHALL show no visible lag on the owner's tablet.

### Reliability
- Unit tests check that each tab holds exactly the commands of R3.

### Usability
- All new texts (tab names and headings) are translated into German.

## Non-Goals

- Changes to the desktop layout, the ring menu, the Properties panel or the toolbar buttons.
- Command search, favorites or user-defined order.
- Icons on the command buttons.
- A phone layout and portrait orientation.
