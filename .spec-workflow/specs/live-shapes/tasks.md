# Tasks Document

Notes for every task:
- Requirement IDs (`R3.1` is Requirement 3, criterion 1) refer to `requirements.md`. Component names refer to `design.md`. Where a task finds that the design does not work, stop and tell the owner (see `spec-writing.md`).
- Core code goes in `src/PressToShape.Core` (public types with XML docs, no Avalonia, no `ILocalizer`). App code goes in `src/PressToShape.App`, tests in `tests/PressToShape.Core.Tests` and `tests/PressToShape.App.Tests` (flat folder, one test class per file, like the existing ones). Clipper2 stays inside `BooleanEngine`.
- Follow `.claude/rules/` (`csharp.md`, `avalonia-mvvm.md`, `localization.md`, `testing-and-quality.md`): no Avalonia types in view models or `Workspace/`, one type per file, `internal` types in App, avoid the word "kind" when "type" works, keep the build warning-free (warnings are errors). Headless test classes carry `[Collection(HeadlessUi.CollectionName)]` and never block the UI thread.
- Translatable texts: `ILocalizer.T("English")` in C#, `Localizer.N("English")` in data tables, `{loc:T 'English'}` in XAML. Every new text goes into `Translations/de.po` in the same task, because `TranslationConsistencyTests` fail on missing or obsolete entries and on clashing mnemonics.
- Tests: xUnit, `Method_Scenario_Expected`, arrange/act/assert, deterministic, no real dialogs, files or time. Existing tests that break because of a task are updated in that task.
- Do not add any NuGet package. Search `.spec-workflow/specs/*/Implementation Logs/` (grep several terms) before writing code.
- Build and test: `dotnet build src/PressToShape.Desktop`, `dotnet build tests/PressToShape.App.Tests`, `dotnet test`, `dotnet format --verify-no-changes`. Regenerate the code index in `docs/index/` after code changes (see `code-index.md`).
- Do not commit unless the owner asks. Work on `master`.
- The names `LiveShapeGeometry`, `LiveShapeOperations`, `LiveShapeResults`, `LiveShapeEditor`, `LiveChildOutlines` and `LiveShapeMenuCommands` are from `design.md`.

## Core: engine and model

- [x] 1. Boolean engine with an operation per operand
  - Files: `src/PressToShape.Core/PathOperations/BooleanEngine.cs`, `tests/PressToShape.Core.Tests/PathOperations/BooleanEngineLiveFoldTests.cs`
  - New overload `Compute(IReadOnlyList<(PathOperationType Operation, Outline Outline)> operands, CancellationToken)`. The first operand's operation is ignored. The existing `Compute(type, outlines)` calls it, so there is one fold and its results do not change. Tests: Add, Subtract, Intersect, Exclude in one list (A + B − C), order matters, first operation ignored, same result as the old overload when all operations are equal, empty accumulated result, cancellation, determinism
  - Purpose: the geometry of R2.1
  - _Leverage: current `BooleanEngine.Compute`, `Flatten`, `Normalized`, `Combine`, `SourceCurves`_
  - _Requirements: R2.1, R2.9_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer with computational geometry experience | Task: Add the per-operand operation overload to BooleanEngine and make the existing method call it | Restrictions: Clipper2 types stay inside BooleanEngine, existing tests must pass unchanged, same input gives the same output, public API gets XML docs | Success: Core builds without warnings, old and new tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. Live group in the model
  - Files: `src/PressToShape.Core/Shapes/Shape.cs`, `src/PressToShape.Core/Shapes/GroupShape.cs`, `src/PressToShape.Core/Documents/ShapeTree.cs`
  - `Shape.LiveOperation` (`PathOperationType`, `init`, default `Union`) and `GroupShape.IsLive` (`init`, default false) with XML docs (update the remark that a group has no appearance of its own: true for a normal group only). In `ShapeTree`, a live group is one leaf in `CollectLeaves`; `ReplaceIn`, `MapIn`, `Reidentify`, `Translate` and `Remove` already use `with`, so check by test that `IsLive` and the children's `LiveOperation` survive them and that removing the last child removes the live group
  - Purpose: the model of R1.1, R1.2, R1.5, R3.1 (leaf rule), R6.3
  - _Leverage: `GroupShape`, `ShapeTree`_
  - _Requirements: R1.1, R1.2, R1.5, R3.1, R6.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add LiveOperation and IsLive and the leaf rule as in design.md (Model) | Restrictions: Immutable records, a normal group behaves exactly as before, no Avalonia, XML docs on public members | Success: Core builds, new tests in tests/PressToShape.Core.Tests (LiveGroupModelTests.cs) cover leaf rule, copy, move, reidentify, remove | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 3. Child rules in document validation
  - Files: `src/PressToShape.Core/Documents/DocumentValidation.cs`, `tests/PressToShape.Core.Tests/Documents/LiveGroupValidationTests.cs`
  - A live group's children must be rectangles, ellipses or closed paths: no group, text, open path or live shape (R1.3). A live group may stand inside a normal group (R1.4), a normal group may not stand inside a live group. At most `MaxLiveChildren` (1,000, a public constant on `GroupShape`) children and `PathShape.MaxPathNodes` nodes in total over the children. The existing check that a group's box follows its children stays. Each violation throws `ArgumentException` like the other validation
  - Purpose: R1.3, R1.4, R9.3 (model side), the security limits
  - _Leverage: `DocumentValidation.ValidateShapes`, `PathShape.MaxPathNodes`_
  - _Requirements: R1.3, R1.4, R9.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer who validates untrusted input | Task: Add the child rules and limits for live groups to DocumentValidation | Restrictions: A document without live groups validates exactly as before, message texts in English like the existing ones | Success: Tests cover every refused child type, the nesting rules and both limits | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. LiveShapeGeometry: result, path, memo
  - Files: `src/PressToShape.Core/Shapes/LiveShapeGeometry.cs`, `src/PressToShape.Core/Shapes/LiveResult.cs`, `tests/PressToShape.Core.Tests/Shapes/LiveShapeGeometryTests.cs`
  - `Compute(live)` folds the visible children bottom first (outline by `ShapeConversion.ToPath` and `WithRotationApplied`, operation from `LiveOperation`) with the engine overload of task 1 and returns a `LiveResult` (`SubPaths`, or the failure `Empty` or `Invalid`; a non-finite number or an engine exception becomes `Invalid`, never thrown, `OperationCanceledException` excepted). `ToPath(live)` returns the result as a `PathShape` (even-odd, no rotation, the live shape's appearance, name and flags) or null. Memo in a `ConditionalWeakTable<GroupShape, LiveResult>` with `TryGetCached` and `Prime`. Above `BooleanEngine.BackgroundNodeLimit` total nodes, `ToPath` and `Compute` do not compute inline (they return the cached result or null) and a separate `ComputeNow(live, token)` is the call for the background. `Contains(live, x, y)` uses `ToPath(...).Contains`, and without a result for a large shape "a visible child is under the point"
  - Purpose: R2.1 to R2.3, R2.7 to R2.9, R1.8
  - _Leverage: `BooleanEngine`, `ShapeConversion.ToPath`, `PathShape.WithRotationApplied`, `PathShape.Create`_
  - _Requirements: R2.1, R2.2, R2.3, R2.7, R2.8, R2.9, R1.7, R1.8_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer with geometry experience | Task: Implement LiveShapeGeometry and LiveResult as in design.md (Geometry) | Restrictions: Pure functions of the immutable group, thread-safe memo, no Avalonia, no static state besides the memo, document the static state in the XML comment with the reason from design.md (Deviations) | Success: Tests cover the four modes, hidden child skipped, bottom operation ignored, empty result, NaN gives Invalid, same instance gives the same cached object, Prime then ToPath, a hole is not contained, determinism | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 5. Hit test of live shapes
  - Files: `src/PressToShape.Core/Documents/ShapeTree.cs`, `src/PressToShape.Core/Documents/Document.cs`, `tests/PressToShape.Core.Tests/Documents/LiveShapeHitTestTests.cs`
  - `Document.HitTest(x, y, Guid? enteredGroupId = null)` and the same parameter on `ShapeTree.HitTest`. For a live group that is not the entered group (and does not contain it), the visible children under the point are added only if `LiveShapeGeometry.Contains` is true. For the entered live group, or one that contains it, the children are added as for a normal group
  - Purpose: R1.8, R4.3
  - _Leverage: `ShapeTree.HitTestIn`, `LiveShapeGeometry.Contains`_
  - _Requirements: R1.8, R4.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the entered-group parameter and the live shape rule to the hit test | Restrictions: The old call without the parameter behaves as before for documents without live shapes, topmost first order stays, hidden shapes and groups still skipped | Success: Tests: click in a hole hits nothing, click in the result hits the children under it, entered live shape returns a cutter that lies in a hole, nested in a normal group works | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Core: commands, files, export

- [x] 6. Make and Add
  - Files: `src/PressToShape.Core/Documents/PathShapeOperations.cs` (share the operand rules), `src/PressToShape.Core/Documents/LiveShapeOperations.cs`, `tests/PressToShape.Core.Tests/Documents/LiveShapeMakeAddTests.cs`
  - Make the existing `Operands`/`IsUsable` rules reachable for the new class (internal helper, behavior unchanged for the destructive commands) and add the live rules: not a group, text, open path, live shape, locked or hidden. `Make(document, ids, operation, newId)` as in design.md; `Add(document, liveId, ids, operation)` appends the objects as top children in stacking order and refuses a live shape that is locked, hidden or inside a hidden or locked parent. Both return `PathOperationResult` (the ids to select)
  - Purpose: R5, R6.1, R6.6
  - _Leverage: `PathShapeOperations.Operands`, `StackingOrder`, `ReplaceInPlace`, `GroupOperations.WithSiblings`, `PathOperationResult`_
  - _Requirements: R5.1, R5.2, R5.3, R5.5, R5.6, R6.1, R6.6_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement Make and Add in LiveShapeOperations, sharing the operand rules with PathShapeOperations | Restrictions: Never change the input document, the existing boolean-operations tests must pass unchanged, children keep their appearance and ids, the bottom child gets Union and the others the chosen operation, new live shape appearance from the bottom operand and no name | Success: Tests cover place and order, operands from different layers or groups, every refused case, Add order, and that the result computed from the made live shape equals the destructive Boolean result for the same operation | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 7. Remove, Expand, Release, SetOperation
  - Files: `src/PressToShape.Core/Documents/LiveShapeOperations.cs`, `tests/PressToShape.Core.Tests/Documents/LiveShapeEditTests.cs`
  - `Remove(document, childId)` moves the child directly above its live shape in the same parent with `LiveOperation = Union` (the live shape goes if it was the last child). `Expand(document, liveId)` replaces the live shape by `LiveShapeGeometry.ToPath`, keeping the id, in place; an empty result gives `Empty`. `Release(document, liveId)` replaces it with its children in order, `LiveOperation = Union`. `SetOperation(document, childId, operation)` changes one child (a bottom child accepts it)
  - Purpose: R6.2 to R6.4, R7.1, R8
  - _Leverage: `GroupOperations`, `ShapeTree.Remove`, `LiveShapeGeometry.ToPath`, `PathShapeOperations.ReplaceInPlace`_
  - _Requirements: R6.2, R6.3, R6.4, R7.1, R7.3, R8.1, R8.2, R8.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement Remove, Expand, Release and SetOperation as in design.md | Restrictions: Never change the input, a live shape inside a normal group keeps its place, Release gives back exactly the shapes that Make took (round trip test), no Avalonia | Success: Tests: remove from the middle, from the bottom (next child becomes the start), the last child, expand equals the result path, empty expand fails unchanged, release round trip, SetOperation on the bottom child | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Live shapes in the project file
  - Files: `src/PressToShape.Core/IO/ProjectFile.cs`, `src/PressToShape.Core/IO/ProjectFileDtos.cs`, `tests/PressToShape.Core.Tests/IO/LiveShapeFileTests.cs`
  - Write a live group as `type: group`, `live: true`, the appearance fields and `children`; a child with an operation other than union gets `op` (`difference`, `intersection`, `exclusion`). Read: a live group needs its appearance fields, at least one child, children that are rectangles, ellipses or closed paths, a known `op`, at most `MaxLiveChildren` children and `MaxPathNodes` nodes. A normal group is written and read as before, and a file without live shapes is byte-for-byte unchanged. Decide and test what `live` and `op` on other shapes do (refuse with `InvalidValue`)
  - Purpose: R9.1 to R9.3
  - _Leverage: `BuildGroup`, `BuildPlainShape`, `ToDto`, `ProjectFileResult`_
  - _Requirements: R9.1, R9.2, R9.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer who treats file input as untrusted | Task: Extend the project file for live groups as in design.md (Project file and export) | Restrictions: Validate before building, no new file version unless the existing code requires one (if it does, stop and ask the owner), failures are InvalidValue or NotProjectFile | Success: Tests: round trip with all four operations and an appearance, an old file loads, every corrupt case of R9.3 fails safely, the limits, a document without live shapes serializes exactly as before | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. SVG export of live shapes
  - Files: `src/PressToShape.Core/IO/SvgExport.cs`, `tests/PressToShape.Core.Tests/IO/LiveShapeSvgExportTests.cs`
  - A visible live group is written as the `path` of `LiveShapeGeometry.ToPath` (existing path writer, appearance of the live shape, label from its name), nothing for an empty or invalid result, and nothing of the children. A hidden live group is skipped like any hidden shape. A large live shape that has no cached result is computed with `ComputeNow` (export may wait)
  - Purpose: R9.4
  - _Leverage: `SvgExport.WriteShape`, `WriteGroup`, the path writer_
  - _Requirements: R9.4_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Export live shapes as one path as in design.md | Restrictions: Output for documents without live shapes unchanged, valid SVG, no child elements | Success: Tests: ring gives one path with two M, fill rule and appearance of the live shape, empty gives no element, children not written, live shape inside a normal group | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 10. History step types
  - Files: `src/PressToShape.Core/History/HistoryStepType.cs`, `src/PressToShape.App/Workspace/HistoryStepNames.cs`, `src/PressToShape.App/Translations/de.po`
  - New values `MakeLiveShape`, `AddToLiveShape`, `RemoveFromLiveShape`, `ExpandLiveShape`, `ReleaseLiveShape`, `ChangeLiveOperation`, each with a translated name; the existing test that every step type has a name must pass
  - Purpose: R5.4, R6.5, R7.4, R8.4
  - _Leverage: how `GroupShapes` and the boolean step types are named_
  - _Requirements: R5.4, R6.5, R7.4, R8.4, R10.4_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the step types and their translated names | Restrictions: Follow the existing naming in HistoryStepNames, English text is the message id, German in de.po in the same task | Success: HistoryStepNames tests and TranslationConsistencyTests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## App: results, canvas, commands

- [x] 11. LiveShapeResults
  - Files: `src/PressToShape.App/Workspace/LiveShapeResults.cs`, `tests/PressToShape.App.Tests/LiveShapeResultsTests.cs`
  - `PathFor(GroupShape live)` as in design.md: cached or small gives the path and remembers it as the last good one for the shape id; large and not cached gives the last good path (or null) and starts one background run per id through the injected `background` delegate (default `Task.Run`), cancelling an older run for the same id; when it ends, `LiveShapeGeometry.Prime` and the `Changed` event; an `Invalid` result gives the last good path and raises `Failed(id)` once until the shape works again. `IsBusy` and `BusyChanged`. `Forget(ids)` drops state of removed shapes. No Avalonia types
  - Purpose: R2.4 to R2.6, R2.8
  - _Leverage: `PathEditor` (injected `background`, busy pattern), `LiveShapeGeometry`_
  - _Requirements: R2.4, R2.5, R2.6, R2.8_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer experienced with async and UI-thread rules | Task: Implement LiveShapeResults as in design.md (App) | Restrictions: Never block the UI thread, no .Result or .Wait, pass a CancellationToken, events are raised on the context that called PathFor, tests use a fake background delegate and a low node limit, deterministic | Success: Tests: small shape inline, large shape shows the old path then the new one, a newer change cancels the older run and its result is not shown, Failed raised once, busy flag, Forget | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 12. Canvas draws live shapes
  - Files: `src/PressToShape.App/Workspace/CanvasScene.cs`, `src/PressToShape.App/Workspace/EditorState.cs` (owns `LiveShapes`, passes `Failed` to a message), `src/PressToShape.App/Controls/DocumentCanvasControl.cs`
  - `CanvasScene.Build` takes the `LiveShapeResults` and draws a visible live group as one path `ScreenShape` (nothing if the result is null), dimmed like other shapes when another group is entered, and no longer its children. The canvas redraws on `Changed`. `StatusBarViewModel.IsBusy` becomes "path editing busy or live results busy". The first `Failed` per shape shows one translated message through `IMessageDialogs`. Ids of removed shapes are forgotten on a document change
  - Purpose: R2.4, R2.5, R2.7, R2.8, R3.3
  - _Leverage: `CanvasScene.BuildShape`, `StatusBarViewModel.IsBusy`, `IMessageDialogs.ShowErrorAsync`_
  - _Requirements: R2.4, R2.5, R2.7, R2.8, R3.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia and C# developer | Task: Draw live shapes as their result and wire the busy state and the failure message as in design.md | Restrictions: No Avalonia types in Workspace or view models, existing CanvasScene tests keep passing (update only signatures), every new text translated in de.po, drawing must not recompute on pan or zoom (cache hit) | Success: Tests in CanvasSceneTests (one path for a live shape, none for an empty result, children not drawn, dimmed), StatusBarViewModel tests for the busy source, a headless check that the control repaints on Changed if one exists for similar events | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 13. Selection and entering with the new hit test
  - Files: `src/PressToShape.App/Workspace/CanvasInteraction.Groups.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Nodes.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Text.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.cs`
  - Every `Document.HitTest(x, y)` call passes `_state.EnteredGroupId`. A click in a hole does not select the live shape, a double-click on the live shape enters it, a click on a child inside selects it, and a click beside it leaves it (the existing group code, checked by tests). Tablet and mouse use the same paths
  - Purpose: R1.8, R4.3
  - _Leverage: `SelectableTargetAt`, `EnterGroup`, `LeaveGroup`, `SelectionQueries.TargetFor`_
  - _Requirements: R1.8, R4.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Pass the entered group to the hit test everywhere and verify the group interaction for live shapes | Restrictions: Behavior for normal groups unchanged, do not add input handling that duplicates group code | Success: CanvasInteraction tests: click in a hole selects what is below, double-click enters, cutter in a hole selectable when entered, Escape and click beside leave | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 14. Child outlines
  - Files: `src/PressToShape.App/Workspace/LiveChildOutlines.cs`, `src/PressToShape.App/Styles/Theme.axaml`, `src/PressToShape.App/Controls/DocumentCanvasControl.cs`
  - Pure `LiveChildOutlines.Build(document, selectedIds, enteredGroupId, ...)` lists the visible children of every live shape that is selected, entered, has a selected child, or has an empty result, each with a role (Bottom, Add, Cut) and a screen path. The control draws them in the overlay pass: thin solid line for Bottom and Add, dashed for Cut, with theme brushes `LiveOutlineAdd` and `LiveOutlineCut` and thickness and dash from `Theme.axaml` (light and dark). Nothing is drawn for other live shapes, and nothing in export
  - Purpose: R2.7, R4.1, R4.2, R4.4, R4.5
  - _Leverage: `SelectionOverlay`, the overlay pass in `DocumentCanvasControl`, `CanvasScene.BuildShape`, the theme test that bans hardcoded colors_
  - _Requirements: R2.7, R4.1, R4.2, R4.4, R4.5_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Implement LiveChildOutlines and draw them in the overlay as in design.md | Restrictions: No colors outside Theme.axaml, line style differs between Add and Cut (not color alone), the pure class has no Avalonia types, no change to hit testing | Success: Tests: when outlines appear (selected, entered, child selected, empty result, not otherwise), roles, hidden children skipped, theme resources exist in both variants | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 15. LiveShapeEditor
  - Files: `src/PressToShape.App/Workspace/LiveShapeEditor.cs`, `tests/PressToShape.App.Tests/LiveShapeEditorTests.cs`
  - `CanMake`, `CanAdd`, `CanRemove`, `CanExpand`, `CanRelease` from the selection (R5.5, R6.6, R10.3, disabled during a drag and with nothing selected); `Make(op)`, `Add(op)`, `Remove()`, `Expand()`, `Release()`, `SetOperation(op)` each as one `EditorState.Edit` step with the right `HistoryStepType`, selection after (R5.1, R6.1, R6.2, R8), the entered group cleared or kept as the design says, a failed or empty `Expand` shows a translated message. Tests with a fake `IMessageDialogs`
  - Purpose: R5 to R8, R10.3
  - _Leverage: `PathEditor`, `ObjectEditor`, `LiveShapeOperations`, `EditorState.Edit`, `SelectionQueries`_
  - _Requirements: R5.1, R5.4, R5.5, R6.1, R6.2, R6.5, R6.6, R7.1, R7.4, R8.1, R8.2, R8.4, R10.3_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement LiveShapeEditor like PathEditor | Restrictions: No Avalonia types, one undo step per command and Undo restores objects, order and selection, new ids from an injected source, texts via ILocalizer with German entries in de.po | Success: Tests for can-run rules and for each command including undo and the entered-group handling | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 16. Menu commands on desktop and tablet
  - Files: `src/PressToShape.App/ViewModels/Editor/LiveShapeMenuCommands.cs`, `src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs`, `src/PressToShape.App/ViewModels/Tablet/OverflowMenuViewModel.cs` (and `EditorShellViewModel` to create the commands)
  - A record of 11 commands (Make ×4, Add ×4, Remove, Expand, Release). Desktop `_Path` menu: submenu `_Live Shape` with `_Make`, `_Add to` (each with Union, Difference, Intersection, Exclusion), `_Remove`, `_Expand`, `Re_lease`. The tablet "Path" submenu gets the same submenu. Entries are disabled, not hidden, as the editor says. Mnemonics unique per menu. All texts in `de.po`
  - Purpose: R10.1, R10.2, R10.4
  - _Leverage: `PathMenuCommands`, `MenuItemViewModel`, the existing Path submenus_
  - _Requirements: R10.1, R10.2, R10.3, R10.4_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Add the Live Shape commands to both menus as in design.md | Restrictions: Follow avalonia-mvvm.md and localization.md, tablet entries touch-sized through the existing menu styles, mnemonics unique (TranslationConsistencyTests), view models do not reference views | Success: Menu view model tests (items, enabled state, command calls), TranslationConsistencyTests and the Android-free App build pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 17. Mode control and appearance in the Properties panel
  - Files: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.LiveShape.cs`, `src/PressToShape.App/Views/Editor/PropertiesView.axaml`, `src/PressToShape.App/Translations/de.po`
  - A single selected child of a live shape shows "Mode" with Add, Subtract, Intersect, Exclude (disabled for the bottom child) that calls `LiveShapeEditor.SetOperation`, and hides fill, stroke and opacity (R3.2). A selected live shape shows its appearance as other shapes and, when its result is empty, the text "The result is empty." The control uses touch sizes from `Theme.axaml`, has accessible names and works in the tablet panel
  - Purpose: R3, R7.1, R7.2, R2.7, R10.2
  - _Leverage: `PropertiesViewModel` and its partial files, `LocalizedViewModel`, `PropertiesView.axaml` sections_
  - _Requirements: R2.7, R3.1, R3.2, R7.1, R7.2, R10.2, R10.4_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Add the mode control and the live shape appearance rules to the Properties panel | Restrictions: Compiled bindings with x:DataType, sizes via DynamicResource from Theme.axaml, no hardcoded colors, texts via loc:T and de.po, logic in the view model | Success: View model tests (mode list, bottom child disabled, appearance hidden for a child, empty text, change goes through the editor as one step), TranslationConsistencyTests | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 18. Layers, grouping and inserting rules
  - Files: `src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs`, `src/PressToShape.App/Workspace/ObjectEditor.cs`, `src/PressToShape.App/Workspace/LayerEditor.cs` (and the one file that inserts into an entered group, found by search)
  - A live shape row shows "Live shape" if it has no name. A drop of rows into a live shape or one of its children is refused. `Ungroup` is disabled for a live shape. `Group` is refused when the selection is inside a live shape, and works with a live shape among the selected objects. Search for every command that inserts shapes into the entered group (paste, duplicate, draw tools, move to layer) and make each refuse or insert next to the live shape instead, and say which in the log
  - Purpose: R1.3, R1.4, design Error Handling 7
  - _Leverage: `LayersViewModel`, `ObjectEditor.CanGroup/CanUngroup`, `GroupOperations`_
  - _Requirements: R1.3, R1.4, R1.2_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Keep forbidden children out of live shapes and give live shapes their place in the Layers panel | Restrictions: Normal groups unchanged, DocumentValidation is only the safety net so the commands must refuse first, texts in de.po | Success: Tests for each refusal and for Group and Ungroup rules, TranslationConsistencyTests | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

## Finish

- [x] 19. Benchmark
  - Files: `tests/PressToShape.Benchmarks/LiveShapeBenchmarks.cs`
  - Four children of 200 nodes each with mixed modes, and a growing node count, to check R2.9 (under 200 ms) and whether `BooleanEngine.BackgroundNodeLimit` fits a fold of more than two operands. Report the numbers in the log; change the limit constant only if the numbers say so, and then update its comment
  - Purpose: the performance requirement
  - _Leverage: the existing `PathOperationBenchmarks`_
  - _Requirements: Non-functional (performance)_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer who measures performance | Task: Write the benchmark and record the result | Restrictions: Benchmarks only, release build, no production code except the limit constant if needed | Success: Numbers written in the log | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 20. End-to-end test and manual check
  - Files: `tests/PressToShape.App.Tests/LiveShapeCanvasTests.cs`, `.spec-workflow/specs/live-shapes/check-report.md`
  - One headless test (`[Collection(HeadlessUi.CollectionName)]`, dispatcher pumped, no blocking): make a live shape, the canvas shows its result and its child outlines when selected. Then run the desktop app (run skill, window placement per the memory notes) and check: gear and ring, drag a cutter, change a mode, undo and redo, Expand, Release, save and reopen, SVG export opened in a viewer. Write what was checked and what could not be checked (tablet touch sizes, left to the owner on the device) in `check-report.md`
  - Purpose: R2.4, R4, R9 and a real look at the feature
  - _Leverage: existing headless tests, the run skill, `.spec-workflow/specs/path-operations-in-properties/check-report.md` as an example of a report_
  - _Requirements: All_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Write the headless test and the manual check report | Restrictions: Be honest in the report about what was not checked, never claim a tablet check | Success: Test passes, report written | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 21. Documentation, steering entry and code index
  - Files: `.spec-workflow/steering/tech.md`, `docs/feature-gap.md`, `docs/index/` (generated)
  - Add decision 21 to `tech.md` (live shape as a flagged group, result memoized per instance, background service) through the steering approval flow, and say so before editing. Update `docs/feature-gap.md` where it lists live booleans. Regenerate the code index and run its `check`. Then run `dotnet build`, `dotnet test` and `dotnet format --verify-no-changes` and report failures honestly
  - Purpose: keeps the project's records true
  - _Leverage: `code-index.md`, the format of the existing decisions in `tech.md`_
  - _Requirements: Non-functional (documentation)_
  - _Prompt: Implement the task for spec live-shapes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer who keeps documentation accurate | Task: Write the steering decision, update the feature list, regenerate the index and run the full checks | Restrictions: Steering changes go through approvals with category steering, do not duplicate the spec in the docs, do not commit | Success: Index check passes, build and tests pass or failures are reported | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
