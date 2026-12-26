using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasSceneWidthTests
{
    private static PathShape Line(params WidthPoint[] widths) =>
        PathShape.Create([new DocumentSubPath([new DocumentNode(10, 10), new DocumentNode(110, 10)]) { Widths = [.. widths] }]) with
        {
            Appearance = new Appearance { Stroke = Color.FromRgb(0, 0, 0), StrokeWidth = 4 },
        };

    [Fact]
    public void BuildShape_WidthPoints_GivesScaledPiecesRelativeToTheBox()
    {
        var screen = CanvasScene.BuildShape(Line(new WidthPoint(0.5, 3)), 200, 50, 60);

        var points = screen.StrokePieces!.SelectMany(piece => piece).ToList();
        Assert.Equal(-12, points.Min(point => point.Y), 0.5);
        Assert.Equal(12, points.Max(point => point.Y), 0.5);
        Assert.Equal(200, points.Max(point => point.X), 0.5);
    }

    [Fact]
    public void BuildShape_EvenStroke_HasNoPieces() => Assert.Null(CanvasScene.BuildShape(Line(), 100, 0, 0).StrokePieces);
}
