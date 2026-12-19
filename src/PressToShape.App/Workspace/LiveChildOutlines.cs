using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>What a child does in its live shape, which decides how its outline is drawn.</summary>
internal enum LiveChildRole
{
    /// <summary>The lowest visible child. The others are combined onto it, so its own operation does not count.</summary>
    Bottom,

    /// <summary>A child that is added (union).</summary>
    Add,

    /// <summary>A child that cuts: it is subtracted, intersected or excluded.</summary>
    Cut,
}

/// <summary>The outline of one child of a live shape, in screen pixels, with its role. The shape has no fill and no stroke, only its geometry counts.</summary>
internal sealed record LiveChildOutline(LiveChildRole Role, ScreenShape Shape);

/// <summary>
/// The outlines of the children of live shapes, drawn above the result so the user can see and pick what the shape is made of. Only live
/// shapes that are selected, entered, have a selected child or have an empty result get them. Nothing of this is part of the document or an export.
/// </summary>
internal static class LiveChildOutlines
{
    /// <summary>Lists the outlines of the visible children, bottom first.</summary>
    /// <param name="document">The document.</param>
    /// <param name="selectedIds">The selected shape ids.</param>
    /// <param name="enteredGroupId">The entered group, or <c>null</c>.</param>
    /// <param name="zoomPercent">Zoom in percent.</param>
    /// <param name="originX">Screen position of the artboard's left edge.</param>
    /// <param name="originY">Screen position of the artboard's top edge.</param>
    public static IReadOnlyList<LiveChildOutline> Build(Document document, IEnumerable<Guid> selectedIds, Guid? enteredGroupId, double zoomPercent, double originX, double originY)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(selectedIds);

        var selected = selectedIds.ToHashSet();
        var outlines = new List<LiveChildOutline>();
        foreach (var layer in document.Layers)
        {
            if (layer.IsVisible)
            {
                Visit(layer.Shapes, selected, enteredGroupId, zoomPercent, originX, originY, outlines);
            }
        }

        return outlines;
    }

    private static void Visit(IEnumerable<Shape> shapes, HashSet<Guid> selected, Guid? entered, double zoomPercent, double originX, double originY, List<LiveChildOutline> outlines)
    {
        foreach (var shape in shapes)
        {
            if (!shape.IsVisible || shape is not GroupShape group)
            {
                continue;
            }

            if (group.Generator is not null && group.Id != entered)
            {
                continue;
            }

            if (!group.IsLive)
            {
                Visit(group.Children, selected, entered, zoomPercent, originX, originY, outlines);
            }
            else if (IsShown(group, selected, entered))
            {
                AddChildren(group, zoomPercent, originX, originY, outlines);
            }
        }
    }

    private static bool IsShown(GroupShape live, HashSet<Guid> selected, Guid? entered) =>
        selected.Contains(live.Id)
        || live.Id == entered
        || live.Children.Any(child => selected.Contains(child.Id))
        // Without outlines an empty live shape would be invisible and could not be picked. A large shape without a result yet is not empty.
        || LiveShapeGeometry.Compute(live) is { Path: null, Failure: PathOperationFailure.Empty };

    private static void AddChildren(GroupShape live, double zoomPercent, double originX, double originY, List<LiveChildOutline> outlines)
    {
        var first = true;
        foreach (var child in live.Children.Where(child => child.IsVisible))
        {
            var role = first ? LiveChildRole.Bottom : child.LiveOperation == PathOperationType.Union ? LiveChildRole.Add : LiveChildRole.Cut;
            first = false;
            var screen = CanvasScene.BuildShape(child, zoomPercent, originX, originY) with { Fill = null, Stroke = null, StrokeWidth = 0, Opacity = 1 };
            outlines.Add(new LiveChildOutline(role, screen));
        }
    }
}
