namespace PressToShape.App.Workspace;

/// <summary>The ring that shows the width of the Brush, in screen pixels.</summary>
internal readonly record struct ScreenBrushRing(double X, double Y, double Diameter);

/// <summary>The marks at the two ends of the line a stroke can carry on, in screen pixels.</summary>
/// <param name="Start">The first end.</param>
/// <param name="End">The last end.</param>
/// <param name="Near">The end a press at the pointer would carry on: 0 the first, 1 the last, -1 none.</param>
internal readonly record struct ScreenBrushEnds((double X, double Y) Start, (double X, double Y) End, int Near);
