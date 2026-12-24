# Design Document

## Overview

The desktop shell gets a second panel column for Properties, between the tool column and the canvas. The right inspector drops its Properties tab. The toolbar gains two button groups and the "Align to" dropdown, inside a small overflow control. The view models stay shared with the tablet, whose layout does not change.

## Decisions beyond the requirements

Settled with the owner during design. Approving this document approves them.

- **Font menu:** Text > Font… and Text > Character Panel show the left panel if it is hidden, and it stays visible (extends R2).
- **Canvas width:** when the window is narrow, the panels shrink toward 280 px so the canvas keeps at least 300 px. The wanted width returns when there is room (extends R2 and R3).
  - At the 900 px minimum window this cannot be met: tool column, splitters and two 280 px panels leave about 280 px. The panels then stay at 280 px and the canvas takes the rest.
- **Overflow:** an own small control, not Avalonia's `CommandBar`, which moves single commands into a menu-style list and does not hold the dropdown (R6).

## Steering Document Alignment

### Technical Standards (tech.md)
CommunityToolkit.Mvvm, no new packages. Sizes go in `Styles/Theme.axaml`. User settings are raw `JsonElement?` values in `AppSettings`.

### Project Structure (structure.md)
Pure logic in `Workspace/`, controls in `Controls/`, desktop views and view models in their `Desktop/` folders. `product.md` and `structure.md` are updated for the new layout (R7).

## Code Reuse Analysis

### Existing Components to Leverage
- **`PropertiesView` / `PropertiesViewModel`**: placed in the left column unchanged, apart from one visibility flag.
- **`AlignPreferences`**: the pattern for the new `PanelPreferences`, and the single source of the "Align to" choice.
- **`ToolbarButtonViewModel`**: the seven new buttons, bound to the existing `ObjectMenuCommands.Group`/`Ungroup` and `PathMenuCommands`, so enabled state matches the menus.
- **`MenuItemViewModel.Toggle`**: the checkable Window > Properties item.

### Integration Points
- **Settings file**: two new entries, `ShowPropertiesPanel` and `PropertiesPanelWidth`.

## Architecture

```mermaid
graph TD
    Shell[DesktopShellViewModel] --> Prefs[PanelPreferences]
    Shell --> Props[PropertiesViewModel]
    Shell --> Toolbar[ToolbarViewModel]
    Toolbar --> Align[AlignTargetViewModel]
    Props --> Align
    View[DesktopShellView] --> Widths[PanelWidths]
    ToolbarView --> Overflow[OverflowToolbar] --> Fit[ToolbarOverflow]
```

## Components and Interfaces

### PanelPreferences (`Workspace/PanelPreferences.cs`, new)
- **Purpose:** left panel visibility and wanted width (R2).
- **Interfaces:** `bool ShowProperties`, `double PropertiesWidth`, `event Changed`. Defaults: visible, 330. Widths are clamped to 280–520; damaged values give the default.
- **Dependencies:** `ISettingsStore`.

### PanelWidths (`Workspace/PanelWidths.cs`, new)
- **Purpose:** pure calculation of the two shown widths from the available width, the two wanted widths and whether the left panel is shown.
- **Rule:** the missing space is taken from both panels equally, never below 280. A hidden left panel counts as 0.

### DesktopShellView
- Columns: tool column, Properties, splitter, canvas, splitter, inspector.
- Code-behind applies `PanelWidths` on size or preference changes and sets the column's min and max. A hidden panel has width 0 and no splitter.
- The wanted width is saved when the user finishes a splitter move (drag or keyboard), not when the window shrinks it.
- F4 is a `KeyBinding` to `TogglePropertiesCommand`. It works while a text box has focus, which is harmless as F4 types nothing.

### InspectorView and InspectorViewModel
- `InspectorView` is used only by the desktop: remove the Properties tab and map tab index 0 to `InspectorTab.Layers`.
- `InspectorTab.Properties` stays for the tablet. The desktop shell selects Layers at start (R3.2).

### PropertiesViewModel
- New `bool ShowCommandSections` (default true). `ShowAlign`, `ShowPathOperations` and `ShowQuickActions` also require it. The desktop shell sets it to false (R4, R8).

### MenuBarViewModel
- Window > Properties becomes a toggle bound to `PanelPreferences.ShowProperties`, gesture F4.
- The two Text items call an action that sets `ShowProperties = true`.

### AlignTargetViewModel (`ViewModels/Editor/AlignTargetViewModel.cs`, new)
- **Purpose:** the dropdown's translated entries and two-way choice, moved out of `PropertiesViewModel` so the toolbar and the tablet Properties share one implementation (R5.3).

### ToolbarViewModel
- Takes `PathMenuCommands` as an extra argument.
- New groups after the last one: path operations (Union, Difference, Intersection, Exclusion, Combine), then Group and Ungroup.
- The "Align to" dropdown forms one group with the horizontal align buttons. Its width is fixed in `Theme.axaml`, so a language change does not move the toolbar.

### ToolbarOverflow (`Workspace/ToolbarOverflow.cs`, new)
- **Purpose:** how many groups fit. All fit if their sum is within the width; otherwise room for the "…" button is reserved first. Deterministic, so it cannot oscillate.

### OverflowToolbar (`Controls/OverflowToolbar.cs`, new)
- **Purpose:** holds the groups, a "…" button and its flyout (R6).
- Moves whole group controls from the end of the strip into the flyout and back, keeping their order. The same controls are moved, so commands, enabled state, tooltips and the dropdown behave the same.
- Group widths are cached from the strip. Moving happens after the layout pass, not inside it.

## Data Models

```
AppSettings
- ShowPropertiesPanel: JsonElement?   (bool; missing means true)
- PropertiesPanelWidth: JsonElement?  (number; missing means 330)
```

## Error Handling

1. **Damaged or out-of-range setting:** default or nearest limit, no message (R2.6).
2. **Settings cannot be written:** handled by the settings store as today.
3. **Panel hidden while a Properties field has focus:** focus returns to the shell, so shortcuts keep working. Unfinished input is committed as on any focus loss.

## Testing Strategy

### Unit Testing
- `PanelPreferences`: defaults, clamping, damaged values, save and reload.
- `PanelWidths` and `ToolbarOverflow`: limits, boundaries, hidden panel, 900 px.
- `ToolbarViewModel`: new buttons, their commands and enabled state.
- `PropertiesViewModel`: sections hidden on desktop, present by default.
- Menu: toggle state, F4 gesture, Font items showing the panel.

### Headless UI Testing
- Panel order, hiding, no splitter when hidden, F4 key.
- Groups move into the flyout when narrow and return when wide; a moved button and the dropdown still work.

### Manual Check
- Desktop run: splitter drag, narrow window, dropdown inside the flyout (a popup within a popup, the main risk), German texts.
- No tablet-specific work. The existing tablet tests must pass unchanged (R8).
