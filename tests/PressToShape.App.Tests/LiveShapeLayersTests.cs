using System;
using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LiveShapeLayersTests
{
    private static RectangleShape Square(string name, double x, PathOperationType operation = PathOperationType.Union) =>
        new() { Name = name, X = x, Y = x, Width = 50, Height = 50, LiveOperation = operation };

    private sealed record Fixture(EditorState State, ObjectEditor Editor, LayersViewModel List, GroupShape Live, RectangleShape Plain);

    private static Fixture Create(string liveName = "")
    {
        var live = new GroupShape { Name = liveName, IsLive = true, Children = [Square("base", 0), Square("cutter", 20, PathOperationType.Difference)] };
        var plain = Square("plain", 200);
        var document = Document.Create("Layer");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [live, plain]));
        var editor = new ObjectEditor(state);
        return new Fixture(state, editor, new LayersViewModel(state, editor, FakeLocalizer.Create()), live, plain);
    }

    private static ObjectRowViewModel Row(Fixture f, Guid id) => f.List.Rows.Single(r => r.Id == id);

    [Fact]
    public void Row_LiveShapeWithoutName_IsCalledLiveShapeAndHasItsOwnType()
    {
        var f = Create();

        var row = Row(f, f.Live.Id);

        Assert.Equal("Live shape 1", row.Name);
        Assert.True(row.IsLiveShape);
        Assert.False(row.IsGroup);
        Assert.True(row.HasChildren);
    }

    [Fact]
    public void Row_LiveShapeWithAName_KeepsIt()
    {
        var f = Create("Gear");

        Assert.Equal("Gear", Row(f, f.Live.Id).Name);
    }

    [Fact]
    public void Rows_LiveShapeOpened_ListsItsChildrenBelowIt()
    {
        var f = Create();
        f.List.SetExpanded(Row(f, f.Live.Id), true);

        Assert.Equal(["Layer", "plain", "Live shape 1", "cutter", "base"], f.List.Rows.Select(r => r.Name));
    }

    [Fact]
    public void CanReorder_PlainShapeOntoAChildOfALiveShape_IsRefused()
    {
        var f = Create();
        f.List.SetExpanded(Row(f, f.Live.Id), true);

        Assert.False(f.List.CanReorder(Row(f, f.Plain.Id), Row(f, f.Live.Children[0].Id)));
        Assert.False(f.List.CanReorder(Row(f, f.Live.Children[0].Id), Row(f, f.Plain.Id)));
    }

    [Fact]
    public void Reorder_ChildrenOfALiveShape_ChangesTheirOrder()
    {
        var f = Create();
        f.List.SetExpanded(Row(f, f.Live.Id), true);
        var (bottom, cutter) = (f.Live.Children[0], f.Live.Children[1]);

        f.List.Reorder(Row(f, bottom.Id), Row(f, cutter.Id));

        var live = (GroupShape)f.State.Document.Layers[0].Shapes[0];
        Assert.Equal([cutter.Id, bottom.Id], live.Children.Select(c => c.Id));
    }

    [Fact]
    public void CanUngroup_LiveShape_IsFalse()
    {
        var f = Create();
        f.State.SetSelection([f.Live.Id]);

        Assert.False(f.Editor.CanUngroup);
    }

    [Fact]
    public void Ungroup_LiveShapeAndAGroupSelected_OnlyTheGroupIsUngrouped()
    {
        var group = new GroupShape { Children = [Square("a", 300), Square("b", 340)] };
        var live = new GroupShape { IsLive = true, Children = [Square("base", 0), Square("cutter", 20, PathOperationType.Difference)] };
        var document = Document.Create("Layer");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [live, group]));
        var editor = new ObjectEditor(state);
        state.SetSelection([live.Id, group.Id]);

        Assert.True(editor.CanUngroup);
        editor.Ungroup();

        var shapes = state.Document.Layers[0].Shapes;
        Assert.Equal(3, shapes.Length);
        Assert.Equal(live.Id, shapes[0].Id);
        Assert.True(((GroupShape)shapes[0]).IsLive);
        Assert.Equal([live.Id, group.Children[0].Id, group.Children[1].Id], state.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void CanGroup_ChildrenOfALiveShape_IsFalse()
    {
        var f = Create();
        f.State.EnterGroup(f.Live.Id);
        f.State.SetSelection(f.Live.Children.Select(c => c.Id));

        Assert.False(f.Editor.CanGroup);
    }

    [Fact]
    public void CanGroup_LiveShapeAndAPlainShape_IsTrueAndTheLiveShapeBecomesAMember()
    {
        var f = Create();
        f.State.SetSelection([f.Live.Id, f.Plain.Id]);

        Assert.True(f.Editor.CanGroup);
        f.Editor.Group();

        var group = Assert.IsType<GroupShape>(Assert.Single(f.State.Document.Layers[0].Shapes));
        Assert.False(group.IsLive);
        Assert.True(((GroupShape)group.Children[0]).IsLive);
    }

    [Fact]
    public void MoveSelectionToAnotherLayer_ChildOfALiveShape_LeavesItAndTheLiveShapeKeepsTheRest()
    {
        var f = Create();
        var other = Guid.NewGuid();
        f.State.Document = f.State.Document.AddLayer(new Layer { Id = other, Name = "Other" });
        f.State.SetSelection([f.Live.Children[1].Id]);

        f.State.Document = f.State.Document.MoveShapesToLayer(new System.Collections.Generic.HashSet<Guid> { f.Live.Children[1].Id }, other);

        var live = (GroupShape)f.State.Document.Layers[0].Shapes[0];
        Assert.Single(live.Children);
        Assert.Equal(f.Live.Children[1].Id, f.State.Document.Layers[1].Shapes.Single().Id);
    }

    [Fact]
    public void Duplicate_ChildOfALiveShape_AddsTheCopyToTheLiveShape()
    {
        var f = Create();
        f.State.EnterGroup(f.Live.Id);
        f.State.SetSelection([f.Live.Children[1].Id]);
        var editor = new SelectionEditor(f.State);

        editor.Duplicate();

        var live = (GroupShape)f.State.Document.Layers[0].Shapes[0];
        Assert.Equal(3, live.Children.Length);
        Assert.Equal(PathOperationType.Difference, live.Children[2].LiveOperation);
    }

    [Fact]
    public void Duplicate_ChildOfAFullLiveShape_ChangesNothing()
    {
        var children = Enumerable.Range(0, GroupShape.MaxLiveChildren).Select(i => (Shape)Square("c" + i, i)).ToArray();
        var live = new GroupShape { IsLive = true, Children = [.. children] };
        var document = Document.Create("Layer");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [live]));
        state.EnterGroup(live.Id);
        state.SetSelection([children[5].Id]);
        var before = state.Document;

        new SelectionEditor(state).Duplicate();

        Assert.Same(before, state.Document);
    }

    [Fact]
    public void Paste_WithALiveShapeEntered_GoesToTheActiveLayerNotIntoTheLiveShape()
    {
        var f = Create();
        var editor = new SelectionEditor(f.State);
        f.State.SetSelection([f.Plain.Id]);
        editor.Copy();
        f.State.EnterGroup(f.Live.Id);

        editor.Paste(inPlace: false);

        var layer = f.State.Document.Layers[0].Shapes;
        Assert.Equal(3, layer.Length);
        Assert.Equal(2, ((GroupShape)layer[0]).Children.Length);
    }
}
