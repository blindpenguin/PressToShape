# Tasks Document

- [x] 1. The saved switch
  - Files: `Workspace/PenPreferences.cs` (new), `Settings/AppSettings.cs`, `Workspace/EditorState.cs`, `tests/.../PenPreferencesTests.cs` (new)
  - _Leverage: `SnapPreferences`_
  - _Requirements: R1.1, R2.1, R2.3_
  - _Prompt: Implement the task for spec pen-only-drawing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer. Task: `PenPreferences` as in design.md. Restrictions: unknown settings are kept. Success: tests for unset, stored, damaged and unchanged writes. Set [-], log with log-implementation, then [x]._

- [x] 2. Fingers in the canvas
  - Files: `ViewModels/Editor/CanvasAreaViewModel.Pen.cs` (new), `ViewModels/Editor/CanvasAreaViewModel.cs`, `Views/Editor/CanvasAreaView.axaml.cs`, `tests/.../CanvasAreaViewModelPenOnlyTests.cs` (new)
  - _Leverage: `ApplyTouch`, `PressGuard`, `WatchLongPress`, `Tick`_
  - _Requirements: R1.3, R3, R4_
  - _Prompt: Implement the task for spec pen-only-drawing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer. Task: deferred finger presses, `TakesFocus` and the ruler rule as in design.md. Restrictions: no behavior change while the switch is off. Success: tests of design.md pass. Set [-], log with log-implementation, then [x]._

- [x] 3. The question
  - Files: `ViewModels/Editor/PenQuestion.cs` (new), `Services/IMessageDialogs.cs` and its two implementations, `ViewModels/MessageDialogViewModel.cs`, desktop dialog view, `CanvasAreaViewModel.Pen.cs`, `EditorShellViewModel.cs`, `tests/.../PenQuestionTests.cs` (new)
  - _Leverage: `MessageDialogViewModel` factories_
  - _Requirements: R2_
  - _Prompt: Implement the task for spec pen-only-drawing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer. Task: ask at the first pen press. Restrictions: the press draws nothing; texts translated. Success: tests for once per run, yes, no, dismissed. Set [-], log with log-implementation, then [x]._

- [x] 4. Switches and texts
  - Files: `SettingsViewModel`, canvas settings page, `StatusBarViewModel` and both status bar views, `MenuBarViewModel`, `Translations/de.po`
  - _Leverage: the snapping switches_
  - _Requirements: R1.1, R1.2_
  - _Prompt: Implement the task for spec pen-only-drawing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer. Task: the three switches. Restrictions: colors and sizes from the theme; unique mnemonics. Success: view model tests and translation tests pass. Set [-], log with log-implementation, then [x]._

- [x] 5. Manual, screenshots, index, device test
  - Files: `docs/manual/`, `docs/index/`, `docs/tablet-usability.md`, `.spec-workflow/specs/pen-only-drawing/device-report.md` (new)
  - _Leverage: the screenshot tool, adb_
  - _Requirements: all_
  - _Prompt: Implement the task for spec pen-only-drawing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer. Task: update the manual, render screenshots, run all checks, test on the tablet. Restrictions: no emulator; leave the owner's drawings alone; restore the setting's undecided state on the tablet so the owner sees the question. Success: checks pass and the report says what was not checked. Set [-], log with log-implementation, then [x]._
