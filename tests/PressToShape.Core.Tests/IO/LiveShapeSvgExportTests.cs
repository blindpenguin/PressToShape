using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class LiveShapeSvgExportTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    private static XElement Layer(params Shape[] shapes)
    {
        var document = Document.Create("Layer 1");
        document = document.AddShapes(document.Layers[0].Id, shapes);
        var svg = XDocument.Parse(new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(SvgExport.ToUtf8(document, new FakeTextMeasurer())));
        return svg.Root!.Elements(Svg + "g").Single();
    }

    private static RectangleShape Square(double x, double y, double size, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Y = y, Width = size, Height = size, LiveOperation = operation, Appearance = new Appearance { Fill = Color.FromRgb(255, 0, 0), StrokeWidth = 9 } };

    private static GroupShape Live(params Shape[] children) =>
        new() { IsLive = true, Children = [.. children], Appearance = new Appearance { Fill = Color.FromRgb(0, 128, 0), Stroke = Color.FromRgb(0, 0, 255), StrokeWidth = 2, Opacity = 0.5 } };

    [Fact]
    public void ToUtf8_Ring_IsOnePathWithTwoSubPathsAndTheLiveShapesAppearance()
    {
        var layer = Layer(Live(Square(0, 0, 100), Square(30, 30, 40, PathOperationType.Difference)));

        var path = Assert.Single(layer.Elements());

        Assert.Equal(Svg + "path", path.Name);
        Assert.Equal(2, ((string)path.Attribute("d")!).Split('M').Length - 1);
        Assert.Equal("evenodd", (string?)path.Attribute("fill-rule"));
        Assert.Equal("#008000", (string?)path.Attribute("fill"));
        Assert.Equal("#0000ff", (string?)path.Attribute("stroke"));
        Assert.Equal("2", (string?)path.Attribute("stroke-width"));
        Assert.Equal("0.5", (string?)path.Attribute("opacity"));
    }

    [Fact]
    public void ToUtf8_LiveShape_WritesNothingOfItsChildren()
    {
        var layer = Layer(Live(Square(0, 0, 100), Square(30, 30, 40, PathOperationType.Difference)));

        Assert.DoesNotContain(layer.Descendants(), element => element.Name == Svg + "rect" || element.Name == Svg + "g");
        Assert.DoesNotContain("#ff0000", layer.ToString());
    }

    [Fact]
    public void ToUtf8_EmptyResult_WritesNoElement()
    {
        var layer = Layer(Live(Square(30, 30, 40), Square(0, 0, 100, PathOperationType.Difference)));

        Assert.Empty(layer.Elements());
    }

    [Fact]
    public void ToUtf8_HiddenLiveShape_IsLeftOut()
    {
        var layer = Layer(Live(Square(0, 0, 100), Square(5, 5, 10)) with { IsVisible = false });

        Assert.Empty(layer.Elements());
    }

    [Fact]
    public void ToUtf8_HiddenChild_IsNotPartOfThePath()
    {
        var visible = Layer(Live(Square(0, 0, 100), Square(200, 0, 100)));
        var hidden = Layer(Live(Square(0, 0, 100), Square(200, 0, 100) with { IsVisible = false }));

        Assert.Equal(2, ((string)visible.Elements().Single().Attribute("d")!).Split('M').Length - 1);
        Assert.Equal(1, ((string)hidden.Elements().Single().Attribute("d")!).Split('M').Length - 1);
    }

    [Fact]
    public void ToUtf8_LiveShapeInsideAGroup_IsAPathInsideThatGroup()
    {
        var layer = Layer(new GroupShape { Children = [Live(Square(0, 0, 100), Square(5, 5, 10)), Square(300, 0, 10)] });

        var group = Assert.Single(layer.Elements());
        Assert.Equal(Svg + "g", group.Name);
        Assert.Equal([Svg + "path", Svg + "rect"], group.Elements().Select(element => element.Name));
    }

    [Fact]
    public void ToUtf8_NormalGroup_IsStillAGroupWithItsChildren()
    {
        var layer = Layer(new GroupShape { Children = [Square(0, 0, 10), Square(20, 0, 10)] });

        var group = Assert.Single(layer.Elements());
        Assert.Equal(2, group.Elements(Svg + "rect").Count());
    }
}
