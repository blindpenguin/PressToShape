using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class NodeLongPressTests
{
    private sealed class Fixture
    {
        public Fixture()
        {
            Line = PathShape.Create([new DocumentNode(100, 100), new DocumentNode(300, 100), new DocumentNode(500, 100)]);
            var document = Document.Create("L");
            State = new EditorState(document.AddShapes(document.Layers[0].Id, [Line])) { ActiveTool = Tool.Node };
            State.SelectOnly(Line.Id);
            Ring = new RingMenuViewModel(FakeLocalizer.Create());
            Canvas = new CanvasAreaViewModel(State, time: Clock, ring: Ring) { ViewportWidth = 2000, ViewportHeight = 1200 };
        }

        public ManualTimeProvider Clock { get; } = new();

        public PathShape Line { get; }

        public EditorState State { get; }

        public RingMenuViewModel Ring { get; }

        public CanvasAreaViewModel Canvas { get; }

        public double ScreenX(double documentX) => Canvas.OriginX + documentX * Canvas.ZoomPercent / 100;

        public double ScreenY => Canvas.OriginY + 100 * Canvas.ZoomPercent / 100;

        public void Hold(double x)
        {
            Canvas.TouchPressed(1, ScreenX(x), ScreenY);
            Clock.Advance(LongPressTracker.DelayMs);
            Canvas.Tick();
            Canvas.TouchReleased(1, ScreenX(x), ScreenY);
        }

        public int[] Picked => [.. State.NodePicks.OrderBy(p => p.Value).Select(p => p.Key.Index)];
    }

    [Fact]
    public void Hold_OtherNodes_AddsThemInOrder()
    {
        var f = new Fixture();
        f.State.SetNodeSelection([new NodeRef(f.Line.Id, 2)]);

        f.Hold(100);
        f.Hold(300);

        Assert.Equal([2, 0, 1], f.Picked);
        Assert.False(f.Ring.IsOpen);
    }

    [Fact]
    public void Hold_WithPenOnly_AddsTheNode()
    {
        var f = new Fixture();
        f.State.Pen.PenOnly = true;
        f.State.SetNodeSelection([new NodeRef(f.Line.Id, 2)]);

        f.Hold(100);

        Assert.Equal([2, 0], f.Picked);
    }

    [Fact]
    public void Hold_PickedNode_RemovesIt()
    {
        var f = new Fixture();
        f.State.SetNodeSelection([new NodeRef(f.Line.Id, 0), new NodeRef(f.Line.Id, 1)]);

        f.Hold(100);

        Assert.Equal([1], f.Picked);
    }

    [Fact]
    public void Drag_RightAway_StillMovesTheNode()
    {
        var f = new Fixture();

        f.Canvas.TouchPressed(1, f.ScreenX(100), f.ScreenY);
        f.Canvas.TouchMoved(1, f.ScreenX(100) + 60, f.ScreenY);
        f.Clock.Advance(LongPressTracker.DelayMs);
        f.Canvas.Tick();
        f.Canvas.TouchReleased(1, f.ScreenX(100) + 60, f.ScreenY);

        Assert.True(((PathShape)f.State.Document.FindShape(f.Line.Id)!.Shape).ToDocumentNodes()[0].X > 100);
        Assert.Equal([0], f.Picked);
    }

    [Fact]
    public void Press_WithTheMouse_IsNotWatched()
    {
        var f = new Fixture();

        f.Canvas.PointerPressed(f.ScreenX(100), f.ScreenY);

        Assert.False(f.Canvas.IsWatchingLongPress);
    }
}
