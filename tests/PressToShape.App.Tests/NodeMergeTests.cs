using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class NodeMergeTests
{
    private static PathShape Line(params double[] xs) => PathShape.Create([.. xs.Select(x => new DocumentNode(x, 0))]);

    private static (EditorState State, NodeEditor Editor) Create(params Shape[] shapes)
    {
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, shapes)) { ActiveTool = Tool.Node };
        foreach (var shape in shapes)
        {
            state.ToggleSelected(shape.Id);
        }

        return (state, new NodeEditor(state));
    }

    [Fact]
    public void Merge_Neighbors_IsOneStepAndSelectsTheMergedNode()
    {
        var path = Line(0, 10, 20);
        var (state, editor) = Create(path);
        state.SetNodeSelection([new(path.Id, 1), new(path.Id, 2)]);
        var steps = state.History.Steps.Count;

        editor.Merge(MergeTargetType.Middle);

        Assert.Equal(2, ((PathShape)state.Document.FindShape(path.Id)!.Shape).NodeCount);
        Assert.Equal([new NodeRef(path.Id, 1)], state.SelectedNodes);
        Assert.Equal(steps + 1, state.History.Steps.Count);
        Assert.Equal(HistoryStepType.MergeNodes, state.History.Steps[^1]);
    }

    [Fact]
    public void Merge_EndsOfTwoObjects_TheUpperOneTakesUpTheLower()
    {
        var (lower, upper) = (Line(0, 10), Line(20, 30));
        var (state, editor) = Create(lower, upper);
        state.SetNodeSelection([new(lower.Id, 1), new(upper.Id, 0)]);

        editor.Merge(MergeTargetType.First);

        Assert.Null(state.Document.FindShape(lower.Id));
        var joined = (PathShape)state.Document.FindShape(upper.Id)!.Shape;
        Assert.Equal(3, joined.NodeCount);
        // Picked together: the upper object's end is first.
        Assert.Equal(20, joined.ToDocumentNodes()[1].X, 6);
    }

    [Fact]
    public void CanMerge_EndsInTwoLayers_IsFalse()
    {
        var (first, second) = (Line(0, 10), Line(20, 30));
        var (state, editor) = Create(first);
        var other = new Layer { Name = "other" };
        state.Edit(HistoryStepType.AddLayer, d => d.AddLayer(other).AddShapes(other.Id, [second]));
        state.SelectOnly(first.Id);
        state.ToggleSelected(second.Id);
        state.SetNodeSelection([new(first.Id, 1), new(second.Id, 0)]);

        Assert.False(editor.CanMerge);
    }

    [Fact]
    public void CanMerge_LockedObject_IsFalse()
    {
        var path = Line(0, 10, 20) with { IsLocked = true };
        var (state, editor) = Create(path);
        state.SetNodeSelection([new(path.Id, 1), new(path.Id, 2)]);

        Assert.False(editor.CanMerge);
    }

    [Fact]
    public void Merge_Rectangle_BecomesAPathInTheSameStep()
    {
        var rectangle = new RectangleShape { Width = 100, Height = 50 };
        var (state, editor) = Create(rectangle);
        state.SetNodeSelection([new(rectangle.Id, 0), new(rectangle.Id, 1)]);

        editor.Merge(MergeTargetType.Middle);

        Assert.Equal(3, Assert.IsType<PathShape>(state.Document.FindShape(rectangle.Id)!.Shape).NodeCount);
    }
}
