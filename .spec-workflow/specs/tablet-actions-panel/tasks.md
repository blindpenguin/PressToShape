# Tasks Document

Notes for every task:
- Requirement IDs (`R3.2` is Requirement 3, criterion 2) refer to `requirements.md`. Component names refer to `design.md`.
- Follow `.claude/rules/`: compiled bindings with `x:DataType`, no Avalonia types in view models, colors and sizes only in `Styles/Theme.axaml`, "type" rather than "kind", warnings are errors. Every new text goes into `Translations/de.po` in the same task. Headless test classes carry `[Collection(HeadlessUi.CollectionName)]` and never block the UI thread.
- Tests: xUnit, `Method_Scenario_Expected`, arrange/act/assert, deterministic. Search `.spec-workflow/specs/*/Implementation Logs/` before writing code.
- After each task the build is warning-free and `dotnet test` passes. Old and new exist side by side until task 7.
- If anything is unclear or the design does not work, stop and ask the owner with the question tool. No new NuGet packages. Do not commit unless the owner asks.

- [x] 1. Action, section and tab view models
  - Files: `src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs`, `tests/PressToShape.App.Tests/ActionsTabViewModelTests.cs`
  - Add `ActionsTabViewModel`, `ActionsSectionViewModel` and `ActionViewModel` as in design.md. `ActionViewModel` wraps a `MenuItemViewModel`, takes a close action, and its command closes first, then runs the item. Its `CanExecute` follows the item. Headings take an optional translation context.
  - Purpose: the testable model of one button, heading and tab
  - _Leverage: `MenuItemViewModel`, `LocalizedViewModel`_
  - _Requirements: R1.4, R4.2, R4.3, R4.4, R5.5_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add `ActionsTabViewModel`, `ActionsSectionViewModel` and `ActionViewModel` as in design.md. `ActionViewModel` wraps a `MenuItemViewModel`, takes a close action, and its command closes first, then runs the item. Its `CanExecute` follows the item. Headings take an optional translation context. | Restrictions: Do not change MenuItemViewModel beyond what is needed; no Avalonia control types | _Leverage: `MenuItemViewModel`, `LocalizedViewModel` | _Requirements: R1.4, R4.2, R4.3, R4.4, R5.5 | Success: Tests cover close-before-run order, unavailable command not run and panel not closed, CanExecute change raised, check state, language change, accessible name with and without a duplicate label. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. ActionsPanelViewModel with the contents
  - Files: `src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs`, `src/PressToShape.App/Translations/de.po`, `tests/PressToShape.App.Tests/ActionsPanelViewModelTests.cs`
  - Build the six tabs, headings and commands of R3 as data, with `IsOpen`, `ToggleCommand`, `Close`, `CurrentTab` (starts at File) and `SelectTabCommand`. Add the new msgids of design.md, with "Group" in context "heading".
  - Purpose: the contents and state of the panel
  - _Leverage: `OverflowMenuViewModel` (item list and constructor), command groups of `EditorShellViewModel`, `LayerCommands`, `MirrorCommands.MakeCentered`, `MenuItemViewModel.LanguageItems`_
  - _Requirements: R2.1-R2.4, R3, R4.1, R4.5_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Build the six tabs, headings and commands of R3 as data, with `IsOpen`, `ToggleCommand`, `Close`, `CurrentTab` (starts at File) and `SelectTabCommand`. Add the new msgids of design.md, with "Group" in context "heading". | Restrictions: Same commands and message ids as the desktop menus; keep the file under 400 lines | _Leverage: `OverflowMenuViewModel` (item list and constructor), command groups of `EditorShellViewModel`, `LayerCommands`, `MirrorCommands.MakeCentered`, `MenuItemViewModel.LanguageItems` | _Requirements: R2.1-R2.4, R3, R4.1, R4.5 | Success: A test asserts per tab the exact headings, labels and order of R3 and that each button runs its command; remembered tab and German texts are tested. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. ActionsPanelView
  - Files: `src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml`, `src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml.cs`, `src/PressToShape.App/Styles/Theme.axaml`, `tests/PressToShape.App.Tests/ActionsPanelViewTests.cs`
  - Six equal tabs with wrapping text, a scrolling area with headings and two columns of buttons, `ToolToggleButton` for checkable actions, scroll to top on opening and on a tab change. Sizes (`ActionsPanelWidth` = 560 and others) in Theme.axaml.
  - Purpose: the panel as approved in the mockup
  - _Leverage: `ToolToggleButton`, theme brushes, `.touch` styles, `HeadlessUi`_
  - _Requirements: R2.2, R2.4, R2.5, R5.1-R5.6_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Six equal tabs with wrapping text, a scrolling area with headings and two columns of buttons, `ToolToggleButton` for checkable actions, scroll to top on opening and on a tab change. Sizes (`ActionsPanelWidth` = 560 and others) in Theme.axaml. | Restrictions: No hardcoded colors; code-behind only for scrolling | _Leverage: `ToolToggleButton`, theme brushes, `.touch` styles, `HeadlessUi` | _Requirements: R2.2, R2.4, R2.5, R5.1-R5.6 | Success: Headless tests: at 1280x800 (minus toolbar) every tab fits without scrolling in English and German, targets are at least 48x48, no text is cut off, a low window scrolls with the tabs staying. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Shell view model: open panel and Back
  - Files: `src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs`, `tests/PressToShape.App.Tests/TabletShellViewModelTests.cs`
  - Add the `Actions` property next to `OverflowMenu`. `RequestBackAsync` closes an open panel after the dialogs and before the tool flyouts and side panel. Opening the panel closes tool column flyouts.
  - Purpose: wire the panel into the shell
  - _Leverage: `RequestBackAsync`, `Column.CloseFlyouts`_
  - _Requirements: R1.3_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add the `Actions` property next to `OverflowMenu`. `RequestBackAsync` closes an open panel after the dialogs and before the tool flyouts and side panel. Opening the panel closes tool column flyouts. | Restrictions: Keep the existing order of the other Back cases | _Leverage: `RequestBackAsync`, `Column.CloseFlyouts` | _Requirements: R1.3 | Success: Tests show Back closes only the panel and opening it closes an open tool flyout. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 5. Overlay, Escape and the toolbar button
  - Files: `src/PressToShape.App/Views/Tablet/TabletShellView.axaml`, `src/PressToShape.App/Views/Tablet/TabletShellView.axaml.cs`, `src/PressToShape.App/ViewModels/Tablet/TabletToolbarViewModel.cs`, `src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml`, `src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml.cs`, `tests/PressToShape.App.Tests/TabletViewsTests.cs`
  - Add the backdrop and the panel to the shell view (below the dialog hosts), handle Escape with `BackRequestGuard`, and make the "..." button toggle the panel and show it as open. Remove the flyout, its styles and the toolbar's flyout tracking. Update the toolbar tests for the new constructor argument. This switches the app over, so it is one task although it has more than three files.
  - Purpose: the panel replaces the menu on screen
  - _Leverage: `ToolToggleButton`, `BackRequestGuard`, the existing dialog host panels_
  - _Requirements: R1.1, R1.2, R1.3, R4.2_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Add the backdrop and the panel to the shell view (below the dialog hosts), handle Escape with `BackRequestGuard`, and make the "..." button toggle the panel and show it as open. Remove the flyout, its styles and the toolbar's flyout tracking. Update the toolbar tests for the new constructor argument. This switches the app over, so it is one task although it has more than three files. | Restrictions: The status bar keeps its own flyout handling; the desktop layout is untouched | _Leverage: `ToolToggleButton`, `BackRequestGuard`, the existing dialog host panels | _Requirements: R1.1, R1.2, R1.3, R4.2 | Success: Headless tests: button opens and closes, backdrop press closes without reaching the canvas, Escape closes, a press on an unavailable button keeps the panel open. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 6. Move the menu tests to the panel
  - Files: `tests/PressToShape.App.Tests/MaskMenuTests.cs`, `tests/PressToShape.App.Tests/MirrorMenuTests.cs`, `tests/PressToShape.App.Tests/LiveShapeMenuTests.cs`, `tests/PressToShape.App.Tests/MenuCompletenessTests.cs`, `tests/PressToShape.App.Tests/TabletToolbarViewModelTests.cs`
  - Point the tablet assertions of these tests at the panel. A mechanical change, so more than three files.
  - Purpose: keep the coverage before the old class goes
  - _Leverage: `ActionsPanelViewModelTests`_
  - _Requirements: R3, R4.1_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Test engineer | Task: Point the tablet assertions of these tests at the panel. A mechanical change, so more than three files. | Restrictions: Do not weaken an assertion; desktop assertions stay | _Leverage: `ActionsPanelViewModelTests` | _Requirements: R3, R4.1 | Success: No test other than those of the old class uses OverflowMenu, and all pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 7. Remove the overflow menu
  - Files: `src/PressToShape.App/ViewModels/Tablet/OverflowMenuViewModel.cs`, `tests/PressToShape.App.Tests/OverflowMenuViewModelTests.cs`, `src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs`
  - Delete the old view model, its tests and the `OverflowMenu` property. Also drop `FlyoutMaxHeight` from Theme.axaml if unused, obsolete entries from de.po, and comments that name the overflow menu.
  - Purpose: no dead code
  - _Leverage: Search for `OverflowMenu`, `FlyoutMaxHeight`, "overflow menu"_
  - _Requirements: R3_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Delete the old view model, its tests and the `OverflowMenu` property. Also drop `FlyoutMaxHeight` from Theme.axaml if unused, obsolete entries from de.po, and comments that name the overflow menu. | Restrictions: `OverflowToolbar` is an unrelated desktop control and stays | _Leverage: Search for `OverflowMenu`, `FlyoutMaxHeight`, "overflow menu" | _Requirements: R3 | Success: Nothing refers to the old menu, build and tests pass, format check is clean. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 8. Documents and code index
  - Files: `docs/manual/files.md`, `docs/index/`, `.spec-workflow/steering/structure.md`
  - Say "actions panel (the ⋮ button)" in the manual. Change "overflow menu" in structure.md through the steering approval. Regenerate the code index and the manual screenshots, and keep changed pictures.
  - Purpose: documents match the app
  - _Leverage: `.claude/rules/code-index.md`, `.claude/rules/user-manual.md`_
  - _Requirements: R1.1_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Say "actions panel (the ⋮ button)" in the manual. Change "overflow menu" in structure.md through the steering approval. Regenerate the code index and the manual screenshots, and keep changed pictures. | Restrictions: Only the named wording changes; never edit the index by hand | _Leverage: `.claude/rules/code-index.md`, `.claude/rules/user-manual.md` | _Requirements: R1.1 | Success: Manual, steering (approved) and index are current. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 9. Device check on the tablet
  - Files: `.spec-workflow/specs/tablet-actions-panel/device-check.md`
  - Install on the owner's tablet over adb and check open and close, Back, every tab in German and English, fit with the system bars, both themes. Record results and list what only the owner can judge (finger and pen feel).
  - Purpose: verify on real hardware
  - _Leverage: `tablet-gui-shell/device-report.md`; never use an emulator_
  - _Requirements: R1, R2.5, R5_
  - _Prompt: Implement the task for spec tablet-actions-panel, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Tester | Task: Install on the owner's tablet over adb and check open and close, Back, every tab in German and English, fit with the system bars, both themes. Record results and list what only the owner can judge (finger and pen feel). | Restrictions: Real device only; do not report unchecked items as passed | _Leverage: `tablet-gui-shell/device-report.md`; never use an emulator | _Requirements: R1, R2.5, R5 | Success: Every item is recorded as passed, failed or for the owner. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._
