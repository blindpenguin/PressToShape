using System;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskOutlineTests
{
    private static RectangleShape Box(double size) => new() { Width = size, Height = size };

    private static GroupShape Masked(Shape mask) => new() { Children = [Box(100), mask], Mask = new MaskSettings() };

    private static int Outlines(GroupShape group, Guid[] selected, Guid? entered = null)
    {
        var document = Document.Create("Layer");
        document = document with { Layers = [document.Layers[0] with { Shapes = [group] }] };
        return LiveChildOutlines.Build(document, selected, entered, 100, 0, 0).Count;
    }

    [Fact]
    public void Build_MaskGroupNotSelected_HasNoOutline() => Assert.Equal(0, Outlines(Masked(Box(10)), []));

    [Fact]
    public void Build_MaskGroupSelectedOrEntered_OutlinesMask()
    {
        var group = Masked(Box(10));

        Assert.Equal(1, Outlines(group, [group.Id]));
        Assert.Equal(1, Outlines(group, [], group.Id));
    }

    [Fact]
    public void Build_GroupAsMask_OutlinesItsShapes()
    {
        var group = Masked(new GroupShape { Children = [Box(10), new TextShape { Width = 20, Height = 10 }] });

        Assert.Equal(2, Outlines(group, [group.Id]));
    }

    [Fact]
    public void Build_HiddenMask_HasNoOutline()
    {
        var group = Masked(Box(10) with { IsVisible = false });

        Assert.Equal(0, Outlines(group, [group.Id]));
    }
}
