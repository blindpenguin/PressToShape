# Tasks Document

- [x] 1. Favorites preference and menu groups
  - Files: src/PressToShape.App/Workspace/ToolFavorites.cs, src/PressToShape.App/Workspace/ToolMenuGroups.cs, src/PressToShape.App/Settings/AppSettings.cs
  - Purpose: Store the two favorite sets and define the menu groups, with unit tests.
  - _Leverage: Workspace/PanelPreferences.cs, Workspace/ToolDefinitions.cs_
  - _Requirements: R1.3, R1.4, R4.3, R4.6, R4.7, R4.8_
  - _Prompt: Implement the task for spec tablet-tool-menu, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add ToolFavorites and ToolMenuGroups as in design.md, with tests ToolFavoritesTests and ToolMenuGroupsTests | Restrictions: Follow .claude/rules (no new packages, colors and sizes only in Theme.axaml, all texts translated in de.po, warnings are errors). Do only this task | Success: Defaults, the limit of six, order, two sets and damaged values are tested; each tool of a layer type is in exactly one group. Set the task to [-] before starting, log it with log-implementation, then set it to [x]._

- [x] 2. Menu and favorites view models
  - Files: src/PressToShape.App/ViewModels/Tablet/ToolMenuViewModel.cs, src/PressToShape.App/ViewModels/Tablet/FavoriteToolsViewModel.cs, src/PressToShape.App/Translations/de.po
  - Purpose: State of the menu (search, edit mode, pick, message) and of the floating buttons, with unit tests.
  - _Leverage: ViewModels/Editor/ToolboxViewModel.cs, ViewModels/LocalizedViewModel.cs_
  - _Requirements: R1, R2, R3.1, R3.2, R3.5, R4_
  - _Prompt: Implement the task for spec tablet-tool-menu, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add ToolMenuViewModel and FavoriteToolsViewModel as in design.md, with tests | Restrictions: Follow .claude/rules (no new packages, colors and sizes only in Theme.axaml, all texts translated in de.po, warnings are errors). Do only this task | Success: Search, edit mode, pin limit message, pick and close, layer change and language change are tested. Set the task to [-] before starting, log it with log-implementation, then set it to [x]._

- [x] 3. Press position on the canvas and proximity
  - Files: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs, src/PressToShape.App/Workspace/Proximity.cs
  - Purpose: Expose where a press or drag is, and a pure nearness test.
  - _Leverage: CanvasAreaViewModel pointer methods_
  - _Requirements: R3.4_
  - _Prompt: Implement the task for spec tablet-tool-menu, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add CanvasAreaViewModel.PressPosition and Proximity.IsWithin, with tests | Restrictions: Follow .claude/rules (no new packages, colors and sizes only in Theme.axaml, all texts translated in de.po, warnings are errors). Do only this task | Success: The position follows mouse, pen and finger and is null after release, cancel and the start of a two-finger gesture. Set the task to [-] before starting, log it with log-implementation, then set it to [x]._

- [x] 4. Views of the launcher, menu and favorites
  - Files: src/PressToShape.App/Views/Tablet/ToolLauncherView.axaml(.cs), src/PressToShape.App/Views/Tablet/ToolMenuView.axaml(.cs), src/PressToShape.App/Views/Tablet/FavoriteToolsView.axaml(.cs)
  - Purpose: The three new views with their sizes; the color buttons stand horizontally in the launcher.
  - _Leverage: Views/Tablet/ToolColorsView, Controls/ToolToggleButton, Styles/Theme.axaml_
  - _Requirements: R1.1, R1.2, R1.5, R2.1, R2.5, R3.1, R3.4, R5.2_
  - _Prompt: Implement the task for spec tablet-tool-menu, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add the three views, adapt ToolColorsView to a row and add the sizes and styles | Restrictions: Follow .claude/rules (no new packages, colors and sizes only in Theme.axaml, all texts translated in de.po, warnings are errors). Do only this task | Success: The views compile with compiled bindings, icon-only buttons have accessible names, texts are in de.po. Set the task to [-] before starting, log it with log-implementation, then set it to [x]._

- [x] 5. Put the new views into the shell and remove the columns
  - Files: src/PressToShape.App/Views/Tablet/TabletShellView.axaml(.cs), src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs
  - Purpose: Wire menu, favorites and launcher; close the menu by backdrop, Back and Escape; delete the columns, tool groups, their tests and unused sizes and the sideways shift.
  - _Leverage: ActionsBackdrop and Back handling in the shell_
  - _Requirements: R1.7, R3.3, R5.1, R5.3_
  - _Prompt: Implement the task for spec tablet-tool-menu, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Wire the new views and view models into the tablet shell and remove everything listed under Removed in design.md; adapt the tests and add headless tests | Restrictions: Follow .claude/rules (no new packages, colors and sizes only in Theme.axaml, all texts translated in de.po, warnings are errors). Do only this task | Success: dotnet test passes; a tap on the canvas closes the menu without drawing; favorites do not move with the settings toolbar; the canvas has the full width. Set the task to [-] before starting, log it with log-implementation, then set it to [x]._

- [x] 6. Landscape only
  - Files: src/PressToShape.App/Views/Tablet/TabletShellView.axaml(.cs), src/PressToShape.Android/MainActivity.cs, src/PressToShape.App/Translations/de.po
  - Purpose: The "Turn your tablet" layer and the orientation lock.
  - _Leverage: TabletShellView root panel, OpenFlyoutTracker_
  - _Requirements: R6_
  - _Prompt: Implement the task for spec tablet-tool-menu, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia and .NET Android developer | Task: Add the portrait layer and SensorLandscape, with headless tests | Restrictions: Follow .claude/rules (no new packages, colors and sizes only in Theme.axaml, all texts translated in de.po, warnings are errors). Do only this task | Success: The layer shows exactly while height exceeds width, flyouts close, and the drawing is unchanged after turning back. Set the task to [-] before starting, log it with log-implementation, then set it to [x]._

- [x] 7. Index, checks and device test
  - Files: docs/index/, .spec-workflow/specs/tablet-tool-menu/device-report.md
  - Purpose: Regenerate the code index, run all checks and test on the tablet.
  - _Leverage: tools/PressToShape.CodeIndex, .claude/rules/project-overview.md_
  - _Requirements: all_
  - _Prompt: Implement the task for spec tablet-tool-menu, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Regenerate docs/index, run dotnet test, the format check and an Android Release build, test on the real tablet (never an emulator) and write the device report | Restrictions: Follow .claude/rules (no new packages, colors and sizes only in Theme.axaml, all texts translated in de.po, warnings are errors). Do only this task | Success: All checks pass and the report says what was and was not checked on the device. Set the task to [-] before starting, log it with log-implementation, then set it to [x]._
