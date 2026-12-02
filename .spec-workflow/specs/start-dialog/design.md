# Design Document

## Overview
A "New document" dialog with presets, a custom size, "Open file…" and the recent files. `DocumentFileService.NewAsync` shows it after the unsaved-changes question, and each layout shows it once after start. The pure logic (preset table, units, size validation) lives in `Workspace/`. One shared view holds the content. Desktop shows it in a modal window, the tablet in an overlay host. This follows the settings window pattern one to one.

## Steering Document Alignment

### Technical Standards (tech.md)
MVVM with CommunityToolkit.Mvvm, `LocalizedViewModel`, `ILocalizer`, theme resources only, no new packages.

### Project Structure (structure.md)
Dependencies stay `Desktop/Android -> App -> Core`. All new code is in `App`. `Document.WithArtboardSize` in Core is reused, so Core does not change.

## Code Reuse Analysis

### Existing Components to Leverage
- **`DocumentFileService`** (`Workspace/`): `NewAsync`, `ConfirmDiscardAsync`, `TryOpenFileAsync`, `PickAsync`, the error messages. Extended, not duplicated.
- **`RecentFiles`** (`Workspace/`): the list, the limit of 10, `Changed`. Changed so a non-persisting list is kept in memory (R5.6).
- **`ISettingsDialogs` / `AvaloniaSettingsDialogs` / `OverlaySettingsDialogs` / `SettingsDialogHost` / `SettingsWindow` / `TabletSettingsView`**: the pattern for modal window versus overlay host, including the Back and Dismiss handling in `TabletShellViewModel`.
- **`NumberParsing`, `NumberFieldViewModel`** (`ViewModels/Editor`): culture-aware number parsing (R3.7).
- **`Document.Create(...).WithArtboardSize`** (Core): builds the new document.
- **`TranslationConsistencyTests`**, `Localizer.N`: new texts and preset names.

### Integration Points
- **`FileServices`**: gets an optional `NewDocumentDialogs` (like `SettingsDialogs`). `null` means no dialog: New creates the default document as today, so existing tests stay valid.
- **`AppLayout`**: passes `AvaloniaNewDocumentDialogs` (desktop) or `OverlayNewDocumentDialogs` (tablet).
- **Settings file**: `RecentFiles` array already exists. No new settings entry.

## Architecture
```mermaid
graph TD
    NewCmd[New command / start] --> FS[DocumentFileService]
    FS -->|ConfirmDiscard first for New| Dlg[INewDocumentDialogs]
    Dlg --> Win[NewDocumentWindow desktop]
    Dlg --> Host[NewDocumentDialogHost tablet]
    Win --> View[NewDocumentView shared]
    Host --> View
    View --> VM[NewDocumentViewModel]
    VM --> Logic[DocumentPresets, SizeUnit, DocumentSize]
    VM -->|open callbacks| FS
    VM --> Rec[RecentFiles]
    FS -->|Created| Doc[Document.Create + WithArtboardSize]
```

### Modular Design Principles
- Logic without Avalonia: `DocumentPresets`, `SizeUnit`, `DocumentSize`.
- The view model gets what it needs through the constructor (callbacks and `RecentFiles`), so it is tested without a UI.

## Components and Interfaces

### `DocumentPresets` (`Workspace/DocumentPresets.cs`)
- **Purpose:** the preset table (R2.1). `IReadOnlyList<PresetGroup>`; `PresetGroup(string Name, IReadOnlyList<DocumentPreset>)`; `DocumentPreset(string Name, double Width, double Height)`. Names go through `Localizer.N` (translated when shown). Sizes are from the requirements.

### `SizeUnit` and `DocumentSize` (`Workspace/DocumentSize.cs`)
- **Purpose:** `enum SizeUnit { Px, Mm, In }`; `static double ToPx(double value, SizeUnit)`, `FromPx(double px, SizeUnit)` (96 px = 1 in = 25.4 mm); `static bool IsValidPx(double)` (1 to 16384, finite). Constants `MinPx`, `MaxPx`.

### `NewDocumentViewModel` (`ViewModels/Editor/NewDocumentViewModel.cs`, extends `LocalizedViewModel`)
- **Purpose:** the state of the dialog.
- **Interface:**
  - `Groups` (presets by group), `SelectedGroup` (the category whose list is shown, the first group at start), `SelectedPreset`, `WidthText`, `HeightText`, `Units`, `SelectedUnit`, `IsLandscape`, `IsPortrait`, `WidthError`, `HeightError`, `CanCreate`, `Recent` (names and paths, empty-state flag).
  - Commands: `SelectPresetCommand`, `CreateFromPresetCommand` (select, then create; for double-click), `SetOrientationCommand(bool landscape)`, `CreateCommand`, `OpenFileCommand`, `OpenRecentCommand(path)`, `CancelCommand`.
  - `Outcome` (`Cancelled`, `Created`, `Opened`), `CreatedWidth/Height` (px), `event CloseRequested`.
- **Rules:** changing `SelectedGroup` changes nothing else (selection and fields stay). Selecting a preset writes its size in the current unit and sets `SelectedPreset`. Editing text clears `SelectedPreset` (a flag stops the preset write from clearing itself). Changing the unit converts a valid value from the old unit to the new one, and leaves invalid text alone. Orientation buttons swap the two texts when needed and clear the preset. Errors show only for non-empty text. `CanCreate` needs both values valid. Numbers are parsed and formatted with `Localizer.Culture`.
- **Open callbacks:** constructor takes `Func<Task<bool>> openFile` and `Func<string, Task<bool>> openRecent` (true = loaded). On true the outcome is `Opened` and the dialog closes. On false it stays open. Failed recent entries are removed from `RecentFiles`.
- **Reuses:** `NumberParsing`, `RecentFiles`, `LocalizedViewModel`.

### `INewDocumentDialogs` (`Services/`)
- `Task ShowAsync(NewDocumentViewModel viewModel)`; returns when closed. Implementations: `AvaloniaNewDocumentDialogs` (modal `NewDocumentWindow`, no owner means nothing is shown), `OverlayNewDocumentDialogs` (calls `NewDocumentDialogHost`).

### `NewDocumentDialogHost` (`ViewModels/Tablet/`)
- Same shape as `SettingsDialogHost` (`Current`, `IsOpen`, `ShowAsync`, `Dismiss`). `TabletShellViewModel.RequestBackAsync` and `RequestLeaveAsync` dismiss it after the message dialog check. Dismiss means Cancelled.

### Views
- `Views/Editor/NewDocumentView.axaml`: the shared content. Left column "Open": "Open file…" button and the recent list (empty-state text). Right column "New document": a tab row for the categories (bound to `Groups` and `SelectedGroup`) and one list of the presets of `SelectedGroup` (rows with name and size, a single selection runs `SelectPresetCommand`, a double tap runs `CreateFromPresetCommand`), custom size row (width, height, unit `ComboBox`, portrait/landscape toggles), Create and Cancel. Uses `{loc:T}` and theme resources only. Enter confirms through `IsDefault` on Create and Esc through `IsCancel` on Cancel.
- `Views/Desktop/NewDocumentWindow.axaml(.cs)`: modal window like `SettingsWindow` (closing counts as Cancelled).
- `Views/Tablet/TabletNewDocumentView.axaml(.cs)`: fills the layout like `TabletSettingsView`, in a `ScrollViewer`, columns stack when narrow, touch sizes from the existing tablet styles. Shown in `TabletShellView.axaml` next to the settings panel.

### Changes to existing code
- `DocumentFileService`: `NewAsync()` = `ConfirmDiscardAsync` then `ShowNewDocumentDialogAsync()`. New public `ShowNewDocumentDialogAsync()` (also used for start-up) builds the view model, shows it, and on `Created` replaces the document (`Document.Create(T("Layer 1")).WithArtboardSize`), resets the session, fits to window. A guard flag stops a second dialog (R1.6). Without a dialog service it creates the default document as before. `OpenFileAsync` returns bool and an `OpenPickedWithoutAskingAsync`/`OpenPathWithoutAskingAsync` pair serves the dialog (the discard question was already answered).
- `RecentFiles`: keeps the list in memory when `persist` is false, and writes the settings only when it is true.
- `FileServices`: `NewDocumentDialogs` parameter; doc of `RemembersRecentFiles` updated.
- `EditorShellViewModel`: `StartAsync()` (shows the dialog once, guarded). `MainWindow.Opened` calls it on the desktop. `TabletShellView` calls it once on `Loaded`. A closed start dialog needs no work: the shell already holds the blank 1200 x 800 document (R6.1).
- `AppLayout`: wires the dialog services.
- `Translations/de.po`: new texts. `docs/feature-gap.md`: note for persistent Android recent files (R5.7), and the row for New/start screen. Code index regenerated.

### Change 2026-12-02: presets as tabbed lists
Replaces the preset buttons. `NewDocumentViewModel.SelectedGroup` is a `NewDocumentPresetGroupViewModel` (initially `Groups[0]`). The view shows the tab row and one list for `SelectedGroup.Presets`. A row is highlighted by the `IsSelected` of its item, so the highlight is back when its tab is shown again. `Button.choice` styles stay for the orientation buttons. Tabs and rows use theme resources only and touch sizes on the tablet. Trade-off: a `ComboBox` would save space, but tabs show all categories at once and are touch friendly (chosen with the owner).

## Data Models
```
DocumentPreset { Name: string (N-marked), Width: double px, Height: double px }
PresetGroup    { Name: string (N-marked), Presets: IReadOnlyList<DocumentPreset> }
NewDocumentOutcome { Cancelled, Created, Opened }
```

## Error Handling
1. **Invalid or out-of-range size:** field error text "Enter a number from 1 to 16384 px." (formatted for the unit), Create disabled.
2. **File missing or unreadable (open or recent):** the existing `Could not open “x”` message, dialog stays open, a recent entry is removed.
3. **File picker fails:** existing `PickAsync` message, dialog stays open.
4. **No owner window or no dialog service:** nothing is shown, the current or default document stays.
5. **Dialog closed:** `Cancelled`, nothing changes.
6. **Alternative considered:** asking about unsaved changes after the user picks Create or Open would avoid asking when the user cancels. Not chosen because R1.3 fixes the order and it keeps one question path.

## Testing Strategy

### Unit Testing
- `DocumentSize`: conversions both ways, limits, NaN and infinity.
- `DocumentPresets`: sizes of all presets are valid, names unique per group.
- `NewDocumentViewModel` (fakes for open callbacks): preset select fills texts, edit clears preset, unit change keeps size, orientation swap, errors, `CanCreate`, culture (de uses comma), Create outcome and px values, open success closes, open failure stays and removes a recent entry, empty-state flag.
- `RecentFiles`: non-persisting list keeps entries in memory and writes nothing (updates the existing "stays empty" test).
- `DocumentFileService`: New shows the dialog after the discard question, cancel keeps the document, Created gives the artboard size, no service gives the default, second call while open is ignored.

### Integration Testing
- Headless: `NewDocumentView` binds, preset click fills the fields, Enter and Esc work (class carries `[Collection(HeadlessUi.CollectionName)]`).
- `TabletShellViewModel`: Back dismisses the host.
- `TranslationConsistencyTests` and the XAML checks pass.

### End-to-End Testing
- Manual desktop run: start shows the dialog, each path works. Tablet over adb as in `project-tablet-device-testing`: Loaded shows the overlay, Back closes it, on-screen keyboard does not hide the fields.
