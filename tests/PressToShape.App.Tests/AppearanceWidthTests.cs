using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class AppearanceWidthTests
{
    private readonly EditorState _state = new();

    private static PathShape Line(double length, params WidthPoint[] widths) =>
        PathShape.Create([new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(length, 0)]) { Widths = [.. widths] }]);

    private Shape Paste(Shape source, Shape target)
    {
        _state.Edit(Core.History.HistoryStepType.DrawRectangle, document => document.AddShapes(document.Layers[0].Id, [source, target]));
        var editor = new AppearanceEditor(_state);
        _state.SelectOnly(source.Id);
        editor.Copy();
        _state.SelectOnly(target.Id);
        editor.Paste();
        return _state.Document.FindShape(target.Id)!.Shape;
    }

    [Fact]
    public void Paste_FromAPathWithPoints_PutsThemAtTheSameShares()
    {
        var pasted = Assert.IsType<PathShape>(Paste(Line(100, new WidthPoint(0.25, 3)), Line(400)));

        Assert.Equal([new WidthPoint(0.25, 3)], pasted.SubPaths[0].Widths.ToArray());
    }

    [Fact]
    public void Paste_FromAPathWithPoints_ConvertsARectangle()
    {
        var pasted = Assert.IsType<PathShape>(Paste(Line(100, new WidthPoint(0.5, 2)), new RectangleShape { Width = 100, Height = 100 }));

        // Half way round a square is its third corner.
        Assert.Equal([new WidthPoint(2, 2)], pasted.SubPaths[0].Widths.ToArray());
    }

    [Fact]
    public void Paste_FromAnEvenPath_RemovesThePoints()
    {
        var pasted = Assert.IsType<PathShape>(Paste(Line(100), Line(100, new WidthPoint(0.5, 3))));

        Assert.Empty(pasted.SubPaths[0].Widths);
    }

    [Fact]
    public void Paste_FromARectangle_LeavesThePoints()
    {
        var pasted = Assert.IsType<PathShape>(Paste(new RectangleShape { Width = 10, Height = 10 }, Line(100, new WidthPoint(0.5, 3))));

        Assert.Single(pasted.SubPaths[0].Widths);
    }
}
