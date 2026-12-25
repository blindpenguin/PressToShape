namespace PressToShape.Core.Images;

/// <summary>What the start of a picture file says about the picture.</summary>
/// <param name="Format">The file format, by content.</param>
/// <param name="Width">Width of the stored pixels, at least 1. The orientation is not applied.</param>
/// <param name="Height">Height of the stored pixels, at least 1. The orientation is not applied.</param>
/// <param name="Orientation">The EXIF orientation, 1 to 8. 1 means the stored pixels are upright.</param>
public readonly record struct PictureHeader(PictureFormat Format, int Width, int Height, int Orientation);
