# Tasks Document

- [x] 1. Built-in default palette
  - Files: src/PressToShape.Core/Documents/DefaultPalette.cs, tests/PressToShape.Core.Tests/Documents/DefaultPaletteTests.cs
  - The 32 colors of the design table, unique and opaque.
  - _Leverage: Documents/Document.cs_
  - _Requirements: R1.1_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: The 32 colors of the design table, unique and opaque. See design.md and requirements R1.1. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: Documents/Document.cs | _Requirements: R1.1 | Success: DefaultPalette.Colors holds the 32 colors; tests check count and uniqueness; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 2. Palette store
  - Files: src/PressToShape.App/Settings/IPaletteStore.cs, src/PressToShape.App/Settings/JsonPaletteStore.cs, tests/PressToShape.App.Tests/JsonPaletteStoreTests.cs
  - PaletteData, Load (never throws, reports damaged data) and Save (throws IOException), limits and format of the design.
  - _Leverage: Settings/JsonFileSettingsStore.cs, Services/LocalFileStore.cs, Core/IO/PaletteFile.cs_
  - _Requirements: R8.1, R8.2, R8.3_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: PaletteData, Load (never throws, reports damaged data) and Save (throws IOException), limits and format of the design. See design.md and requirements R8.1, R8.2, R8.3. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: Settings/JsonFileSettingsStore.cs, Services/LocalFileStore.cs, Core/IO/PaletteFile.cs | _Requirements: R8.1, R8.2, R8.3 | Success: round trip, damaged, too large and invalid entries are tested without touching the user's folder beyond a temporary one; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 3. Palette library
  - Files: src/PressToShape.App/Workspace/PaletteLibrary.cs, tests/PressToShape.App.Tests/PaletteLibraryTests.cs
  - All, Default, Find, FreeName, Add, Replace, Rename, Delete, Duplicate, SetColors, SetDefault, Save.
  - _Leverage: Workspace/DrawingNames.cs, tasks 1-2_
  - _Requirements: R1.2, R1.3, R2.4, R5.2-R5.4, R6.3, R6.4_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: All, Default, Find, FreeName, Add, Replace, Rename, Delete, Duplicate, SetColors, SetDefault, Save. See design.md and requirements R1.2, R1.3, R2.4, R5.2-R5.4, R6.3, R6.4. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: Workspace/DrawingNames.cs, tasks 1-2 | _Requirements: R1.2, R1.3, R2.4, R5.2-R5.4, R6.3, R6.4 | Success: every rule of the listed requirements has a test with a fake store; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 4. Default palette for new drawings
  - Files: src/PressToShape.App/Services/FileServices.cs, src/PressToShape.App/AppLayout.cs, src/PressToShape.App/Workspace/DocumentFileService.cs (also EditorShellViewModel, PictureDrawing, GalleryViewModel as needed)
  - Add the store to FileServices (null offers only the built-in palette) and give every new drawing the default palette; opened files keep theirs; a new drawing is not dirty.
  - _Leverage: DocumentFileService.ReplaceWithNewDocument, Workspace/PictureDrawing.cs_
  - _Requirements: R2.1, R2.2, R2.3_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add the store to FileServices (null offers only the built-in palette) and give every new drawing the default palette; opened files keep theirs; a new drawing is not dirty. See design.md and requirements R2.1, R2.2, R2.3. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: DocumentFileService.ReplaceWithNewDocument, Workspace/PictureDrawing.cs | _Requirements: R2.1, R2.2, R2.3 | Success: tests cover app start, New, picture drawings and opening a file; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 5. Questions for name and clash
  - Files: src/PressToShape.App/Services/IMessageDialogs.cs, src/PressToShape.App/ViewModels/MessageDialogViewModel.cs, src/PressToShape.App/Views/MessageDialogView.axaml (and both implementations, fakes)
  - AskPaletteNameAsync with a text field (empty name cannot be confirmed) and AskPaletteClashAsync(canReplace); German texts.
  - _Leverage: AskPaletteImportAsync_
  - _Requirements: R4.3, R5.1, R5.3_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: AskPaletteNameAsync with a text field (empty name cannot be confirmed) and AskPaletteClashAsync(canReplace); German texts. See design.md and requirements R4.3, R5.1, R5.3. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: AskPaletteImportAsync | _Requirements: R4.3, R5.1, R5.3 | Success: view model tests for both questions; works in window and overlay; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 6. Load and save in the palette menu
  - Files: src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Palette.cs, src/PressToShape.App/ViewModels/Editor/PaletteMenuCommands.cs, src/PressToShape.App/Views/Editor/PropertiesView.axaml(.cs)
  - Load palette submenu and Save palette… with clash handling, history step Load palette, save errors shown, German texts.
  - _Leverage: Workspace/PaletteFileService.cs, tasks 3 and 5_
  - _Requirements: R3.1-R3.4, R4.1-R4.4, R5.1-R5.3, R8.3_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Load palette submenu and Save palette… with clash handling, history step Load palette, save errors shown, German texts. See design.md and requirements R3.1-R3.4, R4.1-R4.4, R5.1-R5.3, R8.3. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: Workspace/PaletteFileService.cs, tasks 3 and 5 | _Requirements: R3.1-R3.4, R4.1-R4.4, R5.1-R5.3, R8.3 | Success: command tests and a headless menu test pass; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 7. Shared color editor
  - Files: src/PressToShape.App/Views/Editor/ColorEditorView.axaml(.cs), src/PressToShape.App/Views/Editor/ColorPickerView.axaml(.cs), src/PressToShape.App/Styles/ColorPicker.axaml
  - Move color view and hex field into ColorEditorView; its swatch tab shows the drawing palette, with No swatches when empty, and can be hidden. Behavior of the picker otherwise unchanged.
  - _Leverage: ColorPickerView, ColorPickerPopupTests_
  - _Requirements: R7.1-R7.4_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Move color view and hex field into ColorEditorView; its swatch tab shows the drawing palette, with No swatches when empty, and can be hidden. Behavior of the picker otherwise unchanged. See design.md and requirements R7.1-R7.4. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: ColorPickerView, ColorPickerPopupTests | _Requirements: R7.1-R7.4 | Success: existing picker tests pass and new headless tests cover the swatch tab from tool column, Properties and tablet; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 8. Palettes settings view model
  - Files: src/PressToShape.App/ViewModels/Editor/PalettesSettingsPageViewModel.cs, src/PressToShape.App/ViewModels/Editor/SettingsViewModel*.cs, src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Settings.cs
  - Working copy of the library: import, delete, rename, duplicate, add/change/remove color, default; OK saves, Cancel drops; Restore defaults only resets the default.
  - _Leverage: SettingsViewModel, PaletteFileService (share the import messages), task 3_
  - _Requirements: R6.2-R6.6, R5.1_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Working copy of the library: import, delete, rename, duplicate, add/change/remove color, default; OK saves, Cancel drops; Restore defaults only resets the default. See design.md and requirements R6.2-R6.6, R5.1. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: SettingsViewModel, PaletteFileService (share the import messages), task 3 | _Requirements: R6.2-R6.6, R5.1 | Success: view model tests cover every action, OK and Cancel; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 9. Palettes settings page
  - Files: src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml(.cs), tests/PressToShape.App.Tests/PalettesSettingsPageViewTests.cs
  - List on top, colors and buttons below, fitting both layouts; color changes use ColorEditorView without swatch tab; dialogs and pickers opened from settings appear above it; German texts; sizes in Theme.axaml.
  - _Leverage: Views/Editor/GeneralSettingsPageView.axaml, tasks 7-8_
  - _Requirements: R6.1-R6.5_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: List on top, colors and buttons below, fitting both layouts; color changes use ColorEditorView without swatch tab; dialogs and pickers opened from settings appear above it; German texts; sizes in Theme.axaml. See design.md and requirements R6.1-R6.5. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: Views/Editor/GeneralSettingsPageView.axaml, tasks 7-8 | _Requirements: R6.1-R6.5 | Success: headless tests pass in the desktop window and the tablet settings view; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 10. Manual, screenshots, index
  - Files: docs/manual/appearance.md, tools/PressToShape.Screenshots/Shots.cs, docs/index/
  - Describe the default palette, Load, Save, the settings page and the swatch tab; render screenshots; regenerate the index.
  - _Leverage: .claude/rules/user-manual.md_
  - _Requirements: R1-R7_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Describe the default palette, Load, Save, the settings page and the swatch tab; render screenshots; regenerate the index. See design.md and requirements R1-R7. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: .claude/rules/user-manual.md | _Requirements: R1-R7 | Success: manual matches behavior; dotnet test, format check and index check pass; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._

- [x] 11. Device check
  - Files: .spec-workflow/specs/palette-library/device-report.md
  - Check on the tablet over adb, including dialogs above the settings; list the Linux checks for the owner. No emulator. Remove only test data you created.
  - _Leverage: palette-import-export/device-report.md_
  - _Requirements: R1-R8_
  - _Prompt: Implement the task for spec palette-library, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Check on the tablet over adb, including dialogs above the settings; list the Linux checks for the owner. No emulator. Remove only test data you created. See design.md and requirements R1-R8. | Restrictions: Follow the project rules in .claude/rules; no new packages; do nothing outside this task. | _Leverage: palette-import-export/device-report.md | _Requirements: R1-R8 | Success: report states what passed, failed and was not checked; build and tests pass without new warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation when done, then mark it [x]._
