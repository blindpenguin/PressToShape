# Tasks Document

- [x] 1. The preview of a stroke, in Core
  - File: src/PressToShape.Core/Brush/BrushPreview.cs (new)
  - File: tests/PressToShape.Core.Tests/Brush/BrushPreviewTests.cs (new)
  - _Leverage: src/PressToShape.Core/Brush/StrokeSmoothing.cs, BrushStrokes.cs (factors, taper, pressure)_
  - _Requirements: R1.2, R1.3, R2.1, R2.2, R2.3_
  - _Prompt: Implement the task for spec brush-performance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Add BrushPreview as in the design: samples are added in batches, old parts are frozen into pieces, only the end is rebuilt. | Restrictions: No Avalonia. Do not change BrushStrokes.Line. No time-based tests: count processed points. | Success: Frozen pieces never change, frozen plus end reach the last sample, and the points processed per Add stay bounded for 9,000 samples, with taper and pressure on and off. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 2. One polygon per preview piece
  - File: src/PressToShape.Core/Brush/BrushRibbon.cs (new)
  - File: tests/PressToShape.Core.Tests/Brush/BrushRibbonTests.cs (new)
  - _Leverage: src/PressToShape.Core/PathOperations/StrokeOutliner.cs_
  - _Requirements: R1.3, R2.1_
  - _Prompt: Implement the task for spec brush-performance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Add BrushRibbon: both sides of a smoothed polyline with a width per point, with round ends, filled with the non-zero rule. | Restrictions: No Avalonia. Finite output for any input. | Success: Tests cover straight, curved, reversing, one-point and zero-width input. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 3. The brush records batches and publishes its own stroke
  - File: src/PressToShape.App/Workspace/CanvasInteraction.Brush.cs
  - File: src/PressToShape.App/Workspace/EditorState.cs
  - File: tests/PressToShape.App.Tests/CanvasInteractionBrushPreviewTests.cs (new)
  - _Leverage: BrushPreview, WithReflections and the mirror transforms, existing brush tests_
  - _Requirements: R1.2, R1.4, R3.1, R3.3_
  - _Prompt: Implement the task for spec brush-performance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Take all positions of an event at once, update once, set EditorState.BrushStroke instead of Draft, keep the click test cheap. | Restrictions: Release, cancel, dot and closing behave as today. Draft stays for the other tools. | Success: The released path equals today's for the same samples, in a mirror too; cancel leaves no stroke and no undo step. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 4. One update per pointer event
  - File: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs
  - File: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Brush.cs
  - File: src/PressToShape.App/Views/Editor/CanvasAreaView.axaml.cs
  - _Leverage: PointerMoved, GetIntermediatePoints in OnViewportPointerMoved_
  - _Requirements: R1.1, R1.2, R1.6_
  - _Prompt: Implement the task for spec brush-performance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Add BrushMoved(positions); move the ring and ruler marker once; a BrushStroke change raises only that property. Add view model tests. | Restrictions: Mouse, pen and finger keep working; the pen-only and press guard rules stay. | Success: A test shows that no overlay property is raised while a stroke is drawn. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 5. The stroke on its own layer
  - File: src/PressToShape.App/Controls/BrushStrokeControl.cs (new)
  - File: src/PressToShape.App/Views/Editor/CanvasAreaView.axaml
  - File: src/PressToShape.App/Controls/DocumentCanvasControl.Brush.cs
  - _Leverage: DocumentCanvasControl.Brush.cs (ring), PaintBrushes, DocumentPen_
  - _Requirements: R1.1, R1.4, R1.5_
  - _Prompt: Implement the task for spec brush-performance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia custom control developer | Task: Draw the stroke and the ring above DocumentCanvasControl; cache the geometry of frozen pieces; one geometry group with non-zero rule. Add headless tests. | Restrictions: Colors only from Theme.axaml. Headless test classes carry the HeadlessUi collection. | Success: Headless tests render a stroke and the ring; the document control has no property that changes during a stroke. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 6. Release time, index and device test
  - File: tests/PressToShape.App.Tests or tests/PressToShape.Benchmarks (release of a long stroke)
  - File: .spec-workflow/specs/brush-performance/measurements.md
  - File: docs/index/, docs/tablet-usability.md
  - _Leverage: measurements.md, the existing benchmarks_
  - _Requirements: R1.1, R1.2, R1.5, R3.2_
  - _Prompt: Implement the task for spec brush-performance, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA developer | Task: Check the release of a 30 s stroke, regenerate the code index, install a Release build with temporary timing lines, have the owner draw with the pen, record the numbers, remove the lines. | Restrictions: No emulator. Delete only scratch drawings made for the test. Do not claim what was not measured. | Success: dotnet build and test pass without warnings; measurements.md has before and after numbers; the owner confirms the line keeps up. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._
