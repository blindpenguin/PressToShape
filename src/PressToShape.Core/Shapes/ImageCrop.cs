using System;

namespace PressToShape.Core.Shapes;

/// <summary>
/// The part of a picture that an image shows, as fractions of the picture: the left and the top edge of the picture are 0, the right and
/// the bottom edge are 1. The fractions are of the stored picture, so a flipped image shows the same part mirrored.
/// </summary>
public sealed record ImageCrop
{
    public ImageCrop(double left, double top, double right, double bottom)
    {
        Left = Guard.FiniteInRange(left, 0, 1, nameof(left));
        Top = Guard.FiniteInRange(top, 0, 1, nameof(top));
        Right = Guard.FiniteInRange(right, 0, 1, nameof(right));
        Bottom = Guard.FiniteInRange(bottom, 0, 1, nameof(bottom));
        if (Right <= Left || Bottom <= Top)
        {
            throw new ArgumentException("The visible part of a picture must not be empty.", right <= left ? nameof(right) : nameof(bottom));
        }
    }

    /// <summary>The whole picture.</summary>
    public static ImageCrop Full { get; } = new(0, 0, 1, 1);

    public double Left { get; }

    public double Top { get; }

    public double Right { get; }

    public double Bottom { get; }

    /// <summary>The visible width as a fraction of the picture's width.</summary>
    public double Width => Right - Left;

    /// <summary>The visible height as a fraction of the picture's height.</summary>
    public double Height => Bottom - Top;
}
