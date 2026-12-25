using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class ClipGroupEditingTests
{
    private readonly RectangleShape _base = Box(0, 100);
    private readonly RectangleShape _content = Box(10, 40);
    private readonly GroupShape _group;
    private readonly EditorState _state;

    public ClipGroupEditingTests()
    {
        _group = new GroupShape { Children = [_base, _content], Mask = new MaskSettings { Type = MaskType.Base } };
        var document = Document.Create("Layer");
        _state = new EditorState(document with { Layers = [document.Layers[0] with { Shapes = [_group] }] });
    }

    private static RectangleShape Box(double at, double size) => new() { X = at, Y = at, Width = size, Height = size };

    private GroupShape Group() => (GroupShape)_state.Document.Layers[0].Shapes[0];

    [Fact]
    public void WithDrawnShape_Entered_AddsOnTop()
    {
        Assert.True(_state.EnterGroup(_group.Id));
        var drawn = Box(1, 1);

        var document = _state.WithDrawnShape(_state.Document, drawn);

        Assert.Equal([_base.Id, _content.Id, drawn.Id], ((GroupShape)document.Layers[0].Shapes[0]).Children.Select(child => child.Id));
    }

    [Fact]
    public void Nudge_Group_MovesBaseAndContent()
    {
        _state.SelectOnly(_group.Id);

        new SelectionEditor(_state).Nudge(5, 0);

        Assert.Equal([5.0, 15.0], Group().Children.Select(child => child.X));
    }

    [Fact]
    public void CanMoveAbove_Base_IsTrueForContentOnly()
    {
        var objects = new ObjectEditor(_state);

        Assert.True(objects.CanMoveAbove(_content.Id, _base.Id));
        Assert.False(objects.CanMoveAbove(_base.Id, _content.Id));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Outlines_ClipGroup_HasNone(bool entered)
    {
        var outlines = LiveChildOutlines.Build(_state.Document, [_group.Id], entered ? _group.Id : null, 100, 0, 0);

        Assert.Empty(outlines);
    }

    [Fact]
    public async System.Threading.Tasks.Task MakeAsync_Base_MakesClipGroupAsOneStep()
    {
        var document = Document.Create("Layer");
        var state = new EditorState(document with { Layers = [document.Layers[0] with { Shapes = [_base, _content] }] });
        state.SetSelection([_content.Id, _base.Id]);
        var editor = new MaskEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());

        await editor.MakeAsync(MaskType.Base);

        var group = (GroupShape)state.Document.Layers[0].Shapes.Single();
        Assert.Equal(_base.Id, group.MaskChild.Id);
        Assert.Equal(Core.History.HistoryStepType.MakeClipGroup, state.History.Steps[^1]);
        Assert.False(editor.Change(settings => settings with { Invert = true }));
    }

    [Fact]
    public void ObjectList_ClipGroup_HasItsNameAndMarksTheBase()
    {
        var shell = new TestShell();
        shell.State.Edit(Core.History.HistoryStepType.DrawRectangle, document => document.AddShapes(shell.State.ActiveLayerId, [_group]));
        var layers = new ViewModels.Editor.LayersViewModel(shell.State, new ObjectEditor(shell.State), FakeLocalizer.Create());

        layers.SetExpanded(layers.Rows.Single(row => row.Id == _group.Id), true);

        var rows = layers.Rows.Where(row => !row.IsLayer).ToList();

        Assert.True(rows[0].IsClipGroup);
        Assert.Equal("Clip Group 1", rows[0].Name);
        Assert.Equal(_base.Id, rows.Single(row => row.IsBase).Id);
        Assert.DoesNotContain(rows, row => row.IsMask);
    }

    [Fact]
    public void MaskPanel_ClipGroup_IsNotShown()
    {
        _state.SelectOnly(_group.Id);
        var panel = new ViewModels.Editor.MaskPanelViewModel(_state, new MaskEditor(_state, new FakeMessageDialogs(), FakeLocalizer.Create()), FakeLocalizer.Create());

        Assert.False(panel.IsShown);
        Assert.True(panel.IsMaskGroupSelected);
    }
}
