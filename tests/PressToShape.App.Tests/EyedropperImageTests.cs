using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using SkiaSharp;
using Xunit;

namespace PressToShape.App.Tests;

public class EyedropperImageTests
{
    private static readonly Color Red = new(255, 0, 0, 255);
    private static readonly Color Blue = new(0, 0, 255, 255);
    private static readonly Color Green = new(0, 255, 0, 255);

    // Three stripes from the left: red, blue and nothing.
    private static PictureData Stripes()
    {
        using var bitmap = new SKBitmap(90, 30);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.Transparent);
            using var red = new SKPaint { Color = SKColors.Red };
            using var blue = new SKPaint { Color = SKColors.Blue };
            canvas.DrawRect(0, 0, 30, 30, red);
            canvas.DrawRect(30, 0, 30, 30, blue);
        }

        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return PictureData.TryCreate(data.ToArray())!;
    }

    private static ImageShape Image() => new() { Picture = Stripes(), Width = 90, Height = 30 };

    private static Color? Pick(double x, double y, params Shape[] shapes)
    {
        var state = new EditorState(Document.Create("L"));
        state.Edit(Core.History.HistoryStepType.ImportImage, d => shapes.Aggregate(d, (document, shape) => document.AddShape(state.ActiveLayerId, shape)));
        var picked = new List<Color>();
        state.ColorPicked += (_, color) => picked.Add(color);
        state.BeginColorPick(ColorPickTarget.Fill);

        new CanvasInteraction(state).PointerPressed(x, y);

        return picked.Count > 0 ? picked[0] : null;
    }

    [Fact]
    public void Pick_Image_TakesThePixelAtThePoint()
    {
        Assert.Equal(Red, Pick(10, 10, Image()));
        Assert.Equal(Blue, Pick(40, 10, Image()));
    }

    [Fact]
    public void Pick_FlippedImage_TakesTheMirroredPixel() =>
        Assert.Equal(Blue, Pick(40, 10, Image() with { IsFlipped = true }));

    [Fact]
    public void Pick_CroppedImage_TakesThePixelOfTheShownPart()
    {
        // Only the middle stripe is shown.
        var image = Image() with { Crop = new ImageCrop(1d / 3, 0, 2d / 3, 1), Width = 30 };

        Assert.Equal(Blue, Pick(2, 10, image));
    }

    [Fact]
    public void Pick_RotatedImage_TakesThePixelUnderThePoint()
    {
        // Turned by half a turn around the center (45, 15), the red stripe is on the right.
        Assert.Equal(Red, Pick(80, 15, Image() with { Rotation = 180 }));
    }

    [Fact]
    public void Pick_TransparentPart_TakesWhatLiesBelow()
    {
        var below = new RectangleShape { Width = 100, Height = 100, Appearance = Appearance.Default with { Fill = Green } };

        Assert.Equal(Green, Pick(75, 10, below, Image()));
        Assert.Null(Pick(75, 10, Image()));
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(75, false)]
    public void Pick_ImageInAMirror_TakesThePixelOrWhatLiesBelow(double x, bool onPicture)
    {
        var below = new RectangleShape { X = -200, Y = -200, Width = 600, Height = 600, Appearance = Appearance.Default with { Fill = Green } };
        var state = new EditorState(Document.Create("L"));
        var image = Image();
        state.Edit(Core.History.HistoryStepType.ImportImage, d => d.AddShape(state.ActiveLayerId, below).AddShape(state.ActiveLayerId, image));
        var mirrored = MirrorOperations.Make(state.Document, [image.Id], System.Guid.NewGuid());
        state.Edit(Core.History.HistoryStepType.ImportImage, _ => mirrored.Document!);
        var picked = new List<Color>();
        state.ColorPicked += (_, color) => picked.Add(color);
        state.BeginColorPick(ColorPickTarget.Fill);

        new CanvasInteraction(state).PointerPressed(x, 10);

        Assert.Equal([onPicture ? Red : Green], picked);
    }
}
