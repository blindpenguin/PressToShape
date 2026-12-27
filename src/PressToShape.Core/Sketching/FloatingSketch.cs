namespace PressToShape.Core.Sketching;

/// <summary>
/// A picture that floats over a sketch until it is placed: cut out with the lasso, pasted or imported. The box is in document units
/// and is turned around its center by <paramref name="Rotation"/> degrees, clockwise, as the box of a shape.
/// </summary>
public sealed record FloatingSketch(SketchPicture Picture, double X, double Y, double Width, double Height, double Rotation = 0);
