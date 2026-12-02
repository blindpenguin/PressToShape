using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

// What rotate 90° and flip leave in a drawing: a rotation of 90, 180, 270 or a mirrored one (360 - angle), swapped corner radii and mirrored path nodes.
public class TransformedDrawingFileTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    private static Document Drawing()
    {
        var rectangle = new RectangleShape { X = 10, Y = 20, Width = 100, Height = 40, Rotation = 270, Radii = new CornerRadii(0, 8, 0, 4) };
        var ellipse = new EllipseShape { X = 200, Y = 20, Width = 60, Height = 30, Rotation = 340 };
        var path = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(50, 0), new DocumentNode(50, 50)]) with { Rotation = 90 };
        var group = new GroupShape { Rotation = 0, Children = [new RectangleShape { X = 0, Y = 100, Width = 10, Height = 10, Rotation = 180 }] };
        var document = Document.Create("L");
        return document.AddShapes(document.Layers[0].Id, [rectangle, ellipse, path, group]);
    }

    [Fact]
    public void WriteThenRead_RotatedAndFlippedShapes_AreEqual()
    {
        var document = Drawing();

        var result = ProjectFile.Read(ProjectFile.Write(document));

        Assert.True(result.Succeeded, result.Detail);
        var before = document.Layers[0].Shapes;
        var after = result.Document!.Layers[0].Shapes;
        Assert.Equal(before.Length, after.Length);
        foreach (var (expected, actual) in before.Zip(after))
        {
            Assert.Equal(expected.Rotation, actual.Rotation);
        }

        var rectangle = Assert.IsType<RectangleShape>(after[0]);
        Assert.Equal(new CornerRadii(0, 8, 0, 4), rectangle.Radii);
        Assert.Equal(180, ((GroupShape)after[3]).Children[0].Rotation);
    }

    [Fact]
    public void ToUtf8_RotatedShapes_TurnAroundTheirCenter()
    {
        var svg = XDocument.Parse(new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(SvgExport.ToUtf8(Drawing(), new FakeTextMeasurer())));

        var transforms = svg.Descendants().Select(element => (string?)element.Attribute("transform")).Where(value => value is not null).ToList();

        Assert.Contains("rotate(270 60 40)", transforms);
        Assert.Contains("rotate(340 230 35)", transforms);
        Assert.Contains("rotate(180 5 105)", transforms);
    }
}
