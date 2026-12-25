namespace PressToShape.Core.Brush;

/// <summary>One recorded pointer position of a brush stroke, in document units.</summary>
/// <param name="X">The x position.</param>
/// <param name="Y">The y position.</param>
/// <param name="Pressure">The stylus pressure from 0 to 1, or null when the device reports none.</param>
public readonly record struct BrushSample(double X, double Y, double? Pressure = null);
