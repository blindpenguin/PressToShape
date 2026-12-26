using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Documents;

namespace PressToShape.App.Workspace;

/// <summary>A width point with its two handles, in screen pixels of the canvas area.</summary>
internal sealed record ScreenWidthPoint(ScreenPoint Center, ScreenPoint First, ScreenPoint Second, bool IsSelected);

internal static partial class CanvasScene
{
    /// <summary>
    /// The width points of the selected lines for the Width tool, where the tool grabs them (see <see cref="WidthHandles"/>). Empty for
    /// the other tools.
    /// </summary>
    public static IReadOnlyList<ScreenWidthPoint> BuildWidthPoints(
        Document document,
        ImmutableArray<Guid> selectedShapeIds,
        WidthPointRef? selected,
        Tool tool,
        double zoomPercent,
        double originX,
        double originY,
        HandleLayout layout)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (tool != Tool.Width || selectedShapeIds.IsDefaultOrEmpty)
        {
            return [];
        }

        ScreenPoint ToScreen((double X, double Y) point) =>
            new(CanvasMapping.ToScreen(point.X, originX, zoomPercent), CanvasMapping.ToScreen(point.Y, originY, zoomPercent));

        return WidthHandles.Of(EditablePath.OnScreenOfSelection(document, selectedShapeIds), zoomPercent, layout)
            .Select(point => new ScreenWidthPoint(ToScreen(point.Center), ToScreen(point.First), ToScreen(point.Second), point.Ref == selected))
            .ToList();
    }
}
