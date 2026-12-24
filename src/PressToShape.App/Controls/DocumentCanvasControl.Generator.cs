using Avalonia;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

// The layout handles of a generator. Each action has its own shape, so none is taken for a resize, rotate or radius handle: a pill is a spacing, a double arrow a size, a plain round knob an end of the arc, a knob with a double arrow the radius and a knob with a spiral the spiral.
internal sealed partial class DocumentCanvasControl
{
    private static readonly DashStyle OutlineDash = new([4, 3], 0);

    private void DrawGeneratorHandles(DrawingContext context, SelectionOverlay overlay, IPen pen, double size)
    {
        if (overlay.GeneratorOutline.Count > 1)
        {
            var outline = new Pen(pen.Brush, 1, OutlineDash);
            for (var i = 1; i < overlay.GeneratorOutline.Count; i++)
            {
                context.DrawLine(outline, ToPoint(overlay.GeneratorOutline[i - 1]), ToPoint(overlay.GeneratorOutline[i]));
            }
        }

        for (var i = 1; i < overlay.GeneratorTrack.Count; i++)
        {
            context.DrawLine(pen, ToPoint(overlay.GeneratorTrack[i - 1]), ToPoint(overlay.GeneratorTrack[i]));
        }

        // Where the spiral knob makes a plain circle again.
        if (overlay.GeneratorHome is { } home)
        {
            context.DrawEllipse(null, new Pen(pen.Brush, 1, OutlineDash), ToPoint(home), size, size);
        }

        if (overlay.GeneratorMeasure is { } measure)
        {
            context.DrawLine(pen, ToPoint(measure.From), ToPoint(measure.To));
        }

        DrawCopyMarkersAndHandles(context, overlay, pen, size);

        foreach (var handle in overlay.GeneratorHandles)
        {
            var center = ToPoint(handle.Center);

            // Drawn around the origin, pointing right, then turned into the drag direction.
            using (context.PushTransform(Matrix.CreateRotation(handle.Direction * System.Math.PI / 180) * Matrix.CreateTranslation(center.X, center.Y)))
            {
                DrawGeneratorHandle(context, handle.Type, pen, size);
            }
        }
    }

    // The markers look like the knobs of an arc: the first is filled, the last open. The open copy has an outline, squares to resize,
    // a circle to turn and a slider for the opacity.
    private void DrawCopyMarkersAndHandles(DrawingContext context, SelectionOverlay overlay, IPen pen, double size)
    {
        foreach (var marker in overlay.CopyMarkers)
        {
            var center = ToPoint(marker.Center);
            context.DrawEllipse(SelectionHandleFillBrush, pen, center, size * 0.75, size * 0.75);
            if (marker.End == CopyEndType.First)
            {
                context.DrawEllipse(pen.Brush, null, center, size * 0.4, size * 0.4);
            }
        }

        for (var i = 0; i < overlay.CopyOutline.Count; i++)
        {
            context.DrawLine(pen, ToPoint(overlay.CopyOutline[i]), ToPoint(overlay.CopyOutline[(i + 1) % overlay.CopyOutline.Count]));
        }

        if (overlay.CopySlider is { } slider)
        {
            // On its own field, so it reads as a control over whatever lies under it.
            var (from, to) = (ToPoint(slider.From), ToPoint(slider.To));
            var field = new Rect(from.X - size * 1.5, from.Y - size * 1.25, to.X - from.X + size * 3, size * 2.5);
            context.DrawRectangle(SelectionHandleFillBrush, pen, field, size * 1.25, size * 1.25);
            context.DrawLine(pen, from, to);
        }

        foreach (var handle in overlay.CopyHandles)
        {
            var center = ToPoint(handle.Center);
            if (handle.Type == CopyHandleType.Opacity)
            {
                context.DrawEllipse(pen.Brush, pen, center, size * 0.75, size * 0.75);
            }
            else if (handle.Type == CopyHandleType.Rotation)
            {
                context.DrawEllipse(SelectionHandleFillBrush, pen, center, size * 0.75, size * 0.75);
            }
            else
            {
                context.DrawRectangle(SelectionHandleFillBrush, pen, new Rect(center.X - size / 2, center.Y - size / 2, size, size));
            }
        }
    }

    private void DrawGeneratorHandle(DrawingContext context, GeneratorHandleType type, IPen pen, double size)
    {
        switch (type)
        {
            case GeneratorHandleType.SpacingX or GeneratorHandleType.SpacingY:
                context.DrawRectangle(SelectionHandleFillBrush, pen, new Rect(-size * 0.4, -size, size * 0.8, size * 2), size * 0.4, size * 0.4);
                break;
            case GeneratorHandleType.AreaWidth or GeneratorHandleType.AreaHeight:
                DrawPolygon(context, SelectionHandleFillBrush, pen,
                    new Point(-size * 1.2, 0), new Point(-size * 0.4, -size * 0.7), new Point(-size * 0.4, -size * 0.3), new Point(size * 0.4, -size * 0.3),
                    new Point(size * 0.4, -size * 0.7), new Point(size * 1.2, 0), new Point(size * 0.4, size * 0.7), new Point(size * 0.4, size * 0.3),
                    new Point(-size * 0.4, size * 0.3), new Point(-size * 0.4, size * 0.7));
                break;
            case GeneratorHandleType.ArcStart or GeneratorHandleType.ArcEnd:
                // A knob on the end of the track: the start is filled, the end is open.
                context.DrawEllipse(type == GeneratorHandleType.ArcStart ? pen.Brush : SelectionHandleFillBrush, pen, default, size * 0.75, size * 0.75);
                break;
            case GeneratorHandleType.Ring:
                // Pointing in and out of the circle.
                context.DrawEllipse(SelectionHandleFillBrush, pen, default, size * 1.2, size * 1.2);
                context.DrawLine(pen, new Point(-size * 0.8, 0), new Point(size * 0.8, 0));
                foreach (var tip in new[] { -size * 0.8, size * 0.8 })
                {
                    context.DrawLine(pen, new Point(tip, 0), new Point(tip * 0.5, -size * 0.4));
                    context.DrawLine(pen, new Point(tip, 0), new Point(tip * 0.5, size * 0.4));
                }

                break;
            default:
                context.DrawEllipse(SelectionHandleFillBrush, pen, default, size * 1.2, size * 1.2);
                DrawSpiral(context, pen, size * 0.85);
                break;
        }
    }

    // Two turns from the center outward.
    private static void DrawSpiral(DrawingContext context, IPen pen, double radius)
    {
        const int Steps = 32;
        var from = new Point(0, 0);
        for (var i = 1; i <= Steps; i++)
        {
            var (sin, cos) = System.Math.SinCos(4 * System.Math.PI * i / Steps);
            var to = new Point(cos * radius * i / Steps, sin * radius * i / Steps);
            context.DrawLine(pen, from, to);
            from = to;
        }
    }

    private static void DrawPolygon(DrawingContext context, IBrush? fill, IPen pen, params Point[] points)
    {
        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.BeginFigure(points[0], true);
            for (var i = 1; i < points.Length; i++)
            {
                path.LineTo(points[i]);
            }

            path.EndFigure(true);
        }

        context.DrawGeometry(fill, pen, geometry);
    }

    // The name or value of a handle, over everything else.
    private void DrawGeneratorLabel(DrawingContext context, SelectionOverlay overlay)
    {
        if (overlay.GeneratorLabel is { } label && SmartGuideTextBrush is { } brush)
        {
            DrawLabel(context, label.Text, brush, ToPoint(label.At), horizontalLine: false, outside: false);
        }
    }

    private static Point ToPoint(ScreenPoint point) => new(point.X, point.Y);
}
