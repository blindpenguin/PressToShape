# Tasks Document

Every code task ends with `dotnet build` and `dotnet test` without new warnings. New texts go into `de.po` in the task that adds them.

- [x] 1. Palette file formats
  - Files: `src/PressToShape.Core/IO/PaletteFile.cs`, `tests/PressToShape.Core.Tests/IO/PaletteFileTests.cs`
  - `PaletteFile.Read` and `Write` for GPL and HEX, with `PaletteFormat`, `PaletteReadResult` and the limits
  - _Leverage: src/PressToShape.Core/IO/ProjectFile.cs, src/PressToShape.Core/Shapes/Color.cs_
  - _Requirements: R2.2, R2.3, R2.4, R2.5, R2.6, R2.7, R4.3, R4.4_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Write PaletteFile as described in the design, with unit tests | Restrictions: No Avalonia, no exceptions for bad file content, XML doc comments on public API | _Leverage: ProjectFile.cs result pattern, Color | _Requirements: R2.2-R2.7, R4.3, R4.4 | Success: Tests cover both formats, CRLF, byte order mark, alpha, duplicates, each error with its line number, 256 and 257 colors, binary input and a round trip. Set the task to [-] in tasks.md first, log it with log-implementation, then set [x]_

- [x] 2. Palette changes on the document
  - Files: `src/PressToShape.Core/Documents/Document.cs`, `tests/PressToShape.Core.Tests/Documents/DocumentPaletteTests.cs`
  - `AddSwatches` and `ReplacePalette`, returning the same instance when nothing changes
  - _Leverage: Document.AddSwatch, Document.RemoveSwatchAt_
  - _Requirements: R3.3, R3.4, R3.7_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the two methods with tests | Restrictions: Keep the no-duplicate rule of Palette | _Leverage: Document.AddSwatch | _Requirements: R3.3, R3.4, R3.7 | Success: Tests show order, skipped duplicates, more than 256 allowed, same instance on no change. Set [-] first, log with log-implementation, then set [x]_

- [x] 3. Palette file dialogs
  - Files: `src/PressToShape.App/Services/IFileDialogs.cs`, `AvaloniaFileDialogs.cs`, `tests/PressToShape.App.Tests/FileServiceFakes.cs`
  - `PickPaletteToOpenAsync`, `PickPaletteToSaveAsync` and `PickedPaletteTarget`
  - _Leverage: PickImportAsync, BuildSaveOptions_
  - _Requirements: R2.1, R4.1, R4.2_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add both pickers as in the design, using SaveFilePickerWithResultAsync, and the fake | Restrictions: No MIME types on the open filter, translate filter names and titles | _Leverage: AvaloniaFileDialogs | _Requirements: R2.1, R4.1, R4.2 | Success: Save options are tested for paths and picker references. Set [-] first, log with log-implementation, then set [x]_

- [x] 4. Add, Replace or Cancel question
  - Files: `Services/IMessageDialogs.cs`, `ViewModels/MessageDialogViewModel.cs`, `Services/AvaloniaMessageDialogs.cs`, `Services/OverlayMessageDialogs.cs`, `FileServiceFakes.cs` (one interface change needs them together)
  - `AskPaletteImportAsync` and `PaletteImportChoice`
  - _Leverage: MessageDialogViewModel.ForChangedFile_
  - _Requirements: R3.2, R3.5_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add the question to both dialog implementations and the fake | Restrictions: Add is the default button, closing counts as Cancel, escapeCancels as in the other questions | _Leverage: ForChangedFile | _Requirements: R3.2, R3.5 | Success: View model test covers buttons, results, default and cancel; German texts present. Set [-] first, log with log-implementation, then set [x]_

- [x] 5. Import and export actions
  - Files: `Workspace/PaletteFileService.cs`, `tests/PressToShape.App.Tests/PaletteFileServiceTests.cs`; small additions in `HistoryStepType.cs`, `HistoryStepNames.cs`, `DocumentFileService.cs`
  - The two flows of the design, history step "Import palette", `SuggestedName` made internal
  - _Leverage: DocumentFileService.ExportAsync, IFileStore, the test fakes_
  - _Requirements: R2.1, R2.5, R2.6, R3.1-R3.7, R4.1, R4.2, R4.5, R4.6_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Write PaletteFileService as described in the design, with tests | Restrictions: No Avalonia types, always release picked files, never change a picker reference's name | _Leverage: DocumentFileService | _Requirements: R2.1, R2.5, R2.6, R3, R4 | Success: Tests cover every row of the design's error table, Add, Replace, Cancel, one undo step, format choice, appended extension, release and unchanged unsaved state. Set [-] first, log with log-implementation, then set [x]_

- [x] 6. Commands
  - Files: `ViewModels/Editor/PaletteMenuCommands.cs`, `EditorShellViewModel.cs`, `PaletteViewModel.cs` (pass-through in `InspectorViewModel.cs`, `PropertiesViewModel.cs`)
  - _Leverage: MaskMenuCommands_
  - _Requirements: R1.1, R1.2, R1.3_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Create the commands in the shell and pass them to PaletteViewModel | Restrictions: Disabled default, no file logic in view models | _Leverage: MaskMenuCommands | _Requirements: R1 | Success: Shell tests show Export is disabled for an empty palette and follows undo, in both shells. Set [-] first, log with log-implementation, then set [x]_

- [x] 7. Menu button
  - Files: `Views/Editor/PropertiesView.axaml`, `PropertiesView.axaml.cs`, a headless test in `tests/PressToShape.App.Tests`
  - Icon button with `MenuFlyout` by the Palette label
  - _Leverage: swatch context menu, CanvasFocus.RestoreAfterFlyout, TouchSizes_
  - _Requirements: R1.1, R1.2_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia XAML developer | Task: Add the button and menu | Restrictions: No colors or sizes in the view, translated tooltip and automation name, explore with docs/index first | _Leverage: PropertiesView.axaml | _Requirements: R1.1, R1.2 | Success: Headless test finds the button and both items bound to the commands, with a touch-sized button on the tablet. Set [-] first, log with log-implementation, then set [x]_

- [x] 8. Manual, screenshots and code index
  - Files: `docs/manual/appearance.md`, `docs/manual/images/`, `docs/index/`
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: Usability_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Describe import and export in the Palette paragraph, render screenshots, regenerate the code index | Restrictions: Describe only what works | _Requirements: Usability | Success: Manual, screenshot and index checks pass. Set [-] first, log with log-implementation, then set [x]_

- [-] 9. Check on the real desktop and tablet
  - Files: `.spec-workflow/specs/palette-import-export/device-report.md`
  - Linux dialogs (including switching the file type), tablet dialogs over `adb`, menu in the floating panel, Back key
  - _Leverage: .spec-workflow/specs/tablet-gui-shell/device-report.md_
  - _Requirements: R1.2, R2.1, R4.1, Verification_
  - _Prompt: Implement the task for spec palette-import-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Tester | Task: Run the app on Linux and on the connected tablet and record the results | Restrictions: Never use an emulator, say what was not checked | _Requirements: R1.2, R2.1, R4.1 | Success: Report written; any deviation from the design is raised with the user. Set [-] first, log with log-implementation, then set [x]_
