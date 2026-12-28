using System;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

// What we export is read again as it was.
public sealed class SvgImportRoundTripTests
{
    private static async Task<Document> RoundTrip(Document document)
    {
        var result = await SvgImport.ReadAsync(SvgExport.ToUtf8(document, new FakeTextMeasurer()), SvgReads.Options());

        Assert.Null(result.Error);
        Assert.Empty(result.Notes);
        return result.ToDocument("Layer 1");
    }

    private static Document OneLayer(params Shape[] shapes) =>
        shapes.Aggregate(Document.Create("Layer 1"), (document, shape) => document.AddShape(document.Layers[0].Id, shape));

    private static void Same(Shape expected, Shape actual)
    {
        Assert.IsType(expected.GetType(), actual);
        SvgReads.Box(actual, expected.X, expected.Y, expected.Width, expected.Height);
        SvgReads.Near(expected.Rotation, actual.Rotation);
    }

    [Fact]
    public async Task Shapes_KeepTypeBoxTurnAndLook()
    {
        var look = Appearance.Default with
        {
            Fill = new LinearGradientPaint
            {
                Stops = [new GradientStop(0, new Color(255, 0, 0, 255)), new GradientStop(1, new Color(0, 0, 255, 128))],
                Start = new BoxPoint(0, 0.5),
                End = new BoxPoint(1, 0.5),
            },
            Stroke = new Color(10, 20, 30, 200),
            StrokeWidth = 3,
            StrokeCap = StrokeCapType.Round,
            StrokeJoin = StrokeJoinType.Bevel,
            Opacity = 0.5,
        };
        var rect = new RectangleShape { X = 10, Y = 20, Width = 100, Height = 50, Rotation = 30, Radii = CornerRadii.Uniform(8), Appearance = look };
        var ellipse = new EllipseShape { X = 200, Y = 100, Width = 60, Height = 40, Rotation = 45, Appearance = Appearance.Default with { Stroke = new Color(0, 0, 0, 255), StrokeWidth = 2, Dash = StrokeDash.Dashed } };
        var path = PathShape.Create(
            [new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(50, 0), new DocumentNode(50, 50)], isClosed: true)], FillRule.EvenOdd);

        var read = (await RoundTrip(OneLayer(rect, ellipse, path))).Layers[0].Shapes;

        Same(rect, read[0]);
        Same(ellipse, read[1]);
        Same(path, read[2]);
        var seen = read[0].Appearance;
        Assert.Equal((look.Stroke, 3.0, StrokeCapType.Round, StrokeJoinType.Bevel), (seen.Stroke, seen.StrokeWidth, seen.StrokeCap, seen.StrokeJoin));
        Assert.Equal((StrokeDash.Dashed, 0.5), (read[1].Appearance.Dash, seen.Opacity));
        var gradient = Assert.IsType<LinearGradientPaint>(seen.Fill);
        SvgReads.Near(0, gradient.Start.X);
        SvgReads.Near(1, gradient.End.X);
        Assert.Equal(128, gradient.Stops[1].Color.A);
    }

    [Fact]
    public async Task Layers_KeepNameOpacityAndGroups()
    {
        var group = new GroupShape
        {
            Name = "Pair",
            Children = [new RectangleShape { Width = 10, Height = 10 }, new EllipseShape { X = 20, Width = 10, Height = 10 }],
        };
        var document = OneLayer(group);
        document = document with { Layers = [document.Layers[0] with { Name = "Ink", Opacity = 0.75 }] };

        var read = await RoundTrip(document);

        var layer = Assert.Single(read.Layers);
        Assert.Equal(("Ink", 0.75), (layer.Name, layer.Opacity));
        var seen = Assert.IsType<GroupShape>(Assert.Single(layer.Shapes));
        Assert.Equal(("Pair", 2), (seen.Name, seen.Children.Length));
        Assert.Equal((document.ArtboardWidth, document.ArtboardHeight), (read.ArtboardWidth, read.ArtboardHeight));
    }

    [Theory]
    [InlineData(TextAlignType.Left, 0)]
    [InlineData(TextAlignType.Center, 20)]
    public async Task Texts_KeepWordsPlaceAndStyle(TextAlignType alignment, double rotation)
    {
        var text = new TextShape { Text = "Hello\nWorld wide", FontSize = 20, IsBold = true, Alignment = alignment, LineSpacing = 1.5, X = 30, Y = 40, Rotation = rotation };
        var layout = new FakeTextMeasurer().Layout(text);
        text = text with { Width = layout.Width, Height = layout.Height };

        var seen = Assert.IsType<TextShape>((await RoundTrip(OneLayer(text))).Layers[0].Shapes[0]);

        Same(text, seen);
        Assert.Equal((text.Text, 20.0, true, alignment), (seen.Text, seen.FontSize, seen.IsBold, seen.Alignment));
        SvgReads.Near(1.5, seen.LineSpacing);
    }

    [Fact]
    public async Task Pictures_KeepCropFlipAndTurn()
    {
        var image = new ImageShape
        {
            Picture = PictureData.TryCreate(Convert.FromBase64String(SvgReads.Png))!,
            Crop = new ImageCrop(0.25, 0, 0.75, 1),
            IsFlipped = true,
            X = 5,
            Y = 6,
            Width = 40,
            Height = 40,
            Rotation = 15,
        };

        var seen = Assert.IsType<ImageShape>((await RoundTrip(OneLayer(image))).Layers[0].Shapes[0]);

        Same(image, seen);
        Assert.Equal((image.Crop, true, image.Picture), (seen.Crop, seen.IsFlipped, seen.Picture));
    }

    [Theory]
    [InlineData(MaskType.Clipping)]
    [InlineData(MaskType.Opacity)]
    public async Task Masks_StayMasks(MaskType type)
    {
        var group = new GroupShape
        {
            Children = [new RectangleShape { Width = 40, Height = 40 }, new EllipseShape { Width = 20, Height = 20 }],
            Mask = new MaskSettings { Type = type },
        };

        var read = (await RoundTrip(OneLayer(group))).Layers[0].Shapes[0];

        var mask = Masks(read).Single();
        Assert.Equal(type, mask.Mask!.Type);
        Assert.IsType<EllipseShape>(mask.MaskChild);
        var before = OneLayer(group).Layers[0].Shapes[0];
        SvgReads.Box(read, before.X, before.Y, before.Width, before.Height);

        static System.Collections.Generic.IEnumerable<GroupShape> Masks(Shape shape) =>
            shape is GroupShape found ? (found.Mask is null ? found.Children.SelectMany(Masks) : [found]) : [];
    }
}
