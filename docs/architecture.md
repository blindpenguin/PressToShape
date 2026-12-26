# Architecture

For developers who are new to the code. It says how the parts fit and where to start reading. Decisions and their reasons are
in `.spec-workflow/steering/tech.md`, the folder layout in `.spec-workflow/steering/structure.md`, and symbol-level detail in
the generated index in `docs/index/`.

## The parts

```
Desktop ─┐
         ├─► App ─► Core
Android ─┘
```

| Project | Holds | Must not |
|---|---|---|
| `PressToShape.Core` | Document model, geometry, operations, history, file formats, SVG export | know about Avalonia |
| `PressToShape.App` | Everything on screen: views, view models, editing logic, services, translations | know about a platform head |
| `PressToShape.Desktop`, `PressToShape.Android` | Startup, and what only the platform can do | hold app logic |

Inside App, `Workspace/` is editing logic without Avalonia types, so it is tested without a UI. View models translate between
`Workspace` and the views. Views are thin.

There are two layouts over the same view models: `DesktopShellViewModel` and `TabletShellViewModel`, both deriving from
`EditorShellViewModel`. `AppLayout` is the one place that chooses between them and wires up the services.

## The document

`Document` (`Core/Documents`) is immutable. It holds layers, layers hold `Shape` records, and groups and live shapes hold
shapes again. A change makes a new document that shares every unchanged part with the old one. Changes are static or
instance operations (`Core/Documents/*Operations.cs`) that take a document and return a document; if nothing changes, they
return **the same instance**, which is how the rest of the app knows that there is nothing to record.

This is why undo is simple: `DocumentHistory` (`Core/History`) keeps whole documents as snapshots, at most 100 steps. There
are no inverse operations to write.

`EditorState` (`App/Workspace`, several partial files) holds the current document, the selection, the active tool and layer
and the history. **It is the only place that changes the document:**

| Call | For |
|---|---|
| `Edit(stepType, document => ...)` | one finished change: one undo step |
| `Preview(document)` then `Commit(stepType)` | a change in progress, such as a drag: one step at the end |
| `ReplaceDocument(document)` | New and Open: a fresh history |

## From a pointer press to an undo step

Drawing an ellipse:

1. `Views/Editor/CanvasAreaView` gets the Avalonia pointer event.
2. `CanvasAreaViewModel` turns screen coordinates into document coordinates and passes them to `CanvasInteraction`.
3. `CanvasInteraction.PointerPressed` (`App/Workspace`) looks at the active `Tool` and starts a drag, here
   `DragType.Drawing`. `CanvasInteraction` is one class split by topic (`CanvasInteraction.Pen.cs`, `.Text.cs`, ...).
4. `PointerMoved` shows the shape so far as `EditorState.Draft`. The document is not touched.
5. `PointerReleased` creates the final shape and calls
   `EditorState.Edit(HistoryStepType.DrawEllipse, document => ...)`.
6. `Edit` assigns the new document and records it in the history.
7. `EditorState` raises property changes. `CanvasAreaViewModel` builds a new `CanvasScene`, and
   `Controls/DocumentCanvasControl` draws it.

Menu and panel commands skip steps 1 to 4: they call an editor class (`ObjectEditor`, `LayerEditor`, `PathEditor`, ... in
`Workspace`) which calls `Edit`.

## Adding a tool

1. Add it to `Workspace/Tool.cs`, with name, key and icon in `ToolDefinitions`, and place it in `ToolGroups`.
2. Handle its press, move and release in `CanvasInteraction`, preferably in a new partial file.
3. Say which panel sections it shows (`PropertiesSections`), its cursor (`CanvasAreaViewModel`) and its effect on the
   selection (`ToolSelection`).
4. Add the texts to `Translations/de.po` and the key to `docs/manual/shortcuts.md`. Tests fail if either is missing.

## Adding a shape type

This is the larger change, because a shape is known in many places. Shape types can only be declared inside Core. Search for
an existing one (`EllipseShape` is the smallest) and visit every use:

- `Core/Shapes`: the record, its geometry (`LiveShapeGeometry`), conversion to a path (`ShapeConversion`) and mirroring.
- `Core/Documents`: `DocumentValidation`, `ObjectType` (its automatic name) and the path operations.
- `Core/IO`: `ProjectFile` with its DTOs, and `SvgExport`. Changing the file format needs a format version decision.
- `App/Workspace`: `CanvasScene` (how it is drawn) and the editors that treat types differently.
- A new `HistoryStepType` also needs its name in `HistoryStepNames`.

The compiler does not find all of these places. Write a round-trip test for the file format and SVG export first.

## Services

Whatever needs the outside world (files, pickers, dialogs, clipboard, camera, clock) is an interface in `App/Services`,
passed in through the constructor, mostly bundled in `FileServices`. Tests pass fakes.

The desktop shows dialogs as windows (`Avalonia*Dialogs`). Android has no windows, so the tablet layout shows them inside
itself (`Overlay*Dialogs` with an `OverlayDialogHost`). A new dialog needs one view model, one shared view and both adapters,
plus its place in the tablet's Back key handling.

## Start, saving and failures

- **Heads** call `CrashReporting.Install()` first, then start Avalonia. `PressToShapeApp` loads settings and language, then
  `AppLayout` builds the layout.
- **Shell start** (`TryStartAsync`): offer recovery, tell of an earlier crash, then the new document dialog (desktop) or the
  gallery (tablet).
- **Desktop** saves when the user says so, and keeps a recovery copy meanwhile (`AutosaveController`). **Tablet** keeps each
  drawing in a library and saves by itself (`DrawingSaver`).
- **Errors** of expected types are caught where they happen and shown to the user. Anything else ends the app and leaves a
  report (`CrashReportStore`). One exception to know: Avalonia swallows an error thrown directly inside a `DispatcherTimer`
  callback, so such a callback must handle its own failures.

## Working on the code

- `dotnet build` and `dotnet test`. Warnings are errors, and `.editorconfig` is enforced by the build.
- All visible text is translated (`.claude/rules/localization.md`). Colors and sizes live in `Styles/Theme.axaml`.
- A change of desktop behavior updates `docs/manual/`. After code changes, regenerate the index:
  `dotnet run --project tools/PressToShape.CodeIndex -- generate`.
- Features that span several files are written up as a spec in `.spec-workflow/specs/` before they are built.
