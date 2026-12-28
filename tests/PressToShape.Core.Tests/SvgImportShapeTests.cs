using System.Linq;
using System.Threading.Tasks;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class SvgImportShapeTests
{
    [Fact]
    public async Task Read_Rect_WithRoundCorners()
    {
        var rect = await SvgReads.Single<RectangleShape>("<rect x='1' y='2' width='30' height='20' rx='4'/>");

        SvgReads.Box(rect, 1, 2, 30, 20);
        Assert.Equal(CornerRadii.Uniform(4), rect.Radii);
    }

    [Fact]
    public async Task Read_Rect_WithUnevenRadii_IsAPath()
    {
        var path = await SvgReads.Single<PathShape>("<rect width='30' height='20' rx='10' ry='5'/>");

        SvgReads.Box(path, 0, 0, 30, 20);
        Assert.Equal(8, path.NodeCount);
    }

    [Fact]
    public async Task Read_TurnedAndScaledRect_StaysARectangle()
    {
        var rect = await SvgReads.Single<RectangleShape>("<rect width='10' height='4' transform='translate(50 50) rotate(90) scale(2)'/>");

        SvgReads.Box(rect, 36, 56, 20, 8);
        SvgReads.Near(90, rect.Rotation);
    }

    [Fact]
    public async Task Read_SlantedRect_LosesTheSlantAndKeepsItsSides()
    {
        var result = await SvgReads.Body("<rect width='10' height='10' transform='skewX(45)'/>");

        var rect = Assert.IsType<RectangleShape>(result.Layers[0].Shapes[0]);
        SvgReads.Near(10, rect.Width);
        SvgReads.Near(14.14, rect.Height);
        SvgReads.Near(10, rect.CenterX);
        Assert.Equal(1, result.Count(SvgNoteType.Slant));
    }

    [Fact]
    public async Task Read_CircleAndEllipse()
    {
        var circle = await SvgReads.Single<EllipseShape>("<circle cx='10' cy='10' r='5'/>");
        var ellipse = await SvgReads.Single<EllipseShape>("<ellipse cx='10' cy='10' rx='5' ry='2'/>");

        SvgReads.Box(circle, 5, 5, 10, 10);
        SvgReads.Box(ellipse, 5, 8, 10, 4);
    }

    [Fact]
    public async Task Read_LinePolylinePolygon_ArePaths()
    {
        var result = await SvgReads.Body("<line x2='5' y2='5'/><polyline points='0,0 5,0 5,5'/><polygon points='0 0 5 0 5 5 7'/>");

        var paths = result.Layers[0].Shapes.Cast<PathShape>().ToArray();
        Assert.Equal([2, 3, 3], paths.Select(path => path.NodeCount));
        Assert.Equal([false, false, true], paths.Select(path => path.SubPaths[0].IsClosed));
    }

    [Fact]
    public async Task Read_SlantedPath_KeepsItsExactOutline()
    {
        var path = await SvgReads.Single<PathShape>("<path fill-rule='evenodd' d='M0 0H10V10H0Z' transform='skewX(45)'/>");

        SvgReads.Box(path, 0, 0, 20, 10);
        Assert.Equal(FillRule.EvenOdd, path.FillRule);
    }

    [Fact]
    public async Task Read_UseAndSymbolAndNestedSvg_PlaceTheirContent()
    {
        var result = await SvgReads.Body(
            "<defs><rect id='r' width='2' height='2'/><symbol id='s' viewBox='0 0 1 1'><rect width='1' height='1'/></symbol></defs>" +
            "<use href='#r' x='5' y='6'/><use xlink:href='#s' x='10' width='20' height='20'/><svg x='50' y='50' width='10' height='10' viewBox='0 0 5 5'><rect width='5' height='5'/></svg>");

        var shapes = result.Layers[0].Shapes;
        SvgReads.Box(shapes[0], 5, 6, 2, 2);
        SvgReads.Box(shapes[1], 10, 0, 20, 20);
        SvgReads.Box(shapes[2], 50, 50, 10, 10);
    }

    [Fact]
    public async Task Read_NothingToDraw_IsDroppedWithoutANote()
    {
        var result = await SvgReads.Body("<rect width='0' height='5'/><circle r='0'/><path d=''/><g/>");

        Assert.Empty(result.Layers);
        Assert.Empty(result.Notes);
    }
}
