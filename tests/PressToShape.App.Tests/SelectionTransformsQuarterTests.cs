using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class SelectionTransformsQuarterTests
{
    private const int Precision = 9;

    private static RectangleShape Rect(double x = 100, double y = 50, double w = 200, double h = 100, double rotation = 0) =>
        new() { X = x, Y = y, Width = w, Height = h, Rotation = rotation };

    private static (IReadOnlyList<Shape> Shapes, SelectionFrame Frame) Selection(params Shape[] shapes) =>
        (shapes, SelectionGeometry.FrameOf(shapes)!);

    private static (double X, double Y) Corner(Shape shape, int dx, int dy)
    {
        var radians = shape.Rotation * Math.PI / 180;
        var lx = dx * shape.Width / 2;
        var ly = dy * shape.Height / 2;
        return (shape.CenterX + lx * Math.Cos(radians) - ly * Math.Sin(radians), shape.CenterY + lx * Math.Sin(radians) + ly * Math.Cos(radians));
    }

    private static void Near((double X, double Y) actual, (double X, double Y) expected)
    {
        Assert.Equal(expected.X, actual.X, Precision);
        Assert.Equal(expected.Y, actual.Y, Precision);
    }

    private static PathShape SamplePath(double rotation) =>
        PathShape.Create(
            [
                new DocumentNode(10, 10, outX: 40, outY: -20),
                new DocumentNode(120, 30, inX: 90, inY: 50, outX: 150, outY: 0, type: NodeType.Smooth),
                new DocumentNode(60, 140),
            ]) with
        { Rotation = rotation };

    private static (double X, double Y) OnScreen(PathShape path, int node)
    {
        var local = path.ToDocumentSubPaths()[0].Nodes[node];
        return path.FromLocal(local.X, local.Y);
    }

    [Fact]
    public void RotateQuarter_SingleShape_TurnsInPlaceByNinetyDegrees()
    {
        var (shapes, frame) = Selection(Rect(rotation: 10));

        var result = SelectionTransforms.RotateQuarter(shapes, frame, clockwise: true);

        Assert.Equal(100, result[0].Rotation, Precision);
        Assert.Equal(shapes[0].CenterX, result[0].CenterX, Precision);
        Assert.Equal(shapes[0].CenterY, result[0].CenterY, Precision);
    }

    [Fact]
    public void RotateQuarter_Counterclockwise_SubtractsNinetyDegrees()
    {
        var (shapes, frame) = Selection(Rect(rotation: 0));

        var result = SelectionTransforms.RotateQuarter(shapes, frame, clockwise: false);

        Assert.Equal(270, result[0].Rotation, Precision);
    }

    [Fact]
    public void RotateQuarter_SeveralShapes_TurnAsOneUnitAroundTheFrameCenter()
    {
        var left = Rect(0, 0, 100, 100);
        var right = Rect(200, 0, 100, 100);
        var (shapes, frame) = Selection(left, right);

        var result = SelectionTransforms.RotateQuarter(shapes, frame, clockwise: true);

        // The frame center is (150, 50). The left center (50, 50) moves to the top, the right center (250, 50) to the bottom.
        Near((result[0].CenterX, result[0].CenterY), (150, -50));
        Near((result[1].CenterX, result[1].CenterY), (150, 150));
        Assert.All(result, shape => Assert.Equal(90, shape.Rotation, Precision));
    }

    [Fact]
    public void RotateQuarter_FourTurns_AreTheIdentity()
    {
        var (shapes, frame) = Selection(Rect(3.3, 7.7, 120.1, 80.9, rotation: 17), Rect(300.5, -40, 10, 20));
        IReadOnlyList<Shape> current = shapes;

        for (var i = 0; i < 4; i++)
        {
            current = SelectionTransforms.RotateQuarter(current, frame, clockwise: true);
        }

        for (var i = 0; i < shapes.Count; i++)
        {
            Assert.Equal(shapes[i].X, current[i].X, Precision);
            Assert.Equal(shapes[i].Y, current[i].Y, Precision);
            Assert.Equal(shapes[i].Rotation, current[i].Rotation, Precision);
        }
    }

    [Fact]
    public void RotateQuarter_ClockwiseThenCounterclockwise_IsTheIdentity()
    {
        var (shapes, frame) = Selection(Rect(3, 4), Rect(300, 40, rotation: 33));

        var turned = SelectionTransforms.RotateQuarter(shapes, frame, clockwise: true);
        var back = SelectionTransforms.RotateQuarter(turned, SelectionGeometry.FrameOf(turned)!, clockwise: false);

        for (var i = 0; i < shapes.Count; i++)
        {
            Assert.Equal(shapes[i].CenterX, back[i].CenterX, Precision);
            Assert.Equal(shapes[i].CenterY, back[i].CenterY, Precision);
            Assert.Equal(shapes[i].Rotation, back[i].Rotation, Precision);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Flip_RectangleWithRotation_MirrorsTheCorners(bool horizontal)
    {
        var axis = horizontal ? FlipAxis.Horizontal : FlipAxis.Vertical;
        var rect = Rect(rotation: 25) with { Radii = new CornerRadii(20, 0, 0, 0) };
        var other = Rect(400, 300, 60, 60);
        var (shapes, frame) = Selection(rect, other);

        var result = SelectionTransforms.Flip(shapes, frame, axis);

        var flipped = Assert.IsType<RectangleShape>(result[0]);
        foreach (var (dx, dy) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) })
        {
            var source = Corner(rect, -dx, dy);
            var expected = axis == FlipAxis.Horizontal ? (2 * frame.CenterX - source.X, source.Y) : (source.X, 2 * frame.CenterY - source.Y);
            Near(Corner(flipped, dx, dy), expected);
        }

        // The rounded corner was the top left one, so it is now where the old top left corner went.
        Assert.Equal(20, flipped.Radii.TopRight);
        Assert.Equal(0, flipped.Radii.TopLeft);
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(true, 40)]
    [InlineData(false, 0)]
    [InlineData(false, 40)]
    public void Flip_Path_MirrorsEveryNodeOnScreen(bool horizontal, double rotation)
    {
        var axis = horizontal ? FlipAxis.Horizontal : FlipAxis.Vertical;
        var path = SamplePath(rotation);
        var other = Rect(300, 200, 50, 50);
        var (shapes, frame) = Selection(path, other);

        var result = SelectionTransforms.Flip(shapes, frame, axis);

        var flipped = Assert.IsType<PathShape>(result[0]);
        for (var i = 0; i < path.NodeCount; i++)
        {
            var source = OnScreen(path, i);
            var expected = axis == FlipAxis.Horizontal ? (2 * frame.CenterX - source.X, source.Y) : (source.X, 2 * frame.CenterY - source.Y);
            Near(OnScreen(flipped, i), expected);
        }
    }

    [Fact]
    public void Flip_Ellipse_MirrorsTheCenter()
    {
        var ellipse = new EllipseShape { X = 10, Y = 20, Width = 50, Height = 30, Rotation = 15 };
        var (shapes, frame) = Selection(ellipse, Rect(200, 200, 40, 40));

        var result = SelectionTransforms.Flip(shapes, frame, FlipAxis.Horizontal);

        Assert.Equal(2 * frame.CenterX - ellipse.CenterX, result[0].CenterX, Precision);
        Assert.Equal(ellipse.CenterY, result[0].CenterY, Precision);
        Assert.Equal(345, result[0].Rotation, Precision);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Flip_Text_MovesTheBoxAndKeepsTheGlyphsReadable(bool horizontal)
    {
        var axis = horizontal ? FlipAxis.Horizontal : FlipAxis.Vertical;
        var text = new TextShape { X = 10, Y = 20, Width = 80, Height = 24, Rotation = 20, Text = "Hello" };
        var (shapes, frame) = Selection(text, Rect(300, 200, 40, 40));

        var result = SelectionTransforms.Flip(shapes, frame, axis);

        var flipped = Assert.IsType<TextShape>(result[0]);
        var expectedCenter = axis == FlipAxis.Horizontal
            ? (2 * frame.CenterX - text.CenterX, text.CenterY)
            : (text.CenterX, 2 * frame.CenterY - text.CenterY);
        Near((flipped.CenterX, flipped.CenterY), expectedCenter);
        Assert.Equal(340, flipped.Rotation, Precision);
        Assert.Equal(text with { X = flipped.X, Y = flipped.Y, Rotation = flipped.Rotation }, flipped);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Flip_TwiceOnTheSameAxis_IsTheIdentity(bool horizontal)
    {
        var axis = horizontal ? FlipAxis.Horizontal : FlipAxis.Vertical;
        var (shapes, frame) = Selection(Rect(rotation: 30) with { Radii = new CornerRadii(1, 2, 3, 4) }, SamplePath(12), Rect(300, 200, 40, 40));

        var once = SelectionTransforms.Flip(shapes, frame, axis);
        var twice = SelectionTransforms.Flip(once, SelectionGeometry.FrameOf(once)!, axis);

        for (var i = 0; i < shapes.Count; i++)
        {
            Assert.Equal(shapes[i].CenterX, twice[i].CenterX, Precision);
            Assert.Equal(shapes[i].CenterY, twice[i].CenterY, Precision);
            Assert.Equal(shapes[i].Rotation, twice[i].Rotation, Precision);
        }

        Assert.Equal(((RectangleShape)shapes[0]).Radii, ((RectangleShape)twice[0]).Radii);
    }

    [Fact]
    public void Flip_SingleShape_MirrorsInPlace()
    {
        var rect = Rect(rotation: 25);
        var (shapes, frame) = Selection(rect);

        var result = SelectionTransforms.Flip(shapes, frame, FlipAxis.Horizontal);

        Assert.Equal(rect.CenterX, result[0].CenterX, Precision);
        Assert.Equal(rect.CenterY, result[0].CenterY, Precision);
        Assert.Equal(335, result[0].Rotation, Precision);
    }

    [Fact]
    public void Flip_HugeCoordinates_ReturnsTheInput()
    {
        var (shapes, frame) = Selection(Rect(1e308, 0, 1e308, 10), Rect(-1e308, 0, 10, 10));

        var result = SelectionTransforms.Flip(shapes, frame, FlipAxis.Horizontal);

        Assert.Same(shapes, result);
    }
}
