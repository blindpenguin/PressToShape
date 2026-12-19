using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorTransformTests
{
    private static readonly GroupShape Generator = new()
    {
        Children = [new RectangleShape { X = 0, Y = 0, Width = 20, Height = 10, Rotation = 15 }],
        Generator = new GeneratorSettings { Columns = 3, Rows = 2, SpacingX = 40, SpacingY = 30, OriginX = 100, OriginY = 100 },
    };

    // The copies of the transformed generator must be the transformed copies.
    private static void AssertCopies(GroupShape result, Func<double, double, (double X, double Y)> map)
    {
        var expected = GeneratorCopies.Of(Generator).Copies.Select(c => map(c[0].CenterX, c[0].CenterY)).OrderBy(p => (Math.Round(p.X, 3), Math.Round(p.Y, 3))).ToList();
        var actual = GeneratorCopies.Of(result).Copies.Select(c => (X: c[0].CenterX, Y: c[0].CenterY)).OrderBy(p => (Math.Round(p.X, 3), Math.Round(p.Y, 3))).ToList();

        Assert.Equal(expected.Count, actual.Count);
        for (var i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i].X, actual[i].X, 6);
            Assert.Equal(expected[i].Y, actual[i].Y, 6);
        }
    }

    private static SelectionFrame Frame => SelectionGeometry.FrameOf([Generator])!;

    [Fact]
    public void Move_Generator_MovesTheCopies() =>
        AssertCopies((GroupShape)SelectionTransforms.Move([Generator], 5, 7)[0], (x, y) => (x + 5, y + 7));

    [Fact]
    public void RotateQuarter_Generator_TurnsTheCopies()
    {
        var frame = Frame;

        var result = (GroupShape)SelectionTransforms.RotateQuarter([Generator], frame, clockwise: true)[0];

        AssertCopies(result, (x, y) => (frame.CenterX - (y - frame.CenterY), frame.CenterY + (x - frame.CenterX)));
    }

    [Theory]
    [InlineData(FlipAxis.Horizontal)]
    [InlineData(FlipAxis.Vertical)]
    internal void Flip_Generator_MirrorsTheCopies(FlipAxis axis)
    {
        var frame = Frame;

        var result = (GroupShape)SelectionTransforms.Flip([Generator], frame, axis)[0];

        AssertCopies(result, (x, y) => axis == FlipAxis.Horizontal ? (2 * frame.CenterX - x, y) : (x, 2 * frame.CenterY - y));
    }

    [Fact]
    public void Resize_GeneratorByOneSide_StaysProportional()
    {
        var frame = Frame;

        var result = (GroupShape)SelectionTransforms.Resize([Generator], frame, HandleType.Right, frame.CenterX + frame.Width * 1.5, frame.CenterY, false, false)[0];

        var left = frame.CenterX - frame.Width / 2;
        Assert.Equal(20 * 2, result.Children[0].Width, 6);
        Assert.Equal(10 * 2, result.Children[0].Height, 6);
        Assert.Equal(80, result.Generator!.SpacingX, 6);
        Assert.Equal(frame.Width * 2, result.Width, 3);
        Assert.Equal(left, result.X, 3);
    }

    [Fact]
    public void Move_Result_IsNotTheSameInstance() => Assert.NotSame(Generator, SelectionTransforms.Move([Generator], 1, 0)[0]);
}
