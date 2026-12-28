using System.Collections.Generic;

namespace PressToShape.App.Workspace;

/// <summary>The trail of an eraser or knife drag that is shown, in document units. The width of a knife is zero.</summary>
internal sealed record CutTrail(IReadOnlyList<(double X, double Y)> Points, double Width);
