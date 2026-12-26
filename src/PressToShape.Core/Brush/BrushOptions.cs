namespace PressToShape.Core.Brush;

/// <summary>How a brush stroke is built.</summary>
/// <param name="Width">The brush width in document units.</param>
/// <param name="TaperEnds">Whether the stroke narrows towards both ends.</param>
/// <param name="UsePressure">Whether reported stylus pressure changes the width.</param>
/// <param name="StartFactor">
/// For a stroke that carries on a line: the share of the width it starts with, changing to its own over the length of a taper. Its
/// start does not narrow.
/// </param>
public readonly record struct BrushOptions(double Width, bool TaperEnds, bool UsePressure, double? StartFactor = null);
