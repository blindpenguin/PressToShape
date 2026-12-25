# Tasks Document

- [x] 1. Add Shape.Number, ObjectType and the file field
  - Files: src/PressToShape.Core/Shapes/Shape.cs, src/PressToShape.Core/Documents/ObjectType.cs, src/PressToShape.Core/IO/ProjectFile.cs (and ProjectFileDtos.cs)
  - Shape.Number, never negative; enum ObjectType and ObjectTypes.Of(Shape)
  - Save and read the optional number; a negative number is invalid data
  - ShapeTree.Reidentify sets Number to 0
  - Tests in Core for all of the above
  - _Leverage: Shape, ShapeTree.Reidentify, ProjectFile.BuildShape, the type switch in LayersViewModel_
  - _Requirements: R1.2, R1.6, R1.9_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer of the document model | Task: Add Shape.Number, ObjectType and the file field as listed above and in design.md, covering R1.2, R1.6, R1.9 | Restrictions: Do not change FormatVersion; no UI dependencies in Core | _Leverage: Shape, ShapeTree.Reidentify, ProjectFile.BuildShape, the type switch in LayersViewModel | _Requirements: R1.2, R1.6, R1.9 | Success: A number survives a file round trip, copies have none, all Core tests pass. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 2. Add ObjectNumbering
  - Files: src/PressToShape.Core/Documents/ObjectNumbering.cs, tests/PressToShape.Core.Tests/ObjectNumberingTests.cs
  - Document Apply(Document? before, Document after) with the three rules of the design
  - Return the same instance when nothing changes
  - _Leverage: ObjectTypes.Of, Document.Layers, GroupShape.Children_
  - _Requirements: R1.3, R1.4, R1.5, R1.10_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer of the document model | Task: Add ObjectNumbering as listed above and in design.md, covering R1.3, R1.4, R1.5, R1.10 | Restrictions: Single pass over the document per call; no mutation | _Leverage: ObjectTypes.Of, Document.Layers, GroupShape.Children | _Requirements: R1.3, R1.4, R1.5, R1.10 | Success: Every rule, nested containers, duplicates, 10,000 shapes and the unchanged instance are tested. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 3. Number documents in the editor
  - Files: src/PressToShape.App/Workspace/EditorState.cs, src/PressToShape.App/Workspace/DocumentFileService.cs, tests/PressToShape.App.Tests/EditorStateNumberingTests.cs
  - Apply in Edit, Commit, ReplaceDocument and the constructor, not in Preview
  - The session gets the numbered document, so opening is not dirty
  - _Leverage: EditorState, DocumentSession, ObjectNumbering_
  - _Requirements: R1.3, R1.9, R1.10_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer of the editor workspace | Task: Number documents in the editor as listed above and in design.md, covering R1.3, R1.9, R1.10 | Restrictions: Keep the existing history behavior; a change that changes nothing still records no step | _Leverage: EditorState, DocumentSession, ObjectNumbering | _Requirements: R1.3, R1.9, R1.10 | Success: Draw, duplicate, paste, undo, redo and open behave as R1; all App tests pass. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 4. Show numbers in the Layers list
  - Files: src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs, tests/PressToShape.App.Tests/LayersViewModelTests.cs, docs/manual/organizing.md
  - Row text is the name, else type word and number
  - Use ObjectTypes.Of; adjust tests that expect the bare type word
  - Describe the numbers in the manual
  - _Leverage: LayersViewModel.DefaultName_
  - _Requirements: R1.1, R1.2, R1.7, R1.8_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia view model developer | Task: Show numbers in the Layers list as listed above and in design.md, covering R1.1, R1.2, R1.7, R1.8 | Restrictions: The rename field still starts with the typed name only | _Leverage: LayersViewModel.DefaultName | _Requirements: R1.1, R1.2, R1.7, R1.8 | Success: Rows read Path 1 / Pfad 1; renaming and clearing work. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 5. Checkerboard behind colors
  - Files: src/PressToShape.App/Styles/Theme.axaml, src/PressToShape.App/Views/Editor/PropertiesView.axaml, GradientView.axaml, GeneratorPanelView.axaml
  - CheckerboardBrush in the light and dark dictionary
  - Wrap the swatches: fill, stroke, palette, recent, stop color, generator colors
  - _Leverage: Border.swatch and Border.smallSwatch styles_
  - _Requirements: R2.1, R2.2, R2.3_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia XAML developer | Task: Checkerboard behind colors as listed above and in design.md, covering R2.1, R2.2, R2.3 | Restrictions: Colors only in Theme.axaml; leave the Mixed swatch and tablet-only views | _Leverage: Border.swatch and Border.smallSwatch styles | _Requirements: R2.1, R2.2, R2.3 | Success: Transparent colors show the checkerboard, opaque ones look as before, in both themes. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 6. Checkerboard in the gradient stop bar
  - Files: src/PressToShape.App/Controls/GradientStopBar.cs, src/PressToShape.App/Views/Editor/GradientView.axaml, docs/manual/appearance.md
  - Styled property Checker, drawn under the gradient and under each stop marker
  - Describe the checkerboard in the manual
  - _Leverage: GradientStopBar.Render, CheckerboardBrush_
  - _Requirements: R2.1, R2.2, R2.3_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia custom control developer | Task: Checkerboard in the gradient stop bar as listed above and in design.md, covering R2.1, R2.2, R2.3 | Restrictions: No color literals | _Leverage: GradientStopBar.Render, CheckerboardBrush | _Requirements: R2.1, R2.2, R2.3 | Success: The bar and its markers show transparency; a headless render test covers it. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 7. Add HexColor and HexColorBox
  - Files: src/PressToShape.App/Workspace/HexColor.cs, src/PressToShape.App/Controls/HexColorBox.cs, tests/PressToShape.App.Tests/HexColorBoxTests.cs
  - TryParse and Format
  - TextBox with a two-way Color, Commit(), Chosen; Enter, lost focus and Escape as in the design
  - _Leverage: TextBox with StyleKeyOverride_
  - _Requirements: R3.2, R3.3, R3.5_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia control developer | Task: Add HexColor and HexColorBox as listed above and in design.md, covering R3.2, R3.3, R3.5 | Restrictions: No view model knowledge in the control | _Leverage: TextBox with StyleKeyOverride | _Requirements: R3.2, R3.3, R3.5 | Success: Parsing and the key behavior are tested. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 8. Put the hex box into the desktop color pickers
  - Files: src/PressToShape.App/Views/Editor/PropertiesView.axaml(.cs), GradientView.axaml(.cs), GeneratorPanelView.axaml(.cs)
  - IsHexInputVisible=False and a HexColorBox bound to each ColorView
  - Chosen calls ColorFieldViewModel.Choose; commit before EndEdit on close
  - Headless tests; translate the accessible name in de.po; update the manual page
  - _Leverage: ColorFieldViewModel.Choose/BeginEdit/EndEdit, the existing ColorChanged handlers_
  - _Requirements: R3.1, R3.3, R3.4, R3.6_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia view developer | Task: Put the hex box into the desktop color pickers as listed above and in design.md, covering R3.1, R3.3, R3.4, R3.6 | Restrictions: One opening makes at most one undo step | _Leverage: ColorFieldViewModel.Choose/BeginEdit/EndEdit, the existing ColorChanged handlers | _Requirements: R3.1, R3.3, R3.4, R3.6 | Success: A typed color applies to fill, stroke, stop and generator color, also on a shape without stroke. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 9. Add Mirror at Center
  - Files: src/PressToShape.Core/Documents/MirrorOperations.cs, src/PressToShape.App/Workspace/MirrorEditor.cs, ViewModels/Editor (EditorShellViewModel.Mirrors.cs, MirrorMenuCommands.cs), ViewModels/Desktop/MenuBarViewModel.cs
  - Optional axisX in Make; MakeCenteredAsync; command and menu item after Mirror
  - German text, tests, docs/manual/mirrors.md
  - _Leverage: MirrorOperations.Make, MirrorEditor.MakeAsync, MirrorMenuCommands_
  - _Requirements: R4.1, R4.2, R4.3, R4.4_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add Mirror at Center as listed above and in design.md, covering R4.1, R4.2, R4.3, R4.4 | Restrictions: Mirror and the toolbar button stay unchanged; menu mnemonics stay unique | _Leverage: MirrorOperations.Make, MirrorEditor.MakeAsync, MirrorMenuCommands | _Requirements: R4.1, R4.2, R4.3, R4.4 | Success: The axis is at the artboard's center; enabled exactly like Mirror. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 10. Final checks
  - Files: docs/manual/images/, docs/index/
  - dotnet build, dotnet test, dotnet format --verify-no-changes
  - Render the screenshots, regenerate the code index, zensical build --strict
  - Try the four changes in the running app, light and dark
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: R1, R2, R3, R4_
  - _Prompt: Implement the task for spec drawing-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Tester | Task: Final checks as listed above and in design.md, covering R1, R2, R3, R4 | Restrictions: Report failures honestly | _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex | _Requirements: R1, R2, R3, R4 | Success: All checks pass and the live check is recorded. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._
