# Tasks Document

- [x] 1. Preset the stroke width
  - Files: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs`, `tests/PressToShape.App.Tests/PropertiesViewModelTests.cs`, `tests/PressToShape.App.Tests/DefaultAppearanceTests.cs`
  - The stroke width field edits the preset when nothing is selected; opacity stays disabled
  - _Leverage: PropertiesViewModel.SetColorNow, EditorState.DefaultAppearance_
  - _Requirements: R1_
  - _Prompt: Implement the task for spec new-shape-presets, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Enable the stroke width field with nothing selected as in design.md, with tests. Read requirements.md and design.md first. | Restrictions: No change for a selection; no preset opacity; brush width untouched. | _Leverage: PropertiesViewModel.SetColorNow | _Requirements: R1 | Success: Drawn rectangle and pen path get the preset width, no history step for the preset, tests pass. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. Swap and reset colours
  - Files: `src/PressToShape.Core/History/HistoryStepType.cs`, `src/PressToShape.App/Workspace/HistoryStepNames.cs`, `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs` (plus `de.po` and tests)
  - `SwapColors()` and `ResetColors()` for the selection or the preset, one step each
  - _Leverage: PropertiesViewModel.SetColorNow, SelectionEditor.Apply, Appearance.Default_
  - _Requirements: R3_
  - _Prompt: Implement the task for spec new-shape-presets, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add swap and reset as in design.md, with tests for selection, preset, gradient, none and no-change. | Restrictions: Do not change width, cap, join, dashes or opacity. | _Leverage: SetColorNow, SelectionEditor.Apply | _Requirements: R3 | Success: One named history step per action, none without change, tests pass. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. Swatches view model
  - Files: `src/PressToShape.App/ViewModels/Editor/SwatchesViewModel.cs`, `ToolboxViewModel.cs`, `EditorShellViewModel.cs` (plus tests)
  - Commands with their enabled state; replace the placeholder commands and their test
  - _Leverage: ViewModels/Tablet/TabletColorSwatchViewModel.cs_
  - _Requirements: R2.1, R2.4, R2.5, R3_
  - _Prompt: Implement the task for spec new-shape-presets, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add SwatchesViewModel and wire it into the toolbox as in design.md. | Restrictions: No colour logic of its own. | _Leverage: TabletColorSwatchViewModel | _Requirements: R2.1, R2.4, R2.5, R3 | Success: Commands disabled when fill and stroke do not apply; tests pass. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Shared colour picker view
  - Files: `src/PressToShape.App/Views/Editor/ColorPickerView.axaml`, `ColorPickerView.axaml.cs`, `PropertiesView.axaml(.cs)`
  - Move the flyout content and its code-behind; add the optional "None" button
  - _Leverage: the Fill and Stroke flyouts of PropertiesView_
  - _Requirements: R2.2, R2.3_
  - _Prompt: Implement the task for spec new-shape-presets, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Extract ColorPickerView as in design.md and use it in both flyouts of PropertiesView. | Restrictions: The Properties panel behaves and looks as before. Compiled bindings. | _Leverage: PropertiesView flyouts | _Requirements: R2.2, R2.3 | Success: PropertiesViewColorTests pass, no duplicated picker markup. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 5. Working toolbox squares
  - Files: `src/PressToShape.App/Views/Editor/SwatchesView.axaml(.cs)`, `ToolboxView.axaml`, `Styles/Theme.axaml` (plus `de.po` and a headless test)
  - Fill square and stroke ring with flyout, none and mixed states
  - _Leverage: ColorPickerView, PaintBrushConverter, TabletColorSwatchView_
  - _Requirements: R2_
  - _Prompt: Implement the task for spec new-shape-presets, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Make the toolbox squares show and edit fill and stroke as in design.md, with a headless test. | Restrictions: Colours and sizes only from Theme.axaml; tooltips and accessible names. | _Leverage: ColorPickerView, PaintBrushConverter | _Requirements: R2 | Success: Picking and "None" from the toolbox work; test passes. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 6. Manual, screenshots, index and verification
  - Files: `docs/manual/appearance.md`, `docs/manual/images/`, `docs/index/`
  - Run build, all tests, format check; try the feature in the real app
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: R1-R3_
  - _Prompt: Implement the task for spec new-shape-presets, first run spec-workflow-guide to get the workflow guide then implement the task: Role: developer | Task: Describe the width preset and the toolbox squares in the manual, render screenshots, regenerate the index, run all checks and a GUI check on a private display. | Restrictions: Describe only what works; no emulator. | _Leverage: tools | _Requirements: R1-R3 | Success: Build without warnings, tests and format check pass, manual matches the app. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._
