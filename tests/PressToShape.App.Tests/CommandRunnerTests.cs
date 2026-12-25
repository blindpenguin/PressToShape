using System;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CommandRunnerTests
{
    private static readonly RectangleShape Square = new() { Width = 10, Height = 10 };

    private readonly EditorState _state = new(Document.Create("x"));
    private readonly FakeMessageDialogs _messages = new();

    private CommandRunner Runner(Func<Func<PathOperationResult>, Task<PathOperationResult>>? background = null) =>
        new(_state, _messages, FakeLocalizer.Create(), background);

    private PathOperationResult AddSquare() =>
        PathOperationResult.Success(_state.Document.AddShapes(_state.Document.Layers[0].Id, [Square]), [Square.Id]);

    [Fact]
    public async Task RunAsync_Success_IsOneStepBetweenTheHooksAndSelectsTheShapes()
    {
        var order = "";

        await Runner().ApplyAsync(
            AddSquare(),
            HistoryStepType.Combine,
            beforeEdit: () => order += _state.Document.Layers[0].Shapes.Length,
            afterEdit: () => order += _state.SelectedShapeId == Square.Id ? "s" : "-");

        Assert.Equal("0s", order);
        Assert.Equal(HistoryStepType.Combine, _state.History.Steps[^1]);
    }

    [Theory]
    [InlineData(PathOperationFailure.Empty, "The operation left nothing, so nothing was changed.")]
    [InlineData(PathOperationFailure.Invalid, "The operation could not be done.")]
    public async Task RunAsync_Failure_ExplainsItAndChangesNothing(PathOperationFailure failure, string message)
    {
        var start = _state.Document;
        var hooks = 0;

        await Runner().RunAsync(start, () => PathOperationResult.Fail(failure), HistoryStepType.Combine, beforeEdit: () => hooks++);

        Assert.Equal(message, Assert.Single(_messages.Errors));
        Assert.Same(start, _state.Document);
        Assert.Equal(0, hooks);
    }

    [Fact]
    public async Task RunAsync_ThrowingOperation_CountsAsFailed()
    {
        await Runner().RunAsync(_state.Document, () => throw new InvalidOperationException(), HistoryStepType.Combine);

        Assert.Equal("The operation could not be done.", Assert.Single(_messages.Errors));
    }

    [Fact]
    public async Task RunAsync_InBackground_IsBusyUntilTheWorkEnds()
    {
        var work = new TaskCompletionSource<PathOperationResult>();
        var runner = Runner(_ => work.Task);
        var changes = 0;
        runner.BusyChanged += (_, _) => changes++;

        var running = runner.RunAsync(_state.Document, AddSquare, HistoryStepType.Combine, background: true);

        Assert.True(runner.IsBusy);
        Assert.True(_state.IsDragInProgress);
        work.SetResult(AddSquare());
        await running;
        Assert.False(runner.IsBusy);
        Assert.False(_state.IsDragInProgress);
        Assert.Equal(2, changes);
        Assert.Single(_state.Document.Layers[0].Shapes);
    }

    [Fact]
    public async Task RunAsync_DocumentChangedMeanwhile_DropsTheResult()
    {
        var work = new TaskCompletionSource<PathOperationResult>();
        var start = _state.Document;
        var running = Runner(_ => work.Task).RunAsync(start, AddSquare, HistoryStepType.Combine, background: true);
        _state.Edit(HistoryStepType.Combine, document => document.AddShapes(document.Layers[0].Id, [new EllipseShape { Width = 1, Height = 1 }]));
        var changed = _state.Document;

        work.SetResult(PathOperationResult.Fail(PathOperationFailure.Invalid));
        await running;

        Assert.Same(changed, _state.Document);
        Assert.Empty(_messages.Errors);
    }
}
