using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class GradientSvgTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    private static readonly LinearGradientPaint Linear = new()
    {
        Stops = [new(0, Color.FromRgb(10, 20, 30)), new(1, new Color(10, 20, 30, 0))],
        Start = new(0, 0),
        End = new(1, 0),
    };

    private static RectangleShape Box(Paint? fill, Paint? stroke = null) => new()
    {
        X = 5,
        Width = 10,
        Height = 10,
        Appearance = Appearance.Default with { Fill = fill, Stroke = stroke, StrokeWidth = 2 },
    };

    private static XElement Export(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        document = document with { Layers = [document.Layers[0] with { Shapes = [.. shapes] }] };
        return XElement.Parse(Encoding.UTF8.GetString(SvgExport.ToUtf8(document, new FakeTextMeasurer())));
    }

    [Fact]
    public void Linear_FillAndStroke_AreDefinedAndUsed()
    {
        var svg = Export(Box(Linear, Linear));

        var gradients = svg.Descendants(Svg + "linearGradient").ToList();
        Assert.Equal(2, gradients.Count);
        Assert.Equal("5", (string?)gradients[0].Attribute("x1"));
        Assert.Equal("15", (string?)gradients[0].Attribute("x2"));
        Assert.Equal("0", (string?)gradients[0].Elements().Last().Attribute("stop-opacity"));
        var rect = svg.Descendants(Svg + "rect").Single();
        Assert.Equal("url(#gradient-1)", (string?)rect.Attribute("fill"));
        Assert.Equal("url(#gradient-2)", (string?)rect.Attribute("stroke"));
    }

    [Fact]
    public void Radial_HasTheEllipseAsTransform()
    {
        var radial = new RadialGradientPaint { Stops = Linear.Stops, Center = new(0.5, 0.5), AxisX = new(0.5, 0), AxisY = new(0, 0.5), Focal = new(0.5, 0) };

        var gradient = Export(Box(radial)).Descendants(Svg + "radialGradient").Single();

        Assert.Equal("matrix(5 0 0 5 10 5)", (string?)gradient.Attribute("gradientTransform"));
        Assert.Equal("0.5", (string?)gradient.Attribute("fx"));
    }

    [Theory]
    [InlineData(MaskType.Clipping, 0)]
    [InlineData(MaskType.Opacity, 1)]
    public void Mask_GradientCountsOnlyWhereItsColorsDo(MaskType type, int gradients)
    {
        var svg = Export(new GroupShape { Children = [Box(Color.FromRgb(0, 0, 0)), Box(Linear)], Mask = new MaskSettings { Type = type } });

        Assert.Equal(gradients, svg.Descendants(Svg + "linearGradient").Count());
    }

    [Fact]
    public void InvertedOpacityMask_InvertsTheStops()
    {
        var mask = new MaskSettings { Type = MaskType.Opacity, Invert = true };

        var svg = Export(new GroupShape { Children = [Box(Color.FromRgb(0, 0, 0)), Box(Linear)], Mask = mask });

        Assert.Equal("#f5ebe1", (string?)svg.Descendants(Svg + "stop").First().Attribute("stop-color"));
    }

    [Fact]
    public void ClipGroup_Base_WritesAGradientForEachPass()
    {
        var group = new GroupShape { Children = [Box(Linear, Linear), Box(Linear)], Mask = new MaskSettings { Type = MaskType.Base } };

        var ids = Export(group).Descendants(Svg + "linearGradient").Select(gradient => (string)gradient.Attribute("id")!).ToList();

        Assert.Equal(3, ids.Distinct().Count());
        Assert.Equal(3, ids.Count);
    }
}
