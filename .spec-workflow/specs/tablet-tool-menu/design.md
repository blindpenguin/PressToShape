# Design Document

## Overview

The tool column and the variants column are removed. Three things take over: a launcher at the left end of the status bar (Tools button and color buttons), a tool menu above it, and a column of favorite buttons floating over the canvas. The list of tools stays `ToolDefinitions` and the active tool stays `EditorState.ActiveTool`, so shortcuts, the ring menu and the settings toolbar keep working unchanged.

## Steering Document Alignment

- `tech.md`: CommunityToolkit.Mvvm, compiled bindings, no new packages.
- `structure.md`: view models in `ViewModels/Tablet`, views in `Views/Tablet`, logic in `Workspace`; nothing changes in Core.

## Code Reuse Analysis

- `ToolboxViewModel` / `ToolItemViewModel` / `ToolToggleButton`: the items, selected state and select command for menu and favorites.
- `PanelPreferences`: the pattern for `ToolFavorites` (load once, tolerate damaged values, save at once, `Changed`).
- `ActionsBackdrop` with its Back and Escape handling in `TabletShellView` and `TabletShellViewModel`: the pattern for closing the menu without drawing.
- `ToolColorsView` with `SettingsBarViewModel`: the color buttons move; their rules stay.
- `KeyboardInset`: the layout already stays above the keyboard, so the menu does too.

## Architecture

```mermaid
graph TD
    Shell[TabletShellViewModel] --> Menu[ToolMenuViewModel]
    Shell --> Favs[FavoriteToolsViewModel]
    Menu --> Pref[ToolFavorites]
    Favs --> Pref
    Menu --> Box[ToolboxViewModel]
    Favs --> Box
    Pref --> Store[ISettingsStore]
    Menu --> Groups[ToolMenuGroups]
```

## Components and Interfaces

### Workspace/ToolMenuGroups (replaces ToolGroups)
- `For(bool sketch)`: the titled groups of R1.3 and R1.4, titles marked with `Localizer.N`.

### Workspace/ToolFavorites
- `Get(bool sketch)`: up to 6 tools in pinning order.
- `TryToggle(Tool, bool sketch)`: pins or unpins; false, without a change, when a seventh would be pinned.
- `Changed` after every change.
- Reads and writes `AppSettings.FavoriteTools` and `FavoriteSketchTools` (raw JSON arrays of tool names). Missing or not an array gives the defaults of R4.7; unknown names, duplicates, tools of the other layer type and entries past 6 are skipped. An empty array stays empty.

### ViewModels/Tablet/ToolMenuViewModel
- `IsOpen`, `SearchText`, `IsEditing`, `IsFull` (shows the message of R4.3), `HasNoMatch`, `Groups` (title and entries: `ToolItemViewModel` plus `IsPinned`), `ActiveIcon`, `Colors` (the `SettingsBarViewModel`).
- Commands `ToggleOpen`, `ToggleEdit`, `Pick(entry)`; method `Close()`.
- Closing clears search, edit mode and message. A change of the layer type rebuilds the groups.
- Search compares translated names with the localizer culture, ignoring case. Extends `LocalizedViewModel`.

### ViewModels/Tablet/FavoriteToolsViewModel
- `Items` (`ToolItemViewModel`s of the pinned tools of the active layer type), rebuilt on `ToolFavorites.Changed` and on a change of the layer type.

### Views/Tablet
- **ToolLauncherView**: the Tools button and `ToolColorsView` (now horizontal, pickers open upward), with the status bar's background and top line. It stands left of `TabletStatusBarView` in the bottom row.
- **ToolMenuView**: scrolling groups on top, search field at the bottom, anchored above the status bar. It takes the focus only when the field is tapped. A backdrop over the whole layout closes it, which also covers a second tap on the Tools button.
- **FavoriteToolsView**: round `ToolToggleButton`s, `Focusable="False"`. It spans both rows of the canvas column (settings toolbar and canvas) with a top margin of the toolbar's height, so it does not move when the toolbar comes and goes.

### Fading (R3.4)
- `CanvasAreaViewModel.PressPosition` (`(double X, double Y)?`): where the running press or drag is; `null` after release, cancel or the start of a two-finger gesture.
- `Workspace/Proximity.IsWithin(point, rectangle, distance)`: pure test.
- `FavoriteToolsView` code-behind sets the class `faded` on each button that is within one button width of the position. The canvas holds the pointer capture during a stroke, so a button cannot intercept it.

### Portrait (R6)
- `TabletShellView` shows an opaque "Turn your tablet" layer over everything while its height exceeds its width, and closes open flyouts.
- `MainActivity`: `ScreenOrientation = ScreenOrientation.SensorLandscape`.

### Back and Escape
- An open tool menu is closed in `RequestBackAsync` before the actions panel, and by Escape in the view. Going to the gallery closes it.

## Removed

`TabletToolColumnViewModel`, `ToolGroupViewModel`, `ToolGroups`, `ToolGroupDefinition`, `TabletToolColumnView`, `ToolVariantsView`, their tests, the variants sizes in `Theme.axaml`, and the sideways artboard shift (`ExpectLeftShift`) if nothing else uses it then.

## Data Models

```
settings.json
  FavoriteTools:       ["Select", "Pen", "Brush", "Rectangle"]
  FavoriteSketchTools: ["Pencil", "SketchEraser", "Fill", "Lasso"]
```

## Error Handling

1. **Damaged or unknown favorite entries**: skipped or replaced by the defaults; no message.
2. **Settings cannot be saved**: handled by the settings store as for every other setting.

## Testing Strategy

- **Unit**: `ToolFavorites` (defaults, limit, order, two sets, damaged values), `ToolMenuGroups` (every tool of a layer type exactly once), `ToolMenuViewModel` (search, edit mode, pick, closing), `FavoriteToolsViewModel`, `Proximity`, `PressPosition`, Back order.
- **Headless**: menu opens and closes without drawing on the canvas; favorites do not move with the toolbar; a button fades and returns; the portrait layer; color buttons in the status bar.
- **Device**: the owner's tablet: menu with keyboard, pinning, fading with a stroke, rotation. A real pen is the owner's check.
