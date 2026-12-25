# Tasks Document

- [x] 1. Stroke outline in Core
  - Files: Core/PathOperations/StrokeOutliner.cs, BooleanEngine.cs, tests
  - Flatten, cut dashes, build and unite the stroke pieces, fit curves
  - _Leverage: BooleanEngine.Union, Flattening, CubicFitter_
  - _Requirements: R2.2, R2.3_
  - _Prompt: Implement the task for spec stroke-to-path-and-simplify, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Flatten, cut dashes, build and unite the stroke pieces, fit curves. | Restrictions: No UI code; only BooleanEngine uses Clipper2. | _Leverage: BooleanEngine.Union, Flattening, CubicFitter | _Requirements: R2.2, R2.3 | Success: Tests show the outline within 0.1 px for every cap, join and dash type, including dots and closed paths. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 2. Stroke to Path on a document
  - Files: Core/Documents/PathShapeOperations.StrokeToPath.cs, tests
  - Replace or group, rotation, gradient position, cut fill
  - _Leverage: AffectedLeaves, ReplaceInPlace, ShapeConversion, GradientGeometry_
  - _Requirements: R1.2, R1.3, R2.1, R2.4-R2.7_
  - _Prompt: Implement the task for spec stroke-to-path-and-simplify, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Replace or group, rotation, gradient position, cut fill. | Restrictions: The input document is never changed. | _Leverage: AffectedLeaves, ReplaceInPlace, ShapeConversion, GradientGeometry | _Requirements: R1.2, R1.3, R2.1, R2.4-R2.7 | Success: Tests for replace, group, rotation, gradient, opacity cut, groups, masks, hidden and locked pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 3. Simplify in Core
  - Files: Core/PathOperations/PathSimplifier.cs, tests
  - Strength to distance, keep corners and ends, refit, never add nodes
  - _Leverage: CubicFitter, Flattening_
  - _Requirements: R3.3, R3.5, R3.6_
  - _Prompt: Implement the task for spec stroke-to-path-and-simplify, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Strength to distance, keep corners and ends, refit, never add nodes. | Restrictions: No UI code. | _Leverage: CubicFitter, Flattening | _Requirements: R3.3, R3.5, R3.6 | Success: Tests for corners, ends, closed and compound paths, distance and node count pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 4. Stroke to Path command
  - Files: App/Workspace/PathEditor.cs, HistoryStepNames.cs, ViewModels menus, Core/History/HistoryStepType.cs, de.po, tests
  - Command with enabled state and one undo step in desktop menu and tablet overflow
  - _Leverage: PathEditor.ConvertToPath and ReverseDirection, CommandRunner_
  - _Requirements: R1, R2.8_
  - _Prompt: Implement the task for spec stroke-to-path-and-simplify, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Command with enabled state and one undo step in desktop menu and tablet overflow. | Restrictions: Follow the existing menu pattern. | _Leverage: PathEditor.ConvertToPath and ReverseDirection, CommandRunner | _Requirements: R1, R2.8 | Success: Enabled, undo, selection, menu and translation tests pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 5. Simplify session and preview
  - Files: App/Workspace/SimplifySession.cs, EditorState.cs, CanvasScene.cs, tests
  - Start, strength, preview without changing the document, apply, cancel, close on changes
  - _Leverage: CommandRunner background delegate, BrushStroke preview_
  - _Requirements: R3.1, R3.3, R3.4, R3.6-R3.8_
  - _Prompt: Implement the task for spec stroke-to-path-and-simplify, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Start, strength, preview without changing the document, apply, cancel, close on changes. | Restrictions: The document and history change only on Apply. | _Leverage: CommandRunner background delegate, BrushStroke preview | _Requirements: R3.1, R3.3, R3.4, R3.6-R3.8 | Success: Session tests with a controlled background pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 6. Simplify bar and command
  - Files: App/ViewModels/Editor/SimplifyBarViewModel.cs, Views/Editor/SimplifyBarView.axaml, CanvasAreaView, menus, de.po, tests
  - Floating bar with slider, node count, Apply, Cancel; Escape and Android Back
  - _Leverage: GeneratorBarView, floatingBar style, BackRequestGuard_
  - _Requirements: R1, R3.2, R3.8_
  - _Prompt: Implement the task for spec stroke-to-path-and-simplify, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Floating bar with slider, node count, Apply, Cancel; Escape and Android Back. | Restrictions: Colors and sizes only from the theme. | _Leverage: GeneratorBarView, floatingBar style, BackRequestGuard | _Requirements: R1, R3.2, R3.8 | Success: View model, headless, menu and Back tests pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 7. Manual and checks
  - Files: docs/manual/*, docs/feature-gap.md, screenshots, docs/index
  - Describe both commands and run all checks
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: NFR_
  - _Prompt: Implement the task for spec stroke-to-path-and-simplify, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Describe both commands and run all checks. | Restrictions: Describe only what works. | _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex | _Requirements: NFR | Success: Build without warnings, tests, format, index and manual build pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._
