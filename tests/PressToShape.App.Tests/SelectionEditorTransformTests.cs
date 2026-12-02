using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class SelectionEditorTransformTests
{
    private static RectangleShape Rect(double x, double y = 0, double w = 10, double h = 10, double rotation = 0) =>
        new() { X = x, Y = y, Width = w, Height = h, Rotation = rotation };

    private static (EditorState State, SelectionEditor Editor) Create(Shape[] shapes, AlignTarget target = AlignTarget.Selection, params Guid[] selected)
    {
        var document = Document.Create("Layer");
        var align = AlignPreferences.InMemory();
        align.Target = target;
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, shapes), align: align);
        state.SetSelection(selected);
        return (state, new SelectionEditor(state));
    }

    private static Shape Find(EditorState state, Guid id) => state.Document.FindShape(id)!.Shape;

    [Fact]
    public void RotateQuarter_Selection_IsOneStepAndKeepsTheSelection()
    {
        var a = Rect(0);
        var b = Rect(100);
        var (state, editor) = Create([a, b], selected: [a.Id, b.Id]);
        var steps = state.History.Steps.Count;

        editor.RotateQuarter(clockwise: true);

        Assert.Equal(steps + 1, state.History.Steps.Count);
        Assert.Equal(HistoryStepType.RotateQuarter, state.History.Steps[^1]);
        Assert.Equal(90, Find(state, a.Id).Rotation);
        Assert.Equal(90, Find(state, b.Id).Rotation);
        Assert.Equal(new[] { a.Id, b.Id }, state.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void RotateQuarter_Undo_RestoresTheDocument()
    {
        var a = Rect(0);
        var (state, editor) = Create([a], selected: a.Id);
        var before = state.Document;

        editor.RotateQuarter(clockwise: false);
        state.Undo();

        Assert.Same(before, state.Document);
    }

    [Fact]
    public void RotateQuarter_NothingSelected_AddsNoStep()
    {
        var (state, editor) = Create([Rect(0)]);
        var steps = state.History.Steps.Count;

        editor.RotateQuarter(clockwise: true);

        Assert.Equal(steps, state.History.Steps.Count);
        Assert.False(editor.CanTransform);
    }

    [Fact]
    public void RotateQuarter_Group_TurnsItsLeavesAroundTheGroupCenter()
    {
        var a = Rect(0, 0, 10, 10);
        var b = Rect(30, 0, 10, 10);
        var group = new GroupShape { Children = [a, b] };
        var (state, editor) = Create([group], selected: group.Id);

        editor.RotateQuarter(clockwise: true);

        // The group center is (20, 5): the left shape goes to the top, the right one to the bottom.
        Assert.Equal(20, Find(state, a.Id).CenterX, 9);
        Assert.Equal(-10, Find(state, a.Id).CenterY, 9);
        Assert.Equal(20, Find(state, b.Id).CenterX, 9);
        Assert.Equal(20, Find(state, b.Id).CenterY, 9);
        Assert.Equal(90, Find(state, a.Id).Rotation);
    }

    [Fact]
    public void Flip_Selection_IsOneStepWithItsName()
    {
        var a = Rect(0);
        var b = Rect(100);
        var (state, editor) = Create([a, b], selected: [a.Id, b.Id]);
        var steps = state.History.Steps.Count;

        editor.Flip(FlipAxis.Horizontal);

        Assert.Equal(steps + 1, state.History.Steps.Count);
        Assert.Equal(HistoryStepType.Flip, state.History.Steps[^1]);
        Assert.Equal(100, Find(state, a.Id).X, 9);
        Assert.Equal(0, Find(state, b.Id).X, 9);
    }

    [Fact]
    public void Flip_LiveShape_MirrorsItsChildren()
    {
        var a = Rect(0, 0, 40, 40);
        var b = Rect(30, 10, 40, 20) with { LiveOperation = PathOperationType.Difference };
        var live = new GroupShape { IsLive = true, Children = [a, b] };
        var other = Rect(200);
        var (state, editor) = Create([live, other], selected: [live.Id, other.Id]);

        editor.Flip(FlipAxis.Horizontal);

        // The frame spans 0 to 210, so a child at x 0 to 40 ends up at 170 to 210.
        Assert.Equal(170, Find(state, a.Id).X, 9);
        Assert.Equal(PathOperationType.Difference, Find(state, b.Id).LiveOperation);
        Assert.True(((GroupShape)Find(state, live.Id)).IsLive);
    }

    [Fact]
    public void AlignSelection_SelectionTarget_MovesToTheCommonEdge()
    {
        var a = Rect(10, 0);
        var b = Rect(100, 50);
        var (state, editor) = Create([a, b], selected: [a.Id, b.Id]);
        var steps = state.History.Steps.Count;

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(steps + 1, state.History.Steps.Count);
        Assert.Equal(HistoryStepType.AlignShapes, state.History.Steps[^1]);
        Assert.Equal(10, Find(state, b.Id).X);
        Assert.Equal(50, Find(state, b.Id).Y);
        Assert.Equal(10, Find(state, a.Id).X);
        Assert.Equal(new[] { a.Id, b.Id }, state.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void AlignSelection_ArtboardTarget_AlignsASingleShape()
    {
        var a = Rect(10, 20, 30, 40);
        var (state, editor) = Create([a], AlignTarget.Artboard, a.Id);
        var artboard = state.Document.ArtboardWidth;

        editor.AlignSelection(AlignType.Right);

        Assert.Equal(artboard - 30, Find(state, a.Id).X, 9);
        Assert.Equal(20, Find(state, a.Id).Y);
    }

    [Fact]
    public void AlignSelection_RotatedShape_UsesItsVisibleBounds()
    {
        var a = Rect(100, 100, 100, 20, rotation: 90);
        var (state, editor) = Create([a], AlignTarget.Artboard, a.Id);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(0, Find(state, a.Id).RotatedBounds.X, 9);
    }

    [Fact]
    public void AlignSelection_AlreadyAligned_AddsNoStep()
    {
        var a = Rect(10, 0);
        var b = Rect(10, 50);
        var (state, editor) = Create([a, b], selected: [a.Id, b.Id]);
        var steps = state.History.Steps.Count;

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(steps, state.History.Steps.Count);
    }

    [Fact]
    public void AlignSelection_Group_MovesItsLeavesTogether()
    {
        var a = Rect(0, 0, 10, 10);
        var b = Rect(30, 20, 10, 10);
        var group = new GroupShape { Children = [a, b] };
        var plain = Rect(200, 100);
        var (state, editor) = Create([group, plain], selected: [group.Id, plain.Id]);

        editor.AlignSelection(AlignType.Right);

        Assert.Equal(170, Find(state, a.Id).X, 9);
        Assert.Equal(200, Find(state, b.Id).X, 9);
        Assert.Equal(200, Find(state, plain.Id).X, 9);
    }

    [Fact]
    public void AlignSelection_LiveShape_MovesThroughItsChildren()
    {
        var a = Rect(0, 0, 40, 40);
        var b = Rect(10, 10, 40, 20) with { LiveOperation = PathOperationType.Difference };
        var live = new GroupShape { IsLive = true, Children = [a, b] };
        var plain = Rect(100, 100);
        var (state, editor) = Create([live, plain], selected: [live.Id, plain.Id]);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(0, Find(state, a.Id).X);
        Assert.Equal(10, Find(state, b.Id).X);
        Assert.Equal(0, Find(state, plain.Id).X);
    }

    [Fact]
    public void AlignSelection_GroupAndItsMemberSelected_CountsAsOneObject()
    {
        var a = Rect(0);
        var b = Rect(30);
        var group = new GroupShape { Children = [a, b] };
        var (state, editor) = Create([group], selected: [group.Id, a.Id]);

        Assert.False(editor.CanAlign);
        editor.AlignSelection(AlignType.Left);

        Assert.Equal(0, Find(state, a.Id).X);
    }

    [Fact]
    public void AlignSelection_LockedShape_IsNeverTouched()
    {
        var a = Rect(10, 0);
        var b = Rect(100, 50);
        var locked = Rect(300, 80) with { IsLocked = true };
        var (state, editor) = Create([a, b, locked], selected: [a.Id, b.Id, locked.Id]);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(300, Find(state, locked.Id).X);
        Assert.Equal(10, Find(state, b.Id).X);
    }

    [Fact]
    public void AlignSelection_Undo_RestoresTheDocument()
    {
        var a = Rect(10, 0);
        var b = Rect(100, 50);
        var (state, editor) = Create([a, b], selected: [a.Id, b.Id]);
        var before = state.Document;

        editor.AlignSelection(AlignType.Top);
        state.Undo();

        Assert.Same(before, state.Document);
    }

    [Fact]
    public void DistributeSelection_ThreeShapes_SpacesThemEvenly()
    {
        var a = Rect(0);
        var b = Rect(15);
        var c = Rect(100);
        var (state, editor) = Create([a, b, c], selected: [a.Id, b.Id, c.Id]);
        var steps = state.History.Steps.Count;

        editor.DistributeSelection(DistributeAxis.Horizontal);

        Assert.Equal(steps + 1, state.History.Steps.Count);
        Assert.Equal(HistoryStepType.DistributeShapes, state.History.Steps[^1]);
        Assert.Equal(0, Find(state, a.Id).X, 9);
        Assert.Equal(50, Find(state, b.Id).X, 9);
        Assert.Equal(100, Find(state, c.Id).X, 9);
    }

    [Fact]
    public void DistributeSelection_AlreadyEven_AddsNoStep()
    {
        var a = Rect(0);
        var b = Rect(50);
        var c = Rect(100);
        var (state, editor) = Create([a, b, c], selected: [a.Id, b.Id, c.Id]);
        var steps = state.History.Steps.Count;

        editor.DistributeSelection(DistributeAxis.Horizontal);

        Assert.Equal(steps, state.History.Steps.Count);
    }

    [Theory]
    [InlineData(0, false, false)]
    [InlineData(1, false, false)]
    [InlineData(2, true, false)]
    [InlineData(3, true, true)]
    public void CanAlignAndCanDistribute_SelectionTarget_FollowTheNumberOfObjects(int count, bool canAlign, bool canDistribute)
    {
        var shapes = Enumerable.Range(0, 3).Select(i => (Shape)Rect(i * 50)).ToArray();
        var (_, editor) = Create(shapes, AlignTarget.Selection, shapes.Take(count).Select(s => s.Id).ToArray());

        Assert.Equal(canAlign, editor.CanAlign);
        Assert.Equal(canDistribute, editor.CanDistribute);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void CanAlign_ArtboardTarget_NeedsOneObject(int count, bool canAlign)
    {
        var shapes = Enumerable.Range(0, 3).Select(i => (Shape)Rect(i * 50)).ToArray();
        var (_, editor) = Create(shapes, AlignTarget.Artboard, shapes.Take(count).Select(s => s.Id).ToArray());

        Assert.Equal(canAlign, editor.CanAlign);
    }

    [Fact]
    public void CanAlign_TargetChanged_FollowsTheNewTarget()
    {
        var a = Rect(0);
        var (state, editor) = Create([a], selected: a.Id);

        Assert.False(editor.CanAlign);
        state.Align.Target = AlignTarget.Artboard;

        Assert.True(editor.CanAlign);
    }

    [Fact]
    public void CanDistribute_ArtboardTargetWithTwoShapes_IsFalse()
    {
        var a = Rect(0);
        var b = Rect(50);
        var (_, editor) = Create([a, b], AlignTarget.Artboard, a.Id, b.Id);

        Assert.False(editor.CanDistribute);
    }

    [Fact]
    public void AlignSelection_FirstSelected_KeepsTheFirstClickedObjectInPlace()
    {
        var low = Rect(0);
        var high = Rect(100);
        var (state, editor) = Create([low, high], AlignTarget.FirstSelected, high.Id, low.Id);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(100, Find(state, low.Id).Bounds.X);
        Assert.Equal(100, Find(state, high.Id).Bounds.X);
    }

    [Fact]
    public void AlignSelection_LastSelected_KeepsTheLastClickedObjectInPlace()
    {
        var low = Rect(0);
        var high = Rect(100);
        var (state, editor) = Create([low, high], AlignTarget.LastSelected, high.Id, low.Id);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(0, Find(state, low.Id).Bounds.X);
        Assert.Equal(0, Find(state, high.Id).Bounds.X);
    }

    [Fact]
    public void AlignSelection_LastSelected_FollowsAToggledSelection()
    {
        var a = Rect(0);
        var b = Rect(100);
        var c = Rect(200);
        var (state, editor) = Create([a, b, c], AlignTarget.LastSelected, a.Id, b.Id);
        state.ToggleSelected(c.Id);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(200, Find(state, a.Id).Bounds.X);
        Assert.Equal(200, Find(state, b.Id).Bounds.X);
    }

    [Fact]
    public void AlignSelection_Largest_AlignsToTheLargestObject()
    {
        var small = Rect(0, w: 10, h: 10);
        var large = Rect(100, w: 50, h: 50);
        var (state, editor) = Create([small, large], AlignTarget.Largest, small.Id, large.Id);

        editor.AlignSelection(AlignType.Right);

        Assert.Equal(140, Find(state, small.Id).Bounds.X);
        Assert.Equal(100, Find(state, large.Id).Bounds.X);
    }

    [Fact]
    public void AlignSelection_Smallest_AlignsToTheSmallestObject()
    {
        var small = Rect(0, w: 10, h: 10);
        var large = Rect(100, w: 50, h: 50);
        var (state, editor) = Create([small, large], AlignTarget.Smallest, small.Id, large.Id);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(0, Find(state, small.Id).Bounds.X);
        Assert.Equal(0, Find(state, large.Id).Bounds.X);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AlignSelection_EqualAreas_TheLowestInTheStackIsTheKeyObject(bool largest)
    {
        var low = Rect(0);
        var high = Rect(100);
        var (state, editor) = Create([low, high], largest ? AlignTarget.Largest : AlignTarget.Smallest, high.Id, low.Id);

        editor.AlignSelection(AlignType.Left);

        Assert.Equal(0, Find(state, low.Id).Bounds.X);
        Assert.Equal(0, Find(state, high.Id).Bounds.X);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(0)]
    public void CanAlign_KeyObjectTargetsAndSelection_NeedTwoObjects(int value)
    {
        var target = (AlignTarget)value;
        var a = Rect(0);
        var b = Rect(100);
        var (_, one) = Create([a, b], target, a.Id);
        var (_, two) = Create([a, b], target, a.Id, b.Id);

        Assert.False(one.CanAlign);
        Assert.True(two.CanAlign);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void DistributeSelection_KeyObjectTarget_IsIgnored(int value)
    {
        var target = (AlignTarget)value;
        var a = Rect(0);
        var b = Rect(20);
        var c = Rect(100);
        var (state, editor) = Create([a, b, c], target, a.Id, b.Id, c.Id);

        editor.DistributeSelection(DistributeAxis.Horizontal);

        Assert.Equal(50, Find(state, b.Id).Bounds.X);
    }
}
