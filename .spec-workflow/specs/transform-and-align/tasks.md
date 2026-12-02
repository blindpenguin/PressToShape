# Tasks Document

Notes for every task:
- Requirement IDs (`R2.3` is Requirement 2, criterion 3) refer to `requirements.md`. Component names refer to `design.md`. If the design does not work for a task, stop and ask the owner.
- Core code goes in `src/PressToShape.Core` (public types with XML docs, no Avalonia, no `ILocalizer`). App code goes in `src/PressToShape.App`, tests in `tests/PressToShape.Core.Tests` and `tests/PressToShape.App.Tests`. Do not change the heads or add any NuGet package.
- Follow `.claude/rules/` (`csharp.md`, `avalonia-mvvm.md`, `localization.md`, `testing-and-quality.md`): compiled bindings with `x:DataType`, no Avalonia types in view models or `Workspace/`, one type per file, `internal` types in App, no hardcoded colors or sizes in views, avoid the word "kind" when "type" works. Keep the build warning-free. Headless test classes carry `[Collection(HeadlessUi.CollectionName)]` and never block the UI thread.
- Translatable texts: `ILocalizer.T("English")`, `Localizer.N("English")` in data tables, `{loc:T 'English'}` in XAML. Every new text goes into `Translations/de.po` in the same task (`TranslationConsistencyTests` fail on missing or obsolete entries and on clashing mnemonics).
- Tests: xUnit, `Method_Scenario_Expected`, arrange/act/assert, deterministic. Existing tests that break because of a task are updated in that task. Search `.spec-workflow/specs/*/Implementation Logs/` before writing code. Tests count as extra files next to the 1 to 3 files of a task.
- If a task cannot build without another one, say so and do them together, and log them separately.
- Build and test: `dotnet build src/PressToShape.Desktop`, `dotnet build tests/PressToShape.App.Tests`, `dotnet test`, `dotnet format --verify-no-changes`. Regenerate the code index in `docs/index/` after code changes (task 15). Do not commit unless the owner asks.

## Core

- [x] 1. `ShapeMirroring`
  - Files: `src/PressToShape.Core/Shapes/ShapeMirroring.cs`, `tests/PressToShape.Core.Tests/Shapes/ShapeMirroringTests.cs`
  - Public static `MirrorX(Shape)`: rectangle swaps left and right corner radii, ellipse unchanged, path maps every anchor and handle x to `1 - x` (box, node types and node order unchanged), text unchanged, group throws `ArgumentException`
  - Tests: rectangle radii swap, ellipse unchanged, path nodes and handles mirror with the box unchanged, node types kept, open and compound paths, mirror twice is the identity, text unchanged, group throws, null throws
  - Purpose: mirror one shape left to right in its own unrotated frame
  - _Leverage: `RectangleShape`, `CornerRadii`, `PathShape`, `PathNode`, `SubPath`, `PathReversal` (as a pattern for rebuilding sub-paths)_
  - _Requirements: R2.3, R2.4, R2.6_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Create ShapeMirroring as in design.md with ShapeMirroringTests | Restrictions: No Avalonia, immutable results, keep ids, names, flags and appearance, XML docs on public members | Success: Core build has no warnings, ShapeMirroringTests and all Core tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. History step types and names
  - Files: `src/PressToShape.Core/History/HistoryStepType.cs`, `src/PressToShape.App/Workspace/HistoryStepNames.cs`, `src/PressToShape.App/Translations/de.po`
  - New step types `RotateQuarter`, `Flip`, `AlignShapes`, `DistributeShapes` with XML docs, and their translated names (for example "Rotate 90°", "Flip", "Align", "Distribute")
  - Tests: the existing test that every `HistoryStepType` has a name (extend it if it does not exist), `TranslationConsistencyTests`
  - Purpose: named history entries for the new commands
  - _Leverage: `HistoryStepType`, `HistoryStepNames`, the names of `GroupShapes` and `ChangeRotation`_
  - _Requirements: R1.5, R2.7, R3.8, R4.5_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the four step types and their names and German translations | Restrictions: Do not renumber or reorder existing values in a way that breaks tests, follow the existing naming | Success: Build has no warnings, step name tests and TranslationConsistencyTests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Workspace (pure logic)

- [x] 3. Rotate 90° and flip math
  - Files: `src/PressToShape.App/Workspace/FlipAxis.cs`, `src/PressToShape.App/Workspace/SelectionTransforms.Quarter.cs`, `tests/PressToShape.App.Tests/SelectionTransformsQuarterTests.cs`
  - Make `SelectionTransforms` a `partial` class. `RotateQuarter(shapes, frame, clockwise)` calls `TurnAround` with ±90. `Flip(shapes, frame, FlipAxis)` mirrors each shape's center on the axis through the frame center, applies `ShapeMirroring.MirrorX` (not to text), sets rotation to -θ (horizontal) or 180-θ (vertical), and for text sets rotation to -θ on both axes. Results that are not finite return the input list (existing `Guarded` and `Result`)
  - Tests: rotate one shape (also one that is already rotated), several shapes as one unit, four turns are the identity, clockwise then counterclockwise is the identity; flip rectangle, ellipse and path on both axes (compare the world geometry with the mirrored geometry, using `PathShape.WithRotationApplied`), flip of a rotated shape, text keeps its glyphs and gets a mirrored box and -θ, two flips are the identity, flip of several shapes as a unit, non-finite result returns the input
  - Purpose: the math of rotate 90° and flip
  - _Leverage: `SelectionTransforms.TurnAround`, `Guarded`, `Result`, `SelectionGeometry.FrameOf`, `ShapeMirroring`_
  - _Requirements: R1.1, R1.2, R1.3, R1.7, R2.1, R2.2, R2.3, R2.4, R2.6_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer with geometry knowledge | Task: Add RotateQuarter and Flip as in design.md with SelectionTransformsQuarterTests | Restrictions: Pure functions, no Avalonia, keep SelectionTransforms.cs under 400 lines by using the new partial file, change nothing about existing methods | Success: Build has no warnings, the new tests and all existing SelectionTransforms tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. Align and distribute math
  - Files: `src/PressToShape.App/Workspace/AlignType.cs`, `src/PressToShape.App/Workspace/DistributeAxis.cs`, `src/PressToShape.App/Workspace/SelectionAlignment.cs`, `tests/PressToShape.App.Tests/SelectionAlignmentTests.cs`
  - `Align(unitBounds, target, type)` and `Distribute(unitBounds, axis)` return one offset per unit, `SelectionBounds(unitBounds)` the common bounds. Offsets below 1e-9 are 0. Distribute sorts by center on the axis (ties keep input order), keeps the first and last, equal gaps that may be negative, fewer than three units give zero offsets
  - Tests: each align type to the selection bounds and to an artboard box, units of different sizes, rotated units by their bounds, already aligned gives zero offsets, distribute with 3 and 5 units, unsorted input keeps the result in input order, overlap gives a negative gap, two units give zero offsets, the other axis never moves
  - Purpose: the offsets for align and distribute
  - _Leverage: `Bounds`, `SelectionGeometry` (bounds of units), `Snapper` as a pattern for pure offset math_
  - _Requirements: R3.1, R3.2, R3.3, R3.4, R3.8, R3.9, R4.1, R4.2, R4.3, R4.5_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Create SelectionAlignment and the two enums as in design.md with SelectionAlignmentTests | Restrictions: Pure functions, no Avalonia, no mutation of input, one type per file | Success: Build has no warnings, SelectionAlignmentTests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Settings

- [x] 5. Align target setting
  - Files: `src/PressToShape.App/Workspace/AlignTarget.cs`, `src/PressToShape.App/Workspace/AlignPreferences.cs`, `src/PressToShape.App/Settings/AppSettings.cs`
  - `AlignTarget` (Selection, Artboard). `AlignPreferences` with `Target`, `Changed`, `InMemory()`, read from and saved to `AppSettings.AlignTarget` (raw `JsonElement?`, the text `"selection"` or `"artboard"`). A missing, damaged or unknown value gives Selection and does not change the file; a real change is saved at once
  - Tests: in the next task (6)
  - Purpose: the remembered align target
  - _Leverage: `SnapPreferences` (`ReadBool`, `Set`, `Changed`, `InMemory`, `NoStore`), `AppSettings`_
  - _Requirements: R5.1, R5.2, R5.3_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Create AlignPreferences following the SnapPreferences pattern | Restrictions: Keep unknown settings entries, do not add a package, no Avalonia in Workspace | Success: Build has no warnings, existing settings tests still pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 6. Tests and wiring of the align target
  - Files: `src/PressToShape.App/Workspace/EditorState.cs`, `src/PressToShape.App/Workspace/EditorState.Align.cs`, `tests/PressToShape.App.Tests/AlignPreferencesTests.cs`
  - `EditorState.Align` exposes the preferences, created where `Snapping` is created (constructor parameter with an in-memory default, like `snapping`), and the shell passes the file-backed instance
  - Tests: default is Selection, set Artboard saves and a new instance reads it back, damaged value and unknown text give Selection, `Changed` fires only on a real change, other settings entries survive a save
  - Purpose: give the editor the align target and prove the setting works
  - _Leverage: `EditorState.Snapping`, `EditorState.Snapping.cs`, tests of `SnapPreferences`_
  - _Requirements: R5.2, R5.3_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Wire AlignPreferences into EditorState and write AlignPreferencesTests | Restrictions: Same construction pattern as Snapping, do not change existing constructor callers more than necessary | Success: Build has no warnings, AlignPreferencesTests and all existing EditorState tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Editor commands

- [x] 7. `SelectionEditor` commands
  - Files: `src/PressToShape.App/Workspace/SelectionEditor.Transform.cs` (new partial; make `SelectionEditor` partial), `src/PressToShape.App/Workspace/SelectionEditor.cs`, `tests/PressToShape.App.Tests/SelectionEditorTransformTests.cs`
  - `RotateQuarter(clockwise)` and `Flip(axis)` through `ApplyTransformWithFrame`. `AlignSelection(type)` and `DistributeSelection(axis)` through a private `MoveUnits`: units are the selected shapes without a selected ancestor, bounds are `RotatedBounds`, the target is the artboard box or the common bounds by `State.Align.Target`, and each unit's leaves (`SelectedTransformLeaves` of the unit) move by its offset. One history step each, none if nothing changes. Add `CanRotate`, `CanFlip`, `CanAlign`, `CanDistribute` (rules of R3.6, R3.7, R4.4)
  - Tests: one undo step each and the selection stays, no step when already aligned or distributed, align to selection and to artboard, a group is one unit and its leaves move together, a live shape moves through its children, a selected group together with a selected member counts as one unit, locked and hidden shapes are untouched, the Can* rules for 0, 1, 2, 3 units and both targets, undo restores the document
  - Purpose: run the four commands on the selection
  - _Leverage: `SelectionEditor.ApplyTransformWithFrame`, `ReplaceShapes`, `SelectionQueries.SelectedShapes`, `SelectedTransformLeaves`, `SelectionTransforms.Move`, `SelectionAlignment`_
  - _Requirements: R1.4, R1.5, R1.6, R2.5, R2.7, R2.8, R3.5, R3.6, R3.7, R3.8, R3.9, R4.4, R4.5, R4.6_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the four commands and the Can* rules as in design.md with SelectionEditorTransformTests | Restrictions: Keep SelectionEditor.cs under 400 lines through the partial, no math in the editor, use the existing Edit and history, do not select anything new | Success: Build has no warnings, the new tests and all SelectionEditor tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Shell commands
  - Files: `src/PressToShape.App/ViewModels/Editor/ObjectMenuCommands.cs`, `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs`, `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Transform.cs`
  - `ObjectMenuCommands` gets `RotateClockwise`, `RotateCounterclockwise`, `FlipHorizontal`, `FlipVertical`, `AlignLeft`, `AlignCenter`, `AlignRight`, `AlignTop`, `AlignMiddle`, `AlignBottom`, `DistributeHorizontally`, `DistributeVertically`. The shell makes `RelayCommand`s with can-execute from the `SelectionEditor` Can* rules, notified on selection, document and `State.Align` changes and busy changes, in the pattern of `GroupCommand` (including the guard while a canvas action or text edit runs, R6.7). Update `RingMenuContent`, `OverflowMenuViewModel` and other constructors of `ObjectMenuCommands` only as far as the new parameters need
  - Tests: in the next task (9)
  - Purpose: the commands every layout can bind
  - _Leverage: `EditorShellViewModel` (Group, Arrange), `NotifyObjectCommands`, `ObjectMenuCommands`_
  - _Requirements: R6.5, R6.7_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and MVVM developer | Task: Add the twelve commands as in design.md | Restrictions: Follow the pattern of the Group and Arrange commands, no math in the view model, keep EditorShellViewModel.cs from growing by using the new partial file | Success: Build has no warnings, existing shell and menu tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. Tests of the shell commands
  - Files: `tests/PressToShape.App.Tests/EditorShellTransformCommandsTests.cs`
  - Test the commands through the shell
  - Tests: every command is disabled with no selection, rotate and flip are enabled with one object, align with Selection target needs two units and with Artboard one, distribute needs three whatever the target, a changed target updates the enabled state at once, running a command changes the document and the history name, a command does not run while a text edit or a canvas action is in progress
  - Purpose: prove the commands and their enabled states
  - _Leverage: existing shell view model tests (for example the Group and Arrange command tests)_
  - _Requirements: R3.6, R3.7, R4.4, R5.4, R6.5, R6.7_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Write EditorShellTransformCommandsTests | Restrictions: Deterministic, fakes only, no dialogs, follow the existing test helpers | Success: All new tests pass with no warnings | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Menus, toolbar, panel, shortcuts

- [x] 10. Desktop menu
  - Files: `src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs`, `src/PressToShape.App/Translations/de.po`, `tests/PressToShape.App.Tests/MenuBarViewModelTransformTests.cs`
  - Object > Transform items get their commands and the shortcut texts `Ctrl+]`, `Ctrl+[`, `Ctrl+Shift+H` (Flip Vertical none). New Object > Align submenu with the six align items and two distribute items, with mnemonics that are unique within the menu. German translations for every new text
  - Tests: the items run the matching commands and show the shortcut texts, the Align submenu has the eight items, `TranslationConsistencyTests` (no clashing mnemonics), disabled items follow the commands
  - Purpose: the desktop menu entries
  - _Leverage: `MenuBarViewModel` Arrange submenu and its tests_
  - _Requirements: R6.1, R6.5, R6.6_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and MVVM developer | Task: Wire the Transform items and add the Align submenu | Restrictions: English text is the message id, keep the Alt-key underscores unique, do not hardcode shortcuts in the handler | Success: Build has no warnings, menu tests and TranslationConsistencyTests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 11. Desktop toolbar
  - Files: `src/PressToShape.App/ViewModels/Desktop/ToolbarViewModel.cs`, `src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs`, `src/PressToShape.App/Translations/de.po`, `tests/PressToShape.App.Tests/ToolbarViewModelTransformTests.cs`
  - Rotate 90° (clockwise), Flip Horizontal, the six Align buttons and the Distribute buttons get commands. The single "Distribute" button becomes "Distribute Horizontally" and a "Distribute Vertically" button follows it (icon `DistributeVerticalCenter`). Buttons are disabled when their command is. Update `de.po` (rename and add)
  - Tests: each button runs its command and is enabled like it, the new button exists, `TranslationConsistencyTests`
  - Purpose: the desktop toolbar buttons
  - _Leverage: `ToolbarViewModel`, `ToolbarButtonViewModel`, the Undo and Redo buttons as the pattern for a button with a command_
  - _Requirements: R6.2, R6.5, R6.6_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and MVVM developer | Task: Bind the toolbar buttons | Restrictions: Icons from Material.Icons only, no new colors or sizes, keep existing buttons otherwise | Success: Build has no warnings, toolbar tests and TranslationConsistencyTests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 12. Properties view model
  - Files: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Transform.cs` (new partial), `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs`, `src/PressToShape.App/ViewModels/Editor/InspectorViewModel.cs`, `tests/PressToShape.App.Tests/PropertiesViewModelTransformTests.cs`
  - `PropertiesViewModel` exposes the commands for rotate, flip, the six align and the two distribute actions (from `ObjectMenuCommands`), and `AlignToArtboard` (two-way, reads and writes `State.Align.Target`, raises a change when the preference changes)
  - Tests: `AlignToArtboard` reflects and writes the preference, the exposed commands are the shell's, the section flags are unchanged
  - Purpose: what the Transform and Align & Distribute sections bind to
  - _Leverage: `PropertiesViewModel.Path.cs` (commands exposed from the shell), `PathOperations`_
  - _Requirements: R5.1, R5.2, R5.4, R5.5, R6.3_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and MVVM developer | Task: Expose commands and the target toggle | Restrictions: No Avalonia types, partial file to keep sizes down, no duplicate logic | Success: Build has no warnings, tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 13. Properties view
  - Files: `src/PressToShape.App/Views/Editor/PropertiesView.axaml`, `src/PressToShape.App/Translations/de.po`
  - Align & Distribute section: bind the six align buttons and the horizontal distribute button, add the vertical distribute button, add a two-state control (Selection, Artboard) bound to `AlignToArtboard`. Transform section: a row of four icon buttons (rotate counterclockwise, rotate clockwise, flip horizontal, flip vertical). Tooltips and accessible names with `{loc:T}`, sizes by `DynamicResource`, wrapping or layout that fits the tablet panel width. German translations
  - Tests: a headless test that the buttons exist and are bound, `TranslationConsistencyTests`, a theme check test for colors if one exists
  - Purpose: the buttons in both layouts
  - _Leverage: `PropertiesView.axaml` Path Operations buttons, `TouchSizes`_
  - _Requirements: R5.1, R6.3, R6.5, R6.6_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Bind and extend the two sections | Restrictions: Compiled bindings with x:DataType, no hardcoded colors, tablet touch sizes keep working, existing controls stay | Success: Build has no warnings, the view test and TranslationConsistencyTests pass, the app starts and shows the buttons | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 14. Keyboard shortcuts
  - Files: `src/PressToShape.App/Views/Desktop/DesktopShellView.axaml.cs`, `src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs`, `tests/PressToShape.App.Tests/DesktopShellShortcutTests.cs`
  - `EditShortcut` maps `Ctrl+]` to rotate clockwise, `Ctrl+[` to rotate counterclockwise and `Ctrl+Shift+H` to flip horizontal, through the shell commands. Handled like the other shortcuts, so a focused text box keeps its keys
  - Tests: headless: each shortcut runs its command with the canvas focused and does nothing while a text box has focus (class carries `[Collection(HeadlessUi.CollectionName)]`), existing shortcuts still work
  - Purpose: the three shortcuts
  - _Leverage: `DesktopShellView.EditShortcut` and its tests_
  - _Requirements: R6.4_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add the three shortcuts | Restrictions: Do not use key bindings, never block the UI thread in a test, do not change other shortcuts | Success: Build has no warnings, the shortcut tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Verification and documents

- [x] 15. File, export and the documents
  - Files: `tests/PressToShape.Core.Tests/IO/TransformedDrawingFileTests.cs`, `docs/feature-gap.md`, `docs/index/` (generated)
  - Tests that a rotated and flipped drawing (rectangle with radii, ellipse, path, group, text) saves and loads equal and that the SVG export has the same geometry as the canvas shapes. Update `docs/feature-gap.md` (Rotate 90° and flip Done, Align and distribute Done, summary text and the date line). Regenerate the code index (`generate`, then `check`)
  - Tests: the round-trip and SVG tests, `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`, and a manual run on the desktop that checks every command, the toggle, the shortcuts and undo
  - Purpose: prove R7 and finish the spec
  - _Leverage: `ProjectFile` and `SvgExport` tests of groups and paths, the code-index rule_
  - _Requirements: R7.1, R7.2_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer and maintainer | Task: Write the tests, update the feature gap list and regenerate the index, then run the full checks and report honestly | Restrictions: Do not change the file format version, report any failing test as it is, do not commit | Success: All tests pass, format check is clean, the index check exits 0, the feature gap list is correct | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 16. Align target values and key objects
  - Files: `src/PressToShape.App/Workspace/AlignTarget.cs`, `AlignPreferences.cs`, `SelectionEditor.Transform.cs`, tests `AlignPreferencesTests.cs`, `SelectionEditorTransformTests.cs`
  - Add `FirstSelected`, `LastSelected`, `Largest`, `Smallest` to `AlignTarget` and to the stored text (`first`, `last`, `largest`, `smallest`). `SelectionEditor` picks the key unit (R5.6, R5.7), uses its bounds as the target, and `CanAlign` needs two units for every target except Artboard
  - Purpose: R3a, R3.6, R5.2 to R5.4, R5.6 to R5.8
  - _Leverage: `EditorState.SelectedShapeIds` (selection order), `SelectionAlignment.Align`_
  - _Requirements: R3.2, R3.3, R3.6, R3.7, R5.2, R5.3, R5.4, R5.6, R5.7, R5.8_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Extend the align target and the key-object logic as in design.md, with tests | Restrictions: Keep old stored values valid, Distribute ignores the target, no new tracking of selection order, do not commit | Success: build 0 warnings, tests pass | Instructions: set this task to [-] before starting, log it with log-implementation, then set it to [x]_

- [x] 17. Align to dropdown in the Properties panel
  - Files: `PropertiesViewModel.cs`, `PropertiesView.axaml`, `src/PressToShape.App/Translations/de.po`, tests `PropertiesViewModelTransformTests.cs`, `PropertiesViewTransformTests.cs`
  - Replace the check box and `AlignToArtboard` with a labelled "Align to" `ComboBox` and `AlignTargetChoice`; translate the label and the six entries (German); the dropdown works with touch sizes
  - Purpose: R5.1, R5.5
  - _Leverage: existing ComboBox use in the Properties panel, `LocalizedViewModel`_
  - _Requirements: R5.1, R5.5_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Replace the checkbox by the dropdown as in design.md | Restrictions: No hardcoded colors, all texts translated, no new packages, do not commit | Success: build 0 warnings, tests pass, TranslationConsistencyTests pass | Instructions: set this task to [-] before starting, log it with log-implementation, then set it to [x]_

- [x] 18. Finish: docs, index, checks
  - Files: `docs/feature-gap.md`, `docs/index/` (generated)
  - Update the feature gap text for the dropdown, regenerate the code index, run `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`
  - Purpose: close the change
  - _Requirements: R5_
  - _Prompt: Implement the task for spec transform-and-align, first run spec-workflow-guide to get the workflow guide then implement the task: Role: maintainer | Task: Update docs and run the full checks | Restrictions: do not commit, report failures as they are | Success: all checks clean | Instructions: set this task to [-] before starting, log it with log-implementation, then set it to [x]_
