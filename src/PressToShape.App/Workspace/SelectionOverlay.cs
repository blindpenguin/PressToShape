using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>A layout handle of a generator on the screen.</summary>
/// <param name="Type">What it changes.</param>
/// <param name="Center">Its middle.</param>
/// <param name="Direction">The direction it is dragged in, in degrees, clockwise from the right.</param>
internal readonly record struct ScreenGeneratorHandle(GeneratorHandleType Type, ScreenPoint Center, double Direction);

/// <summary>The marker on the first or last copy, in screen pixels.</summary>
internal readonly record struct ScreenCopyMarker(CopyEndType End, ScreenPoint Center);

/// <summary>A handle of the open copy, in screen pixels.</summary>
internal readonly record struct ScreenCopyHandle(CopyHandleType Type, ScreenPoint Center);

/// <summary>A handle of a mirror axis, in screen pixels.</summary>
internal readonly record struct ScreenMirrorHandle(int Axis, MirrorHandleType Type, ScreenPoint Center);

/// <summary>A short text at a place on the canvas.</summary>
internal sealed record ScreenLabel(ScreenPoint At, string Text);

/// <summary>
/// Everything the canvas draws for the selection, in screen pixels: an outline for every selected shape, the box and handles
/// around the selection, the line to the rotate handle, and the box that is being dragged on empty space.
/// </summary>
/// <param name="Outlines">One turned outline per selected shape. For every tool.</param>
/// <param name="Box">The frame around the selection (Select tool only).</param>
/// <param name="Handles">The eight resize handles and the rotate handle (Select tool only).</param>
/// <param name="RotateLink">The line from the middle of the top edge to the rotate handle (Select tool only).</param>
/// <param name="SelectionBox">The box being dragged, if any (Select tool only).</param>
/// <param name="EnteredGroup">The outline of the entered group, if one is entered. Drawn for every tool.</param>

internal sealed record SelectionOverlay(
    IReadOnlyList<ScreenPolygon> Outlines,
    ScreenPolygon? Box,
    IReadOnlyList<ScreenHandle> Handles,
    ScreenLine? RotateLink,
    ScreenRect? SelectionBox,
    ScreenPolygon? EnteredGroup = null)
{
    /// <summary>
    /// The four radius handles of the one selected rectangle (Select and Direct Select only). Empty for anything else, and for a
    /// rectangle that is small on the screen.
    /// </summary>
    public IReadOnlyList<ScreenRadiusHandle> RadiusHandles { get; init; } = [];

    /// <summary>The layout handles of the one selected generator (Select tool only). Empty for anything else.</summary>
    public IReadOnlyList<ScreenGeneratorHandle> GeneratorHandles { get; init; } = [];

    /// <summary>The ring of a circle generator or the edge of a scatter area (Select tool only). Empty for anything else.</summary>
    public IReadOnlyList<ScreenPoint> GeneratorOutline { get; init; } = [];

    /// <summary>The covered range of a circle generator, drawn inside its copies (Select tool only). Empty for anything else.</summary>
    public IReadOnlyList<ScreenPoint> GeneratorTrack { get; init; } = [];

    /// <summary>Where the spiral knob makes a plain circle again, or <c>null</c>.</summary>
    public ScreenPoint? GeneratorHome { get; init; }

    /// <summary>The markers on the first and last copy of the selected generator (Select tool only).</summary>
    public IReadOnlyList<ScreenCopyMarker> CopyMarkers { get; init; } = [];

    /// <summary>The handles of the open copy, or none.</summary>
    public IReadOnlyList<ScreenCopyHandle> CopyHandles { get; init; } = [];

    /// <summary>The outline of the open copy, or none.</summary>
    public IReadOnlyList<ScreenPoint> CopyOutline { get; init; } = [];

    /// <summary>The line of the opacity slider of the open copy, or <c>null</c>.</summary>
    public ScreenLine? CopySlider { get; init; }

    /// <summary>The spacing that is hovered or dragged, as a line between two copy centers, or <c>null</c>.</summary>
    public ScreenLine? GeneratorMeasure { get; init; }

    /// <summary>The name of the hovered generator handle, or the value of the dragged one, or <c>null</c>.</summary>
    public ScreenLabel? GeneratorLabel { get; init; }

    /// <summary>The axes of the selected or entered mirror. For every tool.</summary>
    public IReadOnlyList<ScreenLine> MirrorAxes { get; init; } = [];

    /// <summary>The move and turn handles of those axes (Select tool only).</summary>
    public IReadOnlyList<ScreenMirrorHandle> MirrorHandles { get; init; } = [];

    /// <summary>The name of the hovered or dragged axis handle, or <c>null</c>.</summary>
    public ScreenLabel? MirrorLabel { get; init; }

    /// <summary>The gradient handles of the selected shapes (Gradient tool only).</summary>
    public IReadOnlyList<ScreenGradient> Gradients { get; init; } = [];

    /// <summary>The side of a handle in screen pixels.</summary>
    public const double HandleSize = 8;

    /// <summary>An overlay without anything to draw.</summary>
    public static SelectionOverlay Empty { get; } = new([], null, [], null, null);

    /// <summary>
    /// Builds the overlay. Shapes of hidden or locked layers are not part of it, even if their ids are in the selection.
    /// Handles, the box and the link exist only for the Select tool; outlines and the dragged box exist for every tool.
    /// </summary>
    /// <param name="document">The document that holds the shapes.</param>
    /// <param name="selectedIds">The selected shape ids.</param>
    /// <param name="tool">The active tool.</param>
    /// <param name="zoomPercent">Zoom in percent.</param>
    /// <param name="originX">Screen position of the artboard's left edge.</param>
    /// <param name="originY">Screen position of the artboard's top edge.</param>
    /// <param name="selectionBox">The box being dragged, in document units, or <c>null</c>.</param>
    /// <param name="enteredGroupId">The entered group, whose outline is part of the overlay, or <c>null</c>.</param>
    /// <param name="handleLayout">The layout the handles are placed for.</param>
    public static SelectionOverlay Build(
        Document document,
        IEnumerable<Guid> selectedIds,
        Tool tool,
        double zoomPercent,
        double originX,
        double originY,
        SelectionBox? selectionBox = null,
        Guid? enteredGroupId = null,
        CopyEndType editedCopy = CopyEndType.None,
        PaintSlot slot = PaintSlot.Fill,
        int selectedStop = 0,
        Guid? stopShapeId = null,
        HandleLayout handleLayout = HandleLayout.Desktop)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(selectedIds);

        var ids = selectedIds.ToList();
        var overlay = BuildSelection(document, ids, tool, zoomPercent, originX, originY, selectionBox, enteredGroupId, editedCopy, handleLayout);
        if (tool == Tool.Gradient)
        {
            overlay = overlay with { Gradients = BuildGradients(document, ids, slot, selectedStop, stopShapeId, zoomPercent, originX, originY) };
        }

        if (Workspace.MirrorHandles.Current(document, ids, enteredGroupId) is not { Mirror: { } settings } mirror)
        {
            return overlay;
        }

        ScreenPoint ToScreen(double x, double y) =>
            new(CanvasMapping.ToScreen(x, originX, zoomPercent), CanvasMapping.ToScreen(y, originY, zoomPercent));

        return overlay with
        {
            MirrorAxes = Enumerable.Range(0, settings.SecondAxis ? 2 : 1)
                .Select(axis => Workspace.MirrorHandles.Line(mirror, axis, zoomPercent, handleLayout))
                .Select(line => new ScreenLine(ToScreen(line.From.X, line.From.Y), ToScreen(line.To.X, line.To.Y)))
                .ToList(),
            MirrorHandles = tool == Tool.Select
                ? Workspace.MirrorHandles.Positions(mirror, zoomPercent, handleLayout)
                    .Select(handle => new ScreenMirrorHandle(handle.Axis, handle.Type, ToScreen(handle.X, handle.Y)))
                    .ToList()
                : [],
        };
    }

    private static List<ScreenGradient> BuildGradients(
        Document document,
        IReadOnlyList<Guid> selectedIds,
        PaintSlot slot,
        int selectedStop,
        Guid? stopShapeId,
        double zoomPercent,
        double originX,
        double originY)
    {
        ScreenPoint ToScreen(GradientHandle handle) =>
            new(CanvasMapping.ToScreen(handle.X, originX, zoomPercent), CanvasMapping.ToScreen(handle.Y, originY, zoomPercent));

        return Workspace.GradientHandles.Shapes(document, selectedIds, slot).Select(shape =>
        {
            var paint = (GradientPaint)Workspace.GradientHandles.PaintOf(shape, slot)!;
            var handles = Workspace.GradientHandles.Positions(shape, paint);
            var box = Workspace.GradientHandles.BoxOf(shape);
            var (from, to) = Workspace.GradientHandles.Line(paint, box);

            ScreenPoint Turned((double X, double Y) point)
            {
                var (x, y) = Workspace.GradientHandles.ToDocument(shape, box, point.X, point.Y);
                return new ScreenPoint(CanvasMapping.ToScreen(x, originX, zoomPercent), CanvasMapping.ToScreen(y, originY, zoomPercent));
            }

            var lines = new List<ScreenLine> { new(Turned(from), Turned(to)) };
            if (paint is RadialGradientPaint)
            {
                lines.Add(new ScreenLine(Turned(from), ToScreen(handles.First(handle => handle.Type == GradientHandleType.AxisY))));
            }

            return new ScreenGradient(lines, handles
                .Select(handle => new ScreenGradientHandle(
                    handle.Type,
                    ToScreen(handle),
                    handle.Type == GradientHandleType.Stop ? paint.Stops[handle.Stop].Color : null,
                    shape.Id == stopShapeId && handle.Stop == selectedStop))
                .ToList());
        }).ToList();
    }

    private static SelectionOverlay BuildSelection(
        Document document,
        IReadOnlyList<Guid> selectedIds,
        Tool tool,
        double zoomPercent,
        double originX,
        double originY,
        SelectionBox? selectionBox,
        Guid? enteredGroupId,
        CopyEndType editedCopy,
        HandleLayout handleLayout)
    {
        var scale = zoomPercent / 100;
        var isSelect = tool == Tool.Select;
        var box = selectionBox is { } dragged
            ? new ScreenRect(
                CanvasMapping.ToScreen(dragged.X, originX, zoomPercent),
                CanvasMapping.ToScreen(dragged.Y, originY, zoomPercent),
                dragged.Width * scale,
                dragged.Height * scale)
            : (ScreenRect?)null;

        var entered = enteredGroupId is { } groupId && document.FindShape(groupId) is { Shape: GroupShape group }
            ? ScreenPolygon.FromBox(
                CanvasMapping.ToScreen(group.CenterX, originX, zoomPercent),
                CanvasMapping.ToScreen(group.CenterY, originY, zoomPercent),
                group.Width * scale,
                group.Height * scale,
                0)
            : null;

        var shapes = SelectionQueries.SelectedSelectable(document, selectedIds);
        if (shapes.Count == 0)
        {
            return Empty with { SelectionBox = box, EnteredGroup = entered };
        }

        var outlines = shapes
            .Select(shape => ScreenPolygon.FromBox(
                CanvasMapping.ToScreen(shape.CenterX, originX, zoomPercent),
                CanvasMapping.ToScreen(shape.CenterY, originY, zoomPercent),
                shape.Width * scale,
                shape.Height * scale,
                shape.Rotation))
            .ToList();
        var radiusHandles = tool is Tool.Select or Tool.DirectSelect ? BuildRadiusHandles(shapes, zoomPercent, originX, originY, handleLayout) : [];
        if (!isSelect)
        {
            return Empty with { Outlines = outlines, SelectionBox = box, EnteredGroup = entered, RadiusHandles = radiusHandles };
        }

        var frame = SelectionGeometry.FrameOf(shapes)!;
        ScreenPoint ToScreen((double X, double Y) point) =>
            new(CanvasMapping.ToScreen(point.X, originX, zoomPercent), CanvasMapping.ToScreen(point.Y, originY, zoomPercent));

        var markers = shapes is [GroupShape { Generator: not null } marked]
            ? GeneratorCopyHandles.Markers(marked, zoomPercent).Select(marker => new ScreenCopyMarker(marker.End, ToScreen((marker.X, marker.Y)))).ToList()
            : [];

        // While a copy is edited, only its handles are shown: those of the whole generator would lie on them.
        if (editedCopy != CopyEndType.None && shapes is [GroupShape { Generator: not null } edited])
        {
            return Empty with
            {
                Outlines = outlines,
                EnteredGroup = entered,
                CopyMarkers = markers,
                CopyOutline = GeneratorCopyHandles.Outline(edited, editedCopy).Select(ToScreen).ToList(),
                CopyHandles = GeneratorCopyHandles.Handles(edited, editedCopy, zoomPercent)
                    .Select(handle => new ScreenCopyHandle(handle.Type, ToScreen((handle.X, handle.Y))))
                    .ToList(),
                CopySlider = GeneratorCopyHandles.OpacitySlider(edited, editedCopy, zoomPercent) is var (from, to)
                    ? new ScreenLine(ToScreen(from), ToScreen(to))
                    : null,
            };
        }

        var frameBox = ScreenPolygon.FromBox(
            CanvasMapping.ToScreen(frame.CenterX, originX, zoomPercent),
            CanvasMapping.ToScreen(frame.CenterY, originY, zoomPercent),
            frame.Width * scale,
            frame.Height * scale,
            frame.Rotation);
        var handles = Enum.GetValues<HandleType>()
            .Select(type => new ScreenHandle(type, ToScreen(SelectionGeometry.HandlePosition(frame, type, zoomPercent)), HandleSize))
            .ToList();
        var link = new ScreenLine(
            ToScreen(SelectionGeometry.HandlePosition(frame, HandleType.Top, zoomPercent)),
            ToScreen(SelectionGeometry.HandlePosition(frame, HandleType.Rotate, zoomPercent)));

        var generatorHandles = shapes is [GroupShape { Generator: not null } generator]
            ? Workspace.GeneratorHandles.Positions(generator, zoomPercent, handleLayout)
                .Select(handle => new ScreenGeneratorHandle(
                    handle.Type, ToScreen((handle.X, handle.Y)), Workspace.GeneratorHandles.DirectionOf(generator.Generator!, handle.Type, handle.X, handle.Y)))
                .ToList()
            : [];
        var generatorOutline = shapes is [GroupShape { Generator: { } layout }]
            ? Workspace.GeneratorHandles.Outline(layout).Select(ToScreen).ToList()
            : [];

        return new SelectionOverlay(outlines, frameBox, handles, link, box, entered)
        {
            RadiusHandles = radiusHandles,
            CopyMarkers = markers,
            GeneratorHandles = generatorHandles,
            GeneratorOutline = generatorOutline,
            GeneratorHome = shapes is [GroupShape { Generator: not null } spiral] && Workspace.GeneratorHandles.Home(spiral, zoomPercent, handleLayout) is { } home
                ? ToScreen(home)
                : null,
            GeneratorTrack = shapes is [GroupShape { Generator: not null } circle]
                ? Workspace.GeneratorHandles.Track(circle, zoomPercent).Select(ToScreen).ToList()
                : [],
        };
    }

    // Only one selected rectangle has radius handles, and only when it is big enough on the screen to leave its resize handles reachable.
    private static List<ScreenRadiusHandle> BuildRadiusHandles(
        IReadOnlyList<Shape> shapes, double zoomPercent, double originX, double originY, HandleLayout handleLayout)
    {
        if (shapes is not [RectangleShape rectangle] || !Workspace.RadiusHandles.IsShown(rectangle, zoomPercent, handleLayout))
        {
            return [];
        }

        return Enum.GetValues<Corner>()
            .Select(corner =>
            {
                var (x, y) = Workspace.RadiusHandles.Position(rectangle, corner, zoomPercent, handleLayout);
                return new ScreenRadiusHandle(
                    corner,
                    new ScreenPoint(CanvasMapping.ToScreen(x, originX, zoomPercent), CanvasMapping.ToScreen(y, originY, zoomPercent)),
                    HandleSize);
            })
            .ToList();
    }
}
