# Tasks Document

- [x] 1. Add cap and join to the appearance and the project file
  - Files: src/PressToShape.Core/Shapes (StrokeCapType.cs, StrokeJoinType.cs, Appearance.cs), IO/ProjectFile.cs, IO/ProjectFileDtos.cs
  - Two enums, two validated properties with defaults Flat and Sharp
  - Optional strokeCap and strokeJoin, written only when not the default; unknown text is invalid
  - Core tests, also that path conversion and generator and mirror expand keep them
  - _Leverage: Appearance, ProjectFile.TryReadAppearance and AddAppearance_
  - _Requirements: R1.1, R1.6, R1.8, R1.9_
  - _Prompt: Implement the task for spec stroke-and-appearance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer of the document model | Task: Add cap and join to the appearance and the project file as listed above and in design.md, covering R1.1, R1.6, R1.8, R1.9 | Restrictions: Do not change FormatVersion | _Leverage: Appearance, ProjectFile.TryReadAppearance and AddAppearance | _Requirements: R1.1, R1.6, R1.8, R1.9 | Success: Values survive a round trip; old files open with the defaults. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 2. Write cap and join to SVG
  - Files: src/PressToShape.Core/IO/SvgExport.cs, tests/PressToShape.Core.Tests
  - stroke-linecap, stroke-linejoin when not default; stroke-miterlimit=10 with a sharp join
  - Update expected SVG in existing tests
  - _Leverage: SvgExport.WriteAppearance_
  - _Requirements: R1.7_
  - _Prompt: Implement the task for spec stroke-and-appearance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Write cap and join to SVG as listed above and in design.md, covering R1.7 | Restrictions: Elements without a stroke get none of the attributes | _Leverage: SvgExport.WriteAppearance | _Requirements: R1.7 | Success: Attributes are tested for each value. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 3. Draw cap and join on the canvas
  - Files: src/PressToShape.App/Controls/DocumentCanvasControl.cs, DocumentCanvasControl.Text.cs, the ScreenShape type
  - ScreenShape carries cap and join
  - One helper builds the document pen with miter limit 10, for shapes, paths, text and lines without area
  - _Leverage: the ImmutablePen uses for shape strokes_
  - _Requirements: R1.7_
  - _Prompt: Implement the task for spec stroke-and-appearance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia rendering developer | Task: Draw cap and join on the canvas as listed above and in design.md, covering R1.7 | Restrictions: Do not touch the pens of selection outlines and handles | _Leverage: the ImmutablePen uses for shape strokes | _Requirements: R1.7 | Success: ScreenShape tests pass; a visual check shows all values. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 4. Choose cap and join in the Properties panel
  - Files: src/PressToShape.App/ViewModels/Editor (PropertiesViewModel.cs, StrokeOptionViewModel.cs), Views/Editor/PropertiesView.axaml(.cs)
  - Single, mixed and default values; one undo step per choice
  - Buttons with a drawn icon, tooltip and a MenuFlyout with three checked items
  - History step names, German texts, tests, docs/manual/appearance.md
  - _Leverage: SelectionEditor.Apply, SelectionValues, PropertiesViewModel.SetColorNow_
  - _Requirements: R1.2, R1.3, R1.4, R1.5_
  - _Prompt: Implement the task for spec stroke-and-appearance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Choose cap and join in the Properties panel as listed above and in design.md, covering R1.2, R1.3, R1.4, R1.5 | Restrictions: Colors only from the theme; dashes and alignment stay disabled | _Leverage: SelectionEditor.Apply, SelectionValues, PropertiesViewModel.SetColorNow | _Requirements: R1.2, R1.3, R1.4, R1.5 | Success: The buttons work with a selection, a mixed selection and none. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 5. Add AppearanceEditor
  - Files: src/PressToShape.App/Workspace/AppearanceEditor.cs, EditorState.cs, tests/PressToShape.App.Tests
  - CopiedAppearance on the editor state
  - CanCopy, Copy, CanPaste, Paste as in the design, one history step PasteAppearance
  - _Leverage: SelectionQueries, EditorState.Edit, Document.UpdateShapes_
  - _Requirements: R2.2, R2.3, R2.4, R2.5, R3.2, R3.3, R3.4, R3.5, R3.6, R3.7_
  - _Prompt: Implement the task for spec stroke-and-appearance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer of the editor workspace | Task: Add AppearanceEditor as listed above and in design.md, covering R2.2, R2.3, R2.4, R2.5, R3.2, R3.3, R3.4, R3.5, R3.6, R3.7 | Restrictions: Do not touch the object clipboard | _Leverage: SelectionQueries, EditorState.Edit, Document.UpdateShapes | _Requirements: R2.2, R2.3, R2.4, R2.5, R3.2, R3.3, R3.4, R3.5, R3.6, R3.7 | Success: Groups, mirror, generator, live shape, locked, hidden and no-op cases are tested. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 6. Add the Edit menu items and shortcuts
  - Files: src/PressToShape.App/ViewModels (EditorShellViewModel.cs, EditMenuCommands.cs, Desktop/MenuBarViewModel.cs), Views/Desktop/DesktopShellView.axaml.cs
  - Copy Appearance Ctrl+Alt+C, Paste Appearance Ctrl+Alt+V
  - German texts with unique mnemonics, tests, docs/manual/shortcuts.md and appearance.md
  - _Leverage: EditMenuCommands, EditShortcut_
  - _Requirements: R2.1, R2.2, R3.1_
  - _Prompt: Implement the task for spec stroke-and-appearance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add the Edit menu items and shortcuts as listed above and in design.md, covering R2.1, R2.2, R3.1 | Restrictions: Not in the tablet overflow menu | _Leverage: EditMenuCommands, EditShortcut | _Requirements: R2.1, R2.2, R3.1 | Success: Menu items and shortcuts run the commands and enable correctly. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 7. Final checks
  - Files: docs/manual/images/, docs/index/
  - dotnet build, dotnet test, dotnet format --verify-no-changes
  - Render the screenshots, regenerate the code index, zensical build --strict
  - Visual check of caps, joins, the buttons, copy and paste, and an exported SVG
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: R1, R2, R3_
  - _Prompt: Implement the task for spec stroke-and-appearance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Tester | Task: Final checks as listed above and in design.md, covering R1, R2, R3 | Restrictions: Report failures honestly | _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex | _Requirements: R1, R2, R3 | Success: All checks pass and the visual check is recorded. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._
