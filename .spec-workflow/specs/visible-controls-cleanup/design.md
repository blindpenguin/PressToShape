# Design Document

## Overview

Wire one button and remove what has no function. No new types, texts or dependencies, and no Core changes.

## Steering Document Alignment

- `product.md` and `structure.md` (changed and approved): the desktop panel has the Layers and History tabs.
- structure.md: the commands stay in view models; the views only bind.

## Code Reuse Analysis

- `MaskMenuCommands`: the commands of Object > Mask, with their enabled state and undo steps.
- The stroke cap and join buttons of `PropertiesView.axaml`: a button with a `MenuFlyout`.
- The texts of the mask menu entries are already translated.

## Components and Interfaces

### R1: Mask button

- `EditorShellViewModel` creates `MaskCommands` before the inspector, as it does for the path and object commands, and passes it on.
- `InspectorViewModel` and `PropertiesViewModel` take an optional `MaskMenuCommands` (default `MaskMenuCommands.Disabled`); `PropertiesViewModel` exposes it as `MaskCommands`.
- `PropertiesView.axaml`: the Mask button gets a `MenuFlyout` with four items bound to `MakeClipping`, `MakeOpacity`, `MakeClipGroup` and `Release`. Only the tablet layout shows Quick Actions (the desktop shell sets `ShowCommandSections` to false). The section stays disabled without a selection, as today.

### R2: Removed entries

- `MenuBarViewModel`: remove Document Settings, Stroke to Path, Simplify and Window > Assets. In the File menu one of the two separators around Document Settings goes too.
- `PropertiesView.axaml`: remove the Stroke alignment and Dashes buttons.
- Assets: remove the tab from `InspectorView.axaml`, `InspectorViewModel.Assets`, `InspectorTab.Assets`, the now unused `PlaceholderPanelViewModel` and `PlaceholderPanelView`, and the Assets cases of `TabletPanelViewModel`. The later specs and a future assets panel add their entries again.
- `de.po`: remove the texts that are no longer used.

## Data Models

None. The selected tab is not saved anywhere.

## Error Handling

No new error cases: the mask commands report their own errors as from the menu.

## Testing Strategy

- `PropertiesViewModel`: exposes the shell's mask commands; they are enabled for the right selections.
- Headless view test: the Mask button opens a flyout with the four entries, each bound to its command, in the order of the requirements.
- `MenuBarViewModel` and `OverflowMenuViewModel` (built from a real shell): every item without sub-items that is not a separator has a command. The only exception is the "(No recent files)" note.
- Menu test: no menu starts or ends with a separator or has two in a row.
- Existing tests that expect the placeholders, the Assets tab or `InspectorTab.Assets` are changed with them.
- Manual pages (`index.md`, `limitations.md`), screenshots, `docs/feature-gap.md` and the code index are updated.
