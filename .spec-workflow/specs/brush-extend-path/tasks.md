# Tasks Document

- [x] 1. Find an end or a tail, and cut the path there
  - File: src/PressToShape.Core/Brush/PathExtension.cs (new)
  - File: tests/PressToShape.Core.Tests/Brush/PathExtensionFindTests.cs (new)
  - _Leverage: PathReversal, Bezier.Split, ArcLengths, WidthRemap_
  - _Requirements: R2.1, R3.1, R3.2_
  - _Prompt: Implement the task for spec brush-extend-path, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: IsSimpleOpen, Find and Trim as in the design. | Restrictions: No Avalonia. Finite results for any input. | Success: Tests: both ends, tail, too far back, away from the line, rotated path, widths kept through reversing and cutting. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 2. Combine, close, join and the widths at the join
  - File: src/PressToShape.Core/Brush/PathExtension.Combine.cs (new)
  - File: src/PressToShape.Core/Brush/BrushOptions.cs, BrushStrokes.cs, BrushPreview.cs (taper at the start optional)
  - File: tests/PressToShape.Core.Tests/Brush/PathExtensionCombineTests.cs (new)
  - _Leverage: WidthReduction, WidthPoint limits_
  - _Requirements: R2.2, R2.3, R2.4, R4.1, R4.2_
  - _Prompt: Implement the task for spec brush-extend-path, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Combine, Close, Join with the join-zone width rule, and BrushOptions.TaperStart. | Restrictions: New strokes behave exactly as before (TaperStart defaults to true). | Success: Tests show no width dip at any join, one node at the join, scaled factors of a joined path, and the point limit. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 3. Target, switch and selection rules
  - File: src/PressToShape.App/Workspace/BrushPreferences.cs, Settings/AppSettings.cs
  - File: src/PressToShape.App/Workspace/EditorState.cs, ToolSelection.cs
  - File: tests/PressToShape.App.Tests/BrushTargetTests.cs (new)
  - _Leverage: BrushPreferences pattern, ToolSelection_
  - _Requirements: R1.1, R2.8, Terms_
  - _Prompt: Implement the task for spec brush-extend-path, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: ExtendStrokes (saved, default on), BrushTargetId with its clearing rules, and the Brush keeping one simple open path selected. | Restrictions: Other tools' selection rules unchanged. | Success: Tests cover every case of R2.8 and the target terms. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 4. Extending, redrawing, closing and joining by stroke
  - File: src/PressToShape.App/Workspace/CanvasInteraction.BrushExtend.cs (new)
  - File: src/PressToShape.App/Workspace/CanvasInteraction.Brush.cs, ViewModels/Editor/CanvasAreaViewModel.cs (hidden original)
  - File: tests/PressToShape.App.Tests/CanvasInteractionBrushExtendTests.cs (new)
  - _Leverage: PathExtension, the Pen's continue code, EditablePath.AsOnScreen_
  - _Requirements: R1.2, R2, R3, R4, R6_
  - _Prompt: Implement the task for spec brush-extend-path, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Wire target and hit into the brush drag, draft the old part, combine on release as one step. | Restrictions: With the switch off, behavior is exactly today's. Cancel leaves the document untouched. | Success: Tests: extend both ends, tail, crossing, close, join, other layer not joined, undo, mirror, switch off. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 5. Marks, check box, texts and manual
  - File: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.BrushExtend.cs (new), Controls/BrushStrokeControl.cs
  - File: src/PressToShape.App/Views/Editor/PropertiesView.axaml, ViewModels/Editor/PropertiesViewModel.Brush.cs, Translations/de.po
  - File: docs/manual/drawing.md, screenshots, docs/index
  - _Leverage: Theme handle colors and size, localization rules_
  - _Requirements: R1.1, R5, Usability_
  - _Prompt: Implement the task for spec brush-extend-path, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: End marks with hover highlight, the check box, German text, manual section; add view model and headless tests. | Restrictions: Colors and sizes only from Theme.axaml. | Success: dotnet build and test pass; translation and manual tests pass; index is current. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 6. Device check
  - File: .spec-workflow/specs/brush-extend-path/device-report.md, docs/tablet-usability.md
  - _Leverage: adb (input stylus), Release build_
  - _Requirements: R2, R3, R4, R5_
  - _Prompt: Implement the task for spec brush-extend-path, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA developer | Task: Install a Release build, check with adb what adb can, have the owner try the pen, record it. | Restrictions: No emulator. Delete only scratch drawings made for the test. Do not claim what was not checked. | Success: The report says what passed and what was not checked. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._
