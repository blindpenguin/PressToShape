# Tasks Document

- [x] 1. Filled brush uses the fill color; no dot beside the artboard
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.Brush.cs, tests/PressToShape.App.Tests/CanvasInteractionBrushTests.cs
  - Fill, then stroke, then default stroke color; same color in the preview
  - No shape, step or preview for a click outside the artboard in filled mode
  - _Leverage: BrushFill, BrushShape, ShowBrush, Document.ArtboardWidth/Height_
  - _Requirements: R1, R2_
  - _Prompt: Implement the task for spec brush-and-selection-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Change BrushFill and add the click-outside-the-artboard check as design R1 and R2 describe, with tests first. | Restrictions: Line mode and dragged strokes stay as they are; no new types or settings. | _Leverage: BrushFill, BrushShape, ShowBrush, Document.ArtboardWidth/Height | _Requirements: R1, R2 | Success: The tests of design Testing Strategy for the brush pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 2. Shift+click on a handle adds or removes the object under it
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.cs, tests/PressToShape.App.Tests (selection tests)
  - A Shift press on a handle stays a click within ClickPixels and toggles on release
  - Beyond that it resizes or rotates as today
  - _Leverage: PressWithSelectTool, SelectableTargetAt, ToggleSelected, Abort, ClickPixels_
  - _Requirements: R3_
  - _Prompt: Implement the task for spec brush-and-selection-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement design R3 with tests first. | Restrictions: Do not change the handles of generators, mirrors, gradients, corners or nodes; a press without Shift behaves as today. | _Leverage: PressWithSelectTool, SelectableTargetAt, ToggleSelected, Abort, ClickPixels | _Requirements: R3 | Success: The selection tests of design Testing Strategy pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._

- [x] 3. Manual, code index and final checks
  - Files: docs/manual/drawing.md, docs/index/
  - Describe the brush color, the artboard rule for dots and Shift+click
  - Regenerate the code index; build, test, format check, manual build
  - _Leverage: docs/manual/drawing.md, tools/PressToShape.CodeIndex_
  - _Requirements: R1, R2, R3_
  - _Prompt: Implement the task for spec brush-and-selection-friction, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer and technical writer | Task: Update the manual, regenerate the index and run all checks. | Restrictions: Describe only what works; report unchecked points honestly. | _Leverage: docs/manual/drawing.md, tools/PressToShape.CodeIndex | _Requirements: R1, R2, R3 | Success: Build without warnings, all tests and checks pass. | Set the task to [-] in tasks.md first; when done, call log-implementation with artifacts, then mark it [x]._
