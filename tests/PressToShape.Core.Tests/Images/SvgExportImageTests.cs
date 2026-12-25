using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Images;

public class SvgExportImageTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private static readonly XNamespace Xlink = "http://www.w3.org/1999/xlink";
    private static readonly PictureData Picture = PictureData.TryCreate(TestPictures.Png(400, 200))!;

    private static ImageShape Image() => new() { Picture = Picture, X = 100, Y = 50, Width = 200, Height = 100 };

    private static XElement Export(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        document = document.AddShapes(document.Layers[0].Id, shapes);
        return XDocument.Parse(Encoding.UTF8.GetString(SvgExport.ToUtf8(document, new FakeTextMeasurer()))).Root!;
    }

    private static List<XElement> All(XElement root, string name) => [.. root.Descendants(Svg + name)];

    [Fact]
    public void ToUtf8_Image_ShowsThePictureThroughItsCrop()
    {
        var root = Export(Image() with { Crop = new ImageCrop(0.25, 0.5, 0.75, 1), Appearance = Appearance.Default with { Opacity = 0.5 } });

        var definition = Assert.Single(All(root, "image"));
        Assert.StartsWith("data:image/png;base64,", (string)definition.Attribute(Xlink + "href")!);
        var view = Assert.Single(All(root, "svg"));
        Assert.Equal("100 100 200 100", (string)view.Attribute("viewBox")!);
        Assert.Equal(("100", "50", "200", "100"), ((string)view.Attribute("x")!, (string)view.Attribute("y")!, (string)view.Attribute("width")!, (string)view.Attribute("height")!));
        Assert.Equal("#" + (string)definition.Attribute("id")!, (string)view.Element(Svg + "use")!.Attribute(Xlink + "href")!);
        Assert.Equal("0.5", (string)view.Parent!.Attribute("opacity")!);
    }

    [Fact]
    public void ToUtf8_FlippedAndTurned_TransformsTheImage()
    {
        var root = Export(Image() with { IsFlipped = true, Rotation = 90 });

        Assert.Equal("rotate(90 200 100) translate(400 0) scale(-1 1)", (string)Assert.Single(All(root, "svg")).Parent!.Attribute("transform")!);
    }

    [Fact]
    public void ToUtf8_PictureUsedTwice_IsWrittenOnce()
    {
        var root = Export(Image(), Image());

        Assert.Single(All(root, "image"));
        Assert.Equal(2, All(root, "use").Count);
    }

    [Fact]
    public void ToUtf8_HiddenImage_LeavesItsPictureOut()
    {
        var root = Export(Image() with { IsVisible = false });

        Assert.Empty(All(root, "image"));
    }

    [Fact]
    public void ToUtf8_ImageAsClippingMask_ClipsToItsBox()
    {
        var content = new RectangleShape { Width = 500, Height = 500 };
        var group = new GroupShape { Children = [content, Image()], Mask = new MaskSettings { Type = MaskType.Clipping } };

        var root = Export(group);

        var clip = Assert.Single(All(root, "clipPath"));
        var area = Assert.Single(clip.Elements());
        Assert.Equal(Svg + "rect", area.Name);
        Assert.Equal("200", (string)area.Attribute("width")!);
        Assert.Empty(All(root, "use"));
    }

    [Fact]
    public void ToUtf8_ImageInAnInvertedOpacityMask_UsesTheInvertFilter()
    {
        var content = new RectangleShape { Width = 500, Height = 500 };
        var group = new GroupShape { Children = [content, Image()], Mask = new MaskSettings { Type = MaskType.Opacity, Invert = true } };

        var root = Export(group);

        var filtered = Assert.Single(root.Descendants(Svg + "g"), g => g.Attribute("filter") is not null);
        Assert.Contains(filtered.Ancestors(), a => a.Name == Svg + "mask");
        Assert.Equal("url(#" + (string)All(root, "filter").Single().Attribute("id")! + ")", (string)filtered.Attribute("filter")!);
    }

    [Fact]
    public void ToUtf8_WithoutImages_HasNoXlinkNamespace()
    {
        Assert.DoesNotContain(Export(new RectangleShape()).Attributes(), a => a.Value == Xlink.NamespaceName);
    }
}
