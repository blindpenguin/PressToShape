using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Geometry;
using Xunit;

namespace PressToShape.App.Tests;

public class SelectionAlignmentTests
{
    private static readonly double[] Values00225 = [0.0, 22.5, 45.0, 67.5, 90.0];
    private static readonly double[] Values00150 = [0.0, 15.0, 30.0];

    private static readonly Bounds A = new(10, 20, 30, 40);
    private static readonly Bounds B = new(100, 5, 50, 10);
    private static readonly Bounds Artboard = new(0, 0, 800, 600);

    [Fact]
    public void SelectionBounds_Units_GivesTheBoxAroundAll()
    {
        Assert.Equal(new Bounds(10, 5, 140, 55), SelectionAlignment.SelectionBounds([A, B]));
    }

    [Fact]
    public void SelectionBounds_NoUnits_GivesAnEmptyBox()
    {
        Assert.Equal(new Bounds(0, 0, 0, 0), SelectionAlignment.SelectionBounds([]));
    }

    [Fact]
    public void Align_ToTheSelection_HorizontalTypesMoveOnlyX()
    {
        var target = SelectionAlignment.SelectionBounds([A, B]);

        Assert.Equal([(0.0, 0.0), (-90.0, 0.0)], SelectionAlignment.Align([A, B], target, AlignType.Left).Select(o => (o.Dx, o.Dy)));
        Assert.Equal([(110.0, 0.0), (0.0, 0.0)], SelectionAlignment.Align([A, B], target, AlignType.Right).Select(o => (o.Dx, o.Dy)));
        Assert.Equal([(55.0, 0.0), (-45.0, 0.0)], SelectionAlignment.Align([A, B], target, AlignType.Center).Select(o => (o.Dx, o.Dy)));
    }

    [Fact]
    public void Align_ToTheSelection_VerticalTypesMoveOnlyY()
    {
        var target = SelectionAlignment.SelectionBounds([A, B]);

        Assert.Equal([(0.0, -15.0), (0.0, 0.0)], SelectionAlignment.Align([A, B], target, AlignType.Top).Select(o => (o.Dx, o.Dy)));
        Assert.Equal([(0.0, 0.0), (0.0, 45.0)], SelectionAlignment.Align([A, B], target, AlignType.Bottom).Select(o => (o.Dx, o.Dy)));
    }

    [Fact]
    public void Align_Middle_PutsTheCentersOnTheMiddleOfTheTarget()
    {
        var offsets = SelectionAlignment.Align([A, B], SelectionAlignment.SelectionBounds([A, B]), AlignType.Middle);

        // The selection spans y 5 to 60, its middle is 32.5. A is centered at 40, B at 10.
        Assert.Equal((0.0, -7.5), offsets[0]);
        Assert.Equal((0.0, 22.5), offsets[1]);
    }

    [Fact]
    public void Align_ToTheArtboard_UsesTheArtboardEdges()
    {
        Assert.Equal((-10.0, 0.0), SelectionAlignment.Align([A], Artboard, AlignType.Left)[0]);
        Assert.Equal((760.0, 0.0), SelectionAlignment.Align([A], Artboard, AlignType.Right)[0]);
        Assert.Equal((375.0, 0.0), SelectionAlignment.Align([A], Artboard, AlignType.Center)[0]);
        Assert.Equal((0.0, -20.0), SelectionAlignment.Align([A], Artboard, AlignType.Top)[0]);
        Assert.Equal((0.0, 540.0), SelectionAlignment.Align([A], Artboard, AlignType.Bottom)[0]);
        Assert.Equal((0.0, 260.0), SelectionAlignment.Align([A], Artboard, AlignType.Middle)[0]);
    }

    [Fact]
    public void Align_AlreadyAligned_GivesZeroOffsets()
    {
        var units = new List<Bounds> { new(10, 0, 30, 10), new(10, 50, 30, 10), new(10, 90, 30.0000000000001, 10) };

        var offsets = SelectionAlignment.Align(units, SelectionAlignment.SelectionBounds(units), AlignType.Left);

        Assert.All(offsets, offset => Assert.Equal((0.0, 0.0), offset));
    }

    [Fact]
    public void Distribute_ThreeUnits_MakesTheGapsEqualAndKeepsTheOuterOnes()
    {
        var units = new List<Bounds> { new(0, 0, 10, 10), new(15, 0, 20, 10), new(100, 0, 10, 10) };

        var offsets = SelectionAlignment.Distribute(units, DistributeAxis.Horizontal);

        // Free space 110 - 40 = 70, so the gap is 35. The middle box moves from 15 to 45.
        Assert.Equal((0.0, 0.0), offsets[0]);
        Assert.Equal((30.0, 0.0), offsets[1]);
        Assert.Equal((0.0, 0.0), offsets[2]);
    }

    [Fact]
    public void Distribute_FiveUnitsVertically_SpacesThemEvenly()
    {
        var units = new List<Bounds>
        {
            new(0, 0, 10, 10), new(0, 12, 10, 10), new(0, 20, 10, 10), new(0, 25, 10, 10), new(0, 90, 10, 10),
        };

        var offsets = SelectionAlignment.Distribute(units, DistributeAxis.Vertical);

        var starts = units.Select((unit, i) => unit.Y + offsets[i].Dy).ToList();
        Assert.Equal(Values00225, starts);
        Assert.All(offsets, offset => Assert.Equal(0, offset.Dx));
    }

    [Fact]
    public void Distribute_UnsortedInput_GivesOffsetsInInputOrder()
    {
        var units = new List<Bounds> { new(100, 0, 10, 10), new(0, 0, 10, 10), new(15, 0, 20, 10) };

        var offsets = SelectionAlignment.Distribute(units, DistributeAxis.Horizontal);

        Assert.Equal((0.0, 0.0), offsets[0]);
        Assert.Equal((0.0, 0.0), offsets[1]);
        Assert.Equal((30.0, 0.0), offsets[2]);
    }

    [Fact]
    public void Distribute_OverlappingUnits_UsesANegativeGap()
    {
        var units = new List<Bounds> { new(0, 0, 50, 10), new(10, 0, 50, 10), new(30, 0, 50, 10) };

        var offsets = SelectionAlignment.Distribute(units, DistributeAxis.Horizontal);

        // Span 80, sizes 150, so the gap is -35 and the starts are 0, 15, 30.
        Assert.Equal(Values00150, units.Select((unit, i) => unit.X + offsets[i].Dx));
    }

    [Fact]
    public void Distribute_EvenlySpacedAlready_GivesZeroOffsets()
    {
        var units = new List<Bounds> { new(0, 0, 10, 10), new(30, 0, 10, 10), new(60, 0, 10, 10) };

        var offsets = SelectionAlignment.Distribute(units, DistributeAxis.Horizontal);

        Assert.All(offsets, offset => Assert.Equal((0.0, 0.0), offset));
    }

    [Fact]
    public void Distribute_FewerThanThreeUnits_GivesZeroOffsets()
    {
        Assert.All(SelectionAlignment.Distribute([A, B], DistributeAxis.Horizontal), offset => Assert.Equal((0.0, 0.0), offset));
        Assert.Empty(SelectionAlignment.Distribute([], DistributeAxis.Vertical));
    }
}
