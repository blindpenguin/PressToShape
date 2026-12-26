# Tasks Document

- [x] 1. Press guard in the canvas
  - Files: `src/PressToShape.App/ViewModels/Editor/ICanvasPressGuard.cs` (new), `ViewModels/Editor/CanvasAreaViewModel.cs`,
    `tests/PressToShape.App.Tests/CanvasAreaViewModelPressGuardTests.cs` (new)
  - _Leverage: `ApplyTouch`, `TouchGestureStepType.CancelPress`, `RingMenu.Content`_
  - _Requirements: R2.1, R2.2, R2.3, R2.5, R2.7_
  - _Prompt: Implement the task for spec tablet-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer. Task: add `ICanvasPressGuard` and `CanvasAreaViewModel.PressGuard` as in design.md. Restrictions: no behavior change without a guard; ring menu, middle button and ruler drags unchanged. Success: tests show a claimed mouse, pen and finger press leaves document, selection and pen path alone, two fingers do not dismiss, a color pick is not claimed, the next press works. Set the task to [-] in tasks.md, log it with log-implementation, then set [x]._

- [x] 2. The panel claims presses
  - Files: `ViewModels/Tablet/TabletPanelViewModel.cs`, `ViewModels/Tablet/TabletShellViewModel.cs`,
    `tests/PressToShape.App.Tests/TabletPanelViewModelTests.cs`
  - _Leverage: `TabletPanelViewModel.Close`, `Tool`_
  - _Requirements: R1.5, R2.1, R2.4, R2.6_
  - _Prompt: Implement the task for spec tablet-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer. Task: implement `ICanvasPressGuard` in the panel view model and connect it in the tablet shell. Restrictions: tablet only. Success: tests cover every tool with the panel open and closed, and pending values are applied on dismiss. Set the task to [-] in tasks.md, log it with log-implementation, then set [x]._

- [x] 3. Keep the tab views
  - Files: `Views/Tablet/TabletPanelView.axaml`, `Views/Tablet/TabletPanelView.axaml.cs`, `ViewModels/Tablet/TabletPanelViewModel.cs`
  - _Leverage: `ViewLocator`, `HeadlessUi`_
  - _Requirements: R1.1, R1.3, R1.4_
  - _Prompt: Implement the task for spec tablet-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer. Task: one content control per tab, shown by the `Shows...` properties, remove `Content`, clear the focus when a focused control is hidden. Restrictions: no logic in the view beyond focus. Success: a headless test in `tests/PressToShape.App.Tests/TabletPanelViewTests.cs` (new) finds the same view instance and scroll position after reopening. Set the task to [-] in tasks.md, log it with log-implementation, then set [x]._

- [x] 4. Build the Properties view ahead
  - Files: `ViewModels/Tablet/TabletPanelViewModel.cs`, `Views/Tablet/TabletPanelView.axaml(.cs)`, `ViewModels/Tablet/TabletShellViewModel.cs`
  - _Leverage: the place in the shell that closes the gallery when a drawing opens_
  - _Requirements: R1.2_
  - _Prompt: Implement the task for spec tablet-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer. Task: `RequestPrepare` and `IsPreparing` as in design.md. Restrictions: once per run, never visible or hit-testable. Success: view model tests for once-only and for a tab opened meanwhile, headless test that the view exists and is not visible afterwards. Set the task to [-] in tasks.md, log it with log-implementation, then set [x]._

- [x] 5. Checks and device test
  - Files: `docs/index/`, `docs/tablet-usability.md`, `.spec-workflow/specs/tablet-panel/device-report.md` (new)
  - _Leverage: `dotnet test`, `dotnet format`, the index tool, adb_
  - _Requirements: all, non-functional performance and reliability_
  - _Prompt: Implement the task for spec tablet-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer. Task: build, test, format check, regenerate the index, then do the device checks of design.md in a release build and write the report. Restrictions: no emulator; leave the owner's drawings alone; temporary timing code is never committed; restore the debug build. Success: all checks pass and the report states measured times and what was not checked. Set the task to [-] in tasks.md, log it with log-implementation, then set [x]._
