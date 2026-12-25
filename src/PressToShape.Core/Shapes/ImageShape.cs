using System;
using PressToShape.Core.Images;

namespace PressToShape.Core.Shapes;

/// <summary>
/// A picture placed in the drawing. The box holds the visible part of the picture (see <see cref="Crop"/>), stretched to the box. An image
/// has no fill and no stroke: of its appearance only the opacity is used, and a fill or stroke that is set is dropped.
/// </summary>
public sealed record ImageShape : Shape
{
    private readonly PictureData _picture = null!;
    private readonly ImageCrop _crop = ImageCrop.Full;

    public ImageShape() => Appearance = Appearance.Default;

    public required PictureData Picture
    {
        get => _picture;
        init => _picture = value ?? throw new ArgumentNullException(nameof(Picture));
    }

    /// <summary>The part of the picture that is shown. The default is the whole picture.</summary>
    public ImageCrop Crop
    {
        get => _crop;
        init => _crop = value ?? throw new ArgumentNullException(nameof(Crop));
    }

    /// <summary>Whether the picture is shown mirrored left to right, before the rotation.</summary>
    public bool IsFlipped { get; init; }

    /// <inheritdoc />
    public override Appearance Appearance
    {
        get => base.Appearance;
        init => base.Appearance = value is null ? throw new ArgumentNullException(nameof(Appearance)) : value with { Fill = null, Stroke = null };
    }

    /// <inheritdoc />
    protected override bool ContainsLocal(double x, double y) => x >= X && x <= X + Width && y >= Y && y <= Y + Height;
}
