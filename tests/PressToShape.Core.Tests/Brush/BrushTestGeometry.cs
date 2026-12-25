using System.Collections.Generic;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Tests.Brush;

internal static class BrushTestGeometry
{
    // How often the closed paths wind around the point.
    public static int Winding(IReadOnlyList<DocumentSubPath> paths, double x, double y)
    {
        var winding = 0;
        foreach (var path in paths)
        {
            foreach (var segment in PathShape.BuildSegments(path.Nodes, path.IsClosed))
            {
                var points = Bezier.Flatten(segment, 0.05);
                for (var i = 1; i < points.Count; i++)
                {
                    var (a, b) = (points[i - 1], points[i]);
                    if (a.Y <= y == b.Y <= y)
                    {
                        continue;
                    }

                    if (a.X + (y - a.Y) / (b.Y - a.Y) * (b.X - a.X) > x)
                    {
                        winding += b.Y > a.Y ? 1 : -1;
                    }
                }
            }
        }

        return winding;
    }
}
