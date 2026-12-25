using System.Collections.Generic;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>A filled brush stroke being drawn, in screen pixels.</summary>
/// <param name="Pieces">Convex pieces that are filled together with the non-zero rule.</param>
/// <param name="Fill">The paint.</param>
/// <param name="Opacity">From 0 to 1.</param>
internal sealed record ScreenBrushStroke(IReadOnlyList<IReadOnlyList<(double X, double Y)>> Pieces, Paint Fill, double Opacity);

/// <summary>The ring that shows the width of the Brush, in screen pixels.</summary>
internal readonly record struct ScreenBrushRing(double X, double Y, double Diameter);
