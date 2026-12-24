# Requirements Document

## Introduction

On desktop, the Properties tab has grown long, and while it is shown the Layers panel is hidden. This feature moves Properties into its own panel on the left, between the tool column and the canvas, and removes the Properties sections that only repeat commands. The right panel keeps Layers, Assets and History.

## Alignment with Product Vision

Supports "approachable first": properties and layers are visible at the same time, in a familiar layout. The desktop layout described in `product.md` and `structure.md` changes, so both are updated (R7).

## Requirements

### R1: Properties panel on the left

**User Story:** As a desktop user, I want Properties beside the tool column, so that it does not hide my layers.

#### Acceptance Criteria

1. WHEN the desktop layout is shown THEN the system SHALL arrange, left to right: tool column, Properties panel, canvas, right panel.
2. The left panel SHALL show the same content the Properties tab shows today, including the generator settings, except for the sections removed in R4.

### R2: Resize and hide the Properties panel

**User Story:** As a desktop user, I want to size or hide the panel, so that I can give the canvas more room.

#### Acceptance Criteria

1. WHEN the user drags the splitter between the panel and the canvas THEN the system SHALL change the panel width, within 280 to 520 px (the limits of today's inspector).
2. IF no width has been saved THEN the panel SHALL be 330 px wide and visible.
3. WHEN the user chooses Window > Properties or presses F4 THEN the system SHALL toggle the panel. The menu item SHALL show a checkmark while the panel is visible.
4. WHEN the panel is hidden THEN the canvas SHALL take its space and no splitter SHALL remain.
5. WHEN the app is restarted THEN the system SHALL restore the panel's width and visibility.
6. IF a saved value is damaged or outside the limits THEN the system SHALL use the default or the nearest limit.

### R3: Right panel

**User Story:** As a desktop user, I want Layers on screen while I edit properties.

#### Acceptance Criteria

1. The right panel SHALL have the tabs Layers, Assets and History, and no Properties tab.
2. WHEN the app starts THEN the right panel SHALL show Layers.
3. The right panel SHALL keep its current resize behavior.

### R4: Remove repeated sections

**User Story:** As a desktop user, I want a shorter Properties panel.

#### Acceptance Criteria

1. On desktop, Properties SHALL NOT show the Align & Distribute, Path Operations and Quick Actions sections.
2. Every working command from those sections SHALL be available on the desktop toolbar (R5). The Mask button does nothing today and is dropped; Object > Clipping Mask stays as it is.

### R5: Toolbar additions

**User Story:** As a desktop user, I want the removed commands to stay one click away.

#### Acceptance Criteria

1. The toolbar SHALL offer Union, Difference, Intersection, Exclusion, Combine, Group and Ungroup, in addition to the align and distribute buttons it already has.
2. Each new button SHALL run the same command as its menu item, be enabled under the same conditions, and have a translated tooltip and accessible name.
3. The toolbar SHALL have an "Align to" dropdown next to the align buttons, with the same choices as today's dropdown in Properties and the same remembered setting.

### R6: Toolbar overflow

**User Story:** As a user with a narrow window, I want every toolbar command to stay reachable.

#### Acceptance Criteria

1. IF the toolbar does not fit the window width THEN the system SHALL move whole button groups, starting from the right end, into a flyout opened by a "…" button at the end of the toolbar.
2. WHEN the window becomes wide enough again THEN the groups SHALL return to the toolbar.
3. Controls in the flyout SHALL behave as on the toolbar, including enabled state, tooltips and the "Align to" dropdown.
4. This SHALL work at the minimum window width of 900 px.

### R7: Steering documents

#### Acceptance Criteria

1. `product.md` and `structure.md` SHALL describe the desktop layout as: menu, toolbar, tool column, Properties panel, canvas, tabbed panel (Layers, Assets, History), status bar. The owner approves the change in the dashboard.

### R8: Tablet unchanged

#### Acceptance Criteria

1. The tablet layout SHALL keep its floating panels, its Properties tab and all Properties sections.

## Non-Goals

- Changes to the tablet layout.
- Movable, dockable or floating panels on desktop.
- Making the disabled toolbar buttons (New, Open, Save, Export) work.
- Redesigning the sections that remain in Properties.

## Non-Functional Requirements

### Code Architecture and Modularity
- Desktop and tablet keep using the same view models and the same Properties view.
- No new NuGet packages.

### Performance
- Resizing the window or a panel SHALL NOT cause visible flicker or repeated toolbar rearranging.

### Usability
- New texts are translated into German. Colors and sizes come from `Theme.axaml`.
- The "…" button and the flyout are reachable by keyboard.
