using System.Collections.Generic;

namespace PressToShape.App.Workspace;

/// <summary>The trail of an eraser or knife drag that is shown, in document units. The width of a knife is its gap, and then the trail is a strip.</summary>
internal sealed record CutTrail(IReadOnlyList<(double X, double Y)> Points, double Width, bool IsStrip = false);
