using System;
using System.Linq;
using PressToShape.Core.Cutting;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;
using static PressToShape.Core.Tests.CutShapes;

namespace PressToShape.Core.Tests;

public class MirrorCutTests
{
    private static RectangleShape Box(double x, double y = 0, double width = 40, double height = 40) =>
        new() { X = x, Y = y, Width = width, Height = height, Appearance = Filled };

    private static Document With(Shape shape)
    {
        var document = Document.Create("Layer 1");
        return document.AddShapes(document.Layers[0].Id, [shape]);
    }

    private static GroupShape Mirror(Shape source, bool secondAxis = false) =>
        new() { Children = [source], Mirror = new MirrorSettings { X = 100, Y = 100, SecondAxis = secondAxis } };

    private static GroupShape Group(CutResult result) => Assert.IsType<GroupShape>(Assert.Single(result.Document.Layers[0].Shapes));

    [Fact]
    public void Apply_DragOverTheCopy_CutsTheSourceThere()
    {
        // The source is at 20..60, so its copy is at 140..180; the drag runs over the copy at 150.
        var result = CutOperations.Apply(With(Mirror(Box(20))), CutTool.Slice([(150, -10), (150, 50)]), [], Guid.NewGuid);

        var pieces = Group(result).Children;
        Assert.Equal(2, pieces.Length);
        Assert.Equal(50, pieces.Max(piece => piece.X), 1);
    }

    [Fact]
    public void Apply_TwoAxes_DragOverTheFarCopy_CutsTheSource()
    {
        var result = CutOperations.Apply(With(Mirror(Box(20), secondAxis: true)), CutTool.Slice([(150, 150), (150, 210)]), [], Guid.NewGuid);

        Assert.Equal(2, Group(result).Children.Length);
    }

    [Fact]
    public void Apply_KnifeAcrossJoinedHalves_SplitsTheSource()
    {
        var result = CutOperations.Apply(With(Mirror(Box(70, width: 60))), CutTool.Slice([(60, 20), (140, 20)]), [], Guid.NewGuid);

        Assert.Equal(2, Group(result).Children.Length);
    }

    private static GroupShape Masked() =>
        new() { Children = [Box(0, width: 100, height: 100), Box(0, width: 100, height: 100)], Mask = new MaskSettings { Type = MaskType.Clipping } };

    private static readonly CutTool Across = CutTool.Erase([(50, -20), (50, 120)], 5);

    [Fact]
    public void Apply_MaskNotSelected_IsLeftAlone()
    {
        var group = Masked();

        var result = CutOperations.Apply(With(group), Across, [], Guid.NewGuid);

        Assert.Same(group.MaskChild, Group(result).MaskChild);
        Assert.Equal(2, Group(result).ContentChildren.Length);
    }

    [Fact]
    public void Apply_MaskSelected_IsCutAndStaysOneObject()
    {
        var group = Masked();

        var result = CutOperations.Apply(With(group), Across, [group.MaskChild.Id], Guid.NewGuid);

        var mask = Assert.IsType<PathShape>(Group(result).MaskChild);
        Assert.Equal(2, mask.SubPaths.Length);
        Assert.Single(Group(result).ContentChildren);
    }

    [Fact]
    public void Apply_MaskErased_ReleasesTheContent()
    {
        var group = Masked();

        var result = CutOperations.Apply(With(group), CutTool.Erase([(50, 50)], 200), [group.MaskChild.Id], Guid.NewGuid);

        Assert.Null(Group(result).Mask);
        Assert.Single(Group(result).Children);
    }

    [Fact]
    public void Apply_KnifeWithGapOverTheCopy_LeavesTheGapInTheSource()
    {
        var result = CutOperations.Apply(With(Mirror(Box(20))), CutTool.Slice([(150, -10), (150, 50)], 10), [], Guid.NewGuid);

        var widths = Group(result).Children.Select(piece => Math.Round(piece.Width));
        Assert.Equal([5, 25], widths.Order());
    }
}
