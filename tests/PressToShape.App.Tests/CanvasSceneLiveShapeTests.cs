using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasSceneLiveShapeTests
{
    private static RectangleShape Square(double x, double size, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Y = x, Width = size, Height = size, LiveOperation = operation };

    private static GroupShape Live(params Shape[] children) =>
        new() { IsLive = true, Children = [.. children], Appearance = new Appearance { Fill = Color.FromRgb(0, 128, 0) } };

    private static Document Build(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    [Fact]
    public void Build_LiveShape_IsOneEvenOddPathWithTheLiveShapesFill()
    {
        var document = Build(Live(Square(0, 100), Square(30, 40, PathOperationType.Difference)));

        var shape = Assert.Single(CanvasScene.Build(document, 100, 0, 0));

        Assert.Equal(ScreenShapeType.Path, shape.Type);
        Assert.Equal(2, shape.Path!.SubPaths.Length);
        Assert.Equal(FillRule.EvenOdd, shape.Path.FillRule);
        Assert.Equal(Color.FromRgb(0, 128, 0), shape.Fill);
    }

    [Fact]
    public void Build_LiveShapeWithEmptyResult_DrawsNothing()
    {
        var document = Build(Live(Square(30, 40), Square(0, 100, PathOperationType.Difference)));

        Assert.Empty(CanvasScene.Build(document, 100, 0, 0));
    }

    [Fact]
    public void Build_HiddenLiveShape_DrawsNothing()
    {
        var document = Build(Live(Square(0, 100), Square(5, 10)) with { IsVisible = false });

        Assert.Empty(CanvasScene.Build(document, 100, 0, 0));
    }

    [Fact]
    public void Build_LiveShapeWithResults_UsesTheService()
    {
        var results = new LiveShapeResults();
        var document = Build(Live(Square(0, 100), Square(30, 40, PathOperationType.Difference)));

        var shape = Assert.Single(CanvasScene.Build(document, 100, 0, 0, liveResults: results));

        Assert.Equal(2, shape.Path!.SubPaths.Length);
    }

    [Fact]
    public void Build_LiveShapeOutsideTheEnteredGroup_IsDimmed()
    {
        var other = new GroupShape { Children = [Square(0, 10)] };
        var document = Build(Live(Square(0, 100), Square(5, 10)), other);

        var shapes = CanvasScene.Build(document, 100, 0, 0, other.Id);

        Assert.True(shapes[0].IsDimmed);
        Assert.False(shapes[1].IsDimmed);
    }

    [Fact]
    public void Build_LiveShapeInsideAGroup_IsDrawnAmongItsSiblings()
    {
        var document = Build(new GroupShape { Children = [Live(Square(0, 100), Square(5, 10)), Square(300, 10)] });

        var types = CanvasScene.Build(document, 100, 0, 0).Select(s => s.Type).ToArray();

        Assert.Equal([ScreenShapeType.Path, ScreenShapeType.Rectangle], types);
    }

    [Fact]
    public void State_DocumentWithoutTheLiveShape_ForgetsItsResult()
    {
        var state = new EditorState(Document.Create("L"));
        var live = Live(Square(0, 100), Square(5, 10));
        state.Document = state.Document.AddShape(state.ActiveLayerId, live);
        Assert.NotNull(state.LiveResults.PathFor(live));
        var failures = new List<Guid>();
        state.LiveResults.Failed += (_, id) => failures.Add(id);

        state.Document = Document.Create("L");

        Assert.Empty(failures);
        Assert.False(state.LiveResults.IsBusy);
    }
}
