# Design Document

## Overview

Core gets a reader and writer for the two palette formats. The App gets a small workspace service that runs the two file actions, and a menu button by the Palette row. No new packages, no project file change.

## Steering Document Alignment

### Technical Standards (tech.md)
- Palette files are untrusted input, read with a size limit and validated before anything changes.
- The change is made through `EditorState.Edit`, so it is one undo step. No network access.

### Project Structure (structure.md)
- Formats: `Core/IO`. Actions: `App/Workspace`. Commands and button: `ViewModels/Editor` and `Views/Editor`, shared by both layouts.

## Code Reuse Analysis

### Existing Components to Leverage
- **`IFileStore`**: size-limited read, atomic write, `Release` for Android references.
- **`IMessageDialogs`, `MessageDialogViewModel`**: error messages and the new Add/Replace/Cancel question, in windows and inside the tablet layout.
- **`MaskMenuCommands` pattern**: commands made by the shell, passed down to the panel, with a `Disabled` default.
- **`DocumentFileService`**: its `SuggestedName` is made `internal` and reused. Its message and picker error handling is the model.
- **`CanvasFocus.RestoreAfterFlyout`**: focus after the menu closes.

### Integration Points
- **`Document.Palette`**: the only data that changes. It is already saved in `.p2s`.
- **History**: new `HistoryStepType.ImportPalette`, named "Import palette".

## Architecture

```mermaid
graph TD
    B[Menu button in PropertiesView] --> C[PaletteMenuCommands]
    C --> S[Workspace/PaletteFileService]
    S --> D[IFileDialogs]
    S --> F[IFileStore]
    S --> M[IMessageDialogs]
    S --> P[Core/IO/PaletteFile]
    S --> E[EditorState.Edit]
```

## Components and Interfaces

### Core: `IO/PaletteFile`
- `const int MaxBytes = 1_048_576`, `const int MaxColors = 256`.
- `PaletteReadResult Read(ReadOnlySpan<byte> bytes)`: distinct colors in file order, or an error (`BadLine` with the 1-based line number, `NoColors`, `TooManyColors`).
  - The format is detected from the content: a first line `GIMP Palette` means GPL, anything else is HEX. A file without a usable extension (Android) still reads.
  - GPL: skips `Name:`, `Columns:`, `#` and empty lines. A color line is three integers 0 to 255 separated by white space, the rest is the name.
  - HEX: the trimmed line is an optional `#` and 6 or 8 hex digits.
- `byte[] Write(IReadOnlyList<Color> colors, PaletteFormat format, string name)`: UTF-8 without byte order mark, LF line ends. HEX digits in lower case. The GPL `Name:` has line breaks removed.
- `enum PaletteFormat { Gpl, Hex }`.

### Core: `Document.AddSwatches` and `Document.ReplacePalette`
Both return the same instance when the palette would not change, so no undo step is recorded (R3.7).

### App: `Services/IFileDialogs`
- `Task<string?> PickPaletteToOpenAsync()`: filter `*.gpl`, `*.hex` and All files, without MIME types (Android would hide the files).
- `Task<PickedPaletteTarget?> PickPaletteToSaveAsync(string baseName)`: returns the path and the chosen `PaletteFormat`, or `null` for the chosen format if the platform does not report it. Uses `SaveFilePickerWithResultAsync` with the choices GPL, then HEX.
  - Suggested name: `baseName` where files have paths, `baseName.gpl` where they are picker references (Android has no type list, so the user picks HEX by typing `.hex`).

### App: `Services/IMessageDialogs`
- `Task<PaletteImportChoice> AskPaletteImportAsync()` (`Add`, `Replace`, `Cancel`). Closing counts as Cancel. No button replaces by Enter: Add is the default.

### App: `Workspace/PaletteFileService`
- **Import:** pick, read (limit `MaxBytes`), parse, ask if the palette is not empty, finish a text edit, apply one `Edit`. The picked file is always released.
- **Export:** finish a text edit, pick, choose the format, write, release.
  - Format: a `.gpl` or `.hex` extension in the name decides, so content always matches the name. Otherwise the type chosen in the dialog, otherwise GPL.
  - A local path without either extension gets the format's extension. A picker reference keeps the user's name.

### App: `ViewModels/Editor/PaletteMenuCommands`
- `record PaletteMenuCommands(Import, Export)` with `Disabled`. Passed `InspectorViewModel` → `PropertiesViewModel` → `PaletteViewModel`.
- The shell creates the commands. Export can execute only if the palette has swatches, and is refreshed when the document changes (R1.3).

### View: `Views/Editor/PropertiesView.axaml`
- An icon button under the "Palette" label with a `MenuFlyout` holding the two items. Tooltip and automation name "Palette options". Sizes come from the theme and touch dictionary.

## Data Models

No stored model changes.

## Error Handling

| Case | Message | Effect |
|---|---|---|
| Bad line | "Could not import “file”. Line 3 is not a color." | Nothing changes |
| No colors | "… The file has no colors." | Nothing changes |
| Over 256 colors | "… The file has more than 256 colors." | Nothing changes |
| Over 1 MB | "… The file is too large." | Not parsed |
| Read fails | "… The file could not be read." | Nothing changes |
| Write fails | "Could not export “file”. …" | Drawing unchanged |
| Picker throws | "The file dialog could not be used." | Action stops |

## Testing Strategy

### Unit Testing
- `PaletteFile`: both formats, CRLF, byte order mark, `#`, alpha, duplicates, each error, the limits at 256/257, binary input, write then read.
- `Document.AddSwatches` and `ReplacePalette`: order, duplicates, same instance.
- `PaletteFileService` with the existing fakes: empty palette, Add, Replace, Cancel, one undo step, format choice, extension, failures, release, unsaved state unchanged by export.

### Integration Testing
- Shell: command availability. Headless: the menu button and its items in both layouts.

### End-to-End Testing
- Linux: both real dialogs, including what happens to the file name when the type is switched.
- Tablet over `adb`: both dialogs, the menu inside the floating panel, and the Back key with the menu open.

## Also updated
`de.po`, `docs/manual/appearance.md`, manual screenshots, `docs/index/`.
