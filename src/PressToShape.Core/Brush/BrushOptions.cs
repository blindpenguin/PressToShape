namespace PressToShape.Core.Brush;

/// <summary>How a filled brush stroke is built.</summary>
/// <param name="Width">The brush width in document units.</param>
/// <param name="TaperEnds">Whether the stroke narrows towards both ends.</param>
/// <param name="UsePressure">Whether reported stylus pressure changes the width.</param>
public readonly record struct BrushOptions(double Width, bool TaperEnds, bool UsePressure);
