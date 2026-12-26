using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;

namespace PressToShape.App.Controls;

/// <summary>The outline pieces of a path with a changing width.</summary>
internal sealed partial class DocumentCanvasControl
{
    // Convex pieces that add up to one area with the non-zero rule.
    private static StreamGeometry ToGeometry(IReadOnlyList<IReadOnlyList<(double X, double Y)>> pieces, double x, double y)
    {
        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.SetFillRule(FillRule.NonZero);
            foreach (var piece in pieces)
            {
                path.BeginFigure(new Point(x + piece[0].X, y + piece[0].Y), isFilled: true);
                foreach (var point in piece.Skip(1))
                {
                    path.LineTo(new Point(x + point.X, y + point.Y));
                }

                path.EndFigure(isClosed: true);
            }
        }

        return geometry;
    }
}
