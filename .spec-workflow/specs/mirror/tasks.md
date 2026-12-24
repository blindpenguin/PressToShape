# Tasks Document

- [x] 1. Add mirror settings, axis and reflection
  - Files: `src/PressToShape.Core/Mirroring/MirrorSettings.cs, MirrorAxis.cs`, `src/PressToShape.Core/Mirroring/ShapeReflection.cs`, `tests/PressToShape.Core.Tests/MirrorReflectionTests.cs`
  - Validated MirrorSettings record as in the design data models, axis maths (signed distance, reflect and project a point) and the reflection of one shape across any axis, with readable text
  - _Leverage: ShapeMirroring.MirrorX, Guard_
  - _Requirements: R2.1, R3.2, R3.3_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Validated MirrorSettings record as in the design data models, axis maths (signed distance, reflect and project a point) and the reflection of one shape across any axis, with readable text | Restrictions: Core only; do not change the Flip commands | _Leverage: ShapeMirroring.MirrorX, Guard | _Requirements: R2.1, R3.2, R3.3 | Success: Reflections at 0, 45, 90 and arbitrary degrees tested, also rotated rectangle with radii and text; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. Split curves at the axis
  - Files: `src/PressToShape.Core/Mirroring/AxisSplit.cs`, `tests/PressToShape.Core.Tests/AxisSplitTests.cs`
  - Split a sub-path's segments where they cross the axis, put points within 1e-4 exactly on it, drop pieces lying along it and give the chains of each side
  - _Leverage: Bezier.Split, MirrorAxis_
  - _Requirements: R4.3, R4.4, R4.9, R4.10_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Split a sub-path's segments where they cross the axis, put points within 1e-4 exactly on it, drop pieces lying along it and give the chains of each side | Restrictions: No BooleanEngine or Clipper; keep unsplit nodes unchanged | _Leverage: Bezier.Split, MirrorAxis | _Requirements: R4.3, R4.4, R4.9, R4.10 | Success: Crossing, touching, tangent and along-axis segments tested, lines and curves; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 3. Join halves
  - Files: `src/PressToShape.Core/Mirroring/AxisJoin.cs`, `tests/PressToShape.Core.Tests/AxisJoinTests.cs`
  - Join a path with its reflection as in the design steps: crossing test, kept side, chains closed or open, sub-paths that miss the axis, seam node types, and 'not touching'
  - _Leverage: AxisSplit, ShapeReflection, PathShape.Create, ShapeConversion.ToPath_
  - _Requirements: R4.1-R4.6, R4.9_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Join a path with its reflection as in the design steps: crossing test, kept side, chains closed or open, sub-paths that miss the axis, seam node types, and 'not touching' | Restrictions: One-sided shapes ignore the kept side; reflected pieces are reversed | _Leverage: AxisSplit, ShapeReflection, PathShape.Create, ShapeConversion.ToPath | _Requirements: R4.1-R4.6, R4.9 | Success: Open one and both ends, crossing closed, compound with hole, edge on axis, one-point touch, rotated and rounded shapes tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. Compute the mirror result
  - Files: `src/PressToShape.Core/Mirroring/MirrorGeometry.cs`, `tests/PressToShape.Core.Tests/MirrorGeometryTests.cs`, `src/PressToShape.Core/Shapes/GroupShape.cs`
  - GroupShape.Mirror (exclusive with IsLive and Generator, box from the result), and the memoized result: join or copy per leaf, one or two axes, live sources, text copied, LargerSide
  - _Leverage: AxisJoin, LiveShapeGeometry memo, GeneratorCopies_
  - _Requirements: R1.5, R1.7, R1.8, R2.2, R3.1, R3.4, R4.5-R4.8, R5.5_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: GroupShape.Mirror (exclusive with IsLive and Generator, box from the result), and the memoized result: join or copy per leaf, one or two axes, live sources, text copied, LargerSide | Restrictions: Never store the result; normal, live and generator groups unchanged | _Leverage: AxisJoin, LiveShapeGeometry memo, GeneratorCopies | _Requirements: R1.5, R1.7, R1.8, R2.2, R3.1, R3.4, R4.5-R4.8, R5.5 | Success: Order, four-way symmetry, groups, live source, hidden sources and box tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 5. Handle mirrors in the shape tree
  - Files: `src/PressToShape.Core/Documents/ShapeTree.cs`, `src/PressToShape.Core/Documents/ShapeTree.HitTest.cs`, `tests/PressToShape.Core.Tests/MirrorTreeTests.cs`
  - A mirror is one leaf; hit test uses the result (box without visible sources, sources when entered); Translate moves the axis
  - _Leverage: ShapeTree generator branches, MirrorGeometry_
  - _Requirements: R1.5, R1.6, R5.1_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: A mirror is one leaf; hit test uses the result (box without visible sources, sources when entered); Translate moves the axis | Restrictions: Follow the generator branches | _Leverage: ShapeTree generator branches, MirrorGeometry | _Requirements: R1.5, R1.6, R5.1 | Success: Hit on both sides, entered hit and move tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 6. Transform and validate mirrors
  - Files: `src/PressToShape.Core/Mirroring/MirrorTransforms.cs`, `src/PressToShape.Core/Documents/DocumentValidation.cs`, `tests/PressToShape.Core.Tests/MirrorTransformsTests.cs`
  - Move, turn, scale and flip sources with the axis (flip swaps the first kept side), and the nesting and limit rules
  - _Leverage: GeneratorTransforms, DocumentValidation generator checks_
  - _Requirements: R1.2, R1.5, R7.3_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Move, turn, scale and flip sources with the axis (flip swaps the first kept side), and the nesting and limit rules | Restrictions: At most 1,000 sources and 100,000 source nodes | _Leverage: GeneratorTransforms, DocumentValidation generator checks | _Requirements: R1.2, R1.5, R7.3 | Success: Each transform gives the transformed result; forbidden nesting fails; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 7. Allow mirrors inside generators
  - Files: `src/PressToShape.Core/Generators/GeneratorCopies.cs`, `src/PressToShape.Core/Generators/GeneratorTransforms.cs`, `tests/PressToShape.Core.Tests/MirrorInGeneratorTests.cs`
  - A generator source that is or holds a mirror is copied as its result, and generator transforms move the mirror axis too
  - _Leverage: MirrorGeometry, MirrorTransforms_
  - _Requirements: R1.9_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: A generator source that is or holds a mirror is copied as its result, and generator transforms move the mirror axis too | Restrictions: Do not change generator output without mirrors | _Leverage: MirrorGeometry, MirrorTransforms | _Requirements: R1.9 | Success: Copy, turn, scale and flip of a generator with a mirror source tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Add the mirror commands in Core
  - Files: `src/PressToShape.Core/Documents/MirrorOperations.cs`, `tests/PressToShape.Core.Tests/MirrorOperationsTests.cs`
  - Make, Add, Remove, Expand, Release and SetSettings with eligibility checks and default axis
  - _Leverage: GeneratorOperations_
  - _Requirements: R1.1-R1.4, R1.9, R5.6, R5.7, R6.1-R6.3_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Make, Add, Remove, Expand, Release and SetSettings with eligibility checks and default axis | Restrictions: Return failures, never throw for a wrong selection | _Leverage: GeneratorOperations | _Requirements: R1.1-R1.4, R1.9, R5.6, R5.7, R6.1-R6.3 | Success: Each command and refusal tested; Expand looks like the mirror; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. Save, load and export mirrors
  - Files: `src/PressToShape.Core/IO/ProjectFile.Mirror.cs, ProjectFile.cs, ProjectFileDtos.cs`, `src/PressToShape.Core/IO/SvgExport.cs`, `tests/PressToShape.Core.Tests/MirrorFileTests.cs`
  - The mirror object in the project file with load checks, and SVG as a group of result shapes
  - _Leverage: ProjectFile.Generator, SvgExport generator branch_
  - _Requirements: R7.1-R7.4_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: The mirror object in the project file with load checks, and SVG as a group of result shapes | Restrictions: Old files load unchanged; input is untrusted | _Leverage: ProjectFile.Generator, SvgExport generator branch | _Requirements: R7.1-R7.4 | Success: Round trip, corrupt cases and SVG tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 10. Add the mirror editor
  - Files: `src/PressToShape.App/Workspace/MirrorEditor.cs`, `src/PressToShape.App/Workspace/HistoryStepNames.cs and src/PressToShape.Core/History/HistoryStepType.cs`, `tests/PressToShape.App.Tests/MirrorEditorTests.cs`
  - Can-run rules, one history step per command, selection afterwards, messages; add history names to de.po
  - _Leverage: GeneratorEditor_
  - _Requirements: R1.3, R6.3, R8.4, R8.5_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Can-run rules, one history step per command, selection afterwards, messages; add history names to de.po | Restrictions: No change during a drag | _Leverage: GeneratorEditor | _Requirements: R1.3, R6.3, R8.4, R8.5 | Success: One step per command and every can-run rule tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 11. Apply selection transforms to mirrors
  - Files: `src/PressToShape.App/Workspace/SelectionTransforms.cs`, `src/PressToShape.App/Workspace/SelectionTransforms.Quarter.cs`, `tests/PressToShape.App.Tests/MirrorSelectionTransformTests.cs`
  - Move, rotate, proportional resize and flip of a selected mirror
  - _Leverage: MirrorTransforms, generator branches_
  - _Requirements: R1.5_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Move, rotate, proportional resize and flip of a selected mirror | Restrictions: Force uniform scale | _Leverage: MirrorTransforms, generator branches | _Requirements: R1.5 | Success: Each transform tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 12. Treat mirrors like generators elsewhere
  - Files: `src/PressToShape.App/Workspace/ObjectEditor.cs, SelectionQueries.cs, ToolSelection.cs`, `src/PressToShape.App/Workspace/SnapTargets.cs, SmartTargets.cs, PathPointTargets.cs`, `tests/PressToShape.App.Tests/MirrorSelectionTests.cs`
  - Ungroup and path operations refuse a mirror, snapping uses the drawn result, and every other GroupShape.Generator or IsPlain branch is reviewed
  - _Leverage: grep for Generator and IsPlain_
  - _Requirements: R1.5, R2.4_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Ungroup and path operations refuse a mirror, snapping uses the drawn result, and every other GroupShape.Generator or IsPlain branch is reviewed | Restrictions: Change only branches that need it | _Leverage: grep for Generator and IsPlain | _Requirements: R1.5, R2.4 | Success: Behaviour tested; reviewed places listed in the log; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 13. Draw mirrors on the canvas
  - Files: `src/PressToShape.App/Workspace/CanvasScene.cs and CanvasScene.Generator.cs`, `src/PressToShape.App/Workspace/LiveChildOutlines.cs`, `tests/PressToShape.App.Tests/MirrorSceneTests.cs`
  - Draw the result (one layer when faded, live sources requested), and thin source outlines while entered; add a headless opacity test
  - _Leverage: ScreenLayer, AddCopies_
  - _Requirements: R1.7, R1.8, R5.1, R5.2_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Draw the result (one layer when faded, live sources requested), and thin source outlines while entered; add a headless opacity test | Restrictions: Result stays at full strength when entered | _Leverage: ScreenLayer, AddCopies | _Requirements: R1.7, R1.8, R5.1, R5.2 | Success: Scene order, outlines and opacity tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 14. Draw into an entered mirror
  - Files: `src/PressToShape.App/Workspace/EditorState.Groups.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.cs, CanvasInteraction.Pen.cs, CanvasInteraction.Text.cs`, `tests/PressToShape.App.Tests/MirrorDrawingTests.cs`
  - EditorState.AddDrawnShape and the matching can-draw check for shape tools, Pen and Text; reflect the Pen preview
  - _Leverage: LeaveEnteredGroupIfGone, ShapeReflection_
  - _Requirements: R5.2, R5.3_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: EditorState.AddDrawnShape and the matching can-draw check for shape tools, Pen and Text; reflect the Pen preview | Restrictions: Plain groups outside a mirror behave as today | _Leverage: LeaveEnteredGroupIfGone, ShapeReflection | _Requirements: R5.2, R5.3 | Success: Each tool adds to the mirror; Pen preview mirrored; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 15. Snap to the axis
  - Files: `src/PressToShape.App/Workspace/MirrorSnapping.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Snapping.cs`, `tests/PressToShape.App.Tests/MirrorSnappingTests.cs`
  - Project Pen points, dragged nodes and drawn corners onto a near axis or crossing, and shift a moved source to meet it; active with snapping switches off
  - _Leverage: Snapper, MirrorAxis_
  - _Requirements: R4.10, R5.4_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Project Pen points, dragged nodes and drawn corners onto a near axis or crossing, and shift a moved source to meet it; active with snapping switches off | Restrictions: Only inside a mirror; screen distance | _Leverage: Snapper, MirrorAxis | _Requirements: R4.10, R5.4 | Success: Angled axis, two axes, switches off and moved source tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 16. Add the axis handles
  - Files: `src/PressToShape.App/Workspace/MirrorHandles.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Mirror.cs`, `tests/PressToShape.App.Tests/MirrorHandlesTests.cs`
  - Move and turn handles per axis with drag preview, one history step, Escape, angle snapping and Shift
  - _Leverage: GeneratorHandles, CanvasInteraction.Generator_
  - _Requirements: R2.3-R2.5, R2.7, R2.8_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Move and turn handles per axis with drag preview, one history step, Escape, angle snapping and Shift | Restrictions: Select tool only | _Leverage: GeneratorHandles, CanvasInteraction.Generator | _Requirements: R2.3-R2.5, R2.7, R2.8 | Success: Positions, snapping, cancel and single step tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 17. Show axes and handles
  - Files: `src/PressToShape.App/Workspace/SelectionOverlay.cs`, `src/PressToShape.App/Controls (the overlay control) and Styles/Theme.axaml`, `src/PressToShape.App/Translations/de.po and tests/PressToShape.App.Tests/MirrorOverlayTests.cs`
  - Dashed axes and distinct handles when selected or entered, hover names, touch sizes, colors from the theme
  - _Leverage: generator handle drawing_
  - _Requirements: R2.3, R8.3_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Dashed axes and distinct handles when selected or entered, hover names, touch sizes, colors from the theme | Restrictions: No color in a view | _Leverage: generator handle drawing | _Requirements: R2.3, R8.3 | Success: Overlay tested; translations pass; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 18. Add the mirror menu and toolbar button
  - Files: `src/PressToShape.App/ViewModels/Editor/MirrorMenuCommands.cs, EditorShellViewModel.Mirrors.cs`, `src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs, ToolbarViewModel.cs`, `src/PressToShape.App/Translations/de.po and tests/PressToShape.App.Tests/MirrorMenuTests.cs`
  - Mirror menu with Mirror, Add, Remove, Swap Side (Axis 1), Swap Side (Axis 2), Expand, Release, and a toolbar button
  - _Leverage: GeneratorMenuCommands_
  - _Requirements: R8.1, R8.5_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Mirror menu with Mirror, Add, Remove, Swap Side (Axis 1), Swap Side (Axis 2), Expand, Release, and a toolbar button | Restrictions: Unique mnemonics | _Leverage: GeneratorMenuCommands | _Requirements: R8.1, R8.5 | Success: Enabled states, texts and mnemonics tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 19. Add the tablet commands
  - Files: `src/PressToShape.App/ViewModels/Tablet/OverflowMenuViewModel.cs, TabletShellViewModel.cs`, `tests/PressToShape.App.Tests/MirrorTabletMenuTests.cs`
  - Mirror submenu in the tablet overflow with the same commands
  - _Leverage: Generator submenu_
  - _Requirements: R8.3_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Mirror submenu in the tablet overflow with the same commands | Restrictions: Touch-sized targets | _Leverage: Generator submenu | _Requirements: R8.3 | Success: Same commands and states as desktop; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 20. Add the mirror panel
  - Files: `src/PressToShape.App/ViewModels/Editor/MirrorPanelViewModel.cs, InspectorViewModel.cs or PropertiesViewModel.cs`, `src/PressToShape.App/Views/Editor/MirrorPanelView.axaml (.cs), PropertiesView.axaml`, `src/PressToShape.App/Translations/de.po and tests/PressToShape.App.Tests/MirrorPanelTests.cs`
  - Join halves, Second axis, X, Y, Angle and a Swap side button per axis; enabling the second axis sets its side
  - _Leverage: GeneratorPanelViewModel, NumberFieldViewModel_
  - _Requirements: R2.1, R2.6, R4.6, R4.11, R8.2_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Join halves, Second axis, X, Y, Angle and a Swap side button per axis; enabling the second axis sets its side | Restrictions: One undo step per change; DynamicResource sizes | _Leverage: GeneratorPanelViewModel, NumberFieldViewModel | _Requirements: R2.1, R2.6, R4.6, R4.11, R8.2 | Success: Values, steps and visibility tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 21. Show mirrors in the Layers panel
  - Files: `src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs, ObjectRowType.cs, ObjectRowViewModel.cs`, `src/PressToShape.App/Views/Editor/LayersView.axaml`, `src/PressToShape.App/Translations/de.po and tests/PressToShape.App.Tests/MirrorLayersTests.cs`
  - Row 'Mirror' with its own icon; dropping into it refused
  - _Leverage: Generator row_
  - _Requirements: R1.5_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Row 'Mirror' with its own icon; dropping into it refused | Restrictions: Existing Material icons only | _Leverage: Generator row | _Requirements: R1.5 | Success: Row and drop refusal tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 22. Benchmark, document and verify
  - Files: `tests/PressToShape.Benchmarks/MirrorBenchmarks.cs`, `docs/feature-gap.md`, `docs/index/ (regenerated)`
  - Benchmark 500 and 100,000 source nodes, update the feature gap doc, regenerate the code index, run build, tests and format check, then a desktop run (and a tablet check if the tablet is connected, never an emulator)
  - _Leverage: GeneratorBenchmarks, code-index rule_
  - _Requirements: R9.1_
  - _Prompt: Implement the task for spec mirror, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Benchmark 500 and 100,000 source nodes, update the feature gap doc, regenerate the code index, run build, tests and format check, then a desktop run (and a tablet check if the tablet is connected, never an emulator) | Restrictions: Report failures and skipped checks honestly | _Leverage: GeneratorBenchmarks, code-index rule | _Requirements: R9.1 | Success: dotnet build, test, format and index check pass; results reported; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
