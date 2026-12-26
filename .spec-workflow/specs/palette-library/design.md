# Design Document

## Overview

Stored palettes are kept in a new file `palettes.json` next to `settings.json`. A UI-independent library in
`Workspace/` holds the rules (names, default, built-in). The palette menu, a new settings page and new-drawing creation
use it. The color picker's swatch tab shows the drawing palette.

## Steering Document Alignment

- `tech.md`: small JSON file in the application-data folder, read as untrusted input, written atomically. No new
  packages, no network access.
- `structure.md`: `App/Settings` (the file), `App/Workspace` (rules), `ViewModels/Editor` and `Views/Editor` (UI).
  `Core` only gets the built-in colors.

## Code Reuse Analysis

- `PaletteFile.Read`: import on the settings page, with the same limits and messages (the message building moves from
  `PaletteFileService` into a shared helper).
- `Document.AddSwatches`, `ReplacePalette`, `AskPaletteImportAsync`, `HistoryStepType`: loading a stored palette.
- `LocalFileStore.WriteAllBytesAtomic`: writing `palettes.json`.
- `SettingsViewModel` categories, `HexColorBox`, `PaletteMenuCommands`, `MessageDialogViewModel`.

## Architecture

```mermaid
graph TD
    Menu[Palette options menu] --> Lib[PaletteLibrary]
    Page[Palettes settings page] --> Lib
    New[New drawing] --> Lib
    Lib --> Store[IPaletteStore: palettes.json]
    Lib --> BuiltIn[DefaultPalette in Core]
    Picker[Color picker swatch tab] --> Doc[Drawing palette]
```

## Components and Interfaces

### DefaultPalette (`Core/Documents`)
The 32 built-in colors, shown here for approval:

| Group | Light | Dark |
|---|---|---|
| Greys | `#FFFFFF` `#C7C7C7` `#8C8C8C` | `#555555` `#2B2B2B` `#000000` |
| Red, orange, yellow | `#E5484D` `#F7861C` `#FFD13B` | `#9B1C22` `#A8500A` `#B58600` |
| Lime, green, teal | `#A4D65E` `#3DB46D` `#2EC4B6` | `#5C8A1E` `#1C6B3C` `#12736A` |
| Cyan, blue, indigo | `#5BC8F5` `#4A90D9` `#7C7CE8` | `#12749C` `#1F4E8C` `#3B3B99` |
| Purple, pink | `#A873D6` `#F178B6` | `#62338C` `#A3286B` |
| Brown, skin | `#B98A62` `#F5CBA7` | `#6B4528` `#C68863` |

Its name is the translated "Default".

### IPaletteStore / JsonPaletteStore (`App/Settings`)
`PaletteData Load()` (never throws, reports damaged data as such) and `void Save(PaletteData)` (throws `IOException`,
unlike the settings store, so that R8.3 can be met). Added to `FileServices`; `null` offers only the built-in palette.

### PaletteLibrary (`App/Workspace`)
- `All` (built-in first), `Default`, `Find(name)`, `FreeName(name)`.
- `Add`, `Replace`, `Rename`, `Delete`, `Duplicate`, `SetColors`, `SetDefault`, `Save()`.
- Names are trimmed and compared without case. It refuses changes to the built-in palette.
- Each use loads afresh from the store, so there is no cache to keep in step.

### New drawings
`EditorShellViewModel.ReplaceWithNewDocument`, the document made at app start and `PictureDrawing.Create` set the
drawing palette from `Default`. Opening a file does not. The new drawing is not "changed" by this.

### Menu (R3, R4, R5)
`PaletteMenuCommands` gets `Load` (the stored names, rebuilt when the menu opens) and `Save`. `IMessageDialogs` gets
`AskPaletteNameAsync` (a text field) and `AskPaletteClashAsync(canReplace)`, in both implementations. Loading uses a new
history step "Load palette".

### Settings page (R6)
`PalettesSettingsPageViewModel` edits a `PaletteLibrary` working copy. `SettingsViewModel.Apply` saves it, Cancel drops
it, and `HasChanges` includes it. The page lists the palettes on top (name, default mark, color strip) and the selected
one's colors and buttons below, so that it fits both layouts. **Restore defaults** on this page only makes the built-in
palette the default; it deletes nothing.

Changing or adding a color opens the same color area and hex field as the drawing picker. They move out of
`ColorPickerView` into `ColorEditorView`, used by both. Here it has no swatch tab, None, pick or recent colors.

Dialogs and file pickers opened from the settings window must be owned by it (desktop) or lie above its overlay
(tablet).

### Swatch tab (R7)
`ColorEditorView` sets `ColorView.PaletteColors` to the drawing palette and shows a "No swatches" text when it is empty.
If the stock template cannot show the text, the tab's content is replaced by a style in `Styles/ColorPicker.axaml`.

## Data Models

```json
{ "version": 1, "default": "Autumn", "palettes": [ { "name": "Autumn", "colors": ["#RRGGBB", "#RRGGBBAA"] } ] }
```
`default` is missing for the built-in palette, which is never written. Limits when reading: 1 MB file, names up to
100 characters, unique; colors valid and unique.

## Error Handling

1. **Damaged or too large `palettes.json`**: only the built-in palette is offered; the file is left alone until the user
   changes the palettes.
2. **Saving fails**: an error message; the drawing is unaffected.
3. **Bad import file**: the existing import messages; nothing is stored.
4. **Name taken**: Replace / Keep both / Cancel on save and import; a message on rename.

## Testing Strategy

- Unit: the store (round trip, damaged data), the library (names, default, built-in), new-drawing palettes, menu
  commands, the settings page view model.
- Headless: the settings page, the Load submenu, the swatch tab from all three openers.
- Real devices: tablet check over adb; the Linux dialog check by the owner.
