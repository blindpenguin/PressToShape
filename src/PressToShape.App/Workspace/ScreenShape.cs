using System.Collections.Generic;
using PressToShape.Core.Images;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>
/// A shape ready to draw: position, size and stroke width are already in screen pixels.
/// <see cref="Stroke"/> is <c>null</c> when nothing should be stroked, which includes a stroke width of zero.
/// </summary>
/// <param name="Type">Rectangle, ellipse, path or text.</param>
/// <param name="X">Left edge in screen pixels.</param>
/// <param name="Y">Top edge in screen pixels.</param>
/// <param name="Width">Width in screen pixels.</param>
/// <param name="Height">Height in screen pixels.</param>
/// <param name="Fill">Fill color, or <c>null</c> for no fill.</param>
/// <param name="Stroke">Stroke color, or <c>null</c> for no stroke.</param>
/// <param name="StrokeWidth">Stroke width in screen pixels. Zero when there is no stroke.</param>
/// <param name="Opacity">Opacity of the whole shape, 0 to 1.</param>
/// <param name="RotationDegrees">Rotation in degrees, clockwise, around the center of the box. 0 for an upright shape.</param>
/// <param name="Path">The outline of a path, relative to the top left corner of the box. <c>null</c> for every type except <see cref="ScreenShapeType.Path"/>.</param>
/// <param name="Corners">The corner radii of a rectangle in screen pixels (the radii that are really used, see <see cref="RectangleShape.EffectiveRadii"/>). <c>null</c> for square corners and for every other type.</param>
/// <param name="IsDimmed">Whether the shape is drawn faded because a group is entered and the shape is not inside it.</param>
/// <param name="Layer">The layer the shape is part of, or <c>null</c>.</param>
/// <param name="Text">The laid-out lines and the font of a text. <c>null</c> for every type except <see cref="ScreenShapeType.Text"/>.</param>
/// <param name="Masked">What a mask group draws. <c>null</c> for every type except <see cref="ScreenShapeType.Masked"/>.</param>
/// <param name="StrokeCap">How the open ends of the stroke look.</param>
/// <param name="StrokeJoin">How the corners of the stroke look.</param>
/// <param name="Dash">How the stroke is broken into dashes.</param>
/// <param name="Image">The picture of an image. <c>null</c> for every type except <see cref="ScreenShapeType.Image"/>.</param>
/// <param name="StrokePieces">What the stroke of a path with width points covers, relative to the top left corner of the box; filled with the non-zero rule in place of a pen line. <c>null</c> for an even stroke.</param>
internal readonly record struct ScreenShape(
    ScreenShapeType Type,
    double X,
    double Y,
    double Width,
    double Height,
    Paint? Fill,
    Paint? Stroke,
    double StrokeWidth,
    double Opacity,
    double RotationDegrees = 0,
    bool IsDimmed = false,
    ScreenPath? Path = null,
    CornerRadii? Corners = null,
    ScreenText? Text = null,
    ScreenLayer? Layer = null,
    ScreenMask? Masked = null,
    StrokeCapType StrokeCap = StrokeCapType.Flat,
    StrokeJoinType StrokeJoin = StrokeJoinType.Sharp,
    StrokeDash Dash = default,
    ScreenImage? Image = null,
    IReadOnlyList<IReadOnlyList<(double X, double Y)>>? StrokePieces = null)
{
    /// <summary>The faded layer of the document the shape is on, around <see cref="Layer"/>. <c>null</c> on an opaque layer.</summary>
    public ScreenLayer? DocumentLayer { get; init; }

    /// <summary>What a sketch layer draws. <c>null</c> for every type except <see cref="ScreenShapeType.Sketch"/>.</summary>
    public ScreenSketch? Sketch { get; init; }
}

/// <summary>The pixels of a sketch layer on the screen.</summary>
/// <param name="Raster">The pixels.</param>
/// <param name="X">Screen position of the raster's origin.</param>
/// <param name="Y">Screen position of the raster's origin.</param>
/// <param name="Scale">Screen pixels per pixel of the raster.</param>
/// <param name="PageX">Left edge of the artboard, which cuts the sketch off.</param>
/// <param name="PageY">Top edge of the artboard.</param>
/// <param name="PageWidth">Width of the artboard.</param>
/// <param name="PageHeight">Height of the artboard.</param>
internal sealed record ScreenSketch(
    SketchRaster Raster,
    double X,
    double Y,
    double Scale,
    double PageX,
    double PageY,
    double PageWidth,
    double PageHeight)
{
    /// <summary>A picture that floats over the layer, or null.</summary>
    public ScreenFloating? Floating { get; init; }
}

/// <summary>A floating picture of a sketch in screen space, turned around the center of its box.</summary>
internal sealed record ScreenFloating(SketchPicture Picture, double X, double Y, double Width, double Height, double Rotation);

/// <summary>The picture that fills the box of an image.</summary>
/// <param name="Picture">The picture.</param>
/// <param name="Crop">The part of it that is shown.</param>
/// <param name="IsFlipped">Whether it is mirrored left to right.</param>
internal sealed record ScreenImage(PictureData Picture, ImageCrop Crop, bool IsFlipped);

/// <summary>A mask group to compose: content and mask are drawn apart and then combined.</summary>
/// <param name="Content">The shapes of the content, in drawing order.</param>
/// <param name="Mask">The shapes of the mask, or <c>null</c> if the content is not masked because the mask is hidden. For a clipping mask they are painted solid.</param>
/// <param name="Type">What the mask does.</param>
/// <param name="Invert">Whether the mask works the other way round.</param>
/// <param name="X">Left edge of the area that can show anything, in screen pixels.</param>
/// <param name="Y">Top edge of that area.</param>
/// <param name="Width">Width of that area.</param>
/// <param name="Height">Height of that area.</param>
internal sealed record ScreenMask(
    IReadOnlyList<ScreenShape> Content,
    IReadOnlyList<ScreenShape>? Mask,
    MaskType Type,
    bool Invert,
    double X,
    double Y,
    double Width,
    double Height)
{
    /// <summary>What is drawn below the masked content: the fills of the base of a clip group, empty for a mask.</summary>
    public IReadOnlyList<ScreenShape> Under { get; init; } = [];

    /// <summary>What is drawn above the masked content: the strokes of the base of a clip group, empty for a mask.</summary>
    public IReadOnlyList<ScreenShape> Over { get; init; } = [];
}

/// <summary>Shapes that follow each other with the same layer are drawn together and then faded as a whole, for the copies of a generator and for a faded layer of the document.</summary>
/// <param name="Opacity">Opacity of the whole layer, 0 to 1.</param>
internal sealed record ScreenLayer(double Opacity);
