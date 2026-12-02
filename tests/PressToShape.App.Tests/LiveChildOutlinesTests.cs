using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LiveChildOutlinesTests
{
    private static RectangleShape Square(double x, double size, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Y = x, Width = size, Height = size, LiveOperation = operation };

    private static GroupShape Ring() =>
        new() { IsLive = true, Children = [Square(0, 100), Square(40, 20), Square(30, 10, PathOperationType.Difference)] };

    private static (Document Document, GroupShape Live) Create(GroupShape? live = null)
    {
        live ??= Ring();
        var document = Document.Create("Layer");
        return (document.AddShapes(document.Layers[0].Id, [live]), live);
    }

    private static LiveChildRole[] Roles(Document document, Guid[]? selected = null, Guid? entered = null) =>
        LiveChildOutlines.Build(document, selected ?? [], entered, 100, 0, 0).Select(o => o.Role).ToArray();

    [Fact]
    public void Build_NothingSelected_HasNoOutlinesForAShapeWithAResult()
    {
        var (document, _) = Create();

        Assert.Empty(Roles(document));
    }

    [Fact]
    public void Build_SelectedLiveShape_ListsEveryChildWithItsRole()
    {
        var (document, live) = Create();

        Assert.Equal([LiveChildRole.Bottom, LiveChildRole.Add, LiveChildRole.Cut], Roles(document, [live.Id]));
    }

    [Fact]
    public void Build_EnteredLiveShape_ListsTheChildren()
    {
        var (document, live) = Create();

        Assert.Equal(3, Roles(document, entered: live.Id).Length);
    }

    [Fact]
    public void Build_SelectedChild_ListsTheChildrenOfItsLiveShape()
    {
        var (document, live) = Create();

        Assert.Equal(3, Roles(document, [live.Children[1].Id]).Length);
    }

    [Fact]
    public void Build_EmptyResult_ShowsTheOutlinesWithoutASelection()
    {
        var (document, _) = Create(new GroupShape { IsLive = true, Children = [Square(30, 40), Square(0, 100, PathOperationType.Difference)] });

        Assert.Equal([LiveChildRole.Bottom, LiveChildRole.Cut], Roles(document));
    }

    [Fact]
    public void Build_HiddenChild_IsLeftOutAndTheNextVisibleOneIsTheBottom()
    {
        var live = new GroupShape { IsLive = true, Children = [Square(0, 100) with { IsVisible = false }, Square(10, 50, PathOperationType.Difference), Square(20, 20)] };
        var (document, _) = Create(live);

        Assert.Equal([LiveChildRole.Bottom, LiveChildRole.Add], Roles(document, [live.Id]));
    }

    [Fact]
    public void Build_HiddenLiveShape_HasNoOutlines()
    {
        var (document, live) = Create(Ring() with { IsVisible = false });

        Assert.Empty(Roles(document, [live.Id]));
    }

    [Fact]
    public void Build_OtherLiveShape_IsNotShown()
    {
        var document = Document.Create("Layer");
        var a = Ring();
        var b = Ring();
        document = document.AddShapes(document.Layers[0].Id, [a, b]);

        Assert.Equal(3, Roles(document, [a.Id]).Length);
    }

    [Fact]
    public void Build_LiveShapeInsideAGroup_IsFound()
    {
        var live = Ring();
        var document = Document.Create("Layer");
        document = document.AddShapes(document.Layers[0].Id, [new GroupShape { Children = [live] }]);

        Assert.Equal(3, Roles(document, [live.Id]).Length);
    }

    [Fact]
    public void Build_Outline_IsScreenGeometryWithoutFillOrStroke()
    {
        var (document, live) = Create();

        var outline = LiveChildOutlines.Build(document, [live.Id], null, 200, 10, 20)[1].Shape;

        Assert.Null(outline.Fill);
        Assert.Null(outline.Stroke);
        Assert.Equal(10 + (40 * 2), outline.X);
        Assert.Equal(20 + (40 * 2), outline.Y);
        Assert.Equal(40, outline.Width);
    }
}
