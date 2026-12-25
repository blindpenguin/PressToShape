# Tasks Document

- [x] 1. Wire the Mask button
  - Files: EditorShellViewModel.cs, InspectorViewModel.cs, PropertiesViewModel.cs, PropertiesView.axaml, tests
  - Pass MaskMenuCommands to the Properties view model
  - Button with a MenuFlyout of four entries
  - _Leverage: MaskMenuCommands, the stroke cap flyout_
  - _Requirements: R1_
  - _Prompt: Implement the task for spec visible-controls-cleanup, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Implement design R1 with a view model test and a headless view test. | Restrictions: No new texts, no logic in code-behind. | _Leverage: MaskMenuCommands, the stroke cap flyout | _Requirements: R1 | Success: The flyout has the four entries bound to their commands. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 2. Remove the entries without a function
  - Files: MenuBarViewModel.cs, PropertiesView.axaml, de.po, MenuBarViewModelTests.cs
  - Document Settings, Stroke to Path, Simplify, the alignment and Dashes buttons
  - Tests: every menu item has a command, no stray separators
  - _Leverage: MenuBarViewModelTests, OverflowMenuViewModel_
  - _Requirements: R2_
  - _Prompt: Implement the task for spec visible-controls-cleanup, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Remove the entries of design R2 (not Assets) and add the two menu tests. | Restrictions: Change nothing else in the menus. | _Leverage: MenuBarViewModelTests, OverflowMenuViewModel | _Requirements: R2 | Success: The new tests pass for the desktop menu bar and the tablet overflow menu. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 3. Remove the Assets tab
  - Files: InspectorView.axaml, InspectorViewModel.cs, InspectorTab.cs, TabletPanelViewModel.cs, PlaceholderPanel*, de.po, tests
  - Remove the tab, its menu entry and the unused placeholder panel
  - _Leverage: InspectorViewModel.SelectedTabIndex_
  - _Requirements: R2_
  - _Prompt: Implement the task for spec visible-controls-cleanup, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Remove the Assets tab and everything only it used. | Restrictions: No dead code; the Layers and History tabs behave as before. | _Leverage: InspectorViewModel.SelectedTabIndex | _Requirements: R2 | Success: Build without warnings and the tab tests pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 4. Manual, screenshots, gap document, code index, final checks
  - Files: docs/manual/, docs/feature-gap.md, docs/index/
  - Update the pages that mention Assets, render the screenshots, run all checks and look at the desktop app
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: R1, R2_
  - _Prompt: Implement the task for spec visible-controls-cleanup, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer and technical writer | Task: Update the documents and run build, tests, format, index and manual checks. | Restrictions: Describe only what works; report unchecked points. | _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex | _Requirements: R1, R2 | Success: All checks pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._
