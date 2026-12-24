# Tasks Document

- [x] 1. Add the Base mask type to the model
  - Files: `src/PressToShape.Core/Masking/MaskSettings.cs, MaskGeometry.cs`; `src/PressToShape.Core/Shapes/GroupShape.cs`; `tests/PressToShape.Core.Tests/ClipGroupModelTests.cs`
  - MaskType.Base, GroupShape.MaskChild and ContentChildren, box of the base, covering by the base, nothing for a hidden base
  - _Leverage: MaskGeometry, BoxOfMask_
  - _Requirements: R2.6, R3.1, R3.2_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: MaskType.Base, GroupShape.MaskChild and ContentChildren, box of the base, covering by the base, nothing for a hidden base | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: MaskGeometry, BoxOfMask | _Requirements: R2.6, R3.1, R3.2 | Success: Child roles, box, covering and hidden base are tested; mask group behaviour is unchanged; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. Protect the base in tree rules and hit testing
  - Files: `src/PressToShape.Core/Documents/ShapeTree.cs, ShapeTree.HitTest.cs`; `src/PressToShape.Core/Documents/ArrangeOperations.cs, Document.cs`; `tests/PressToShape.Core.Tests/ClipGroupTreeTests.cs`
  - IsMaskObject via MaskChild, dissolve rules for removed base or content, arrange keeps the base first, moving above the base allowed, adding on top, hit testing
  - _Leverage: RemoveIn, ReorderContent, HitTestMasked_
  - _Requirements: R3.2, R4.2, R4.3, R4.6, R4.7_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: IsMaskObject via MaskChild, dissolve rules for removed base or content, arrange keeps the base first, moving above the base allowed, adding on top, hit testing | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: RemoveIn, ReorderContent, HitTestMasked | _Requirements: R3.2, R4.2, R4.3, R4.6, R4.7 | Success: Each rule is tested for clip groups and the mask tests still pass; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 3. Extend the mask operations
  - Files: `src/PressToShape.Core/Documents/MaskOperations.cs`; `src/PressToShape.Core/Generators/GeneratorCopies.cs`; `tests/PressToShape.Core.Tests/ClipGroupOperationsTests.cs`
  - Make, Add, Remove, Release for Base, SetSettings refusing changes from or to Base, generator color list paints the base only
  - _Leverage: MaskOperations, GeneratorCopies.Painted_
  - _Requirements: R1.1-R1.5, R3.3, R3.4, R4.4, R4.5, R4.7, R4.8_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Make, Add, Remove, Release for Base, SetSettings refusing changes from or to Base, generator color list paints the base only | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: MaskOperations, GeneratorCopies.Painted | _Requirements: R1.1-R1.5, R3.3, R3.4, R4.4, R4.5, R4.7, R4.8 | Success: Operations, refusals and generator colors are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. Save and load clip groups
  - Files: `src/PressToShape.Core/IO/ProjectFile.Mask.cs`; `tests/PressToShape.Core.Tests/IO/ClipGroupFileTests.cs`
  - Type "base" in the project file, reject invert or unlinked with it
  - _Leverage: ProjectFile.Mask_
  - _Requirements: R5.1, R5.2_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Type "base" in the project file, reject invert or unlinked with it | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: ProjectFile.Mask | _Requirements: R5.1, R5.2 | Success: Round trip and corrupt input are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 5. Export clip groups to SVG
  - Files: `src/PressToShape.Core/IO/SvgExport.cs, SvgExport.Mask.cs`; `tests/PressToShape.Core.Tests/IO/ClipGroupSvgTests.cs`
  - Base fill, clipped content, base stroke inside a group with opacity; fill-only and stroke-only paint modes; hidden base writes nothing
  - _Leverage: WriteMasked, MaskPaint_
  - _Requirements: R2.1-R2.4, R2.6, R5.3_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Base fill, clipped content, base stroke inside a group with opacity; fill-only and stroke-only paint modes; hidden base writes nothing | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: WriteMasked, MaskPaint | _Requirements: R2.1-R2.4, R2.6, R5.3 | Success: Markup for single, group and nested bases is tested; ids are unique; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 6. Build the canvas scene for clip groups
  - Files: `src/PressToShape.App/Workspace/CanvasScene.Mask.cs, ScreenShape.cs`; `tests/PressToShape.App.Tests/CanvasSceneClipGroupTests.cs`
  - Under and Over lists, clip area from the base painted solid, split applied to every part of a composite base, no entry for a hidden base
  - _Leverage: PaintedSolid, AddMasked_
  - _Requirements: R2.1-R2.4, R2.6_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Under and Over lists, clip area from the base painted solid, split applied to every part of a composite base, no entry for a hidden base | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: PaintedSolid, AddMasked | _Requirements: R2.1-R2.4, R2.6 | Success: Entries for single, group and hidden bases are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 7. Draw clip groups on the canvas
  - Files: `src/PressToShape.App/Controls/DocumentCanvasControl.Mask.cs`; `tests/PressToShape.App.Tests/DocumentCanvasControlClipGroupTests.cs`; `tests/PressToShape.Benchmarks/MaskBenchmarks.cs`
  - Draw Under, composed content and Over inside the group opacity, also when the composed area is empty; add the type to the benchmark
  - _Leverage: DrawMasked, DocumentCanvasControlMaskTests_
  - _Requirements: R2.1, R2.3-R2.7, NFR Performance_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Draw Under, composed content and Over inside the group opacity, also when the composed area is empty; add the type to the benchmark | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: DrawMasked, DocumentCanvasControlMaskTests | _Requirements: R2.1, R2.3-R2.7, NFR Performance | Success: Pixel tests for clipping, outline on top, group opacity, hidden and group base pass; benchmark is within 33 ms; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Adapt editing on the canvas
  - Files: `src/PressToShape.App/Workspace/LiveChildOutlines.cs, CanvasInteraction.Groups.cs, ObjectEditor.cs`; `tests/PressToShape.App.Tests/ClipGroupEditingTests.cs`
  - No mask outline or outline click priority for a base, moving above the base allowed, transforms and drawing inside verified
  - _Leverage: MaskEditingTests, MaskTransformTests_
  - _Requirements: R3.1, R4.1-R4.3_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: No mask outline or outline click priority for a base, moving above the base allowed, transforms and drawing inside verified | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: MaskEditingTests, MaskTransformTests | _Requirements: R3.1, R4.1-R4.3 | Success: Transforms, drawing inside, outlines and reordering are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. Add the command and menus
  - Files: `src/PressToShape.App/Workspace/MaskEditor.cs, HistoryStepNames.cs; src/PressToShape.Core/History/HistoryStepType.cs`; `src/PressToShape.App/ViewModels/Editor/MaskMenuCommands.cs, EditorShellViewModel.Masks.cs; Desktop/MenuBarViewModel.cs; Tablet/OverflowMenuViewModel.cs`; `src/PressToShape.App/Translations/de.po and tests`
  - Clip to Bottom Shape in both menus, history step MakeClipGroup, no settings changes for clip groups
  - _Leverage: MaskEditor, MaskMenuCommands, MaskMenuTests_
  - _Requirements: R1.1-R1.3, R6.1, R6.4_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Clip to Bottom Shape in both menus, history step MakeClipGroup, no settings changes for clip groups | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: MaskEditor, MaskMenuCommands, MaskMenuTests | _Requirements: R1.1-R1.3, R6.1, R6.4 | Success: Command, can-run rules, menus, step name and translations are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 10. Show clip groups in the object list and Properties
  - Files: `src/PressToShape.App/ViewModels/Editor/ObjectRowType.cs, ObjectRowViewModel.cs, LayersViewModel.cs, MaskPanelViewModel.cs, PropertiesViewModel.cs`; `src/PressToShape.App/Views/Editor/LayersView.axaml`; `src/PressToShape.App/Translations/de.po and tests`
  - Clip Group row with icon and name, Base marker, no Mask section, fill and stroke hidden
  - _Leverage: MaskLayersViewModelTests, MaskPanelViewModelTests; explore with docs/index first_
  - _Requirements: R4.1, R4.2, R6.2, R6.3_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Clip Group row with icon and name, Base marker, no Mask section, fill and stroke hidden | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: MaskLayersViewModelTests, MaskPanelViewModelTests; explore with docs/index first | _Requirements: R4.1, R4.2, R6.2, R6.3 | Success: Rows, marker, drag rules and panel visibility are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 11. Documents and checks
  - Files: `docs/feature-gap.md`; `docs/index/`
  - Describe clip groups, regenerate the code index, build, test, format check, run the app on a virtual display, compare the SVG in other viewers, check the tablet if connected
  - _Leverage: tools/PressToShape.CodeIndex_
  - _Requirements: R5.3, R7.1_
  - _Prompt: Implement the task for spec clip-group, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Describe clip groups, regenerate the code index, build, test, format check, run the app on a virtual display, compare the SVG in other viewers, check the tablet if connected | Restrictions: No new package; keep mask group behaviour unchanged; every new text goes into de.po | _Leverage: tools/PressToShape.CodeIndex | _Requirements: R5.3, R7.1 | Success: All checks pass; what could not be checked is reported; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
