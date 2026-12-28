# Tasks Document: Knife gap

- [x] 1. Gap on the tool and the strip through filled shapes
  - Files: src/PressToShape.Core/Cutting/CutTool.cs, AreaCut.Knife.cs, tests/PressToShape.Core.Tests/AreaCutTests.cs
  - Gap property; strip at the gap width; ends lengthened until both corners are outside
  - _Leverage: AreaCut.Strips, IsInside_
  - _Requirements: R3, R1.5_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Give the knife a gap and cut filled shapes with it, see design.md and requirements R3, R1.5 | Restrictions: No Avalonia in Core; gap 0 gives the same result as before. | Success: Tests cover straight, curved and slanted cuts without slivers, an incomplete crossing and a covered piece. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 2. Open lines
  - Files: src/PressToShape.Core/Cutting/LineCut.cs, tests/PressToShape.Core.Tests/LineCutTests.cs
  - Each crossing removes a stretch as long as the gap
  - _Leverage: LineCut.Crossed, Kept_
  - _Requirements: R4.3, R1.5_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Widen the knife's crossings by the gap, see design.md and requirements R4.3, R1.5 | Restrictions: No Avalonia in Core; gap 0 gives the same result as before. | Success: Tests cover the stretch, overlapping crossings, a crossing near an end and a line removed completely. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 3. Closed frames
  - Files: src/PressToShape.Core/Cutting/CutOperations.cs, CutOperations.Frames.cs, tests/PressToShape.Core.Tests/CutOperationsTests.cs
  - With a gap, closed outlines without a fill are cut as areas, open sub-paths as lines
  - _Leverage: AreaCut.Cut, Lines, Piece_
  - _Requirements: R4.1, R4.2_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Cut shapes without a fill into closed frames, see design.md and requirements R4.1, R4.2 | Restrictions: No Avalonia in Core; gap 0 gives the same result as before. | Success: Tests cover a frame, a frame with a hole, variable widths, mixed sub-paths, an incomplete crossing and a mirror source. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 4. Remembered gap and keys
  - Files: src/PressToShape.App/Workspace/CutPreferences.cs, Settings/AppSettings.cs, ViewModels/Editor/CanvasAreaViewModel.Brush.cs (with tests)
  - KnifeGap 0 to 200, default 0; [ and ] step it, down from 1 to 0
  - _Leverage: EraserWidth, BrushPreferences.Step, StepBrushWidth_
  - _Requirements: R1.2, R1.3, R1.4_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Store the gap and step it with the keys, see design.md and requirements R1.2, R1.3, R1.4 | Restrictions: Stored values are untrusted. | Success: Tests cover range, invalid stored values and the steps including 0. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 5. Preview and cut
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.Cut.cs, CutTrail.cs, tests/PressToShape.App.Tests/CutInteractionTests.cs
  - With a gap the preview is the line that will be cut, marked as strip; the release passes the gap
  - _Leverage: CutTool.SmoothSlice, ShowCutTrail_
  - _Requirements: R2, R1.5_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Preview and cut with the gap, see design.md and requirements R2, R1.5 | Restrictions: The preview without a gap stays as it is. | Success: Tests cover trail and result, freehand and straight. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 6. Drawing the strip
  - Files: src/PressToShape.App/Controls/BrushStrokeControl.cs (with a test)
  - Strip with flat ends and the knife line on top
  - _Leverage: DrawTrail, EraserTrailBrush_
  - _Requirements: R2.1_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Draw the knife strip, see design.md and requirements R2.1 | Restrictions: No new colors in code. | Success: A headless test renders a strip trail. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 7. Desktop field
  - Files: src/PressToShape.App/Workspace/PropertiesSections.cs, ViewModels/Editor/PropertiesViewModel*.cs, Views/Editor/PropertiesView.axaml, Translations/de.po (with tests)
  - Knife section with a Gap field
  - _Leverage: The Eraser section_
  - _Requirements: R1.1_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Show the gap in the Properties tab, see design.md and requirements R1.1 | Restrictions: Texts translated. | Success: Section and field are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 8. Tablet field
  - Files: src/PressToShape.App/ViewModels/Tablet/SettingsBarViewModel.cs, Views/Tablet/SettingsBarView.axaml, tests/PressToShape.App.Tests/SettingsBarViewModelTests.cs
  - Bar content Knife with a Gap number and More
  - _Leverage: The eraser bar content, SliderTargetType_
  - _Requirements: R1.1_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Show the gap in the tablet top bar, see design.md and requirements R1.1 | Restrictions: Texts translated. | Success: Bar content, slider and More are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 9. Documentation
  - Files: docs/manual/drawing.md, shortcuts.md, docs/manual/images
  - Knife gap, keys, screenshots re-rendered
  - _Leverage: The knife text_
  - _Requirements: R1, R2, R3, R4_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Describe the gap, see design.md and requirements R1, R2, R3, R4 | Restrictions: Describe only what works. | Success: Manual updated and screenshots generated. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 10. Final checks
  - Files: docs/index, .spec-workflow/specs/knife-gap/device-report.md
  - Code index, all tests, format check, Android Release build, tablet check of a filled shape and an empty frame
  - _Leverage: README build commands_
  - _Requirements: all_
  - _Prompt: Implement the task for spec knife-gap, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Run all checks and try the gap on the tablet, see design.md and requirements all | Restrictions: Never use an emulator. | Success: All checks pass and the report says what was and was not checked. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._
