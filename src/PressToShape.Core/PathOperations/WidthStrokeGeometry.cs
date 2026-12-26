using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.PathOperations;

/// <summary>
/// The stroke pieces (see <see cref="StrokeOutliner.Pieces"/>) of a path that has width points, in document coordinates before the
/// rotation. A shape is immutable, so its pieces are computed once and remembered for as long as the instance lives, as
/// <see cref="LiveShapeGeometry"/> does with its results.
/// </summary>
public static class WidthStrokeGeometry
{
    private static readonly ConditionalWeakTable<PathShape, IReadOnlyList<IReadOnlyList<(double X, double Y)>>> Drawn = new();
    private static readonly ConditionalWeakTable<PathShape, IReadOnlyList<IReadOnlyList<(double X, double Y)>>> Solid = new();

    /// <summary>Whether the stroke of the shape is drawn from pieces: it shows a stroke and a sub-path has width points.</summary>
    public static bool Applies(PathShape path) =>
        path.Appearance is { Stroke: not null, StrokeWidth: > 0 } && path.SubPaths.Any(subPath => !subPath.Widths.IsEmpty);

    /// <summary>What the stroke covers as it is drawn, with its dashes.</summary>
    public static IReadOnlyList<IReadOnlyList<(double X, double Y)>> Pieces(PathShape path) =>
        Drawn.GetValue(path, shape => StrokeOutliner.Pieces(shape.ToDocumentSubPaths(), shape.Appearance));

    /// <summary>What the stroke covers without its dashes, for hit tests: a dashed line is hit like a solid one.</summary>
    public static IReadOnlyList<IReadOnlyList<(double X, double Y)>> SolidPieces(PathShape path) =>
        Solid.GetValue(path, shape => StrokeOutliner.Pieces(shape.ToDocumentSubPaths(), shape.Appearance with { Dash = StrokeDash.Solid }));
}
