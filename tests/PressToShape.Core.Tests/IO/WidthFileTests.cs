using System;
using System.Linq;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class WidthFileTests
{
    private const string Prefix = """{"format":"PressToShape","version":2,"artboard":{"width":100,"height":100},"layers":[{"id":"11111111-1111-1111-1111-111111111111","name":"L","visible":true,"locked":false,"shapes":[{"type":"path","id":"22222222-2222-2222-2222-222222222222","x":0,"y":0,"width":10,"height":10,"fill":"#ff0000ff","stroke":null,"strokeWidth":1,"opacity":1,"nodes":[{"x":0,"y":0},{"x":1,"y":1}],"widths":""";

    private static DocumentSubPath Line(double y, params WidthPoint[] widths) =>
        new([new DocumentNode(0, y), new DocumentNode(100, y)]) { Widths = [.. widths] };

    private static Document With(PathShape path)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, [path]);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void WriteAndRead_KeepTheWidthPoints(int lines)
    {
        var path = PathShape.Create([.. Enumerable.Range(0, lines).Select(i => Line(i * 10, new WidthPoint(0.25, 0), new WidthPoint(0.5, 3)))]);

        var read = ProjectFile.Read(ProjectFile.Write(With(path)));

        var loaded = Assert.IsType<PathShape>(Assert.Single(read.Document!.Layers[0].Shapes));
        Assert.All(loaded.SubPaths, line => Assert.Equal([new WidthPoint(0.25, 0), new WidthPoint(0.5, 3)], line.Widths.ToArray()));
    }

    [Theory]
    [InlineData("[[0.5]]")]
    [InlineData("[null]")]
    [InlineData("[[0.5,10001]]")]
    [InlineData("[[0.5,-1]]")]
    [InlineData("[[2,1]]")]
    [InlineData("[[0.5,1],[0.2,1]]")]
    public void Read_InvalidWidths_Fails(string widths)
    {
        var result = ProjectFile.Read(Encoding.UTF8.GetBytes(Prefix + widths + "}]}]}"));

        Assert.Null(result.Document);
        Assert.Equal(ProjectFileError.InvalidValue, result.Error);
    }

    [Fact]
    public void Svg_VaryingStroke_IsAFilledOutlineOverTheFill()
    {
        var path = PathShape.Create([Line(50, new WidthPoint(0.5, 3))]) with
        {
            Appearance = new Appearance { Fill = Color.FromRgb(1, 2, 3), Stroke = Color.FromRgb(4, 5, 6), StrokeWidth = 10, Opacity = 0.5 },
        };

        var svg = Encoding.UTF8.GetString(SvgExport.ToUtf8(With(path), new FakeTextMeasurer()));

        Assert.Contains("<g opacity=\"0.5\">", svg, StringComparison.Ordinal);
        Assert.Contains("fill=\"#040506\"", svg, StringComparison.Ordinal);
        Assert.Contains("fill=\"#010203\"", svg, StringComparison.Ordinal);
        Assert.DoesNotContain("stroke", svg, StringComparison.Ordinal);
    }

    [Fact]
    public void Svg_GradientStroke_KeepsTheBoxOfTheShape()
    {
        var gradient = new LinearGradientPaint
        {
            Stops = [new GradientStop(0, Color.FromRgb(0, 0, 0)), new GradientStop(1, Color.FromRgb(255, 255, 255))],
            Start = new BoxPoint(0, 0),
            End = new BoxPoint(1, 0),
        };
        var path = PathShape.Create([Line(50, new WidthPoint(0.5, 3))]) with { Appearance = new Appearance { Stroke = gradient, StrokeWidth = 10 } };

        var svg = Encoding.UTF8.GetString(SvgExport.ToUtf8(With(path), new FakeTextMeasurer()));

        Assert.Contains("x1=\"0\"", svg, StringComparison.Ordinal);
        Assert.Contains("x2=\"100\"", svg, StringComparison.Ordinal);
        Assert.Contains("fill=\"url(#gradient-1)\"", svg, StringComparison.Ordinal);
    }
}
