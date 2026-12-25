using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class PathShapeOperationsStrokeTests
{
    private static readonly Paint Red = new SolidPaint(Color.FromRgb(255, 0, 0));
    private static readonly Paint Blue = new SolidPaint(Color.FromRgb(0, 0, 255));

    private static RectangleShape Rect(Paint? fill = null, double opacity = 1, double rotation = 0, Paint? stroke = null, double width = 10) => new()
    {
        Id = Guid.NewGuid(),
        X = 0,
        Y = 0,
        Width = 100,
        Height = 60,
        Rotation = rotation,
        Name = "Box",
        Appearance = Appearance.Default with { Fill = fill, Stroke = stroke ?? Blue, StrokeWidth = width, Opacity = opacity },
    };

    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    private static PathOperationResult Run(Document document, params Guid[] ids) => PathShapeOperations.StrokeToPath(document, ids, Guid.NewGuid);

    [Fact]
    public void StrokeToPath_NoFill_ReplacesTheShapeWithItsOutline()
    {
        var rect = Rect();

        var result = Run(With(rect), rect.Id);

        var path = Assert.IsType<PathShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.Equal(rect.Id, path.Id);
        Assert.Equal("Box", path.Name);
        Assert.Equal(Blue, path.Appearance.Fill);
        Assert.Null(path.Appearance.Stroke);
        Assert.Equal(-5, path.X, 0.1);
        Assert.Equal(110, path.Width, 0.1);
        Assert.Equal(70, path.Height, 0.1);
        Assert.Equal([rect.Id], result.NewShapeIds);
    }

    [Fact]
    public void StrokeToPath_Filled_GivesAGroupOfShapeAndOutline()
    {
        var rect = Rect(fill: Red);

        var result = Run(With(rect), rect.Id);

        var group = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.Equal("Box", group.Name);
        var lower = Assert.IsType<RectangleShape>(group.Children[0]);
        Assert.Equal(Red, lower.Appearance.Fill);
        Assert.Null(lower.Appearance.Stroke);
        Assert.Equal(Blue, Assert.IsType<PathShape>(group.Children[1]).Appearance.Fill);
        Assert.Equal([group.Id], result.NewShapeIds);
    }

    [Fact]
    public void StrokeToPath_HalfTransparent_CutsTheOutlineOutOfTheFill()
    {
        var rect = Rect(fill: Red, opacity: 0.5);

        var result = Run(With(rect), rect.Id);

        var lower = Assert.IsType<PathShape>(Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[0]).Children[0]);
        Assert.Equal(5, lower.X, 0.1);
        Assert.Equal(90, lower.Width, 0.1);
        Assert.Equal(50, lower.Height, 0.1);
        Assert.Equal(0.5, lower.Appearance.Opacity);
    }

    [Fact]
    public void StrokeToPath_RotatedOpenPath_StaysInPlace()
    {
        // A line from (0, 0) to (100, 0) with a square cap on one side only would move the box; a miter does the same.
        var path = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(100, 0), new DocumentNode(100, 40)]) with
        {
            Id = Guid.NewGuid(),
            Rotation = 90,
            Appearance = Appearance.Default with { Fill = null, Stroke = Blue, StrokeWidth = 10 },
        };

        var outline = (PathShape)Run(With(path), path.Id).Document!.Layers[0].Shapes[0];

        Assert.Equal(90, outline.Rotation);
        // The end of the first leg, on screen: turned about the old center, it must lie in the new shape.
        var start = path.FromLocal(path.SubPaths[0].Nodes[0].X, path.SubPaths[0].Nodes[0].Y);
        var next = path.FromLocal(path.SubPaths[0].Nodes[1].X, path.SubPaths[0].Nodes[1].Y);
        var middle = ((start.X + next.X) / 2, (start.Y + next.Y) / 2);
        Assert.True(outline.Contains(middle.Item1 + 4, middle.Item2));
        Assert.False(outline.Contains(middle.Item1 + 7, middle.Item2));
    }

    [Fact]
    public void StrokeToPath_GradientStroke_KeepsTheColorsInPlace()
    {
        var gradient = new LinearGradientPaint
        {
            Start = new BoxPoint(0, 0),
            End = new BoxPoint(1, 0),
            Stops = [new GradientStop(0, Color.FromRgb(0, 0, 0)), new GradientStop(1, Color.FromRgb(255, 255, 255))],
        };
        var rect = Rect(stroke: gradient);

        var path = (PathShape)Run(With(rect), rect.Id).Document!.Layers[0].Shapes[0];

        var line = GradientGeometry.Resolve((LinearGradientPaint)path.Appearance.Fill!, path.Bounds);
        Assert.Equal(0, line.StartX, 0.1);
        Assert.Equal(100, line.EndX, 0.1);
    }

    [Fact]
    public void StrokeToPath_Group_ReachesInsideAndKeepsTheSelection()
    {
        var stroked = Rect();
        var plain = Rect(stroke: Blue, width: 0);
        var group = new GroupShape { Id = Guid.NewGuid(), Children = [stroked, plain] };

        var result = Run(With(group), group.Id);

        var changed = Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[0]);
        Assert.IsType<PathShape>(changed.Children[0]);
        Assert.Equal(plain, changed.Children[1]);
        Assert.Equal([group.Id], result.NewShapeIds);
    }

    [Fact]
    public void StrokeToPath_HiddenLockedOrUnstroked_FailsWithoutChange()
    {
        var hidden = Rect() with { IsVisible = false };
        var locked = Rect() with { IsLocked = true };
        var unstroked = Rect(width: 0);
        var document = With(hidden, locked, unstroked);

        var result = Run(document, hidden.Id, locked.Id, unstroked.Id);

        Assert.Equal(PathOperationFailure.Empty, result.Failure);
        Assert.Empty(PathShapeOperations.StrokedShapeIds(document, [hidden.Id, locked.Id, unstroked.Id]));
    }
}
