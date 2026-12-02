# Tasks Document

Notes for every task:
- Requirement IDs (`R5.3` is Requirement 5, criterion 3) refer to `requirements.md`. Component names refer to `design.md`.
- All code goes in `src/PressToShape.App` with tests in `tests/PressToShape.App.Tests`. Core and the heads (Desktop, Android) stay unchanged. Do not add a NuGet package.
- Follow `.claude/rules/` (`csharp.md`, `avalonia-mvvm.md`, `localization.md`, `testing-and-quality.md`): no Avalonia types in view models, compiled bindings with `x:DataType`, no hardcoded colors or sizes in views (they live in `Styles/Theme.axaml`), avoid the word "kind" when "type" works, files under 400 lines, a warning-free build. Headless test classes carry `[Collection(HeadlessUi.CollectionName)]` and never block the UI thread.
- Translatable texts: `ILocalizer.T`, `{loc:T 'English'}` in XAML, `Localizer.N` in data tables. Each new text goes into `Translations/de.po` in the same task, because `TranslationConsistencyTests` fail on missing or obsolete entries. Reuse existing texts where they fit.
- Tests: xUnit, `Method_Scenario_Expected`, arrange/act/assert, deterministic, `MemorySettingsStore` for settings, no real file system. Existing tests broken by a task are fixed in that task. Search `.spec-workflow/specs/*/Implementation Logs/` (the `settings-window` logs describe the dialog pattern) and use the code index (`.claude/rules/code-index.md`) before writing code.
- If anything is unclear or the design does not work, stop and ask the owner with the question tool. Do not guess. Do not commit unless the owner asks.
- Build and test: `dotnet build src/PressToShape.Desktop`, `dotnet build tests/PressToShape.App.Tests`, `dotnet test`, `dotnet format --verify-no-changes`. Log with `log-implementation` using `statistics: { linesAdded, linesRemoved }` and `artifacts`.

## Logic
- [x] 1. `DocumentSize` and `DocumentPresets`
  - Files: `src/PressToShape.App/Workspace/DocumentSize.cs`, `src/PressToShape.App/Workspace/DocumentPresets.cs`, `tests/PressToShape.App.Tests/DocumentSizeTests.cs`, `tests/PressToShape.App.Tests/DocumentPresetsTests.cs`
  - `SizeUnit { Px, Mm, In }`, `DocumentSize.ToPx/FromPx` (96 px = 1 in = 25.4 mm), `IsValidPx` (finite, 1 to 16384), constants `MinPx`, `MaxPx`
  - `DocumentPresets.Groups` with Paper (A4 794x1123, A5 559x794, A3 1123x1587, Letter 816x1056), Screen (HD 1280x720, Full HD 1920x1080, 4K 3840x2160), Square (1024, 512, 64) and Device (Phone 1080x1920, Tablet 2560x1600). Names marked with `Localizer.N`
  - Tests: conversions both ways and round trip, limits (0, 1, 16384, 16385, NaN, infinity), every preset valid, names unique, the exact table
  - _Leverage: `Localizer.N`, `NumberParsing`_
  - _Requirements: R2.1, R3.3, R3.6_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Create the pure logic for sizes and the preset table as in design.md | Restrictions: No Avalonia types, no UI text translation inside the table (only N marks), no magic numbers outside the constants | Success: Build has no warnings, both test classes pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
- [x] 2. `RecentFiles` keeps its list in memory when it does not persist
  - Files: `src/PressToShape.App/Workspace/RecentFiles.cs`, `src/PressToShape.App/Services/FileServices.cs`, `tests/PressToShape.App.Tests/RecentFilesTests.cs`
  - With `persist` false, `Add` and `Remove` change the in-memory list and raise `Changed`, but nothing is read from or written to the settings store. With `persist` true nothing changes
  - Update the doc comments of `RecentFiles` and `FileServices.RemembersRecentFiles` (Android: in session only)
  - Fix the existing test that expects an empty list. Tests: non-persisting list fills, moves to top, limited to 10, `Save` is never called, the store value stays untouched
  - _Leverage: `RecentFiles`, `MemorySettingsStore`_
  - _Requirements: R5.2, R5.6_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Make the non-persisting recent list work in memory | Restrictions: No change to the settings file format or the persisting behavior | Success: Build has no warnings, RecentFilesTests and the File menu tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## View model
- [x] 3. `NewDocumentViewModel`
  - Files: `src/PressToShape.App/ViewModels/Editor/NewDocumentViewModel.cs` (and a partial file if over 400 lines), `src/PressToShape.App/ViewModels/Editor/NewDocumentOutcome.cs`, `tests/PressToShape.App.Tests/NewDocumentViewModelTests.cs`, `src/PressToShape.App/Translations/de.po`
  - Extends `LocalizedViewModel`. Constructor: `ILocalizer`, `RecentFiles`, `Func<Task<bool>> openFile`, `Func<string, Task<bool>> openRecent`. Members as in design.md: `Groups`, `SelectedPreset`, `WidthText`, `HeightText`, `Units`, `SelectedUnit`, `IsLandscape`, `IsPortrait`, `WidthError`, `HeightError`, `CanCreate`, recent entries with an empty-state flag, the commands, `Outcome`, `CreatedWidth/Height`, `CloseRequested`
  - Rules from design.md: preset fills texts in the current unit, editing clears the preset (no self-clearing), unit change converts valid values, orientation buttons swap and clear the preset, errors only for non-empty text, culture formatting and parsing, a failed recent open removes the entry
  - Add all new texts and preset names with German translations to `de.po` (the dialog texts of tasks 6 to 8 included: add them there when the XAML is written)
  - Tests: every rule above, including `de` comma input, mm and in conversion, limits, open success closes with `Opened`, open failure keeps it open, `CanCreate` false on start
  - _Leverage: `SettingsViewModel`, `NumberParsing`, `LocalizedViewModel`, `DocumentPresets`, `DocumentSize`, `RecentFiles`_
  - _Requirements: R2.2 to R2.4, R3.1 to R3.7, R4.3 to R4.5, R5.1 to R5.5, R7.1_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer with MVVM experience | Task: Create NewDocumentViewModel with tests as in design.md | Restrictions: No Avalonia types, no file system, translated texts through ILocalizer | Success: Build has no warnings, NewDocumentViewModelTests and TranslationConsistencyTests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## File service
- [x] 4. `DocumentFileService`: new-document dialog and open without asking
  - Files: `src/PressToShape.App/Workspace/DocumentFileService.cs` (or a partial file), `src/PressToShape.App/Services/INewDocumentDialogs.cs`, `src/PressToShape.App/Services/FileServices.cs`, `tests/PressToShape.App.Tests/DocumentFileServiceNewTests.cs`
  - `INewDocumentDialogs.ShowAsync(NewDocumentViewModel)`. `FileServices` gets `INewDocumentDialogs? NewDocumentDialogs = null`
  - `NewAsync()` = `ConfirmDiscardAsync` then the new public `ShowNewDocumentDialogAsync()`. It builds the view model (task 3), shows it, and on `Created` replaces the document (`Document.Create(T("Layer 1")).WithArtboardSize`), resets the session, releases the previous file and fits to window. `Opened` and `Cancelled` change nothing more. A second call while the dialog is open returns at once. Without a dialog service it creates the default document as before
  - New `OpenPickedWithoutAskingAsync()` and `OpenPathWithoutAskingAsync(path)` (return whether the document was loaded, no discard question, same errors as today). `OpenAsync` and `OpenRecentAsync` use them
  - Tests with a fake `INewDocumentDialogs`: discard question first (Cancel means no dialog), Created gives the artboard size and a clean session, Cancelled keeps the document, second call ignored, no service gives the default document, open callbacks load and report errors
  - _Leverage: `DocumentFileService`, `ISettingsDialogs`, existing file service tests and fakes_
  - _Requirements: R1.2, R1.3, R1.4, R1.6, R4.2 to R4.5, R6.2_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Wire the dialog into the file service as in design.md | Restrictions: No Avalonia types, keep `OpenAsync` behavior for users unchanged, file under 400 lines (use a partial file) | Success: Build has no warnings, new and existing file service tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Views and hosts
- [x] 5. Shared `NewDocumentView`
  - Files: `src/PressToShape.App/Views/Editor/NewDocumentView.axaml`, `src/PressToShape.App/Views/Editor/NewDocumentView.axaml.cs`, `src/PressToShape.App/Translations/de.po`
  - Content as in design.md: Open column (Open file button, recent list with empty-state text), New column (preset groups as toggle buttons showing name and size, width and height fields, unit `ComboBox`, portrait and landscape toggles, error texts), Create (`IsDefault`) and Cancel (`IsCancel`)
  - `x:DataType="vm:NewDocumentViewModel"`, `{loc:T}` for texts, tooltips and `AutomationProperties.Name`, theme resources only (add missing brushes or sizes to `Styles/Theme.axaml` for light and dark)
  - Views are thin: no logic in code-behind
  - _Leverage: `Views/Editor/SettingsView.axaml`, `Styles/Theme.axaml`_
  - _Requirements: R2.1, R3.1, R4.1, R5.1, R5.5, R7.1, R7.2_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Create the shared dialog content as in design.md | Restrictions: No hardcoded colors or sizes, compiled bindings only, no code-behind logic | Success: Build has no warnings, the view loads in a headless test, TranslationConsistencyTests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
- [x] 6. Desktop window and Avalonia dialog service
  - Files: `src/PressToShape.App/Views/Desktop/NewDocumentWindow.axaml`, `src/PressToShape.App/Views/Desktop/NewDocumentWindow.axaml.cs`, `src/PressToShape.App/Services/AvaloniaNewDocumentDialogs.cs`
  - Modal window like `SettingsWindow` (owner main window, centered, closes on `CloseRequested`, closing with the window button counts as Cancelled). `AvaloniaNewDocumentDialogs(Func<Window?> owner)` shows it, and shows nothing without an owner
  - _Leverage: `Views/Desktop/SettingsWindow.axaml(.cs)`, `Services/AvaloniaSettingsDialogs.cs`_
  - _Requirements: R1.5, R6.1, R7.2_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Create the desktop window and service | Restrictions: Follow the settings window exactly, no logic in code-behind beyond closing | Success: Build has no warnings, a headless test opens and closes the window | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
- [x] 7. Tablet host, overlay view and Back handling
  - Files: `src/PressToShape.App/ViewModels/Tablet/NewDocumentDialogHost.cs`, `src/PressToShape.App/Services/OverlayNewDocumentDialogs.cs`, `src/PressToShape.App/Views/Tablet/TabletNewDocumentView.axaml(.cs)`, `src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs`, `src/PressToShape.App/Views/Tablet/TabletShellView.axaml`, `tests/PressToShape.App.Tests/NewDocumentDialogHostTests.cs`
  - Host like `SettingsDialogHost` (`Current`, `IsOpen`, `ShowAsync`, `Dismiss`, one at a time). `TabletShellViewModel` gets the host: `RequestBackAsync` and `RequestLeaveAsync` dismiss it (after the message dialog check, before the settings). Dismiss means Cancelled
  - `TabletNewDocumentView` hosts `NewDocumentView` in a `ScrollViewer` with touch sizes, shown over the layout in `TabletShellView.axaml` like the settings. The content stays reachable with the on-screen keyboard open
  - Tests: show and dismiss, a second request waits, Back dismisses, existing Back tests still pass
  - _Leverage: `SettingsDialogHost`, `OverlaySettingsDialogs`, `TabletSettingsView`, `TabletShellViewModel` tests_
  - _Requirements: R1.5, R1.6, R6.1, R7.3_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Create the tablet overlay as in design.md | Restrictions: Follow the settings overlay, no platform checks, touch sizes from the existing tablet styles | Success: Build has no warnings, host tests pass, the layout shows the overlay in a headless test | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Integration
- [x] 8. Start-up and layout wiring
  - Files: `src/PressToShape.App/AppLayout.cs`, `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs`, `src/PressToShape.App/Views/MainWindow.axaml.cs`, `src/PressToShape.App/Views/Tablet/TabletShellView.axaml.cs`, `tests/PressToShape.App.Tests/StartDialogTests.cs`
  - `AppLayout` passes `AvaloniaNewDocumentDialogs` (desktop) and `OverlayNewDocumentDialogs` with one host shared with `TabletShellViewModel` (tablet). Tablet `RemembersRecentFiles: false` stays
  - `EditorShellViewModel.StartAsync()` shows `ShowNewDocumentDialogAsync()` once (guarded, errors reported like other guarded actions). `MainWindow.Opened` calls it on the desktop, `TabletShellView` once on `Loaded`
  - Tests: start shows the dialog once, closing it keeps the blank 1200 x 800 document, Created gives the chosen size, New from the menu shows it, existing shell and `AppLayout` tests pass (shells without a dialog service start as today)
  - _Leverage: `AppLayout`, `EditorShellViewModel.Settings.cs`, `GuardAsync`_
  - _Requirements: R1.1 to R1.6, R6.1, R6.2_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer with Avalonia experience | Task: Wire the start dialog into both layouts as in design.md | Restrictions: Layout is chosen only in AppLayout, no platform checks elsewhere, no behavior change when no dialog service is given | Success: Build has no warnings, `dotnet test` passes | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
- [x] 9. Docs, code index and final check
  - Files: `docs/feature-gap.md`, `docs/index/` (regenerated)
  - Feature gap: a row for the New document dialog (Done) and a row or note for persistent Android recent files (Missing, later), R5.7
  - Regenerate the code index (`dotnet run --project tools/PressToShape.CodeIndex -- ...`, see `.claude/rules/code-index.md`)
  - Run `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`. Run the desktop app once (see the window placement memory) and check start, preset, custom size, Open file and recent files. Report what could not be checked (tablet needs the device)
  - _Leverage: `docs/feature-gap.md`, the code index rule_
  - _Requirements: R5.7, all_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Senior developer | Task: Update docs, regenerate the index and verify everything | Restrictions: Do not commit unless the owner asks, report failures honestly | Success: All checks pass or the failures are reported, the feature gap lists the Android note | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Change 2026-12-02: presets as tabbed lists

- [x] 10. Presets as tabbed lists (view model, view, tests)
  - Files: `src/PressToShape.App/ViewModels/Editor/NewDocumentViewModel.cs`, `src/PressToShape.App/Views/Editor/NewDocumentView.axaml`, `src/PressToShape.App/Styles/Controls.axaml`, `tests/PressToShape.App.Tests/NewDocumentViewModelTests.cs`, `tests/PressToShape.App.Tests/NewDocumentViewHeadlessTests.cs`, `tests/PressToShape.App.Tests/NewDocumentDialogHostTests.cs`
  - View model: `SelectedGroup` (first group at start, changing it changes nothing else) and `CreateFromPresetCommand(preset)` (select, then create)
  - View: replace the preset buttons by a tab row for the groups and one list of the presets of the selected group (name and size per row). A single selection runs `SelectPresetCommand`, a double tap runs `CreateFromPresetCommand`. The selected row is highlighted from the item's `IsSelected`. Tab and row styles in `Controls.axaml` with theme resources only. The orientation buttons keep `Button.choice`. The window height may be reduced again if everything still fits
  - Tests: `SelectedGroup` starts on Paper, switching keeps preset and fields, `CreateFromPresetCommand` selects and creates (and does nothing for an invalid state), the view shows only the rows of the selected group (3 tabs change the rows), the selected row is highlighted again when its tab is shown, double tap creates, tablet touch-size test still passes
  - Update the existing view tests that expect all 12 preset buttons. Regenerate the code index and run `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`. Run the desktop app once and check the tabs
  - _Leverage: `NewDocumentPresetGroupViewModel`, `Button.choice` styles, `SettingsView` category `ListBox`, `NewDocumentViewHeadlessTests`_
  - _Requirements: R2.1 to R2.9, R7.2, R7.3_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer with MVVM experience | Task: Show the presets as tabbed lists as in the "Change 2026-12-02" section of design.md | Restrictions: No hardcoded colors or sizes, compiled bindings, no logic in code-behind, new texts get de.po entries, keep touch sizes of 48 dp on the tablet | Success: Build has no warnings, all tests pass, the desktop run shows tabs and one list at a time | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Change 2026-12-02: more European paper formats

- [x] 11. Extend the Paper presets
  - Files: `src/PressToShape.App/Workspace/DocumentPresets.cs`, `src/PressToShape.App/Translations/de.po`, `tests/PressToShape.App.Tests/DocumentPresetsTests.cs`, `tests/PressToShape.App.Tests/NewDocumentViewHeadlessTests.cs`
  - The Paper group gets, in this order: A0 3179x4494, A1 2245x3179, A2 1587x2245, A3 1123x1587, A4 794x1123, A5 559x794, A6 397x559, A7 280x397, A8 197x280, B4 945x1334, B5 665x945, B6 472x665, DL 416x831, C5 612x866, C6 431x612, SRA3 1209x1701, Letter 816x1056. The names are marked with `Localizer.N`; add a `de.po` entry for each new name (the names are the same in German, like "A4")
  - Tests: the exact table of the Paper group, every size valid and equal to the ISO mm size converted at 96 dpi and rounded (except Letter), the existing tests updated to the new order (the first row is A0, the headless test expecting `["A4", "A5", "A3", "Letter"]` changes), the Paper list scrolls (the list is shorter than its content) and the tabs stay visible
  - Run the desktop app once and scroll the Paper list. Regenerate the code index, run `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`
  - _Leverage: `DocumentPresets`, `DocumentPresetsTests`, `Localizer.N`_
  - _Requirements: R2.1, R2.3, R2.10_
  - _Prompt: Implement the task for spec start-dialog, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the European paper formats to the Paper group as in the requirements | Restrictions: Exactly the sizes and order above, no Folio, no change to the other groups, every new name in de.po | Success: Build has no warnings, all tests pass, the Paper list scrolls in the desktop run | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
