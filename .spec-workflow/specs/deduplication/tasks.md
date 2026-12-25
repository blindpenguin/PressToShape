# Tasks Document

- [x] 1. Fix the parent group after removing from a mirror
  - Files: src/PressToShape.App/Workspace/MirrorEditor.cs, src/PressToShape.App/Workspace/EditorState.Groups.cs, tests/PressToShape.App.Tests/MirrorEditorTests.cs
  - _Leverage: GeneratorEditor.LeaveGeneratorIfEntered_
  - _Requirements: R1.1, R1.2_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: First write a failing test: a mirror inside a group, entered, one source removed, expects the parent group to be entered. Also cover a mirror at top level. Then add `EditorState.LeaveEntered(Func<GroupShape,bool>)` and call it from MirrorEditor.RemoveAsync instead of LeaveAllGroups (requirements R1.1, R1.2) | Restrictions: Change no other mirror behavior. Do not commit unless asked | _Leverage: GeneratorEditor.LeaveGeneratorIfEntered | _Requirements: R1.1, R1.2 | Success: The new test fails before the fix and passes after it. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. Use LeaveEntered in the generator and live shape editors
  - Files: src/PressToShape.App/Workspace/GeneratorEditor.cs, src/PressToShape.App/Workspace/LiveShapeEditor.cs
  - _Leverage: EditorState.LeaveEntered_
  - _Requirements: R1.3, R2.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Replace LeaveGeneratorIfEntered and LeaveLiveShapeIfItsChildrenLeave by EditorState.LeaveEntered, adding tests for the entered group first where missing (requirements R1.3, R2.3) | Restrictions: Keep the step condition of the live shape editor and the call order. Do not commit unless asked | _Leverage: EditorState.LeaveEntered | _Requirements: R1.3, R2.3 | Success: Both private methods are gone, tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. Add PointMath
  - Files: src/PressToShape.Core/Geometry/PointMath.cs, tests/PressToShape.Core.Tests/Geometry/PointMathTests.cs
  - _Leverage: Quarter table in Shape.cs and SelectionTransforms.cs_
  - _Requirements: R4.1, R4.2, R4.4_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Geometry developer | Task: Add public PointMath with SinCos (exact at multiples of 90), two Rotate overloads, Length and Distance as in design.md, with XML docs and tests (requirements R4.1, R4.2, R4.4) | Restrictions: Use Math.Sqrt, not Hypot. No Avalonia. Do not commit unless asked | _Leverage: Quarter table in Shape.cs and SelectionTransforms.cs | _Requirements: R4.1, R4.2, R4.4 | Success: Tests cover quarter turns, negative and large angles, and compare with the old formulas. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Rotation in Core shapes and text
  - Files: src/PressToShape.Core/Shapes/Shape.cs, src/PressToShape.Core/Documents/TextOperations.cs, src/PressToShape.Core/Documents/TextOperations.Outlines.cs
  - _Leverage: PointMath_
  - _Requirements: R4.1_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.1) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.1 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 5. Rotation in Core transforms and gradients
  - Files: src/PressToShape.Core/Generators/GeneratorTransforms.cs, src/PressToShape.Core/Mirroring/MirrorTransforms.cs, src/PressToShape.Core/Shapes/GradientGeometry.cs
  - _Leverage: PointMath_
  - _Requirements: R4.1_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.1) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.1 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 6. Rotation and distance in Core generators and mirror axis
  - Files: src/PressToShape.Core/Generators/GeneratorCopies.cs, src/PressToShape.Core/Generators/GeneratorLayout.cs, src/PressToShape.Core/Mirroring/MirrorAxis.cs
  - _Leverage: PointMath_
  - _Requirements: R4.1, R4.2_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath. Keep the snapping of MirrorAxis (requirements R4.1, R4.2) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.1, R4.2 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 7. Rotation and distance in selection code
  - Files: src/PressToShape.App/Workspace/SelectionGeometry.cs, src/PressToShape.App/Workspace/SelectionTransforms.cs, src/PressToShape.App/Workspace/RadiusHandles.cs
  - _Leverage: PointMath_
  - _Requirements: R4.1, R4.2, R4.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.1, R4.2, R4.3) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.1, R4.2, R4.3 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 8. Rotation and distance in generator handles
  - Files: src/PressToShape.App/Workspace/GeneratorHandles.cs, src/PressToShape.App/Workspace/GeneratorCopyHandles.cs, src/PressToShape.App/Workspace/CountSteppers.cs
  - _Leverage: PointMath_
  - _Requirements: R4.1, R4.2, R4.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.1, R4.2, R4.3) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.1, R4.2, R4.3 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 9. Rotation in mirror handles, polygons and live shape turns
  - Files: src/PressToShape.App/Workspace/MirrorHandles.cs, src/PressToShape.App/Workspace/ScreenPolygon.cs, src/PressToShape.App/Workspace/LiveShapeTurns.cs
  - _Leverage: PointMath_
  - _Requirements: R4.1_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.1) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.1 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 10. Rotation in gradient panel and generator bar
  - Files: src/PressToShape.App/ViewModels/Editor/GradientViewModel.cs, src/PressToShape.App/Workspace/GeneratorBarPlacement.cs
  - _Leverage: PointMath_
  - _Requirements: R4.1_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.1) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.1 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 11. Distance in path node editing
  - Files: src/PressToShape.Core/Shapes/PathNodeEditing.cs, src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs, src/PressToShape.Core/Shapes/PathNodeEditing.Types.cs
  - _Leverage: PointMath_
  - _Requirements: R4.2, R4.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.2, R4.3) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.2, R4.3 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 12. Distance in node types and path operations
  - Files: src/PressToShape.Core/Shapes/NodeTypes.cs, src/PressToShape.Core/PathOperations/SourceCurves.cs, src/PressToShape.Core/PathOperations/CurveFitting.cs
  - _Leverage: PointMath_
  - _Requirements: R4.2, R4.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.2, R4.3) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.2, R4.3 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 13. Distance in axis join and Bezier code
  - Files: src/PressToShape.Core/Mirroring/AxisJoin.cs, src/PressToShape.Core/Geometry/Bezier.cs, src/PressToShape.Core/Geometry/Flattening.cs
  - _Leverage: PointMath_
  - _Requirements: R4.2, R4.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.2, R4.3) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.2, R4.3 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 14. Distance in canvas interaction editing
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.Snapping.cs, src/PressToShape.App/Workspace/CanvasInteraction.PenEdit.cs, src/PressToShape.App/Workspace/CanvasInteraction.NodeDrags.cs
  - _Leverage: PointMath_
  - _Requirements: R4.2_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.2) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.2 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 15. Distance in smart guides, snap targets and pen
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.SmartGuides.cs, src/PressToShape.App/Workspace/PathPointTargets.cs, src/PressToShape.App/Workspace/PenDrawing.cs
  - _Leverage: PointMath_
  - _Requirements: R4.2_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath (requirements R4.2) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.2 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 16. Distance in hit tests, ring and touch
  - Files: src/PressToShape.App/Workspace/NodeHits.cs, src/PressToShape.App/Workspace/RingGeometry.cs, src/PressToShape.App/Workspace/TouchGestureTracker.cs
  - _Leverage: PointMath_
  - _Requirements: R4.2_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# refactoring developer | Task: Replace every inline or private rotation by degrees and point-to-point distance calculation in the listed files with PointMath. Then search all of src/ for leftover copies and fix them (requirements R4.2) | Restrictions: No behavior change beyond floating-point rounding. Leave radian polar math and distances to lines, segments or curves (use PointMath only for their point parts). Do not commit unless asked | _Leverage: PointMath | _Requirements: R4.2 | Success: No private copy remains in these files, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 17. Add ContainerOperations and use it for generators
  - Files: src/PressToShape.Core/Documents/ContainerOperations.cs, src/PressToShape.Core/Documents/GeneratorOperations.cs, src/PressToShape.Core/Documents/GeneratorOperations.Expand.cs
  - _Leverage: ShapeTree, PathShapeOperations.ReplaceInPlace_
  - _Requirements: R3.1, R3.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Core developer | Task: First add missing tests for generator results and failures. Then add ContainerOperations and ContainerType as in design.md and make GeneratorOperations call them. Update other callers of IsUsable and Sources (requirements R3.1, R3.3) | Restrictions: Public API and documents produced must not change. Do not commit unless asked | _Leverage: ShapeTree, PathShapeOperations.ReplaceInPlace | _Requirements: R3.1, R3.3 | Success: Generator tests pass unchanged. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 18. Use ContainerOperations for mirrors
  - Files: src/PressToShape.Core/Documents/MirrorOperations.cs
  - _Leverage: ContainerOperations_
  - _Requirements: R3.1, R3.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Core developer | Task: First add missing tests for mirror results and failures, then make MirrorOperations call ContainerOperations (requirements R3.1, R3.3) | Restrictions: Public API and documents produced must not change. Do not commit unless asked | _Leverage: ContainerOperations | _Requirements: R3.1, R3.3 | Success: Mirror tests pass unchanged. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 19. Share the recursive map of the transforms
  - Files: src/PressToShape.Core/Documents/ShapeTree.cs, src/PressToShape.Core/Generators/GeneratorTransforms.cs, src/PressToShape.Core/Mirroring/MirrorTransforms.cs
  - _Leverage: ShapeTree_
  - _Requirements: R3.2, R3.3_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Core developer | Task: Move the private Map to ShapeTree.MapLeaves, adding a nested mirror test first if missing (requirements R3.2, R3.3) | Restrictions: No behavior change. Do not commit unless asked | _Leverage: ShapeTree | _Requirements: R3.2, R3.3 | Success: One implementation, tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 20. Add CommandRunner
  - Files: src/PressToShape.App/Workspace/CommandRunner.cs, tests/PressToShape.App.Tests/CommandRunnerTests.cs
  - _Leverage: PathEditor.ApplyAsync, FakeMessageDialogs_
  - _Requirements: R2.1, R2.2_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add CommandRunner as in design.md, with tests for success, each failure message, a throwing operation, busy state and a document changed during background work (requirements R2.1, R2.2) | Restrictions: Same messages as today. Never block the UI thread. Do not commit unless asked | _Leverage: PathEditor.ApplyAsync, FakeMessageDialogs | _Requirements: R2.1, R2.2 | Success: Tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 21. Use CommandRunner in the path and live shape editors
  - Files: src/PressToShape.App/Workspace/PathEditor.cs, src/PressToShape.App/Workspace/LiveShapeEditor.cs
  - _Leverage: CommandRunner_
  - _Requirements: R2.1, R2.2, R2.4_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Each editor owns a CommandRunner and forwards IsBusy and BusyChanged (requirements R2.1, R2.2, R2.4) | Restrictions: Public members and constructors stay the same. Do not commit unless asked | _Leverage: CommandRunner | _Requirements: R2.1, R2.2, R2.4 | Success: Existing editor tests pass unchanged. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 22. Share the generator and mirror editor logic
  - Files: src/PressToShape.App/Workspace/ContainerSelection.cs, src/PressToShape.App/Workspace/GeneratorEditor.cs, src/PressToShape.App/Workspace/MirrorEditor.cs
  - _Leverage: CommandRunner_
  - _Requirements: R2.1, R2.3, R2.4_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Use CommandRunner.ApplyAsync and add ContainerSelection with RemoveAll and AddPlan, adding missing editor tests first (requirements R2.1, R2.3, R2.4) | Restrictions: Do not add an exception guard these commands do not have today. Do not commit unless asked | _Leverage: CommandRunner | _Requirements: R2.1, R2.3, R2.4 | Success: Duplicated private methods are gone, tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 23. Write settings with the shared atomic write
  - Files: src/PressToShape.App/Settings/JsonFileSettingsStore.cs, tests/PressToShape.App.Tests/SettingsStoreTests.cs
  - _Leverage: LocalFileStore.WriteAllBytesAtomic_
  - _Requirements: R5_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: First add tests for the exact file bytes (no byte order mark), a failed save keeping the old file and no leftover temporary file. Then serialize to UTF-8 bytes and call LocalFileStore.WriteAllBytesAtomic (requirements R5) | Restrictions: ISettingsStore and the constructor stay. Do not commit unless asked | _Leverage: LocalFileStore.WriteAllBytesAtomic | _Requirements: R5 | Success: Own temporary file code and TryDelete are gone, tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 24. Share the tablet dialog host
  - Files: src/PressToShape.App/ViewModels/Tablet/OverlayDialogHost.cs, src/PressToShape.App/ViewModels/Tablet/SettingsDialogHost.cs, src/PressToShape.App/ViewModels/Tablet/NewDocumentDialogHost.cs
  - _Leverage: SettingsDialogHostTests, NewDocumentDialogHostTests_
  - _Requirements: R6.1_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Add the generic abstract OverlayDialogHost and derive both hosts from it, adding missing host tests first (requirements R6.1) | Restrictions: Class names and public members stay. Do not commit unless asked | _Leverage: SettingsDialogHostTests, NewDocumentDialogHostTests | _Requirements: R6.1 | Success: Tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 25. Share node handle drawing
  - Files: src/PressToShape.App/Workspace/IScreenNodeHandles.cs, src/PressToShape.App/Workspace/ScreenPathNode.cs, ScreenOverlayNode.cs, src/PressToShape.App/Controls/DocumentCanvasControl.cs
  - _Leverage: DrawNodeOverlay, DrawPenOverlay_
  - _Requirements: R6.2_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Before changing, take desktop screenshots of the node and pen overlays. Add IScreenNodeHandles and a generic `DrawNodeHandles<T>` (requirements R6.2) | Restrictions: No boxing of the node structs. No visual change. No emulator. Do not commit unless asked | _Leverage: DrawNodeOverlay, DrawPenOverlay | _Requirements: R6.2 | Success: Screenshots after the change match. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 26. Add the unit field style and use it in the properties panel
  - Files: src/PressToShape.App/Styles/Controls.axaml, src/PressToShape.App/Views/Editor/PropertiesView.axaml, tests/PressToShape.App.Tests/UnitFieldTests.cs
  - _Leverage: Existing TextBox.field and TextBlock.unit styles_
  - _Requirements: R7_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia XAML developer | Task: Take screenshots of the panels first. Add the TextBox.px style with a setter Template, a headless test that two fields each show their own label, and use the class in PropertiesView (requirements R7) | Restrictions: No visual or behavior change. Headless test uses HeadlessUi.CollectionName. Do not commit unless asked | _Leverage: Existing TextBox.field and TextBlock.unit styles | _Requirements: R7 | Success: Test passes, panel looks as before. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 27. Use the unit field style in the generator and mirror panels
  - Files: src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml, src/PressToShape.App/Views/Editor/MirrorPanelView.axaml
  - _Leverage: TextBox.px style_
  - _Requirements: R7_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia XAML developer | Task: Replace the InnerRightContent blocks with the px class (requirements R7) | Restrictions: Free-standing px labels stay. Do not commit unless asked | _Leverage: TextBox.px style | _Requirements: R7 | Success: No InnerRightContent px block remains, panels look as before. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 28. Share the fake shutdown
  - Files: tests/PressToShape.App.Tests/FakeShutdown.cs, the five App test classes that declare FakeShutdown
  - _Leverage: TabletShellViewModelTests_
  - _Requirements: R8.1, R8.4_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Test developer | Task: Add the call-counting FakeShutdown and delete the nested copies (requirements R8.1, R8.4) | Restrictions: Change no test assertions. Do not commit unless asked | _Leverage: TabletShellViewModelTests | _Requirements: R8.1, R8.4 | Success: One declaration, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 29. Share the fake compilation source
  - Files: tests/PressToShape.CodeIndex.Tests/FakeCompilationSource.cs, the CodeIndex test files that declare FakeSource or FakeProjects
  - _Leverage: CliAppTests.FakeSource_
  - _Requirements: R8.2, R8.4_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Test developer | Task: Add FakeCompilationSource with projects and optional load problems, replace every FakeSource and FakeProjects (requirements R8.2, R8.4) | Restrictions: Change no test assertions. Do not commit unless asked | _Leverage: CliAppTests.FakeSource | _Requirements: R8.2, R8.4 | Success: One declaration, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 30. Share RepoPaths
  - Files: tests/PressToShape.CodeIndex.Tests/PressToShape.CodeIndex.Tests.csproj, tests/PressToShape.CodeIndex.Tests/RepoPaths.cs
  - _Leverage: The FakeTextMeasurer link in App.Tests_
  - _Requirements: R8.3, R8.4_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Build developer | Task: Link App.Tests/RepoPaths.cs into CodeIndex.Tests and delete the copy (requirements R8.3, R8.4) | Restrictions: No new project or package. Do not commit unless asked | _Leverage: The FakeTextMeasurer link in App.Tests | _Requirements: R8.3, R8.4 | Success: One file, all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 31. Final verification and code index
  - Files: docs/index/
  - _Leverage: .claude/rules/code-index.md_
  - _Requirements: all_
  - _Prompt: Implement the task for spec deduplication, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer | Task: Run dotnet build, dotnet test and dotnet format --verify-no-changes, regenerate docs/index, run the desktop app and check the items of the design's testing strategy. Check the tablet only if a device is connected, else say so (requirements all) | Restrictions: No emulator. Do not commit unless asked. Never edit docs/index by hand. Do not commit unless asked | _Leverage: .claude/rules/code-index.md | _Requirements: all | Success: All checks pass and the report states what was not checked. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._
