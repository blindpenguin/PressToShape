using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

// The handles of the Gradient tool.
internal sealed partial class DocumentCanvasControl
{
    private void DrawGradientHandles(DrawingContext context, SelectionOverlay overlay, IBrush brush, IPen pen, double size)
    {
        var selected = new Pen(brush, OutlineThickness * 3);
        foreach (var gradient in overlay.Gradients)
        {
            foreach (var line in gradient.Lines)
            {
                context.DrawLine(pen, new Point(line.From.X, line.From.Y), new Point(line.To.X, line.To.Y));
            }

            foreach (var handle in gradient.Handles)
            {
                var center = new Point(handle.Center.X, handle.Center.Y);
                var outline = handle.IsSelected ? selected : pen;
                var fill = handle.Color is { } color ? new ImmutableSolidColorBrush(ToAvalonia(color)) : SelectionHandleFillBrush;
                switch (handle.Type)
                {
                    case GradientHandleType.Stop:
                    case GradientHandleType.Center:
                        context.DrawEllipse(fill, outline, center, size / 2, size / 2);
                        break;
                    case GradientHandleType.Focal:
                        // A small diamond, so the center stays visible around it.
                        using (context.PushTransform(Matrix.CreateTranslation(-center.X, -center.Y) * Matrix.CreateRotation(double.Pi / 4) * Matrix.CreateTranslation(center.X, center.Y)))
                        {
                            context.DrawRectangle(brush, null, new Rect(center.X - size / 4, center.Y - size / 4, size / 2, size / 2));
                        }

                        break;
                    default:
                        context.DrawRectangle(fill, outline, new Rect(center.X - size / 2, center.Y - size / 2, size, size));
                        break;
                }
            }
        }
    }
}
