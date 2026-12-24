using System.Collections.Immutable;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Generators;

/// <summary>One copy of a generator: which source it shows, where, and how it differs from it.</summary>
/// <param name="SourceIndex">Index of the source among the visible sources.</param>
/// <param name="CenterX">Document x of the center of the copy.</param>
/// <param name="CenterY">Document y of the center of the copy.</param>
/// <param name="Scale">Factor of the size of the source.</param>
/// <param name="StretchX">Further factor of the width, for sources that can be stretched.</param>
/// <param name="StretchY">Further factor of the height, for sources that can be stretched.</param>
/// <param name="Rotation">Degrees added to the rotation of the source.</param>
/// <param name="Opacity">Factor of the opacity of the source, 0 to 1.</param>
/// <param name="StrokeFactor">Factor of the stroke width of the source.</param>
/// <param name="Flipped">Whether the copy is mirrored.</param>
/// <param name="Color">The color of the color list for this copy, or <c>null</c> to keep the colors of the source.</param>
internal readonly record struct Placement(
    int SourceIndex,
    double CenterX,
    double CenterY,
    double Scale,
    double StretchX,
    double StretchY,
    double Rotation,
    double Opacity,
    double StrokeFactor,
    bool Flipped,
    Color? Color);

/// <summary>The copies of a generator in drawing order.</summary>
/// <param name="Placements">The copies, the first one drawn first.</param>
/// <param name="IsLimited">Whether copies were left out because of <see cref="GeneratorSettings.MaxCopies"/> or <see cref="GeneratorSettings.MaxShapes"/>.</param>
/// <param name="Progress">Where each copy stands between the first (0) and the last value (1).</param>
internal sealed record PlacementResult(ImmutableArray<Placement> Placements, bool IsLimited, ImmutableArray<double> Progress);
