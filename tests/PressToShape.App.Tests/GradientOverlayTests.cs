using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GradientOverlayTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private static SelectionOverlay Build(Paint fill, Tool tool = Tool.Gradient, double rotation = 0)
    {
        var rectangle = new RectangleShape { Width = 100, Height = 100, Rotation = rotation, Appearance = Appearance.Default with { Fill = fill } };
        var document = Document.Create("L");
        document = document.AddShapes(document.Layers[0].Id, [rectangle]);
        return SelectionOverlay.Build(document, [rectangle.Id], tool, 200, 10, 20, selectedStop: 1, stopShapeId: rectangle.Id);
    }

    private static readonly LinearGradientPaint Linear = new()
    {
        Stops = [new(0, Red), new(0.5, Red), new(1, Red)],
        Start = new(0, 0),
        End = new(1, 0),
    };

    [Fact]
    public void Linear_HasTheEndsAndTheInnerStops_AtScreenPositions()
    {
        var handles = Assert.Single(Build(Linear).Gradients).Handles;

        Assert.Equal([GradientHandleType.Stop, GradientHandleType.Start, GradientHandleType.End], handles.Select(handle => handle.Type));
        Assert.Equal([new ScreenPoint(110, 20), new ScreenPoint(10, 20), new ScreenPoint(210, 20)], handles.Select(handle => handle.Center));
        Assert.True(handles[0].IsSelected);
    }

    [Fact]
    public void RotatedShape_TurnsTheHandles()
    {
        var handles = Assert.Single(Build(Linear, rotation: 180).Gradients).Handles;

        var start = handles.Single(handle => handle.Type == GradientHandleType.Start).Center;
        Assert.Equal((210, 220), (start.X, start.Y), new PointTolerance());
    }

    [Fact]
    public void OtherTools_HaveNoGradientHandles()
    {
        Assert.Empty(Build(Linear, Tool.Select).Gradients);
        Assert.Empty(Build(Linear, Tool.Eyedropper).Gradients);
    }

    [Fact]
    public void FlatFill_HasNoHandles() => Assert.Empty(Build(Red).Gradients);

    private sealed class PointTolerance : System.Collections.Generic.IEqualityComparer<(double X, double Y)>
    {
        public bool Equals((double X, double Y) first, (double X, double Y) second) =>
            System.Math.Abs(first.X - second.X) < 1e-6 && System.Math.Abs(first.Y - second.Y) < 1e-6;

        public int GetHashCode((double X, double Y) point) => 0;
    }
}
