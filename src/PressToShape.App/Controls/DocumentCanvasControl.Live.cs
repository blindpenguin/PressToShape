using Avalonia;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

internal sealed partial class DocumentCanvasControl
{
    // The children of a live shape as thin lines: solid for the bottom child and the added ones, dashed for the ones that cut.
    private void DrawLiveOutlines(DrawingContext context)
    {
        if (LiveOutlines is not { Count: > 0 } outlines || LiveAddBrush is not { } addBrush || LiveCutBrush is not { } cutBrush)
        {
            return;
        }

        var thickness = double.IsFinite(LiveOutlineThickness) && LiveOutlineThickness > 0 ? LiveOutlineThickness : 1;
        var dash = double.IsFinite(LiveOutlineDash) && LiveOutlineDash > 0 ? LiveOutlineDash : 4;
        var solid = new Pen(addBrush, thickness);
        var dashed = new Pen(cutBrush, thickness, new DashStyle([dash, dash * 0.75], 0));
        foreach (var outline in outlines)
        {
            var pen = outline.Role == LiveChildRole.Cut ? dashed : solid;
            var shape = outline.Shape;
            if (shape.RotationDegrees != 0)
            {
                var centerX = shape.X + shape.Width / 2;
                var centerY = shape.Y + shape.Height / 2;
                var turn = Matrix.CreateTranslation(-centerX, -centerY)
                    * Matrix.CreateRotation(shape.RotationDegrees * System.Math.PI / 180)
                    * Matrix.CreateTranslation(centerX, centerY);
                using (context.PushTransform(turn))
                {
                    DrawLiveOutline(context, pen, shape);
                }
            }
            else
            {
                DrawLiveOutline(context, pen, shape);
            }
        }
    }

    private static void DrawLiveOutline(DrawingContext context, IPen pen, ScreenShape shape)
    {
        var bounds = new Rect(shape.X, shape.Y, shape.Width, shape.Height);
        switch (shape.Type)
        {
            case ScreenShapeType.Path when shape.Path is { } path:
                context.DrawGeometry(null, pen, ToGeometry(path, shape, forFill: false));
                break;
            case ScreenShapeType.Ellipse:
                context.DrawEllipse(null, pen, bounds.Center, bounds.Width / 2, bounds.Height / 2);
                break;
            case ScreenShapeType.Rectangle when shape.Corners is { } corners:
                context.DrawRectangle(null, pen, new RoundedRect(bounds, corners.TopLeft, corners.TopRight, corners.BottomRight, corners.BottomLeft));
                break;
            case ScreenShapeType.Rectangle:
                context.DrawRectangle(null, pen, bounds);
                break;
        }
    }
}
