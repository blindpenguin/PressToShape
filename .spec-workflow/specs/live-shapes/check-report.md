# Check report: live-shapes

Date: 2026-12-02.

## Automated
- `dotnet format --verify-no-changes`: clean. Build: 0 warnings.
- `dotnet test`: App 3482 passing, Core 1381 passing at the last full run.
- Headless test `LiveShapeCanvasTests`: make command gives a two-sub-path scene, outline roles and brushes, and follows mode change, undo and redo.
- Benchmarks (`LiveShapeBenchmarks`): 800 nodes 0.98 ms, 20,000 nodes 26 ms, 70,000 nodes 150 ms, 100,000 nodes 269 ms. `BackgroundNodeLimit` unchanged.

## Desktop, by hand (Linux, German UI)
- Two rectangles selected: Pfad > Live-Form > Erstellen > Differenz made a live shape with a hole, a dashed cutter outline and the history step "Live-Form erstellen". Layers shows a "Live-Form" row with two children.
- Double-click entered the shape, dragging the cutter moved the hole live ("Form verschieben").
- Mode buttons in Properties: Abziehen, Schneiden, Hinzufügen each rendered correctly. Undo restored Abziehen.
- Menu with a child selected: only "Entfernen" enabled. "Entfernen" took the cutter out (history "Aus Live-Form entfernen").
- "In Pfad umwandeln" turned the shape into one path (undo worked). "Auflösen" gave two plain rectangles again.

## Bugs found by hand and fixed
- The mode buttons stayed disabled after a drag, because the press that starts a drag selects the child while the drag flag is set. `PropertiesViewModel` now notifies on `IsDragInProgress`. Test: `ModeIsEnabledAgainWhenADragEnds`.
- The fourth mode button was cut off in the narrow panel. The buttons now sit in a `WrapPanel`.

## Not checked by hand
- Save, open and SVG export in the real app (the native file dialog cannot be driven here). Covered by the Core round-trip and SVG tests.
- Large shapes in the background path and the status-bar busy state (covered by tests).
- Tablet: touch sizes and layout are not checked. **Owner**.
