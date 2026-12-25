using System.Collections.Generic;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>A filled brush stroke while it is drawn, in document units.</summary>
/// <param name="Pieces">Convex pieces that are filled together with the non-zero rule.</param>
/// <param name="Fill">The paint of the stroke.</param>
/// <param name="Opacity">From 0 to 1.</param>
internal sealed record BrushPreview(IReadOnlyList<IReadOnlyList<(double X, double Y)>> Pieces, Paint Fill, double Opacity);
