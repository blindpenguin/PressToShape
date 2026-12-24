using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskEditingTests
{
    private readonly RectangleShape _content = Box(0, 100);
    private readonly RectangleShape _mask = Box(10, 40);

    private static RectangleShape Box(double at, double size) => new() { X = at, Y = at, Width = size, Height = size };

    private EditorState Entered(out GroupShape group)
    {
        group = new GroupShape { Children = [_content, _mask], Mask = new MaskSettings() };
        var document = Document.Create("Layer");
        var state = new EditorState(document with { Layers = [document.Layers[0] with { Shapes = [group] }] });
        Assert.True(state.EnterGroup(group.Id));
        return state;
    }

    private static GroupShape Masked(EditorState state) => (GroupShape)state.Document.Layers[0].Shapes[0];

    [Fact]
    public void WithDrawnShape_EnteredMask_AddsBelowMask()
    {
        var state = Entered(out _);
        var drawn = Box(1, 1);

        var document = state.WithDrawnShape(state.Document, drawn);

        Assert.Equal([_content.Id, drawn.Id, _mask.Id], ((GroupShape)document.Layers[0].Shapes[0]).Children.Select(child => child.Id));
    }

    [Fact]
    public void Duplicate_Mask_PutsCopyBelowIt()
    {
        var state = Entered(out _);
        state.SelectOnly(_mask.Id);

        new SelectionEditor(state).Duplicate();

        var children = Masked(state).Children;
        Assert.Equal(3, children.Length);
        Assert.Equal(_mask.Id, children[^1].Id);
    }

    [Fact]
    public void CanGroupAndUngroup_WithMask_AreFalse()
    {
        var state = Entered(out _);
        state.SetSelection([_content.Id, _mask.Id]);

        var objects = new ObjectEditor(state);

        Assert.False(objects.CanGroup);
        Assert.False(objects.CanUngroup);
    }
}
