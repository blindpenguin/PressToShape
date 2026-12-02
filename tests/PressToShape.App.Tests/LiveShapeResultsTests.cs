using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LiveShapeResultsTests
{
    // Collects the work the service starts. The test decides when it runs and ends, on the calling thread.
    private sealed class Runner
    {
        public List<(Func<LiveResult> Work, TaskCompletionSource<LiveResult> Source)> Started { get; } = [];

        public Task<LiveResult> Run(Func<LiveResult> work)
        {
            var source = new TaskCompletionSource<LiveResult>();
            Started.Add((work, source));
            return source.Task;
        }

        public void Finish(int index)
        {
            var (work, source) = Started[index];
            try
            {
                source.SetResult(work());
            }
            catch (OperationCanceledException)
            {
                source.SetCanceled();
            }
        }

        public void Crash(int index) => Started[index].Source.SetException(new InvalidOperationException("boom"));
    }

    private static RectangleShape Square(double x, double y, double size, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Y = y, Width = size, Height = size, LiveOperation = operation };

    private static GroupShape Live(Guid id, params Shape[] children) =>
        new() { Id = id, IsLive = true, Children = [.. children] };

    private static readonly Guid Id1 = new("11111111-0000-0000-0000-000000000001");
    private static readonly Guid Id2 = new("11111111-0000-0000-0000-000000000002");

    // A closed path with more nodes than the background limit, small in size.
    private static PathShape BigPath(double offset = 0)
    {
        var nodes = new List<DocumentNode>();
        var count = BooleanEngine.BackgroundNodeLimit + 10;
        for (var i = 0; i < count; i++)
        {
            var angle = 2 * Math.PI * i / count;
            nodes.Add(new DocumentNode(offset + 5 + (4 * Math.Cos(angle)), 5 + (4 * Math.Sin(angle))));
        }

        return PathShape.Create(nodes, isClosed: true);
    }

    private static GroupShape SmallLive(Guid id) => Live(id, Square(0, 0, 100), Square(30, 30, 40, PathOperationType.Difference));

    private static GroupShape LargeLive(Guid id, double offset = 0) => Live(id, Square(0, 0, 10), BigPath(offset));

    [Fact]
    public void PathFor_SmallShape_GivesThePathAtOnceAndStartsNoRun()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);

        var path = results.PathFor(SmallLive(Id1));

        Assert.NotNull(path);
        Assert.Equal(FillRule.EvenOdd, path.FillRule);
        Assert.Empty(runner.Started);
        Assert.False(results.IsBusy);
    }

    [Fact]
    public void PathFor_EmptyResult_IsNull()
    {
        var results = new LiveShapeResults(new Runner().Run);

        Assert.Null(results.PathFor(Live(Id1, Square(30, 30, 40), Square(0, 0, 100, PathOperationType.Difference))));
    }

    [Fact]
    public void PathFor_LargeShape_StartsOneRunAndIsBusyAndGivesNullWithoutAnEarlierResult()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        var busyChanges = 0;
        results.BusyChanged += (_, _) => busyChanges++;
        var live = LargeLive(Id1);

        Assert.Null(results.PathFor(live));
        Assert.Null(results.PathFor(live));

        Assert.Single(runner.Started);
        Assert.True(results.IsBusy);
        Assert.Equal(1, busyChanges);
    }

    [Fact]
    public void PathFor_LargeShapeAfterTheRunEnds_GivesThePathAndRaisesChanged()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        var changed = 0;
        results.Changed += (_, _) => changed++;
        var live = LargeLive(Id1);
        results.PathFor(live);

        runner.Finish(0);

        Assert.Equal(1, changed);
        Assert.False(results.IsBusy);
        Assert.NotNull(results.PathFor(live));
        Assert.Single(runner.Started);
    }

    [Fact]
    public void PathFor_NewerChangeWhileComputing_KeepsTheLastGoodPathAndCancelsTheOldRun()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        var first = LargeLive(Id1);
        results.PathFor(first);
        runner.Finish(0);
        var shown = results.PathFor(first);
        Assert.NotNull(shown);

        var second = LargeLive(Id1, offset: 50);
        var whileComputing = results.PathFor(second);

        Assert.Same(shown, whileComputing);
        Assert.Equal(2, runner.Started.Count);
        Assert.True(results.IsBusy);
    }

    [Fact]
    public void PathFor_ThirdChangeWhileSecondRuns_CancelsTheSecondAndItsResultIsNotShown()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        var changed = 0;
        results.Changed += (_, _) => changed++;
        var second = LargeLive(Id1, offset: 50);
        var third = LargeLive(Id1, offset: 90);
        results.PathFor(second);
        results.PathFor(third);

        runner.Finish(0);

        Assert.Equal(0, changed);
        Assert.False(LiveShapeGeometry.TryGetCached(second, out _));
        Assert.True(results.IsBusy);

        runner.Finish(1);

        Assert.Equal(1, changed);
        Assert.False(results.IsBusy);
        Assert.NotNull(results.PathFor(third));
    }

    [Fact]
    public void PathFor_RunsOfTwoShapes_AreIndependent()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        var a = LargeLive(Id1);
        var b = LargeLive(Id2, offset: 50);
        results.PathFor(a);
        results.PathFor(b);

        runner.Finish(0);

        Assert.True(results.IsBusy);
        Assert.NotNull(results.PathFor(a));
        Assert.Null(results.PathFor(b));
        runner.Finish(1);
        Assert.False(results.IsBusy);
    }

    [Fact]
    public void PathFor_ShapeBecomesSmallWhileARunIsGoing_CancelsTheRun()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        results.PathFor(LargeLive(Id1));

        var path = results.PathFor(SmallLive(Id1));

        Assert.NotNull(path);
        Assert.False(results.IsBusy);
        runner.Finish(0);
        Assert.False(results.IsBusy);
    }

    [Fact]
    public void PathFor_ResultThatCannotBeComputed_KeepsTheLastGoodPathAndReportsOnce()
    {
        var results = new LiveShapeResults(new Runner().Run);
        var failures = new List<Guid>();
        results.Failed += (_, id) => failures.Add(id);
        var good = SmallLive(Id1);
        var shown = results.PathFor(good);
        var bad = Live(Id1, Square(0, 0, 10), BadPath());

        var first = results.PathFor(bad);
        var again = results.PathFor(bad);

        Assert.Same(shown, first);
        Assert.Same(shown, again);
        Assert.Equal([Id1], failures);
    }

    [Fact]
    public void PathFor_ShapeWorksAgainAfterAFailure_ReportsAgainOnTheNextFailure()
    {
        var results = new LiveShapeResults(new Runner().Run);
        var failures = new List<Guid>();
        results.Failed += (_, id) => failures.Add(id);
        results.PathFor(Live(Id1, Square(0, 0, 10), BadPath()));

        results.PathFor(SmallLive(Id1));
        results.PathFor(Live(Id1, Square(0, 0, 10), BadPath(1)));

        Assert.Equal(2, failures.Count);
    }

    [Fact]
    public void PathFor_BadShapeWithoutAnEarlierResult_IsNullAndReported()
    {
        var results = new LiveShapeResults(new Runner().Run);
        var failures = 0;
        results.Failed += (_, _) => failures++;

        Assert.Null(results.PathFor(Live(Id1, Square(0, 0, 10), BadPath())));
        Assert.Equal(1, failures);
    }

    [Fact]
    public void PathFor_EmptyResultAfterAGoodOne_DropsTheOldPath()
    {
        var results = new LiveShapeResults(new Runner().Run);
        results.PathFor(SmallLive(Id1));

        var empty = results.PathFor(Live(Id1, Square(30, 30, 40), Square(0, 0, 100, PathOperationType.Difference)));

        Assert.Null(empty);
    }

    [Fact]
    public void Run_ThatFails_IsReportedAndNotBusy()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        var failures = new List<Guid>();
        results.Failed += (_, id) => failures.Add(id);
        results.PathFor(LargeLive(Id1));

        runner.Crash(0);

        Assert.Equal([Id1], failures);
        Assert.False(results.IsBusy);
    }

    [Fact]
    public void Retain_ShapeThatIsGone_CancelsItsRunAndForgetsItsPath()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        var changed = 0;
        results.Changed += (_, _) => changed++;
        results.PathFor(SmallLive(Id2));
        results.PathFor(LargeLive(Id1));

        results.Retain(new HashSet<Guid> { Id2 });
        runner.Finish(0);

        Assert.Equal(0, changed);
        Assert.False(results.IsBusy);
    }

    [Fact]
    public void Retain_ShapeThatStays_KeepsItsRun()
    {
        var runner = new Runner();
        var results = new LiveShapeResults(runner.Run);
        results.PathFor(LargeLive(Id1));

        results.Retain(new HashSet<Guid> { Id1 });

        Assert.True(results.IsBusy);
    }

    // A path whose handles are so far out that flattening it overflows.
    private static PathShape BadPath(double x = 0) =>
        PathShape.Create([new DocumentNode(x, 0, outX: 1e308, outY: 1e308), new DocumentNode(x + 10, 0, inX: -1e308, inY: -1e308), new DocumentNode(x + 5, 8)], isClosed: true);
}
