using Avalonia;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

// The axes of a mirror as dashed lines, with a diamond to move an axis and a triangle to turn it, shapes that no other handle has.
internal sealed partial class DocumentCanvasControl
{
    private static readonly DashStyle AxisDash = new([8, 4], 0);

    private void DrawMirrorAxes(DrawingContext context, SelectionOverlay overlay, double size)
    {
        if (overlay.MirrorAxes.Count == 0 || MirrorAxisBrush is not { } brush)
        {
            return;
        }

        var line = new Pen(brush, OutlineThickness, AxisDash);
        foreach (var axis in overlay.MirrorAxes)
        {
            context.DrawLine(line, ToPoint(axis.From), ToPoint(axis.To));
        }

        var pen = new Pen(brush, OutlineThickness);
        var reach = size * 0.8;
        foreach (var handle in overlay.MirrorHandles)
        {
            var center = ToPoint(handle.Center);
            Point[] corners = handle.Type == MirrorHandleType.Move
                ? [center + new Point(0, -reach), center + new Point(reach, 0), center + new Point(0, reach), center + new Point(-reach, 0)]
                : [center + new Point(0, -reach), center + new Point(reach, reach * 0.75), center + new Point(-reach, reach * 0.75)];
            context.DrawGeometry(SelectionHandleFillBrush, pen, new PolylineGeometry(corners, isFilled: true));
            context.DrawLine(pen, corners[^1], corners[0]);
        }

        if (overlay.MirrorLabel is { } label && SmartGuideTextBrush is { } text)
        {
            DrawLabel(context, label.Text, text, ToPoint(label.At), horizontalLine: false, outside: false);
        }
    }
}
