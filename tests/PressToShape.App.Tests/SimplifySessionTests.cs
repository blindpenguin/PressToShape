using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class SimplifySessionTests
{
    // A straight line with many nodes on it: all but the ends can go.
    private static PathShape Line(int nodes = 20) => PathShape.Create([.. Enumerable.Range(0, nodes).Select(i => new DocumentNode(i * 10, 0))]);

    private static (EditorState State, PathShape Path) Selected(PathShape path)
    {
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [path]));
        state.SetSelection([path.Id]);
        return (state, path);
    }

    private static int Nodes(Document document) => ((PathShape)document.Layers[0].Shapes[0]).NodeCount;

    [Fact]
    public async Task Start_ShowsTheResultWithoutChangingTheDocument()
    {
        var (state, _) = Selected(Line());
        var document = state.Document;
        var session = new SimplifySession(state);

        await session.StartAsync();

        Assert.True(session.IsOpen);
        Assert.Equal((20, 2), (session.NodesBefore, session.NodesAfter));
        Assert.Equal(2, Nodes(state.PreviewDocument!));
        Assert.Same(document, state.Document);
    }

    [Fact]
    public async Task Apply_RecordsOneStepAndCloses()
    {
        var (state, _) = Selected(Line());
        var session = new SimplifySession(state);
        var steps = state.History.Steps.Count;
        await session.StartAsync();

        await session.ApplyAsync();

        Assert.False(session.IsOpen);
        Assert.Null(state.PreviewDocument);
        Assert.Equal(2, Nodes(state.Document));
        Assert.Equal(steps + 1, state.History.Steps.Count);
    }

    [Fact]
    public async Task Apply_NothingRemoved_RecordsNoStep()
    {
        var (state, _) = Selected(Line(2));
        var session = new SimplifySession(state);
        var steps = state.History.Steps.Count;
        await session.StartAsync();

        await session.ApplyAsync();

        Assert.False(session.IsOpen);
        Assert.Equal(steps, state.History.Steps.Count);
    }

    [Theory]
    [InlineData("close")]
    [InlineData("selection")]
    [InlineData("tool")]
    [InlineData("document")]
    public async Task CancelOrAChange_ClosesWithoutSimplifying(string change)
    {
        var (state, path) = Selected(Line());
        var session = new SimplifySession(state);
        await session.StartAsync();

        switch (change)
        {
            case "selection":
                state.SetSelection([]);
                break;
            case "tool":
                state.ActiveTool = Tool.Pen;
                break;
            case "document":
                state.Edit(HistoryStepType.ChangePosition, document => document.UpdateShapes(new Dictionary<Guid, Shape> { [path.Id] = path with { X = 5 } }));
                break;
            default:
                session.Close();
                break;
        }

        Assert.False(session.IsOpen);
        Assert.Null(state.PreviewDocument);
        Assert.Equal(20, Nodes(state.Document));
    }

    [Fact]
    public async Task SetStrength_LargePaths_OnlyTheLatestResultCounts()
    {
        var (state, _) = Selected(Line(3000));
        var held = new List<(Func<Dictionary<Guid, Shape>> Work, TaskCompletionSource<Dictionary<Guid, Shape>> Done)>();
        var session = new SimplifySession(state, work =>
        {
            var done = new TaskCompletionSource<Dictionary<Guid, Shape>>();
            held.Add((work, done));
            return done.Task;
        });

        var first = session.StartAsync();
        var second = session.SetStrengthAsync(1);
        held[1].Done.SetResult(held[1].Work());
        await second;
        held[0].Done.SetResult([]);
        await first;

        Assert.Equal(2, session.NodesAfter);
        Assert.NotNull(state.PreviewDocument);
    }

    [Fact]
    public void CanStart_NoPathSelected_IsFalse() =>
        Assert.False(new SimplifySession(new EditorState(Document.Create("x"))).CanStart);
}
