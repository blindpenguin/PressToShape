using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class ClipGroupSvgTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    private static RectangleShape Box(bool visible = true) => new()
    {
        Width = 10,
        Height = 10,
        IsVisible = visible,
        Appearance = Appearance.Default with { Fill = Color.FromRgb(10, 20, 30), Stroke = Color.FromRgb(1, 2, 3), StrokeWidth = 2 },
    };

    private static GroupShape Clip(Shape bottom, params Shape[] content) =>
        new() { Children = [bottom, .. content], Mask = new MaskSettings { Type = MaskType.Base } };

    private static XElement Export(Shape shape)
    {
        var document = Document.Create("Layer");
        document = document with { Layers = [document.Layers[0] with { Shapes = [shape] }] };
        return XElement.Parse(Encoding.UTF8.GetString(SvgExport.ToUtf8(document, new FakeTextMeasurer())));
    }

    private static (bool Fill, bool Stroke) Paint(XElement rect) =>
        ((string?)rect.Attribute("fill") is { } fill && fill != "none", (string?)rect.Attribute("stroke") is { } stroke && stroke != "none");

    private static XElement[] Drawn(XElement svg) =>
        [.. svg.Descendants(Svg + "rect").Where(rect => !rect.Ancestors(Svg + "defs").Any())];

    [Fact]
    public void ClipGroup_WritesBaseFillContentAndBaseStroke()
    {
        var drawn = Drawn(Export(Clip(Box(), Box())));

        Assert.Equal([(true, false), (true, true), (false, true)], drawn.Select(Paint));
        Assert.Equal("url(#mask-1)", (string?)drawn[1].Parent!.Attribute("clip-path"));
    }

    [Fact]
    public void ClipGroup_GroupBase_SplitsEveryPart()
    {
        var drawn = Drawn(Export(Clip(new GroupShape { Children = [Box(), Box()] }, Box())));

        Assert.Equal([(true, false), (true, false), (true, true), (false, true), (false, true)], drawn.Select(Paint));
    }

    [Fact]
    public void ClipGroup_Nested_HasUniqueIds()
    {
        var svg = Export(Clip(Box(), Clip(Box(), Box())));

        var ids = svg.Descendants(Svg + "clipPath").Select(path => (string)path.Attribute("id")!).ToList();
        Assert.Equal(2, ids.Distinct().Count());
    }

    [Fact]
    public void ClipGroup_HiddenBase_WritesNothing() => Assert.Empty(Export(Clip(Box(visible: false), Box())).Descendants(Svg + "rect"));
}
