# Tasks Document

- [x] 1. Pointer state and left shift of the canvas
  - File: src/PressToShape.App/Workspace/EditorState.cs
  - File: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs
  - File: tests/PressToShape.App.Tests/CanvasAreaViewModelSideShiftTests.cs (new)
  - `EditorState.SetViewport(width, height, leftShift = 0)`: set the size, shift pan x by -leftShift / 2 and apply the limit once
  - `CanvasAreaViewModel.ExpectLeftShift(double)`, used by the next width change; observable `IsPointerDown`, set before a press is handled, cleared on release and cancel
  - _Leverage: `ViewGeometry.Origin` and `ClampPan`, `EditorState.SetPan`_
  - _Requirements: R3.2, R3.3, R4.1_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the shift and the pointer state as in the design, with tests | Restrictions: No change of behavior without a shift; the desktop does not call ExpectLeftShift | Success: Tests show the artboard at the same screen place after a shift in both directions, the limit for a far-left pan, and IsPointerDown after press, release and cancel | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. Rename the floating bar to side bar
  - File: src/PressToShape.App/ViewModels/Tablet/SideBarViewModel.cs
  - File: src/PressToShape.App/Views/Tablet/SideBarView.axaml(.cs)
  - File: tests/PressToShape.App.Tests/SideBar*Tests.cs
  - Rename classes, files, the property of the shell and the tests; no change of behavior
  - _Leverage: `FloatingBarViewModel`, `FloatingBarView`_
  - _Requirements: R1.3, R2.1_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Rename with git mv and update all references and comments | Restrictions: Rename only; the classes BarNumberView and BarNumberViewModel and the style floatingBar of other bars keep their names | Success: Builds without warnings and all tests pass | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. New rules for showing, holding still and greying out
  - File: src/PressToShape.App/ViewModels/Tablet/SideBarViewModel.cs
  - File: tests/PressToShape.App.Tests/SideBarViewModelTests.cs
  - `IsVisible` depends only on having something to offer; `Content` and `IsVisible` hold while the pointer is down or a drag runs; new `IsEnabled` is false during crop, Simplify and the ring menu
  - _Leverage: `CanvasAreaViewModel.IsPointerDown`, `EditorState.IsDragInProgress`_
  - _Requirements: R3.1, R4.1, R4.2, R4.3, R4.4_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Write failing tests for the new rules first, then change Refresh | Restrictions: The content rules (Fitting) and the commands do not change | Success: Tests cover holding during press and drag, catching up after, staying with each panel open, greying out in the three cases and hiding without a setting | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Vertical layout of the column
  - File: src/PressToShape.App/Views/Tablet/SideBarView.axaml
  - File: src/PressToShape.App/Views/Tablet/BarNumberView.axaml
  - File: src/PressToShape.App/Styles/Controls.axaml and Styles/Theme.axaml
  - `Border.sideBar` of width `SideBarWidth`, vertical scroll, buttons top to bottom; value below the icon; swatch below the icon; flyouts and tooltips to the right; More last; bound IsEnabled
  - _Leverage: styles `Border.floatingBar`, `Button.barValue`, `ToolColumnBackgroundBrush`_
  - _Requirements: R2.2, R2.3, R2.4, R2.5, R2.6, R2.7, R4.4_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Turn the bar into the column as in the design | Restrictions: Sizes and colors only from Theme.axaml; keep accessible names, HoldName and KeepsEditing; no new texts | Success: The existing view tests pass, adjusted only for the new layout | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 5. Place the column in the tablet shell and keep the drawing in place
  - File: src/PressToShape.App/Views/Tablet/TabletShellView.axaml
  - File: src/PressToShape.App/Views/Tablet/TabletShellView.axaml.cs
  - File: tests/PressToShape.App.Tests/SideBarViewTests.cs
  - Columns `Auto,Auto,*`; report a move of the canvas cell with `ExpectLeftShift`, not on the first layout
  - _Leverage: task 1_
  - _Requirements: R1.1, R1.2, R1.3, R3.1, R3.2_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Place the column and report the shift, with headless tests | Restrictions: The properties panel and the other floating bars stay over the canvas | Success: Tests show the canvas narrower with the column, full width without, and the artboard at the same window position in both | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 6. Device check and notes
  - File: .spec-workflow/specs/tablet-side-bar/device-report.md (new)
  - File: docs/tablet-usability.md
  - On the tablet: no blinking while drawing, drawing stays put, popups, scrolling by finger and pen with the keyboard open, portrait and landscape; regenerate docs/index
  - _Leverage: earlier device reports_
  - _Requirements: R1.1, R2.6, R2.7, R3.2, R4.1_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Tester | Task: Build the Android release, install it, check and write down what was and was not checked; mark item 7 of tablet-usability.md | Restrictions: No emulator; leave the owner's drawings alone | Success: The report lists every check with its result; dotnet test, format check and the code index check pass | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 7. Color button rules in the view model
  - File: src/PressToShape.App/ViewModels/Tablet/SideBarViewModel.cs
  - File: tests/PressToShape.App.Tests/SideBarViewModelTests.cs
  - Flags ShowFill, ShowStroke, ShowBrush, ShowSketchColor after the table of the design; hidden when only More would be left
  - _Leverage: the existing Fitting and Refresh_
  - _Requirements: R3.1, R5.2, R5.3, R5.4, R5.5_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia view model developer | Task: Set which color buttons show and hide the column when only More is left, with a test per row of the design table | Restrictions: No Avalonia types; reuse the values of PropertiesViewModel | Success: The tests pass for every row and for holding still | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 8. Color buttons at the bottom of the tool column
  - File: src/PressToShape.App/Views/Tablet/ToolColorsView.axaml(.cs) (new)
  - File: TabletToolColumnViewModel, TabletToolColumnView, TabletShellViewModel; remove TabletColorSwatchViewModel/View, their tests, text and theme sizes
  - _Leverage: the color flyouts of SideBarView, ColorPickerView_
  - _Requirements: R5.1, R5.2, R5.5_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Show the color buttons in place of the swatch, each opening its picker to the right, with headless tests | Restrictions: Colors and sizes only from Theme.axaml; keep texts translated | Success: A tap opens the picker and not the Properties panel; the build has no warnings | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 9. Take the colors out of the column
  - File: src/PressToShape.App/Views/Tablet/SideBarView.axaml(.cs)
  - File: tests/PressToShape.App.Tests/SideBarViewTests.cs
  - _Leverage: task 8_
  - _Requirements: R2.1, R2.4_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Remove the color buttons and their flyout code from the column and move their tests to the new view | Restrictions: Change nothing else in the column | Success: The column has no color setting and all tests pass | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 10. Device check of the color buttons
  - File: .spec-workflow/specs/tablet-side-bar/device-report.md
  - On the tablet: each button opens its picker on screen in landscape and portrait, the right buttons per tool, nothing changes during a stroke; regenerate docs/index
  - _Leverage: the earlier report_
  - _Requirements: R5.1, R5.3, R5.5_
  - _Prompt: Implement the task for spec tablet-side-bar, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Tester | Task: Build the Android release, install it, check and add the results to the report | Restrictions: No emulator; leave the owner's drawings alone; never tap the reference buttons of the Layers panel | Success: The report lists every check; dotnet test, format check and the code index check pass | Instructions: set this task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._
