using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

// The points and handles of the Width tool. Sizes follow the handle size, so touch layouts get larger ones.
internal sealed partial class DocumentCanvasControl
{
    /// <summary>The width points of the Width tool.</summary>
    public static readonly StyledProperty<IReadOnlyList<ScreenWidthPoint>?> WidthPointsProperty =
        AvaloniaProperty.Register<DocumentCanvasControl, IReadOnlyList<ScreenWidthPoint>?>(nameof(WidthPoints));

    public IReadOnlyList<ScreenWidthPoint>? WidthPoints
    {
        get => GetValue(WidthPointsProperty);
        set => SetValue(WidthPointsProperty, value);
    }

    private void DrawWidthPoints(DrawingContext context, IReadOnlyList<ScreenWidthPoint> points, IBrush brush)
    {
        var pen = new Pen(brush, OutlineThickness);
        var size = double.IsFinite(HandleSize) && HandleSize > 0 ? HandleSize : SelectionOverlay.HandleSize;

        foreach (var point in points)
        {
            var (center, first, second) = (new Point(point.Center.X, point.Center.Y), new Point(point.First.X, point.First.Y), new Point(point.Second.X, point.Second.Y));
            context.DrawLine(pen, first, second);
            context.DrawEllipse(SelectionHandleFillBrush, pen, first, size * 0.375, size * 0.375);
            context.DrawEllipse(SelectionHandleFillBrush, pen, second, size * 0.375, size * 0.375);
            context.DrawEllipse(point.IsSelected ? brush : SelectionHandleFillBrush, pen, center, size / 2, size / 2);
        }
    }
}
