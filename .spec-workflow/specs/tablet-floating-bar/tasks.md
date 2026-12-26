# Tasks Document

- [x] 1. Slider drags and brush settings in the properties view model
  - File: src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Drag.cs (new)
  - File: tests/PressToShape.App.Tests/PropertiesViewModelDragTests.cs (new)
  - _Leverage: the opacity drag, Preview/CommitPreview_
  - _Requirements: R3.2, R3.3, R6.3_
  - _Prompt: Implement the task for spec tablet-floating-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Drags for stroke width and font size, and the brush width and color that also change one selected line. | Restrictions: The panel behaves as before. | Success: Tests: one step per drag, defaults without a selection, brush with and without a selected line. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 2. Floating bar view models
  - File: src/PressToShape.App/ViewModels/Tablet/FloatingBarViewModel.cs (new), BarNumberViewModel.cs (new)
  - File: tests/PressToShape.App.Tests/FloatingBarViewModelTests.cs (new)
  - _Leverage: PropertiesViewModel, NodeEditor, TabletPanelViewModel_
  - _Requirements: R1.3, R1.4, R2, R3, R4, R5.1, R7_
  - _Prompt: Implement the task for spec tablet-floating-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Content and visibility table, commands, number items, More. | Restrictions: Reuse the panel's rules; no copies. | Success: Tests cover every row of R1.3, each reason to hide, node buttons with both tools, More. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 3. Floating bar view in the tablet shell
  - File: src/PressToShape.App/Views/Tablet/FloatingBarView.axaml(.cs) (new)
  - File: src/PressToShape.App/Views/Tablet/TabletShellView.axaml, ViewModels/Tablet/TabletShellViewModel.cs
  - File: src/PressToShape.App/Styles, Translations/de.po
  - _Leverage: floatingBar style, ColorPickerView flyout, localization rules_
  - _Requirements: R1.1, R1.2, R6, R7_
  - _Prompt: Implement the task for spec tablet-floating-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: The bar with number popups and color flyouts, top center. | Restrictions: Colors and sizes only from Theme.axaml; desktop unchanged. | Success: Headless test shows the bar; translation tests pass. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 4. Keep text editing and scroll the panel to a section
  - File: src/PressToShape.App/Controls/TextEditorControl.cs
  - File: src/PressToShape.App/Views/Editor/PropertiesView.axaml(.cs)
  - File: tests/PressToShape.App.Tests/FloatingBarViewTests.cs (new)
  - _Leverage: OnBoxLostFocus_
  - _Requirements: R5.2, R7.1_
  - _Prompt: Implement the task for spec tablet-floating-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Focus in the bar does not end editing; More scrolls the panel to the section. | Restrictions: Focus elsewhere still ends editing. | Success: Headless tests for both; docs/index regenerated. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 6. Format the text being edited
  - File: src/PressToShape.App/Workspace/TextEditSession.cs, TextEditResult.cs
  - File: src/PressToShape.App/ViewModels/Editor/PropertiesViewModel (text and color parts), CanvasAreaViewModel.Text.cs
  - File: tests/PressToShape.App.Tests/TextEditFormatTests.cs (new)
  - _Leverage: TextOperations.SetFormat, the measuring of the draft, TextEditResult_
  - _Requirements: R5.1, R5.2_
  - _Prompt: Implement the task for spec tablet-floating-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: While a text is edited, size, bold, italic, alignment and text color change the draft, show at once, and are recorded with the content as one step, also in the recovery copy. | Restrictions: Behavior without a running edit is unchanged. More than three files are touched, one change. | Success: Tests: each setting on a new and an existing text, one undo step, a format-only edit is recorded, a point text is measured again. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 5. Device check
  - File: .spec-workflow/specs/tablet-floating-bar/device-report.md, docs/tablet-usability.md
  - _Leverage: adb, Release build_
  - _Requirements: R1, R2, R3, R4, R5, R6, R7_
  - _Prompt: Implement the task for spec tablet-floating-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA developer | Task: Install, check with adb, have the owner try it, record it. | Restrictions: No emulator. Only delete own scratch drawings. | Success: The report says what passed and what was not checked. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._
