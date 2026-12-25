using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LiveShapeEditorTests
{
    private sealed class Fixture
    {
        private int _next;

        public Fixture(params Shape[] shapes)
        {
            var document = Document.Create("x");
            State = new EditorState(document.AddShapes(document.Layers[0].Id, shapes));
            Messages = new FakeMessageDialogs();
            Editor = new LiveShapeEditor(State, Messages, FakeLocalizer.Create(), () => new Guid(++_next, 0, 0, new byte[8]));
        }

        public EditorState State { get; }

        public FakeMessageDialogs Messages { get; }

        public LiveShapeEditor Editor { get; }

        public IReadOnlyList<Shape> Shapes => State.Document.Layers[0].Shapes;

        public void Select(params Shape[] shapes) => State.SetSelection(shapes.Select(shape => shape.Id));

        public GroupShape Live => Shapes.OfType<GroupShape>().Single(group => group.IsLive);
    }

    private static RectangleShape Rect(double x, double y, double size = 10) => new() { X = x, Y = y, Width = size, Height = size };

    private static GroupShape Live(params Shape[] children) => new() { IsLive = true, Children = [.. children] };

    private static async Task<Fixture> Made()
    {
        var bottom = Rect(0, 0, 100);
        var cutter = Rect(30, 30, 40);
        var fixture = new Fixture(bottom, cutter);
        fixture.Select(bottom, cutter);
        await fixture.Editor.MakeAsync(PathOperationType.Difference);
        return fixture;
    }

    [Fact]
    public void CanMake_TwoRectangles_True()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var fixture = new Fixture(a, b);
        fixture.Select(a, b);

        Assert.True(fixture.Editor.CanMake);
        Assert.False(fixture.Editor.CanAdd);
        Assert.False(fixture.Editor.CanRemove);
        Assert.False(fixture.Editor.CanExpand);
        Assert.False(fixture.Editor.CanRelease);
    }

    [Fact]
    public void CanMake_OneShapeNothingOrAGroup_False()
    {
        var a = Rect(0, 0);
        var group = new GroupShape { Children = [Rect(5, 5), Rect(9, 9)] };
        var fixture = new Fixture(a, group);

        Assert.False(fixture.Editor.CanMake);
        fixture.Select(a);
        Assert.False(fixture.Editor.CanMake);
        fixture.Select(a, group);
        Assert.False(fixture.Editor.CanMake);
    }

    [Fact]
    public void CanMake_ADragIsInProgress_False()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var fixture = new Fixture(a, b);
        fixture.Select(a, b);

        fixture.State.IsDragInProgress = true;

        Assert.False(fixture.Editor.CanMake);
    }

    [Fact]
    public async Task Make_TwoShapes_IsOneStepAndSelectsTheLiveShape()
    {
        var fixture = await Made();

        var live = fixture.Live;
        Assert.Single(fixture.Shapes);
        Assert.Equal([live.Id], fixture.State.SelectedShapeIds.ToArray());
        Assert.Equal(PathOperationType.Difference, live.Children[1].LiveOperation);
        Assert.Equal([HistoryStepType.MakeLiveShape], fixture.State.History.Steps);
    }

    [Fact]
    public async Task Make_Undo_RestoresTheObjectsTheirOrderAndTheSelection()
    {
        var bottom = Rect(0, 0, 100);
        var cutter = Rect(30, 30, 40);
        var fixture = new Fixture(bottom, cutter);
        fixture.Select(bottom, cutter);
        await fixture.Editor.MakeAsync(PathOperationType.Union);

        fixture.State.Undo();

        Assert.Equal([bottom.Id, cutter.Id], fixture.Shapes.Select(shape => shape.Id));
        Assert.Equal([bottom.Id, cutter.Id], fixture.State.SelectedShapeIds.ToArray());
    }

    [Fact]
    public async Task Release_Undo_RestoresTheLiveShapeAndItsSelection()
    {
        var fixture = await Made();
        var live = fixture.Live;
        await fixture.Editor.ReleaseAsync();

        fixture.State.Undo();

        Assert.Equal(live.Id, Assert.Single(fixture.Shapes).Id);
        Assert.Equal([live.Id], fixture.State.SelectedShapeIds.ToArray());
    }

    [Fact]
    public async Task Release_SelectedLiveShape_GivesTheChildrenAsSelection()
    {
        var fixture = await Made();
        var children = fixture.Live.Children.Select(child => child.Id).ToArray();

        await fixture.Editor.ReleaseAsync();

        Assert.Equal(children, fixture.Shapes.Select(shape => shape.Id));
        Assert.Equal(children, fixture.State.SelectedShapeIds.ToArray());
        Assert.Equal(HistoryStepType.ReleaseLiveShape, fixture.State.History.Steps[^1]);
    }

    [Fact]
    public async Task Expand_SelectedLiveShape_BecomesAPathAndStaysSelected()
    {
        var fixture = await Made();
        var id = fixture.Live.Id;

        await fixture.Editor.ExpandAsync();

        var path = Assert.IsType<PathShape>(Assert.Single(fixture.Shapes));
        Assert.Equal(id, path.Id);
        Assert.Equal(2, path.SubPaths.Length);
        Assert.Equal([id], fixture.State.SelectedShapeIds.ToArray());
        Assert.Equal(HistoryStepType.ExpandLiveShape, fixture.State.History.Steps[^1]);
    }

    [Fact]
    public async Task Expand_EmptyResult_ChangesNothingAndShowsAMessage()
    {
        var live = Live(Rect(30, 30, 40), new RectangleShape { X = 0, Y = 0, Width = 100, Height = 100, LiveOperation = PathOperationType.Difference });
        var fixture = new Fixture(live);
        fixture.Select(live);
        var document = fixture.State.Document;

        await fixture.Editor.ExpandAsync();

        Assert.Same(document, fixture.State.Document);
        Assert.Single(fixture.Messages.Errors);
    }

    [Fact]
    public async Task Add_LiveShapeAndAShape_AddsItAsTopChildAndSelectsTheLiveShape()
    {
        var fixture = await Made();
        var live = fixture.Live;
        var extra = Rect(200, 0, 20);
        fixture.State.Document = fixture.State.Document.AddShape(fixture.State.ActiveLayerId, extra);
        fixture.State.SetSelection([live.Id, extra.Id]);
        Assert.True(fixture.Editor.CanAdd);

        await fixture.Editor.AddAsync(PathOperationType.Intersection);

        var after = fixture.Live;
        Assert.Equal(3, after.Children.Length);
        Assert.Equal(extra.Id, after.Children[2].Id);
        Assert.Equal(PathOperationType.Intersection, after.Children[2].LiveOperation);
        Assert.Equal([live.Id], fixture.State.SelectedShapeIds.ToArray());
        Assert.Equal(HistoryStepType.AddToLiveShape, fixture.State.History.Steps[^1]);
    }

    [Fact]
    public async Task CanAdd_TwoLiveShapesSelected_False()
    {
        var one = Live(Rect(0, 0, 50), Rect(10, 10));
        var two = Live(Rect(100, 0, 50), Rect(110, 10));
        var fixture = new Fixture(one, two);
        fixture.Select(one, two);

        Assert.False(fixture.Editor.CanAdd);
        await fixture.Editor.AddAsync(PathOperationType.Union);
        Assert.Empty(fixture.State.History.Steps);
    }

    [Fact]
    public async Task Remove_SelectedChild_MovesItAboveTheLiveShapeAndKeepsItSelected()
    {
        var fixture = await Made();
        var live = fixture.Live;
        var cutter = live.Children[1];
        fixture.State.EnterGroup(live.Id);
        fixture.State.SetSelection([cutter.Id]);
        Assert.True(fixture.Editor.CanRemove);

        await fixture.Editor.RemoveAsync();

        Assert.Equal([live.Id, cutter.Id], fixture.Shapes.Select(shape => shape.Id));
        Assert.Equal(PathOperationType.Union, fixture.Shapes[1].LiveOperation);
        Assert.Equal([cutter.Id], fixture.State.SelectedShapeIds.ToArray());
        Assert.Null(fixture.State.EnteredGroupId);
        Assert.Equal(HistoryStepType.RemoveFromLiveShape, fixture.State.History.Steps[^1]);
    }

    [Fact]
    public async Task Remove_Undo_PutsTheChildBack()
    {
        var fixture = await Made();
        var live = fixture.Live;
        fixture.State.EnterGroup(live.Id);
        fixture.State.SetSelection([live.Children[1].Id]);
        await fixture.Editor.RemoveAsync();

        fixture.State.Undo();

        Assert.Equal(2, fixture.Live.Children.Length);
        Assert.Single(fixture.Shapes);
    }

    [Fact]
    public async Task CanRemove_ALiveShapeOrAPlainShape_False()
    {
        var fixture = await Made();
        fixture.State.SetSelection([fixture.Live.Id]);

        Assert.False(fixture.Editor.CanRemove);
        await fixture.Editor.RemoveAsync();
        Assert.Single(fixture.State.History.Steps);
    }

    [Fact]
    public async Task SetOperation_SelectedChild_ChangesItAsOneStepAndKeepsTheSelection()
    {
        var fixture = await Made();
        var live = fixture.Live;
        fixture.State.EnterGroup(live.Id);
        fixture.State.SetSelection([live.Children[1].Id]);
        Assert.True(fixture.Editor.CanSetOperation);

        await fixture.Editor.SetOperationAsync(PathOperationType.Exclusion);

        Assert.Equal(PathOperationType.Exclusion, fixture.Live.Children[1].LiveOperation);
        Assert.Equal([live.Children[1].Id], fixture.State.SelectedShapeIds.ToArray());
        Assert.Equal(HistoryStepType.ChangeLiveOperation, fixture.State.History.Steps[^1]);
        Assert.Equal(live.Id, fixture.State.EnteredGroupId);
    }

    [Fact]
    public async Task SetOperation_SameOperation_RecordsNoStep()
    {
        var fixture = await Made();
        var live = fixture.Live;
        fixture.State.EnterGroup(live.Id);
        fixture.State.SetSelection([live.Children[1].Id]);

        await fixture.Editor.SetOperationAsync(PathOperationType.Difference);

        Assert.Single(fixture.State.History.Steps);
    }

    [Fact]
    public async Task CanSetOperation_LiveShapeItselfSelected_False()
    {
        var fixture = await Made();
        fixture.State.SetSelection([fixture.Live.Id]);

        Assert.False(fixture.Editor.CanSetOperation);
        Assert.True(fixture.Editor.CanExpand);
        Assert.True(fixture.Editor.CanRelease);
    }

    [Fact]
    public async Task Commands_LockedLiveShape_CannotRun()
    {
        var fixture = await Made();
        var locked = fixture.Live with { IsLocked = true };
        fixture.State.Document = fixture.State.Document.UpdateShapes(new Dictionary<Guid, Shape> { [locked.Id] = locked });
        fixture.State.SetSelection([locked.Id]);

        Assert.False(fixture.Editor.CanExpand);
        Assert.False(fixture.Editor.CanRelease);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        var state = new EditorState();

        Assert.Throws<ArgumentNullException>(() => new LiveShapeEditor(null!, new FakeMessageDialogs(), FakeLocalizer.Create()));
        Assert.Throws<ArgumentNullException>(() => new LiveShapeEditor(state, null!, FakeLocalizer.Create()));
        Assert.Throws<ArgumentNullException>(() => new LiveShapeEditor(state, new FakeMessageDialogs(), null!));
    }

    [Fact]
    public async Task RemoveAsync_ChildOfALiveShapeInsideAGroup_EntersThatGroup()
    {
        var source = new RectangleShape { Width = 20, Height = 10 };
        var container = new GroupShape { Children = [new RectangleShape { Width = 5, Height = 5 }, source], IsLive = true };
        var outer = new GroupShape { Children = [container, new EllipseShape { X = 40, Width = 10, Height = 10 }] };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [outer]));
        var editor = new LiveShapeEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        Assert.True(state.EnterGroup(outer.Id));
        Assert.True(state.EnterGroup(container.Id));
        state.SetSelection([source.Id]);

        await editor.RemoveAsync();

        Assert.Equal(outer.Id, state.EnteredGroupId);
        Assert.Equal(source.Id, state.SelectedShapeId);
    }
}
