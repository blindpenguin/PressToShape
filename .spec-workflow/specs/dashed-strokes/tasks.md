# Tasks Document

- [x] 1. Dash style in Core
  - Files: Core/Shapes/StrokeDash.cs, Appearance.cs, History/HistoryStepType.cs, tests
  - Types, pattern, cap, Custom start values, limits; new history step and name
  - _Leverage: StrokeCapType and Appearance_
  - _Requirements: R1.3, R2, R3.2, R3.3_
  - _Prompt: Implement the task for spec dashed-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement StrokeDash of the design with tests. | Restrictions: No UI code in Core. | _Leverage: StrokeCapType and Appearance | _Requirements: R1.3, R2, R3.2, R3.3 | Success: Patterns and limits match the design table. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 2. Project file and SVG
  - Files: Core/IO/ProjectFile.cs, ProjectFileDtos.cs, SvgExport.cs, tests
  - Read, write and validate the dash entries; write stroke-dasharray
  - _Leverage: Cap and join handling_
  - _Requirements: R4.1, R4.2_
  - _Prompt: Implement the task for spec dashed-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Store and export the dash style. | Restrictions: Old files read unchanged. | _Leverage: Cap and join handling | _Requirements: R4.1, R4.2 | Success: Round trip, invalid value and SVG tests pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 3. Draw dashes
  - Files: App/Workspace/ScreenShape.cs, CanvasScene.cs, Controls/DocumentCanvasControl.cs, pixel test
  - Pen dash style and cap; check zero-length dashes on an exported picture
  - _Leverage: DocumentPen, DocumentExporter_
  - _Requirements: R2, R4.1, R4.4_
  - _Prompt: Implement the task for spec dashed-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Draw the pattern on the canvas and in picture exports. | Restrictions: Editor outlines stay as they are. | _Leverage: DocumentPen, DocumentExporter | _Requirements: R2, R4.1, R4.4 | Success: The pixel test shows gaps and dots. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 4. Dashes button and custom fields
  - Files: PropertiesViewModel*.cs, SelectionValues.cs, PropertiesView.axaml, StrokeStyleIcon.cs, de.po, tests
  - Menu, icon, Dash and Gap fields
  - _Leverage: The cap button and NumberFieldViewModel_
  - _Requirements: R1, R3_
  - _Prompt: Implement the task for spec dashed-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Add the button and fields of the design with view model tests. | Restrictions: Colors only from the theme; all texts translated. | _Leverage: The cap button and NumberFieldViewModel | _Requirements: R1, R3 | Success: Mixed, undo, defaults and field tests pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 5. Manual, screenshots, gap document, code index, final checks
  - Files: docs/manual/, docs/feature-gap.md, docs/index/
  - Describe dashes, update limitations, render screenshots, run all checks
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: R1-R4_
  - _Prompt: Implement the task for spec dashed-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer and technical writer | Task: Update the documents and run build, tests, format, index and manual checks. | Restrictions: Describe only what works; report unchecked points. | _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex | _Requirements: R1-R4 | Success: All checks pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._
