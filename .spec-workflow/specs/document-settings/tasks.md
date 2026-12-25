# Tasks Document

- [x] 1. Resize the artboard around an anchor in Core
  - Files: Core/Documents/Document.cs, Core/History/HistoryStepType.cs, Core tests
  - ResizeArtboard moving shapes and guides; new history step type and its translated name
  - _Leverage: ShapeTree.Translate_
  - _Requirements: R3, R4.1, R4.2_
  - _Prompt: Implement the task for spec document-settings, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement design Core with tests for every anchor, containers, hidden and locked shapes and guides. | Restrictions: No UI code in Core. | _Leverage: ShapeTree.Translate | _Requirements: R3, R4.1, R4.2 | Success: Core tests pass and an unchanged size returns the same document. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 2. Share the size text handling
  - Files: App/Workspace/SizeText.cs, NewDocumentViewModel.cs, tests
  - Move parsing, formatting, conversion and the error text out of NewDocumentViewModel
  - _Leverage: DocumentSize, NumberParsing_
  - _Requirements: R2.2_
  - _Prompt: Implement the task for spec document-settings, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Extract SizeText as designed. | Restrictions: No change of behavior in New Document. | _Leverage: DocumentSize, NumberParsing | _Requirements: R2.2 | Success: The existing New Document tests pass unchanged. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 3. Document Settings view model
  - Files: App/ViewModels/Editor/DocumentSettingsViewModel.cs, Settings/AppSettings.cs, tests
  - Fields, unit, orientation, anchor, exact values, remembered unit
  - _Leverage: SizeText, ISettingsStore_
  - _Requirements: R2, R3.1_
  - _Prompt: Implement the task for spec document-settings, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Implement the view model of the design with unit tests. | Restrictions: No Avalonia controls in the view model. | _Leverage: SizeText, ISettingsStore | _Requirements: R2, R3.1 | Success: Tests cover untouched values, validation, unit memory and cancel. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 4. Dialog view, window and overlay
  - Files: Views/Editor/DocumentSettingsView, Views/Desktop/DocumentSettingsWindow, ViewModels/Tablet/DocumentSettingsDialogHost, Services dialogs, TabletShellView, AppLayout, Theme.axaml, de.po, headless test
  - Anchor grid with accessible names, default and cancel keys, Back closes the overlay
  - _Leverage: The Export dialog classes and views_
  - _Requirements: R1.2, R2.1, R3.1_
  - _Prompt: Implement the task for spec document-settings, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Build the dialog like the Export dialog. | Restrictions: Colors and sizes only in Theme.axaml; all texts translated. | _Leverage: The Export dialog classes and views | _Requirements: R1.2, R2.1, R3.1 | Success: Headless test passes and the dialog is wired for both layouts. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 5. Menu entries and command
  - Files: EditorShellViewModel, FileMenuCommands, MenuBarViewModel, OverflowMenuViewModel, FileServices, tests
  - Command with guard, finish text edit and pen path, one undo step, fit the view
  - _Leverage: FitToWindow, EditorState.Edit, the export command_
  - _Requirements: R1, R4_
  - _Prompt: Implement the task for spec document-settings, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Add the command and both menu entries with shell tests. | Restrictions: No other menu changes. | _Leverage: FitToWindow, EditorState.Edit, the export command | _Requirements: R1, R4 | Success: Shell tests of the design pass, including menu completeness. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 6. Manual, screenshots, gap document, code index, final checks
  - Files: docs/manual/, docs/feature-gap.md, docs/index/, tools/PressToShape.Screenshots
  - Document the dialog, update limitations, render screenshots, run all checks
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: R1-R4_
  - _Prompt: Implement the task for spec document-settings, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer and technical writer | Task: Update the documents and run build, tests, format, index and manual checks. | Restrictions: Describe only what works; report unchecked points. | _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex | _Requirements: R1-R4 | Success: All checks pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._
