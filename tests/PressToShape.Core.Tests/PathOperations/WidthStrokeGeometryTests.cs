using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.PathOperations;

public class WidthStrokeGeometryTests
{
    private static PathShape Line(params WidthPoint[] widths) =>
        PathShape.Create([new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(100, 0)]) { Widths = [.. widths] }]) with
        {
            Appearance = new Appearance { Stroke = Color.FromRgb(0, 0, 0), StrokeWidth = 10, Dash = StrokeDash.Custom(1, 1) },
        };

    [Fact]
    public void Contains_InsideASwellAndADashGap_IsHit()
    {
        var path = Line(new WidthPoint(0.5, 4));

        Assert.True(path.Contains(50, 18));
        Assert.True(path.Contains(15, 0));
        Assert.False(path.Contains(5, 12));
    }

    [Fact]
    public void Pieces_SameShape_AreComputedOnce()
    {
        var path = Line(new WidthPoint(0.5, 4));

        Assert.Same(WidthStrokeGeometry.Pieces(path), WidthStrokeGeometry.Pieces(path));
        Assert.True(WidthStrokeGeometry.Applies(path));
        Assert.False(WidthStrokeGeometry.Applies(Line()));
    }
}
