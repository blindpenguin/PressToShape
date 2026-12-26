using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskTransformTests
{
    private readonly RectangleShape _content = Box(0, 0, 100);
    private readonly RectangleShape _mask = Box(10, 10, 20);

    private static RectangleShape Box(double x, double y, double size) => new() { X = x, Y = y, Width = size, Height = size };

    private GroupShape Masked(bool linked) => new() { Children = [_content, _mask], Mask = new MaskSettings { IsLinked = linked } };

    private static Document With(Shape shape)
    {
        var document = Document.Create("Layer");
        return document with { Layers = [document.Layers[0] with { Shapes = [shape] }] };
    }

    private static Guid[] Targets(Shape top, Guid selected) =>
        [.. SelectionQueries.SelectedTransformLeaves(With(top), [selected]).Select(shape => shape.Id)];

    [Fact]
    public void SelectedTransformLeaves_Linked_GivesContentAndMask()
    {
        var group = Masked(linked: true);

        Assert.Equal([_content.Id, _mask.Id], Targets(group, group.Id));
    }

    [Fact]
    public void SelectedTransformLeaves_Unlinked_GivesContentOnly()
    {
        var group = Masked(linked: false);

        Assert.Equal([_content.Id], Targets(group, group.Id));
    }

    [Fact]
    public void SelectedTransformLeaves_UnlinkedInsideSelectedGroup_GivesAll()
    {
        var outer = new GroupShape { Children = [Masked(linked: false)] };

        Assert.Equal([_content.Id, _mask.Id], Targets(outer, outer.Id));
    }

    [Fact]
    public void Move_UnlinkedMaskGroup_LeavesMaskInPlace()
    {
        var group = Masked(linked: false);
        var state = new EditorState(With(group));
        state.SelectOnly(group.Id);

        new SelectionEditor(state).Nudge(5, 0);

        var moved = (GroupShape)state.Document.Layers[0].Shapes[0];
        Assert.Equal(5, moved.Children[0].X);
        Assert.Equal(10, moved.Children[1].X);
    }
}
