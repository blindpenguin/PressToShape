using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class MaskSvgTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    private static RectangleShape Box(Color? fill = null, bool visible = true) => new()
    {
        Width = 10,
        Height = 10,
        IsVisible = visible,
        Appearance = Appearance.Default with { Fill = fill ?? Color.FromRgb(10, 20, 30), Stroke = null },
    };

    private static GroupShape Masked(MaskSettings settings, Shape content, Shape mask) => new() { Children = [content, mask], Mask = settings };

    private static XElement Export(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        document = document with { Layers = [document.Layers[0] with { Shapes = [.. shapes] }] };
        return XElement.Parse(Encoding.UTF8.GetString(SvgExport.ToUtf8(document, new FakeTextMeasurer())));
    }

    [Fact]
    public void Clipping_UsesClipPathWithGeometryOnly()
    {
        var svg = Export(Masked(new MaskSettings(), Box(), Box()));

        var rect = Assert.Single(Assert.Single(svg.Descendants(Svg + "clipPath")).Elements());
        Assert.Null(rect.Attribute("fill"));
        Assert.Contains(svg.Descendants(Svg + "g"), g => (string?)g.Attribute("clip-path") == "url(#mask-1)");
        Assert.Empty(svg.Descendants(Svg + "mask"));
    }

    [Theory]
    [InlineData(MaskType.Clipping, true, "#000000", true)]
    [InlineData(MaskType.Opacity, false, "#0a141e", false)]
    [InlineData(MaskType.Opacity, true, "#f5ebe1", true)]
    public void Mask_PaintsTheMaskShapes(MaskType type, bool invert, string fill, bool hasBackground)
    {
        var svg = Export(Masked(new MaskSettings { Type = type, Invert = invert }, Box(), Box()));

        var rects = Assert.Single(svg.Descendants(Svg + "mask")).Elements(Svg + "rect").ToList();
        Assert.Equal(hasBackground ? 2 : 1, rects.Count);
        Assert.Equal(fill, (string?)rects[^1].Attribute("fill"));
    }

    [Fact]
    public void NestedMaskAsMask_UsesMaskAndUniqueIds()
    {
        var inner = Masked(new MaskSettings(), Box(), Box());

        var svg = Export(Masked(new MaskSettings(), Box(), inner));

        var ids = svg.Descendants().Select(e => (string?)e.Attribute("id")).Where(id => id?.StartsWith("mask-", System.StringComparison.Ordinal) == true).ToList();
        Assert.Equal(2, ids.Distinct().Count());
        Assert.Equal(2, ids.Count);
        Assert.Single(svg.Descendants(Svg + "mask"));
    }

    [Fact]
    public void HiddenMask_ExportsPlainContent()
    {
        var svg = Export(Masked(new MaskSettings(), Box(), Box(visible: false)));

        Assert.Empty(svg.Descendants(Svg + "defs"));
        Assert.Single(svg.Descendants(Svg + "rect"));
    }
}
