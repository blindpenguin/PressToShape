# Design Document

## Overview

A refactoring that gives each duplicated rule one home, plus one bug fix (R1). Shared code is extracted by composition and small static helpers. No new packages, no new user-visible text, no file format change.

Order of work: R1, then R4 (others use it), R3, R2, R5, R6, R7, R8.

## Steering Document Alignment

- `tech.md`, `structure.md`: the dependency direction is unchanged. Geometry goes to `Core/Geometry`, document rules to `Core/Documents`, editor logic to `App/Workspace`.
- One type per file, file name equals type name.

## Code Reuse Analysis

| Existing code | Use |
|---|---|
| `LocalFileStore.WriteAllBytesAtomic` | Settings are written with it, as recovery copies already are |
| `PathShapeOperations.ReplaceInPlace`, `ShapeTree` | Basis of the shared container operations; `ShapeTree` gets the recursive map |
| `EditorState.EnterGroup`, `LeaveAllGroups` | Basis of one "leave the entered object" method |
| Linked `FakeTextMeasurer.cs` | Same pattern for `RepoPaths.cs` |

## Components and Interfaces

### R1, R2: editor commands (`App/Workspace`)

**`EditorState.LeaveEntered(Func<GroupShape, bool> matches)`** (in `EditorState.Groups.cs`): if the entered group matches, leave all groups and enter its parent, if it has one. Used by the live shape, generator and mirror editors.

- R1: `MirrorEditor.RemoveAsync` calls it instead of `LeaveAllGroups()`.
- As generators do today, a mirror removal then leaves the entered group only if that group is a mirror.

**`CommandRunner`** (new): holds state, messages, localizer and the background delegate.

- `Task ApplyAsync(PathOperationResult result, HistoryStepType step, Action? beforeEdit = null, Action? afterEdit = null)`: one edit step and the new selection, or the error message.
- `Task RunAsync(Document start, Func<PathOperationResult> operation, HistoryStepType step, bool background, Action? beforeEdit = null)`: exception guard, busy state, drop the result if the document changed, then `ApplyAsync`.
- `IsBusy`, `BusyChanged`.
- `PathEditor` and `LiveShapeEditor` each own one and forward `IsBusy` and `BusyChanged`, so their public surface and constructors stay the same.
- `GeneratorEditor` and `MirrorEditor` use `ApplyAsync`. "Close the newly made object" is their `afterEdit`.
- `MaskEditor` and `EditorShellViewModel.Guard` are not changed; they handle results differently.

**`ContainerSelection`** (new, static): `RemoveAll(document, ids, remove)` and `AddPlan(state, matches)` for the generator and mirror editors.

### R3: document operations (`Core`)

**`ContainerOperations`** (new, internal static, `Core/Documents`) with a small record **`ContainerType(Func<GroupShape, bool> Matches, Func<GroupShape, string?> SourcesProblem)`**.

| Member | Holds |
|---|---|
| `Sources`, `IsUsable`, `Find` | Moved from `GeneratorOperations` and `MirrorOperations` |
| `Make` | The shared part: remove the other sources, put the container where the lowest one was |
| `Add`, `Remove`, `Release` | Complete rule |
| `SetSettings` | Takes a function that returns the changed group, or the same group for equal settings |
| `Expand` | Takes a function that builds the new children from the container; does union mode, opacity, the replacing group and the `Empty` failure |

`GeneratorOperations` and `MirrorOperations` keep their public methods and documentation and call it. They keep their own settings, spacing, axis and copy building. The implementer searches for other callers of `IsUsable` and `Sources` before moving them.

**`ShapeTree.MapLeaves(shapes, change, mirrored)`** replaces the private `Map` in `GeneratorTransforms` and `MirrorTransforms`.

### R4: `PointMath` (new, `Core/Geometry`)

Public, because App uses it and Core shows its internals only to its tests. XML documented.

```
(double Sin, double Cos) SinCos(double degrees)            // exact at multiples of 90
(double X, double Y) Rotate(double x, double y, double degrees)
(double X, double Y) Rotate(double x, double y, (double Sin, double Cos) turn)   // for loops
double Length(double x, double y)
double Distance(double x1, double y1, double x2, double y2)
```

- `SinCos` takes over the quarter-turn table of `Shape` and `SelectionTransforms`.
- Every rotation of a point by degrees uses `Rotate` (the five `Turn` copies and the inline forms in Core and App). Box extents (`|w cos| + |h sin|`) use `SinCos` for the conversion. Polar math that already works in radians is not a rotation by degrees and stays.
- `Length` uses `Math.Sqrt(x * x + y * y)`, not `Math.Hypot` as the DRY review suggested: results stay equal and hit testing gets no slower.
- Pivot rotation is `pivot + Rotate(point - pivot)`; no extra overload.

### R5: settings write

`JsonFileSettingsStore.Save` serializes to UTF-8 bytes (no byte order mark, same text as now) and calls `LocalFileStore.WriteAllBytesAtomic`. Its own temporary file code and `TryDelete` go. The `catch` and the warning stay. `ISettingsStore` and the constructor do not change.

### R6: tablet dialog hosts and node handles

- **`OverlayDialogHost<TViewModel>`** (new, abstract, `ViewModels/Tablet`): `Current`, `IsOpen`, `ShowAsync`, `Dismiss`. A subclass implements `IDisposable Subscribe(TViewModel, Action close)`, because the two close events have different types. `SettingsDialogHost` keeps `Back`. Class names stay, so XAML and callers do not change.
- **Node handles:** `ScreenPathNode` and `ScreenOverlayNode` implement a new `IScreenNodeHandles` (`X`, `Y`, `InX`..`OutY`, `HasIn`, `HasOut`). `DocumentCanvasControl` gets one generic `DrawNodeHandles<T>` (generic, so the structs are not boxed). The squares stay in each overlay, as they differ.

### R7: unit field

A style `TextBox.px` in `Styles/Controls.axaml` sets `InnerRightContent` through a setter `<Template>`, so each box gets its own label. The 23 `InnerRightContent` blocks become the extra class `px`. The three free-standing "px" labels (status bars, canvas settings) are not fields and stay.

### R8: test support

- `App.Tests/FakeShutdown.cs`: the call-counting version.
- `CodeIndex.Tests/FakeCompilationSource.cs`: takes projects and optional load problems; replaces all `FakeSource` and `FakeProjects`.
- `RepoPaths.cs` stays in `App.Tests` and is linked into `CodeIndex.Tests`, which drops its copy.

## Data Models

No changes.

## Error Handling

No new scenarios. Failed or throwing operations, failed settings saves and their messages behave as now. Generator and mirror commands do not get an exception guard they do not have today.

## Testing Strategy

- **R1:** first a failing test in `MirrorEditorTests` (mirror inside a group, enter, remove a source), plus the top level case.
- **Before moving code:** add tests where a behavior has none (check generator and mirror operations and editors, both dialog hosts, settings file content).
- **New unit tests:** `PointMathTests`, `ContainerOperations` through the public generator and mirror operations, `CommandRunnerTests`.
- **R5:** the existing settings store tests; the flush follows from using the same method.
- **R7:** a headless test that two fields with class `px` each show their own label.
- **Manual desktop run:** unit fields and node and pen overlays compared with screenshots taken before the change. The tablet is checked only if a device is connected; otherwise the report says so.
- `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`, then regenerate the code index.
