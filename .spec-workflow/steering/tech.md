# Technology Stack

## Project Type
Cross-platform vector drawing application (desktop and tablet GUI) targeting Linux, Windows and Android.

## Core Technologies

### Primary Language(s)
- **Language**: C# (C# 14)
- **Runtime/Compiler**: .NET 10 (`net10.0`), nullable reference types enabled
- **Language-specific tools**: .NET SDK, NuGet, `dotnet format`

### Key Dependencies/Libraries
- **Avalonia 12.1.6**: cross-platform UI framework (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`)
- **CommunityToolkit.Mvvm 8.4.2**: MVVM source generators (`[ObservableProperty]`, `[RelayCommand]`)
- **AvaloniaUI.DiagnosticsSupport 2.2.3**: developer diagnostics, Debug builds only
- **GetText.NET 10.0.1**: reads compiled gettext `.mo` catalogs for translations (MIT), referenced from `PressToShape.App` only. Building needs the GNU gettext tools (`msgfmt`) on the machine.
- **Clipper2 1.5.4**: polygon clipping for the boolean path operations (MIT), referenced from `PressToShape.Core` only and used by one class, `BooleanEngine`.
- **Material.Icons.Avalonia 3.0.2**: icon set for tool, toolbar and panel icons (built for Avalonia 12), referenced from `PressToShape.App` only
- **Roslyn tooling (developer tool only)**: `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.CSharp.Workspaces`, `Microsoft.CodeAnalysis.Workspaces.MSBuild` (5.12.0) and `Microsoft.Build.Locator` (1.11.2), referenced only by `tools/PressToShape.CodeIndex`. `Microsoft.Build.Framework` and `Microsoft.NET.StringTools` (18.7.1) are pinned there with `ExcludeAssets="runtime"`, because Microsoft.Build.Locator requires it. None of them is referenced by `src/` (checked by a test) or shipped with the app.
- **SkiaSharp 3.119.4 and SkiaSharp.NativeAssets.Linux 3.119.4 (developer tool only)**: referenced only by `tools/PressToShape.CursorImages`, which renders the canvas cursor images. This is the SkiaSharp version Avalonia 12.1.6 already uses. Not referenced by `src/` or shipped with the app.
- **Zensical 0.1.8 (developer tool only, Python)**: builds the user manual in `docs/manual/` into the website; pinned in `docs/requirements-manual.txt`. Not part of the app.
- No other dependencies are decided. New packages require approval (see `project-overview.md`).

### Application Architecture
- **Pattern**: MVVM. Views contain no business logic. View models never reference views or Avalonia controls.
- **Layering**: a UI-independent core library holds the document model, geometry, editing commands, history and file I/O. UI projects depend on the core, never the reverse.
- **Two GUI layouts**: the desktop layout and the tablet (landscape) layout share the core and the view models where possible. The platform decides which layout shell is shown (`AppLayout`). Details of the split are in `structure.md`.
- **Editing model**: all document changes go through commands, so undo/redo works uniformly. The exact mechanism is decided in a spec.

### Data Storage
- **Primary storage**: local files. No database, no cloud.
- **Native project format**: PressToShape's own `.p2s` format, separate from SVG: a ZIP container with the drawing as JSON and each picture as a file of its own (decision 28).
- **Export**: the artboard as PNG, JPEG, WebP, SVG or PDF (decided 2026-12-25). SVG import is planned after the MVP.
- **User settings**: a small JSON file `settings.json` in the user's application-data folder (`PressToShape/settings.json`, found through the .NET special-folder API). It currently holds the chosen language. It is read as untrusted input, written atomically, and unknown entries are preserved.
- **Translations**: `.po` files in `PressToShape.App/Translations/` are the committed sources. The build compiles them to `.mo` with `msgfmt` and embeds them in the app, so no file access is needed at runtime.
- **Caching**: in-memory only unless a spec shows a need.

### External Integrations
None. No network access, accounts, or telemetry.

### Monitoring & Dashboard Technologies
Not applicable.

## Open Technical Decisions
These are deliberately not decided here. Each gets evaluated in its own spec before anything is built:

- **Canvas rendering approach** (for example Avalonia custom drawing versus direct Skia, retained scene graph versus immediate redraw, hit-testing and viewport strategy). To be chosen by comparing options in a spec.
- **Document and geometry model** (the path representation is decided, see decisions 18 to 20; boolean operations are decided in decision 20).
- **Undo/redo mechanism** (command pattern versus snapshots).
- **Native file format** and its versioning.
- **Input handling**: stylus tilt and palm rejection beyond the two-finger rule. (Mouse, touch and stylus as pointers are decided, see decision 13; stylus pressure for the brush in decision 25.)
- **Dependency injection** approach, and whether to add a library for it.

## Development Environment

### Build & Development Tools
- **Build System**: `dotnet build` (MSBuild). Rider is the IDE in use.
- **Package Management**: NuGet
- **Development workflow**: `dotnet run` for desktop. Android runs on a device or emulator via the Android workload.

### Code Quality Tools
- **Static Analysis**: .NET compiler analyzers. Nullable warnings are fixed, not suppressed. Keep the build warning-free.
- **Formatting**: `dotnet format`, checked with `--verify-no-changes`
- **Testing Framework**: xUnit for the core library and view models. Avalonia.Headless for UI behavior that bindings cannot cover (not set up yet). Visual checks are done by running the app.
- **Documentation**: XML doc comments on public APIs of the core library.
- **Code index**: `tools/PressToShape.CodeIndex` writes a searchable index of the C# source (symbols, doc comments, relationships with a verified or inferred mark) to `docs/index/`, which is committed. `check` tells whether it is out of date. DocFX is not used, because it cannot give per-symbol relationships or the small files that agents need.

### Version Control & Collaboration
- **VCS**: Git
- **Branching Strategy**: not decided
- **Code Review Process**: not decided
- **Spec workflow**: feature work follows the spec-workflow MCP process in `.spec-workflow/` (requirements, design, tasks, implementation).

## Deployment & Distribution
- **Target Platform(s)**: Linux, Windows, Android (tablet first). macOS, iOS and web are not targeted.
- **Distribution Method**: not decided
- **Installation Requirements**: .NET 10 runtime, unless published self-contained
- **Update Mechanism**: not decided

## Technical Requirements & Constraints

### Performance Requirements
- Panning, zooming and drawing must feel responsive on typical hobbyist documents, including on mid-range Android tablets.
- Concrete targets (frame rate, document size, object counts) are set in the rendering spec.

### Compatibility Requirements
- **Platform Support**: Linux, Windows 10 or later, Android (`net10.0-android`, minimum API level 23). The tablet layout was verified on an Android 16 tablet.
- **Standards Compliance**: exported SVG must be valid SVG that opens in common viewers and editors (such as Inkscape and web browsers).
- **Dependency Versions**: stay on Avalonia 12.x and .NET 10.

### Security & Compliance
- Local files only. Treat file contents as untrusted: validate on load and fail safely on corrupt or malicious files.
- No credentials, network calls, or user data collection.

### Scalability & Reliability
- Single user, single process. Documents are expected to be small to medium.
- No work should be lost: undo/redo, and safe saving that does not corrupt an existing file on failure.

## Technical Decisions & Rationale

### Decision Log
1. **Avalonia + .NET 10**: one UI framework covering Linux, Windows and Android from a single C# codebase.
2. **MVVM with CommunityToolkit.Mvvm**: source-generated, low-boilerplate view models. This is already in the project.
3. **UI-independent core library**: needed because the two GUI layouts must share the document model and logic, and so logic can be tested without a UI.
4. **Native project format separate from SVG**: SVG cannot hold all editor state faithfully. SVG stays an export target.
5. **Rendering approach deferred**: it depends on performance and touch needs, so it is decided by comparing options in a spec.
6. **Material.Icons.Avalonia for icons**: chosen over Lucide.Avalonia and Projektanker.Icons.Avalonia because it targets Avalonia 12 (the others are built against Avalonia 11). Icons are strongly typed (`MaterialIconKind`).
7. **Theme resources**: all colors and sizes live in `Styles/Theme.axaml` with light and dark variants. Views use named resources and never hardcode colors (checked by a test).
8. **Gettext for translations**: `.po`/`.mo` with GetText.NET, English text as the message id, German as the second language, language switchable at runtime from View > Language and remembered in the settings file. Chosen by the owner over `.resx` resources and JSON files. The build compiles `.po` with `msgfmt`, so the gettext tools are a build prerequisite.
9. **Roslyn code index as a separate developer tool**: agents need facts about the code (who implements, who calls, what is injected) without reading whole files. Roslyn with the MSBuild loader resolves references and source-generator output like the IDE does. The tool lives in `tools/`, so the app dependencies and the shipped output are unchanged. The index is committed and checked with `check`, so it cannot silently go stale. Chosen by the owner (spec `agent-code-index-symbols`).
10. **Lucide cursor artwork, bundled as SVG and shipped as PNG**: Avalonia has no standard rotate, hand or magnifier cursor, and cursors drawn at runtime from Material icons looked jagged and did not match the OS resize cursors. The canvas cursors (all except the plain arrow) are now pre-drawn PNGs at 32 and 64 px, made from ten Lucide icons (ISC licence, `lucide-static` 0.468.0). The SVG sources and the licence are in `assets-src/cursors/`, and `tools/PressToShape.CursorImages` renders them (`generate`, and `check` for a stale image). Only the SVG files are bundled, not the `Lucide.Avalonia` package, so decision 6 still stands: Material.Icons stays the set for tool, toolbar and panel icons. Chosen by the owner (spec `lucide-canvas-cursors`).

11. **Asynchronous file store, files of the Android picker through references** (spec `tablet-gui-shell`): `IFileStore` is asynchronous. Android's file picker returns no path, so a picked file gets a text reference (`storage:<id>/<name>`) in a `StorageFileRegistry`, read and written through `StorageFileStore`, with the rest of the file code unchanged. `IPickedFile` wraps Avalonia's `IStorageFile` because that interface cannot be implemented in tests. References do not survive a restart, so Android keeps no recent files.
12. **Dialogs inside the layout on platforms without windows**: `MessageDialogHost` and `OverlayMessageDialogs` show the message dialogs over the tablet layout. The desktop keeps its dialog windows. Both use the same `MessageDialogView`.
13. **Own touch gesture logic instead of Avalonia's gesture recognizers**: one finger acts with the active tool like the mouse, a second finger undoes that action (`CanvasInteraction.Abort`) and two fingers pan and pinch-zoom (`TouchGestureTracker`, pure logic). Avalonia's scroll recognizer would take over drags that must reach the tools.
14. **Touch sizes as a dictionary applied to a layout root**: shared views read sizes with `DynamicResource`, the tablet layout copies `TouchSizes` into its resources and sets the class `touch`. A `DynamicResource` written on a control loses against a style that sets the same property (for example `Button.icon`), so such sizes are set in a style of the view.
15. **Keyboard and safe area on Android**: Avalonia already keeps the content out from under the system bars, and the on-screen keyboard does not resize the view but reports the area it covers through `InputPane`, so the layout leaves that gap itself.
16. **Tool groups, a floating panel and a long press that is pure logic** (spec `tablet-layout-refinement`): the tablet shows six tool icons; similar tools share one (`ToolGroups` data in `Workspace`, `ToolGroupViewModel`), a tap uses the group's last tool and a long press (`LongPressTracker`, pure, fed with timestamps; `ToolGroupButton` control) opens a flyout. The properties, layers and history panels open from toolbar icons and float over the canvas (`TabletPanelViewModel`), so the canvas never changes its size; a touch on the canvas closes the panel and still reaches the canvas. The active tool of `EditorState` stays the only truth.
17. **Back on Android arrives twice**: as the Escape key and as the back request. Dialogs inside the layout therefore do not cancel on Escape, and `BackRequestGuard` ignores a back request right after a menu or flyout was closed by the Escape half. The order of one Back press is: toolbar menu, dialog, tool flyout, panel, then the unsaved-changes flow or leaving.

18. **Paths are shapes with a box, nodes as fractions of it** (spec `path-and-pen-tool`): `PathShape` derives from `Shape` and keeps X, Y, Width, Height and Rotation like every other shape, so move, resize, rotate, groups and arrange work unchanged. Its nodes (anchor, in handle, out handle) are stored as fractions of the tight box, handles may lie outside it, and every edit recomputes the box and keeps unmoved nodes at the same place on screen, also for a rotated path. A path has one sub-path (no compound paths yet). Chosen over nodes in document coordinates because a transform then changes only the box.
19. **Node type stored per node, left out of the file when derived** (spec `node-and-direct-select`): each node has a type (corner, smooth, symmetric) that decides how its handles follow each other while one is dragged. The project file writes `type` only when it differs from the type derived from the handles, so simple paths stay small and older files load the same. Editing a rectangle or ellipse with a node tool converts it to a path in the same undo step (`ShapeConversion.ToPath`).

20. **Compound paths and Clipper2 for booleans** (spec `boolean-operations`): a `PathShape` has one or more sub-paths (`SubPaths`), each open or closed, with one fill rule for the path; a node is addressed by one flat index across all sub-paths. Union, difference, intersection and exclusion flatten the curves (tolerance 0.1 px), clip them with the Clipper2 package and fit the result back to cubic beziers, keeping unchanged curve pieces. The owner approved the package; it is used only inside `BooleanEngine`, whose API has plain geometry only, so a later live composite shape or Shape Builder can reuse it. The project file writes `nodes` and `closed` for a path with one sub-path (as before) and `subPaths` only for a compound path. This replaces the sentence in decision 18 that a path has one sub-path.

21. **Live shapes as a flagged group** (spec `live-shapes`): a live shape is a `GroupShape` with `IsLive = true`, not a new shape type. Each child carries a `LiveOperation` (add, subtract, intersect, exclude; the first visible child's is ignored) and the group has its own fill, stroke and opacity. `LiveShapeGeometry` folds the children bottom-up with `BooleanEngine` (Clipper2) and memoizes the result per immutable instance in a `ConditionalWeakTable`, a documented exception to "no static state". Inputs above `BooleanEngine.BackgroundNodeLimit` are computed in the background by `LiveShapeResults` (App), which keeps the last good result. Limits: 1000 children and 100,000 nodes per live shape. The project file stays at format version 2: `type: group` with `live: true`, and children with `op`. SVG export writes the computed result as one path.
22. **Generators as a group with settings** (spec `generators`): a generator is a `GroupShape` with `Generator` (`GeneratorSettings`) set; its children are the sources. Copies are computed, never stored, and memoized per immutable instance (`GeneratorCopies`), with an own seeded random generator (SplitMix64) so a file looks the same on every platform. Limits: 2000 copies, 10,000 drawn shapes, 64 colors, 1000 sources, 100,000 source nodes. A generator cannot be a live shape and cannot hold another generator. The project file stays at format version 2: `type: group` with `generator`. SVG export writes one group with the generator opacity and the copy shapes. Dragging a grid handle keeps the first copy in place, typed numbers keep the center. Chosen by the owner.
23. **Gradients as a paint type** (spec `gradients`): a fill or stroke is a `Paint`, either `SolidPaint` or a linear or radial `GradientPaint` with 2 to 256 stops. The geometry is kept as fractions of the shape's box, so move, resize, rotate and flip carry it; a live shape has no rotation, so rotating or flipping it rewrites its gradient. The bands of a linear gradient are square to its line in document units; a radial gradient is a unit circle mapped to an ellipse, with a focal point. The project file stays at format version 2 with optional `fillGradient` and `strokeGradient` entries, so older versions refuse a file that uses them. SVG export writes `userSpaceOnUse` gradients.

24. **User manual as a website** (spec `user-manual`): Markdown pages in `docs/manual/`, built with Zensical and published to GitHub Pages by the nightly workflow as one version; the app opens the fixed address in the system browser and makes no network access itself. Zensical was chosen over MkDocs Material, which reaches end of life in May 2027. Screenshots are rendered headlessly from the real desktop views by `tools/PressToShape.Screenshots` and committed.

25. **Freehand brush makes ordinary paths** (spec `freehand-brush`): a stroke becomes a `PathShape`, either a fitted line with a normal stroke or the fitted outline of the swept brush (circle pairs merged with Clipper2), so the document model, project file and exports need no new shape type. Stylus pressure is used only by the brush, only from pen pointers, and only in the filled outline, because a stroke has one width. Chosen by the owner.

26. **A drawing library on the tablet** (spec `tablet-gallery`): the tablet keeps its drawings in the app's data folder, one folder per drawing with a plain `.p2s` file, a small `info.json` and a thumbnail, and saves them by itself. A gallery is the start screen; there is no Open or Save, only Import and Save a Copy. No database: listing reads only the info files. The desktop keeps its files, its Save command and its recovery copies. Chosen by the owner.

27. **Pictures inside the drawing** (spec `image-import`): an image is an `ImageShape`, its PNG, JPEG or WebP data stored once in the `.p2s` file (see decision 28), so a drawing stays one file. Import limits the longer side to 4096 px and removes metadata; decoding and re-encoding use SkiaSharp, which Avalonia already ships. The Android head raises Skia's GPU cache to 384 MB, without which dragging with several large photos on the tablet fell to about 7 frames per second. Chosen by the owner, except the cache size, which was measured during implementation.

28. **The project file as a ZIP container** (spec `zip-project-file`): every `.p2s` file is a ZIP with `drawing.json` (format version 4) and `pictures/<sha256>.<ext>`, the pictures stored without compression. It replaces base64 pictures in the JSON, which made files a third bigger. Plain JSON files of versions 1 and 2 still open and become containers when saved; version 3, the short-lived base64 form, is no longer read. A file is at most 64 MB and unpacks to at most 128 MB. A lost or damaged picture shows a placeholder. `System.IO.Compression`, no new package. Chosen by the owner.

29. **A local crash report** (spec `crash-log`): an error that ends the app, or one of a background task, is written as a text file into the app's data folder, the five newest kept, with the home folder and the user's file names taken out by pattern. The next start tells of a crash once. Nothing is sent: the user copies, shares or opens the report. No logging package. Chosen by the owner.

30. **SkiaSharp in the core** (spec `sketch-layer`): `PressToShape.Core` references SkiaSharp 3.119.4, the version Avalonia already ships, to paint the pixels of sketch layers; `PressToShape.Core.Tests` also references the Linux native assets. The rest of the core stays free of it, and Avalonia stays out of the core. Chosen by the owner.

## Known Limitations
- `ViewLocator` uses reflection and is not trimming- or AOT-safe. This is acceptable for now. Replace it if trimming or AOT is adopted.
- The Android app is run on a real tablet over `adb`, not on an emulator (the development machine cannot run one). `adb` can inject only one finger, so two-finger gestures, stylus use and the feel of touch sizes are checked by the owner. Portrait orientation is not a goal: the layout is made and checked for landscape.
- On Android a picked file has no path and cannot be replaced atomically. A save reads the old content first and writes it back if the write fails, so a process that is killed in the middle of a save can leave the file cut short.
- The Android build needs JDK 21. JDK 25 is rejected by the Android tooling.
