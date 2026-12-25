using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Geometry;
using PressToShape.Core.Images;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Images;

public class ImageShapeTests
{
    private static ImageShape Image(double rotation = 0, bool flipped = false) => new()
    {
        Picture = PictureData.TryCreate(TestPictures.Png(400, 200))!,
        X = 100,
        Y = 50,
        Width = 200,
        Height = 100,
        Rotation = rotation,
        IsFlipped = flipped,
    };

    // Where a point of the picture (fractions) is in the document.
    private static (double X, double Y) OnScreen(ImageShape image, double u, double v)
    {
        var across = (u - image.Crop.Left) / image.Crop.Width;
        var x = image.X + (image.IsFlipped ? 1 - across : across) * image.Width;
        var y = image.Y + (v - image.Crop.Top) / image.Crop.Height * image.Height;
        var (dx, dy) = PointMath.Rotate(x - image.CenterX, y - image.CenterY, image.Rotation);
        return (image.CenterX + dx, image.CenterY + dy);
    }

    private static (Document Document, Guid Layer) Drawing(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return (document.AddShapes(document.Layers[0].Id, shapes), document.Layers[0].Id);
    }

    [Fact]
    public void Appearance_FillAndStrokeSet_KeepsOnlyOpacity()
    {
        var image = Image();
        var painted = image with { Appearance = Appearance.Default with { Opacity = 0.5 } };

        Assert.Null(image.Appearance.Fill);
        Assert.Null(image.Appearance.Stroke);
        Assert.Null(painted.Appearance.Fill);
        Assert.Null(painted.Appearance.Stroke);
        Assert.Equal(0.5, painted.Appearance.Opacity);
    }

    [Fact]
    public void Contains_PointInTheBox_IsHit()
    {
        Assert.True(Image().Contains(101, 51));
        Assert.False(Image().Contains(99, 51));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(30, false)]
    [InlineData(0, true)]
    [InlineData(115, true)]
    public void Crop_ThenBack_KeepsEveryPixelInPlace(double rotation, bool flipped)
    {
        var image = Image(rotation, flipped);

        var cropped = ImageOperations.Crop(image, new ImageCrop(0.25, 0.1, 0.9, 0.5));
        var back = ImageOperations.Crop(cropped, ImageCrop.Full);

        foreach (var (u, v) in new[] { (0.25, 0.1), (0.9, 0.5), (0.5, 0.3) })
        {
            Assert.Equal(OnScreen(image, u, v).X, OnScreen(cropped, u, v).X, 6);
            Assert.Equal(OnScreen(image, u, v).Y, OnScreen(cropped, u, v).Y, 6);
        }

        Assert.Equal(130, cropped.Width, 6);
        Assert.Equal(40, cropped.Height, 6);
        Assert.Equal(image.X, back.X, 6);
        Assert.Equal(image.Y, back.Y, 6);
        Assert.Equal(image.Width, back.Width, 6);
    }

    [Fact]
    public void Crop_LessThanOnePixel_Throws()
    {
        Assert.Throws<ArgumentException>(() => ImageOperations.Crop(Image(), new ImageCrop(0, 0, 0.002, 1)));
        Assert.Equal(0.5, ImageOperations.Crop(Image(), new ImageCrop(0, 0, 1.0 / 400, 1)).Width, 6);
    }

    [Fact]
    public void ImageCrop_EmptyOrOutside_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new ImageCrop(0.5, 0, 0.5, 1));
        Assert.ThrowsAny<ArgumentException>(() => new ImageCrop(-0.1, 0, 1, 1));
    }

    [Fact]
    public void SetCrop_SameCrop_GivesTheSameDocument()
    {
        var image = Image();
        var (document, _) = Drawing(image);

        Assert.Same(document, ImageOperations.SetCrop(document, image.Id, ImageCrop.Full));
        Assert.Equal(100, ImageOperations.SetCrop(document, image.Id, new ImageCrop(0, 0, 0.5, 1)).FindShape(image.Id)!.Shape.Width);
    }

    [Fact]
    public void Reflect_Image_FlipsThePicture()
    {
        var reflected = (ImageShape)ShapeReflection.Reflect(Image(), new MirrorAxis(0, 0, 90));

        Assert.True(reflected.IsFlipped);
        Assert.False(((ImageShape)ShapeMirroring.MirrorX(reflected)).IsFlipped);
    }

    [Fact]
    public void PathAndLiveCommands_Image_IsNotEligible()
    {
        var image = Image();
        var other = new RectangleShape { Width = 10, Height = 10 };
        var (document, _) = Drawing(image, other);

        Assert.Null(ShapeConversion.ToPath(image));
        Assert.Empty(PathShapeOperations.ConvertibleShapeIds(document, [image.Id]));
        Assert.Null(PathShapeOperations.Operands(document, [image.Id, other.Id], allowOpen: true));
        Assert.NotNull(DocumentValidation.LiveChildrenProblem(new GroupShape { Children = [image, other], IsLive = true }));
    }

    [Fact]
    public void Of_ImageInAGenerator_CopiesKeepThePictureAndGetNoColor()
    {
        var generator = new GroupShape
        {
            Children = [Image()],
            Generator = new GeneratorSettings { Colors = [Color.FromRgb(255, 0, 0)] },
        };

        var copies = GeneratorCopies.Of(generator).Copies.SelectMany(copy => copy).ToList();

        Assert.NotEmpty(copies);
        Assert.All(copies, copy => Assert.Null(Assert.IsType<ImageShape>(copy).Appearance.Fill));
        Assert.Equal(ObjectType.Image, ObjectTypes.Of(copies[0]));
    }
}
