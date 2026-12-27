using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class NodePickOrderTests
{
    private static readonly Guid Shape = Guid.NewGuid();

    private static NodeRef Node(int index) => new(Shape, index);

    private static EditorState State() => new(Document.Create("x"));

    private static int[] Ranks(EditorState state, params int[] indices) => [.. indices.Select(i => state.NodePicks[Node(i)])];

    [Fact]
    public void ToggleNode_OneAfterTheOther_RanksRise()
    {
        var state = State();
        state.SetNodeSelection([Node(2)]);

        state.ToggleNode(Node(0));
        state.ToggleNode(Node(1));

        Assert.Equal([0, 1, 2], Ranks(state, 2, 0, 1));
    }

    [Fact]
    public void ToggleNode_RemovedAndAddedAgain_IsPickedLast()
    {
        var state = State();
        state.SetNodeSelection([Node(0)]);
        state.ToggleNode(Node(1));

        state.ToggleNode(Node(0));
        state.ToggleNode(Node(0));

        Assert.Equal([1, 2], Ranks(state, 1, 0));
    }

    [Fact]
    public void AddToNodeSelection_AfterAPick_SharesOneLaterRank()
    {
        var state = State();
        state.SetNodeSelection([Node(3)]);

        state.AddToNodeSelection([Node(3), Node(1), Node(2)]);

        Assert.Equal([0, 1, 1], Ranks(state, 3, 1, 2));
        Assert.Equal(3, state.SelectedNodes.Count);
    }

    [Fact]
    public void SetNodeSelection_TheSameNodesTogether_ForgetsTheOrder()
    {
        var state = State();
        state.SetNodeSelection([Node(0)]);
        state.ToggleNode(Node(1));

        state.SetNodeSelection([Node(0), Node(1)]);

        Assert.Equal([0, 0], Ranks(state, 0, 1));
    }
}
