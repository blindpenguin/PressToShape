using System;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskEditorTests
{
    private readonly RectangleShape[] _boxes = [Box(0), Box(10), Box(20)];
    private readonly Guid _groupId = Guid.NewGuid();
    private readonly EditorState _state;
    private readonly MaskEditor _editor;

    public MaskEditorTests()
    {
        var document = Document.Create("Layer");
        _state = new EditorState(document with { Layers = [document.Layers[0] with { Shapes = [.. _boxes] }] });
        _editor = new MaskEditor(_state, new FakeMessageDialogs(), FakeLocalizer.Create(), () => _groupId);
    }

    private static RectangleShape Box(double at) => new() { X = at, Y = at, Width = 40, Height = 40 };

    private Guid[] Top => [.. _state.Document.Layers[0].Shapes.Select(shape => shape.Id)];

    private Guid[] Ids(params int[] indexes) => [.. indexes.Select(i => _boxes[i].Id)];

    private async Task MakeAll()
    {
        _state.SetSelection(Ids(0, 1, 2));
        await _editor.MakeAsync(MaskType.Clipping);
    }

    [Fact]
    public void CanMake_OneShape_IsFalse()
    {
        _state.SelectOnly(_boxes[0].Id);

        Assert.False(_editor.CanMake);
        Assert.False(_editor.CanChange);
    }

    [Fact]
    public async Task MakeAsync_Selection_SelectsClosedGroupAsOneStep()
    {
        var steps = _state.History.Steps.Count;

        await MakeAll();

        Assert.Equal([_groupId], Top);
        Assert.Equal<Guid>([_groupId], _state.SelectedShapeIds);
        Assert.Null(_state.EnteredGroupId);
        Assert.Equal(steps + 1, _state.History.Steps.Count);
        Assert.Equal(HistoryStepType.MakeMask, _state.History.Steps[^1]);
    }

    [Fact]
    public async Task RemoveAsync_TwoContentShapes_KeepsTheirOrderAboveTheGroup()
    {
        _state.SetSelection(Ids(0, 1, 2));
        var extra = Box(30);
        _state.Edit(HistoryStepType.DrawRectangle, document => document.AddShape(document.Layers[0].Id, extra));
        _state.SetSelection([.. Ids(0, 1, 2), extra.Id]);
        await _editor.MakeAsync(MaskType.Clipping);

        _state.SetSelection(Ids(0, 1));
        await _editor.RemoveAsync();

        Assert.Equal([_groupId, .. Ids(0, 1)], Top);
    }

    [Fact]
    public async Task CanRemove_Mask_IsFalse()
    {
        await MakeAll();

        _state.SetSelection(Ids(2));

        Assert.False(_editor.CanRemove);
    }

    [Fact]
    public async Task Change_Settings_MakesOneStep()
    {
        await MakeAll();
        var steps = _state.History.Steps.Count;

        Assert.True(_editor.Change(settings => settings with { Invert = true }));

        Assert.True(_editor.Selected!.Mask!.Invert);
        Assert.Equal(steps + 1, _state.History.Steps.Count);
    }

    [Fact]
    public async Task ReleaseAsync_MaskGroup_SelectsAllShapes()
    {
        await MakeAll();

        await _editor.ReleaseAsync();

        Assert.Equal(Ids(0, 1, 2), Top);
        Assert.Equal<Guid>(Ids(0, 1, 2), _state.SelectedShapeIds);
    }
}
