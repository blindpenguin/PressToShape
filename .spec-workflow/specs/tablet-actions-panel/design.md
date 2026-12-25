# Design Document

## Overview

The overflow `MenuFlyout` of the tablet toolbar is replaced by an in-layout panel, driven by a view model: tabs, headings and buttons. It runs the existing commands and reuses `MenuItemViewModel` for their texts, availability and check state. Nothing in Core or in the desktop layout changes.

## Addition to the requirements

Decided with the owner on 2026-12-25, extending R1: WHEN a hardware keyboard is connected AND the user presses Escape while the panel is open THEN the panel SHALL close and nothing else SHALL happen.

## Steering Document Alignment

- **tech.md:** Avalonia, CommunityToolkit.Mvvm, gettext. No new packages.
- **structure.md:** new view models in `ViewModels/Tablet`, views in `Views/Tablet`, sizes in `Styles/Theme.axaml`. Its line that names the "overflow menu" is changed to "actions panel" (owner agreed, through the steering approval).

## Code Reuse Analysis

- `MenuItemViewModel` (`ViewModels/Desktop`): translated text without mnemonic (`PlainHeader`), `IsEnabled`, `Toggle` for Generator Bar, `LanguageItems` for the language buttons.
- Command groups of `EditorShellViewModel`: `FileCommands`, `EditCommands` (has Copy and Paste Appearance), `ObjectCommands`, `PathCommands`, `LiveShapeCommands`, `GeneratorCommands`, `MirrorCommands` (has `MakeCentered`), `MaskCommands`, `LayerCommands` (`MoveSelectionUp`, `MoveSelectionDown`).
- `ToolToggleButton`: a toggle button that does not flip itself, for checked states.
- `TabletPanelViewModel`: the pattern of a panel with `IsOpen` and `Close`.
- `BackRequestGuard`: keeps Escape and Back of one key press from acting twice.

## Architecture

```mermaid
graph TD
    T[TabletToolbarView: ... button] -->|Toggle| P[ActionsPanelViewModel]
    S[TabletShellView: overlay] --> V[ActionsPanelView] --> P
    P --> Tab[ActionsTabViewModel x6] --> Sec[ActionsSectionViewModel] --> A[ActionViewModel]
    A --> M[MenuItemViewModel] --> C[existing commands]
    B[TabletShellViewModel.RequestBackAsync] -->|Close| P
```

**An overlay, not a flyout.** A flyout would need no new host, but its open state, closing after a command, the remembered tab and Back handling would live in the view. With a view model they are testable without a UI (R1, R2). The cost is that the shell view has to host the backdrop and Escape.

## Components and Interfaces

### ActionsPanelViewModel (`ViewModels/Tablet`, replaces `OverflowMenuViewModel`)
- `Tabs` (six), `CurrentTab`, `SelectTabCommand`.
- `IsOpen`, `ToggleCommand`, `Close()`.
- Constructor: the localizer, the command groups, `preferences`, `GeneratorBarPreferences`. Builds the contents of R3 as data.
- `CurrentTab` starts at File and lives as long as the shell, which gives R2.3 and R2.4.

### ActionsTabViewModel, ActionsSectionViewModel, ActionViewModel (one file, `ActionsTabViewModel.cs`)
- Tab and section: translated `Title` (extend `LocalizedViewModel`), tab also `IsCurrent`. The heading "Group" uses `TC("heading", "Group")`, German "Gruppe".
- `ActionViewModel`: `Label`, `AccessibleName`, `IsCheckable`, `IsChecked`, `Command`.
  - `Command` closes the panel and then runs the item's command, so a dialog opens with the panel already gone (R1.4).
  - Its `CanExecute` is the item's `IsEnabled` and follows its changes (R4.2, R4.3).
  - `AccessibleName` is "Heading: Label" when the label occurs twice in the tab, else the label (R5.5).

### ActionsPanelView (`Views/Tablet`, found by `ViewLocator`)
- A bordered panel: a row of six equal tabs (wrapping text), below it a `ScrollViewer` with headings and a two-column `UniformGrid` of buttons per section.
- A `DataTemplate` for checkable actions uses `ToolToggleButton`, the other one `Button`.
- Code-behind only: scroll to the top when the panel opens or the tab changes.

### TabletShellView
- Over all rows: a transparent backdrop (visible while open) that closes the panel on press and takes the touch, so canvas and toolbar see nothing (R1.2). A second tap on "..." hits the backdrop, which closes the panel.
- The panel sits above it, below the toolbar, right-aligned, with a bottom margin so it never leaves the layout. It is declared before the dialog hosts, so dialogs stay on top. It stays above the on-screen keyboard like the rest of `LayoutRoot`.
- Escape: a tunnel `KeyDown` handler closes an open panel, marks the key handled and calls `_backGuard.NoteClosed`.

### TabletShellViewModel
- `Actions` replaces `OverflowMenu`.
- `RequestBackAsync` closes an open panel after the dialogs and before the tool flyouts and the side panel (R1.3).
- Opening the panel closes open tool column flyouts.

### Toolbar
- The "..." button binds `ToggleCommand`, is highlighted while the panel is open, and keeps its icon and name.
- Removed: the `MenuFlyout`, `TabletMenuItemTheme`, the `MenuFlyoutPresenter` style, `FlyoutMaxHeight`, and the toolbar's `OpenFlyoutTracker`, `TryCloseMenu` and `MenuClosed`. The status bar keeps its own.

### Theme and texts
- `Theme.axaml`: `ActionsPanelWidth` = 560, tab height and section spacing. Colors from existing brushes (light and dark, R5.6); the current tab and checked buttons use the accent.
- New msgids: Document, App, Clipboard, Lock and hide, Convert, Boolean, Edit path, Live Shape: Make, Live Shape: Add to, Patterns, Shapes & Masks, Group (context "heading"). Msgids only the old menu used are removed.

## Data Models

```
ActionsTabViewModel     Title, IsCurrent, Sections[]
ActionsSectionViewModel Title, Actions[]
ActionViewModel         Label, AccessibleName, IsCheckable, IsChecked, Command
```

## Error Handling

1. **A command fails** (for example saving): the commands report errors themselves, as from the old menu. The panel is already closed.
2. **Availability changes while open** (autosave, background computation): the buttons follow `CanExecuteChanged`.
3. **A tap on an unavailable button:** must not reach the backdrop behind the panel. The panel's background takes it (R4.2), covered by a headless test.
4. **The screen is lower than a tab:** the content scrolls, the tabs stay (R5.4).

## Testing Strategy

### Unit tests
- Each tab has exactly the headings and commands of R3, in order, each wired to the right command.
- Close after a command, order of close and run, no run when unavailable, remembered tab, check states, language change, accessible names.
- `RequestBackAsync` closes the panel first and does nothing else.
- The old `OverflowMenuViewModelTests` are replaced; the mask, mirror, live shape, completeness, toolbar and shell tests move to the new view model.

### Headless UI tests
- Backdrop press and Escape close the panel; a press on an unavailable button does not.
- At 1280 × 800 every tab fits without scrolling in English and German, buttons are at least 48 × 48 dp and no text is cut off (R5.1 to R5.3). A lower window scrolls.

### Device check (owner's tablet)
Feel of the targets, fit with the Android system bars, Back button, both languages. Screenshot tool and manual (`docs/manual/files.md` names the overflow menu) are updated, and the code index is regenerated.
