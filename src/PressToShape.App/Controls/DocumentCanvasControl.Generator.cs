using Avalonia;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

// The layout handles of a generator.
internal sealed partial class DocumentCanvasControl
{
    // A diamond, so a layout handle is not taken for a resize, rotate or radius handle.
    private void DrawGeneratorHandles(DrawingContext context, SelectionOverlay overlay, IPen pen, double size)
    {
        foreach (var handle in overlay.GeneratorHandles)
        {
            var (x, y) = (handle.X, handle.Y);
            var half = size * 0.7;
            var diamond = new StreamGeometry();
            using (var path = diamond.Open())
            {
                path.BeginFigure(new Point(x, y - half), true);
                path.LineTo(new Point(x + half, y));
                path.LineTo(new Point(x, y + half));
                path.LineTo(new Point(x - half, y));
                path.EndFigure(true);
            }

            context.DrawGeometry(SelectionHandleFillBrush, pen, diamond);
        }
    }
}
