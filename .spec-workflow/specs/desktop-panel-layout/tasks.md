# Tasks Document

- [x] 1. Panel preferences and width calculation
  - Files: `src/PressToShape.App/Workspace/PanelPreferences.cs (new)`, `src/PressToShape.App/Workspace/PanelWidths.cs (new)`, `src/PressToShape.App/Settings/AppSettings.cs`, `tests/PressToShape.App.Tests/PanelPreferencesTests.cs (new)`, `tests/PressToShape.App.Tests/PanelWidthsTests.cs (new)`
  - Store left panel visibility and wanted width (default visible, 330, clamped 280-520). Pure PanelWidths: keep the canvas at least 300, take the missing space from both panels equally, never below 280; a hidden panel counts as 0.
  - _Leverage: AlignPreferences.cs, AlignPreferencesTests.cs_
  - _Requirements: R2_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer of settings and pure logic | Task: Store left panel visibility and wanted width (default visible, 330, clamped 280-520). Pure PanelWidths: keep the canvas at least 300, take the missing space from both panels equally, never below 280; a hidden panel counts as 0. | Restrictions: Do not change other settings or lose unknown entries | _Leverage: AlignPreferences.cs, AlignPreferencesTests.cs | _Requirements: R2 | Success: Tests cover defaults, damaged values, clamping, save and reload, the hidden panel and a 900 px window. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 2. Align target view model
  - Files: `src/PressToShape.App/ViewModels/Editor/AlignTargetViewModel.cs (new)`, `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs`, `src/PressToShape.App/Views/Editor/PropertiesView.axaml`
  - Move the Align to entries and choice out of PropertiesViewModel, so Properties and the toolbar share them. Behavior and language change stay the same.
  - _Leverage: PropertiesViewModel.cs (AlignTargets), AlignPreferences.cs_
  - _Requirements: R5.3, R8_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Move the Align to entries and choice out of PropertiesViewModel, so Properties and the toolbar share them. Behavior and language change stay the same. | Restrictions: No visible change; do not add new texts | _Leverage: PropertiesViewModel.cs (AlignTargets), AlignPreferences.cs | _Requirements: R5.3, R8 | Success: Existing Properties and tablet tests pass, adjusted only for the moved members, and the choice and language change are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 3. Hide command sections and drop the Properties tab
  - Files: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs`, `src/PressToShape.App/Views/Editor/InspectorView.axaml`, `src/PressToShape.App/ViewModels/Editor/InspectorViewModel.cs`
  - Add ShowCommandSections (default true) gating ShowAlign, ShowPathOperations and ShowQuickActions. Remove the Properties tab from InspectorView (desktop only) and map tab index 0 to Layers, without removing InspectorTab.Properties. The desktop shell turns this on in task 6.
  - _Leverage: InspectorViewModelTests.cs, PropertiesSectionsTests.cs_
  - _Requirements: R3.1, R4, R8_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Add ShowCommandSections (default true) gating ShowAlign, ShowPathOperations and ShowQuickActions. Remove the Properties tab from InspectorView (desktop only) and map tab index 0 to Layers, without removing InspectorTab.Properties. The desktop shell turns this on in task 6. | Restrictions: The tablet must not change | _Leverage: InspectorViewModelTests.cs, PropertiesSectionsTests.cs | _Requirements: R3.1, R4, R8 | Success: Tests cover the flag both ways and the index mapping. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 4. Toolbar buttons and Align to dropdown
  - Files: `src/PressToShape.App/ViewModels/Desktop/ToolbarViewModel.cs`, `src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs`, `tests/PressToShape.App.Tests/ToolbarViewModelTests.cs`
  - Add the groups Union, Difference, Intersection, Exclusion, Combine and Group, Ungroup bound to the menu commands, and expose AlignTargetViewModel. Reuse the existing translated names.
  - _Leverage: ToolbarButtonViewModel.cs, PathMenuCommands.cs, ObjectMenuCommands.cs_
  - _Requirements: R5_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Add the groups Union, Difference, Intersection, Exclusion, Combine and Group, Ungroup bound to the menu commands, and expose AlignTargetViewModel. Reuse the existing translated names. | Restrictions: No second command definitions | _Leverage: ToolbarButtonViewModel.cs, PathMenuCommands.cs, ObjectMenuCommands.cs | _Requirements: R5 | Success: Tests show each button runs its menu command and follows its enabled state. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 5. Toolbar overflow control
  - Files: `src/PressToShape.App/Workspace/ToolbarOverflow.cs (new)`, `src/PressToShape.App/Controls/OverflowToolbar.cs (new)`, `tests/PressToShape.App.Tests/ToolbarOverflowTests.cs (new)`
  - Pure function for how many groups fit (reserve the button only if not all fit) and a control that moves whole groups from the end into the flyout of a '…' button and back, after the layout pass, with cached widths. The button has a translated accessible name and is keyboard reachable.
  - _Leverage: OpenFlyoutTracker.cs, ToolGroupButton.cs, localization.md, headless tests with HeadlessUi_
  - _Requirements: R6_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia custom control developer | Task: Pure function for how many groups fit (reserve the button only if not all fit) and a control that moves whole groups from the end into the flyout of a '…' button and back, after the layout pass, with cached widths. The button has a translated accessible name and is keyboard reachable. | Restrictions: No new packages; no layout loop; new texts go into de.po; colors and sizes only in Theme.axaml | _Leverage: OpenFlyoutTracker.cs, ToolGroupButton.cs, localization.md, headless tests with HeadlessUi | _Requirements: R6 | Success: Unit tests cover the boundaries; headless tests show groups moving both ways and a moved button still running its command. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 6. Toolbar view and shell wiring of the sections
  - Files: `src/PressToShape.App/Views/Desktop/ToolbarView.axaml`, `src/PressToShape.App/Styles/Theme.axaml`, `src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs`
  - Put the toolbar groups in OverflowToolbar with a fixed width dropdown next to the align buttons. In the desktop shell set ShowCommandSections to false and select Layers at start. Add missing German texts to de.po.
  - _Leverage: ToolbarView.axaml, DesktopShellViewModelTests.cs_
  - _Requirements: R3.2, R4, R5, R6_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia view developer | Task: Put the toolbar groups in OverflowToolbar with a fixed width dropdown next to the align buttons. In the desktop shell set ShowCommandSections to false and select Layers at start. Add missing German texts to de.po. | Restrictions: No hardcoded colors or sizes | _Leverage: ToolbarView.axaml, DesktopShellViewModelTests.cs | _Requirements: R3.2, R4, R5, R6 | Success: Build and tests pass; a headless test at 900 px reaches every control; the sections are hidden on desktop only. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7. Left panel, menu toggle and F4
  - Files: `src/PressToShape.App/Views/Desktop/DesktopShellView.axaml`, `src/PressToShape.App/Views/Desktop/DesktopShellView.axaml.cs`, `src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs`, `src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs`
  - Add the Properties column and splitter, apply PanelWidths, save the width after a user splitter move (mouse or keyboard), add TogglePropertiesCommand on F4, make Window > Properties a checkable item and let Text > Font and Character Panel show the panel. Move focus to the shell when a focused panel is hidden.
  - _Leverage: PanelPreferences, PanelWidths, MenuItemViewModel.Toggle, DesktopShellKeyBindingTests.cs_
  - _Requirements: R1, R2, R3.3_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia view developer | Task: Add the Properties column and splitter, apply PanelWidths, save the width after a user splitter move (mouse or keyboard), add TogglePropertiesCommand on F4, make Window > Properties a checkable item and let Text > Font and Character Panel show the panel. Move focus to the shell when a focused panel is hidden. | Restrictions: The tablet must not change; shrinking must not overwrite the saved width. Four files because the menu and view share one command | _Leverage: PanelPreferences, PanelWidths, MenuItemViewModel.Toggle, DesktopShellKeyBindingTests.cs | _Requirements: R1, R2, R3.3 | Success: Headless tests cover panel order, hiding without splitter, F4, width save; menu tests cover the toggle and Font items. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 8. Steering documents
  - Files: `.spec-workflow/steering/product.md`, `.spec-workflow/steering/structure.md`
  - Describe the desktop layout as menu, toolbar, tool column, Properties panel, canvas, tabbed panel (Layers, Assets, History), status bar. Request approval for each through the approvals tool (category steering) and wait.
  - _Leverage: approved requirements_
  - _Requirements: R7_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Describe the desktop layout as menu, toolbar, tool column, Properties panel, canvas, tabbed panel (Layers, Assets, History), status bar. Request approval for each through the approvals tool (category steering) and wait. | Restrictions: Change only the layout sentences | _Leverage: approved requirements | _Requirements: R7 | Success: Both documents approved in the dashboard. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 9. Checks, code index and desktop run
  - Files: `docs/index/ (generated)`
  - Run dotnet build, dotnet test and dotnet format --verify-no-changes, regenerate the code index, then check on the desktop: splitter drag, restart, narrow window, dropdown inside the flyout, German texts. Report what was and was not checked.
  - _Leverage: .claude/rules/code-index.md, memory notes on manual runs_
  - _Requirements: R1-R8_
  - _Prompt: Implement the task for spec desktop-panel-layout, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Run dotnet build, dotnet test and dotnet format --verify-no-changes, regenerate the code index, then check on the desktop: splitter drag, restart, narrow window, dropdown inside the flyout, German texts. Report what was and was not checked. | Restrictions: No emulator; do not commit unless asked | _Leverage: .claude/rules/code-index.md, memory notes on manual runs | _Requirements: R1-R8 | Success: All commands pass and the manual results are reported. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._
