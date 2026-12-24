# Tasks Document

- [x] 1. Add the mask settings to groups
  - Files: `src/PressToShape.Core/Masking/MaskSettings.cs`, `src/PressToShape.Core/Shapes/GroupShape.cs`, `src/PressToShape.Core/Documents/DocumentValidation.cs`, `tests/PressToShape.Core.Tests/MaskModelTests.cs`
  - Validated MaskSettings record (Type, Invert, IsLinked) and GroupShape.Mask, exclusive with the other roles and not IsPlain; the last child is the mask. The box follows R5.1 and R5.2 (content bounds if the mask is hidden). A mask group needs at least two children
  - _Leverage: GroupShape.BoxOfGroup, RequireOneRole_
  - _Requirements: R1.5, R5.1, R5.2, R8.2_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Validated MaskSettings record (Type, Invert, IsLinked) and GroupShape.Mask, exclusive with the other roles and not IsPlain; the last child is the mask. The box follows R5.1 and R5.2 (content bounds if the mask is hidden). A mask group needs at least two children | Restrictions: Core only, no Avalonia types; groups without a mask keep their behavior | _Leverage: GroupShape.BoxOfGroup, RequireOneRole | _Requirements: R1.5, R5.1, R5.2, R8.2 | Success: Box cases, role exclusion, child count and Leaves tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. Add mask area and coverage
  - Files: `src/PressToShape.Core/Masking/MaskGeometry.cs`, `src/PressToShape.Core/Shapes/GroupShape.cs`, `tests/PressToShape.Core.Tests/MaskGeometryTests.cs`
  - MaskGeometry.Covers as in the design: live, generator, mirror, nested mask and group rules, inverted and hidden mask; GroupShape.ContainsLocal uses it for mask groups
  - _Leverage: LiveShapeGeometry.Contains, GeneratorCopies.Contains, MirrorGeometry.ShapeAt_
  - _Requirements: R2.2, R2.3, R5.3, R5.4, R5.6_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: MaskGeometry.Covers as in the design: live, generator, mirror, nested mask and group rules, inverted and hidden mask; GroupShape.ContainsLocal uses it for mask groups | Restrictions: Core only, no Avalonia types | _Leverage: LiveShapeGeometry.Contains, GeneratorCopies.Contains, MirrorGeometry.ShapeAt | _Requirements: R2.2, R2.3, R5.3, R5.4, R5.6 | Success: Every mask object type and both types with and without invert tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 3. Hit test and removal rules
  - Files: `src/PressToShape.Core/Documents/ShapeTree.HitTest.cs`, `src/PressToShape.Core/Documents/ShapeTree.cs`, `tests/PressToShape.Core.Tests/MaskTreeTests.cs`
  - Hit test a mask group as in the design (not entered and entered); ShapeTree.Remove replaces a group that loses its mask by its content and removes one that loses all content
  - _Leverage: HitTestLive, RemoveIn_
  - _Requirements: R5.3, R5.4, R6.7, R6.8_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Hit test a mask group as in the design (not entered and entered); ShapeTree.Remove replaces a group that loses its mask by its content and removes one that loses all content | Restrictions: Core only, no Avalonia types; other groups unchanged | _Leverage: HitTestLive, RemoveIn | _Requirements: R5.3, R5.4, R6.7, R6.8 | Success: Entered and not entered hits, both removal rules, also nested, tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. Protect the mask object in stacking and grouping
  - Files: `src/PressToShape.Core/Documents/ArrangeOperations.cs`, `src/PressToShape.Core/Documents/GroupOperations.cs`, `src/PressToShape.Core/Documents/ShapeTree.cs`, `tests/PressToShape.Core.Tests/MaskProtectionTests.cs`
  - IsMaskObject helper; Arrange and MoveAbove never move the mask object or put anything above it; Group refuses it
  - _Leverage: ArrangeOperations.Reorder_
  - _Requirements: R6.3_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: IsMaskObject helper; Arrange and MoveAbove never move the mask object or put anything above it; Group refuses it | Restrictions: Core only, no Avalonia types | _Leverage: ArrangeOperations.Reorder | _Requirements: R6.3 | Success: Every ArrangeType, MoveAbove and Group with the mask tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 5. Commands on shapes in and around mask groups
  - Files: `src/PressToShape.Core/Documents/GeneratorOperations.cs`, `src/PressToShape.Core/Documents/PathShapeOperations.cs`, `src/PressToShape.Core/Documents/LiveShapeOperations.cs`, `tests/PressToShape.Core.Tests/MaskCommandRulesTests.cs`
  - Accept mask groups as containers where plain groups are accepted; Make, boolean, Combine and Break Apart refuse the mask object and mask groups as operands (R8.3); Convert to Path and Reverse Direction walk into mask groups
  - _Leverage: GeneratorOperations.Sources, AffectedLeaves_
  - _Requirements: R6.3, R8.3, R8.4, R8.7_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Accept mask groups as containers where plain groups are accepted; Make, boolean, Combine and Break Apart refuse the mask object and mask groups as operands (R8.3); Convert to Path and Reverse Direction walk into mask groups | Restrictions: Core only, no Avalonia types | _Leverage: GeneratorOperations.Sources, AffectedLeaves | _Requirements: R6.3, R8.3, R8.4, R8.7 | Success: Each acceptance and refusal tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 6. Add the mask commands in Core
  - Files: `src/PressToShape.Core/Documents/MaskOperations.cs`, `tests/PressToShape.Core.Tests/MaskOperationsTests.cs`
  - Make (at the topmost object, depth limit), Add, Remove, SetSettings and Release
  - _Leverage: MirrorOperations, GeneratorOperations.Sources, PathShapeOperations.ReplaceInPlace_
  - _Requirements: R1.1-R1.6, R4.5, R4.6, R6.5-R6.9, R7.1_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Make (at the topmost object, depth limit), Add, Remove, SetSettings and Release | Restrictions: Core only, no Avalonia types; return failures, never throw for a wrong selection | _Leverage: MirrorOperations, GeneratorOperations.Sources, PathShapeOperations.ReplaceInPlace | _Requirements: R1.1-R1.6, R4.5, R4.6, R6.5-R6.9, R7.1 | Success: Each command and refusal tested, also across layers and groups; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 7. Save and load mask groups
  - Files: `src/PressToShape.Core/IO/ProjectFile.Mask.cs, ProjectFile.cs, ProjectFileDtos.cs`, `tests/PressToShape.Core.Tests/MaskFileTests.cs`
  - Read and write the mask entry with the load checks of the design
  - _Leverage: ProjectFile.Mirror_
  - _Requirements: R9.1-R9.3_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Read and write the mask entry with the load checks of the design | Restrictions: Old files and files without masks are written as before; input is untrusted | _Leverage: ProjectFile.Mirror | _Requirements: R9.1-R9.3 | Success: Round trip and every corrupt case tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Export mask groups as SVG
  - Files: `src/PressToShape.Core/IO/SvgExport.Mask.cs, SvgExport.cs`, `tests/PressToShape.Core.Tests/MaskSvgTests.cs`
  - clipPath and mask export as in the design, with running ids, inverted colors and the hidden mask case
  - _Leverage: SvgExport.WriteShape, WriteTextLines_
  - _Requirements: R9.4-R9.6_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: clipPath and mask export as in the design, with running ids, inverted colors and the hidden mask case | Restrictions: Core only, no Avalonia types; no filters, no external references | _Leverage: SvgExport.WriteShape, WriteTextLines | _Requirements: R9.4-R9.6 | Success: Every export variant tested, ids unique, output of other documents unchanged; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. Mask groups in mirrors and generators
  - Files: `src/PressToShape.Core/Mirroring/MirrorGeometry.cs, ShapeReflection.cs`, `src/PressToShape.Core/Generators/GeneratorCopies.cs`, `tests/PressToShape.Core.Tests/MaskInMirrorGeneratorTests.cs`
  - A mirror reflects a mask group as a whole; a generator copies it with its structure and colors only the content; Expand and SVG of both give new ids to nested shapes
  - _Leverage: ShapeReflection, GeneratorCopies.Collect and Copy_
  - _Requirements: R8.4-R8.6_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: A mirror reflects a mask group as a whole; a generator copies it with its structure and colors only the content; Expand and SVG of both give new ids to nested shapes | Restrictions: Core only, no Avalonia types; results without masks must not change | _Leverage: ShapeReflection, GeneratorCopies.Collect and Copy | _Requirements: R8.4-R8.6 | Success: Reflect, copy, color list, expand and export tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 10. Transform targets and snapping
  - Files: `src/PressToShape.App/Workspace/SelectionQueries.cs`, `src/PressToShape.App/Workspace/SnapTargets.cs, SmartTargets.cs, PathPointTargets.cs`, `tests/PressToShape.App.Tests/MaskTransformTests.cs`
  - SelectedTransformLeaves gives all children of a mask group, and only the content for a directly selected unlinked one; snapping uses the box of a mask group
  - _Leverage: SelectedTransformLeaves, SelectionTransforms_
  - _Requirements: R4.2-R4.4, R5.1, R8.1_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: SelectedTransformLeaves gives all children of a mask group, and only the content for a directly selected unlinked one; snapping uses the box of a mask group | Restrictions: Do not add mask cases to SelectionTransforms; frame stays the visible box | _Leverage: SelectedTransformLeaves, SelectionTransforms | _Requirements: R4.2-R4.4, R5.1, R8.1 | Success: Move, resize, rotate, flip and align tested for linked, unlinked and enclosed groups; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 11. Entering, drawing inside and duplicating
  - Files: `src/PressToShape.App/Workspace/EditorState.Mirror.cs, EditorState.Groups.cs`, `src/PressToShape.App/Workspace/SelectionEditor.cs`, `tests/PressToShape.App.Tests/MaskEditingTests.cs`
  - WithDrawnShape and CanDraw cover an entered mask group (below the mask) and groups in it; duplicating the mask object puts the copy below it
  - _Leverage: EnteredMirror, WithDrawnShape_
  - _Requirements: R6.1, R6.3, R6.4, R8.1_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: WithDrawnShape and CanDraw cover an entered mask group (below the mask) and groups in it; duplicating the mask object puts the copy below it | Restrictions: Behavior outside masks unchanged | _Leverage: EnteredMirror, WithDrawnShape | _Requirements: R6.1, R6.3, R6.4, R8.1 | Success: Shape tools, Pen, Text and Duplicate tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 12. Add the mask entry to the canvas scene
  - Files: `src/PressToShape.App/Workspace/CanvasScene.cs, CanvasScene.Generator.cs`, `src/PressToShape.App/Workspace/ScreenShape.cs`, `tests/PressToShape.App.Tests/CanvasSceneMaskTests.cs`
  - ScreenShapeType.Masked with content, mask, type, invert and opacity, also for entries from mirrors and generators; white mask paint for clipping; hidden mask gives plain content
  - _Leverage: CanvasScene.AddMirrored_
  - _Requirements: R2.1-R2.3, R3.3, R3.4_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: ScreenShapeType.Masked with content, mask, type, invert and opacity, also for entries from mirrors and generators; white mask paint for clipping; hidden mask gives plain content | Restrictions: No compositing rules in the control beyond the entry | _Leverage: CanvasScene.AddMirrored | _Requirements: R2.1-R2.3, R3.3, R3.4 | Success: Scene entries tested, dimming and layer opacity kept; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 13. Compose masks on the canvas
  - Files: `src/PressToShape.App/Controls/MaskPixels.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Mask.cs, DocumentCanvasControl.cs`, `tests/PressToShape.App.Tests/MaskPixelsTests.cs, DocumentCanvasControlMaskTests.cs`
  - Pure pixel rules and offscreen composing as in the design, with error handling
  - _Leverage: RenderTargetBitmap, BitmapBlendingMode.DestinationIn, HeadlessUi_
  - _Requirements: R2.1, R2.4, R3.1-R3.3, R4.1_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Pure pixel rules and offscreen composing as in the design, with error handling | Restrictions: No new package; headless tests use the HeadlessUi collection and never block | _Leverage: RenderTargetBitmap, BitmapBlendingMode.DestinationIn, HeadlessUi | _Requirements: R2.1, R2.4, R3.1-R3.3, R4.1 | Success: Pixel tests for clipping, opacity, inverted, nested and stroke at the edge pass; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 14. Show the mask outline
  - Files: `src/PressToShape.App/Workspace/LiveChildOutlines.cs`, `src/PressToShape.App/Workspace/SelectionOverlay.cs`, `tests/PressToShape.App.Tests/MaskOutlineTests.cs`
  - Thin outline of the mask object when the mask group is entered or selected
  - _Leverage: LiveChildOutlines_
  - _Requirements: R5.5, R6.2_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Thin outline of the mask object when the mask group is entered or selected | Restrictions: Theme brushes only | _Leverage: LiveChildOutlines | _Requirements: R5.5, R6.2 | Success: Entered and selected outlines tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 15. Add the mask editor
  - Files: `src/PressToShape.App/Workspace/MaskEditor.cs`, `src/PressToShape.Core/History/HistoryStepType.cs`, `tests/PressToShape.App.Tests/MaskEditorTests.cs`
  - Can-run properties and one history step per command, selection and messages; history step names translated where the others are
  - _Leverage: MirrorEditor_
  - _Requirements: R1.3, R6.5, R6.6, R6.9, R7.1, R7.2, R10.4, R10.5_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Can-run properties and one history step per command, selection and messages; history step names translated where the others are | Restrictions: Update de.po for every new text | _Leverage: MirrorEditor | _Requirements: R1.3, R6.5, R6.6, R6.9, R7.1, R7.2, R10.4, R10.5 | Success: Can-run rules, one step per command and selection tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 16. Add the mask menus
  - Files: `src/PressToShape.App/ViewModels/Editor/MaskMenuCommands.cs`, `src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs`, `src/PressToShape.App/ViewModels/Tablet/OverflowMenuViewModel.cs`, `src/PressToShape.App/Translations/de.po`
  - Object > Mask submenu replacing Clipping Mask, and the same commands in the tablet overflow; tests for menu and commands
  - _Leverage: MirrorMenuCommands_
  - _Requirements: R10.1, R10.3, R10.5_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Object > Mask submenu replacing Clipping Mask, and the same commands in the tablet overflow; tests for menu and commands | Restrictions: Unique mnemonics; no toolbar or ring entries | _Leverage: MirrorMenuCommands | _Requirements: R10.1, R10.3, R10.5 | Success: Menus and enabled states tested, TranslationConsistencyTests pass; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 17. Add the mask section to Properties
  - Files: `src/PressToShape.App/ViewModels/Editor/MaskPanelViewModel.cs`, `src/PressToShape.App/Views/Editor/MaskPanelView.axaml, PropertiesView.axaml`, `tests/PressToShape.App.Tests/MaskPanelViewModelTests.cs`
  - Type, Invert and Link for a single selected mask group, touch sized on the tablet
  - _Leverage: MirrorPanelViewModel and view; explore with docs/index first_
  - _Requirements: R4.5, R4.6, R10.2, R10.3, R10.5_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Type, Invert and Link for a single selected mask group, touch sized on the tablet | Restrictions: No hardcoded colors or sizes; compiled bindings | _Leverage: MirrorPanelViewModel and view; explore with docs/index first | _Requirements: R4.5, R4.6, R10.2, R10.3, R10.5 | Success: Panel behavior and translations tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 18. Show mask groups in the object list
  - Files: `src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs, ObjectRowViewModel.cs`, `src/PressToShape.App/Views/Editor/LayersView.axaml`, `tests/PressToShape.App.Tests/MaskLayersViewModelTests.cs`
  - Rows with own icon and default name, marker on the mask object, drag rules that protect the mask
  - _Leverage: Mirror rows; explore with docs/index first_
  - _Requirements: R6.2, R6.3, R8.1_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Rows with own icon and default name, marker on the mask object, drag rules that protect the mask | Restrictions: Icons from Material.Icons | _Leverage: Mirror rows; explore with docs/index first | _Requirements: R6.2, R6.3, R8.1 | Success: Rows, rename, drag and Ungroup disabled tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 19. Benchmark masked drawing
  - Files: `tests/PressToShape.Benchmarks/MaskBenchmarks.cs`
  - 500 nodes at 1920x1200 for both types against the 33 ms limit
  - _Leverage: MirrorBenchmarks_
  - _Requirements: NFR Performance_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: 500 nodes at 1920x1200 for both types against the 33 ms limit | Restrictions: If the limit is missed, report and ask before adding a faster path | _Leverage: MirrorBenchmarks | _Requirements: NFR Performance | Success: Benchmark runs and the result is reported; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [-] 20. Documents and checks
  - Files: `docs/feature-gap.md, README.md if it lists features`, `docs/index/`
  - Describe masks, regenerate the code index, run dotnet build, test and format check, and check by hand: desktop run, exported SVG in a browser and Inkscape, tablet on the real device
  - _Leverage: docs/index tool_
  - _Requirements: R9.4, R11.1_
  - _Prompt: Implement the task for spec masks, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Describe masks, regenerate the code index, run dotnet build, test and format check, and check by hand: desktop run, exported SVG in a browser and Inkscape, tablet on the real device | Restrictions: No emulator; report what could not be checked | _Leverage: docs/index tool | _Requirements: R9.4, R11.1 | Success: check and all tests pass; manual results reported; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
