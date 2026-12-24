using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GradientInteractionTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private sealed class Fixture
    {
        public Fixture(bool select = true)
        {
            var first = new RectangleShape { X = 100, Y = 100, Width = 100, Height = 100, Appearance = Appearance.Default with { Fill = Red } };
            var second = new RectangleShape { X = 300, Y = 100, Width = 100, Height = 100, Appearance = Appearance.Default with { Fill = Red } };
            var document = Document.Create("L");
            State = new EditorState(document.AddShapes(document.Layers[0].Id, [first, second])) { ActiveTool = Tool.Gradient };
            if (select)
            {
                State.SetSelection([first.Id, second.Id]);
            }

            Interaction = new CanvasInteraction(State);
        }

        public EditorState State { get; }

        public CanvasInteraction Interaction { get; }

        public void Drag(double x, double y, double toX, double toY, bool shift = false, bool suspendSnap = false)
        {
            Interaction.PointerPressed(x, y, suspendSnap: suspendSnap);
            Interaction.PointerMoved(toX, toY, shift, suspendSnap: suspendSnap);
            Interaction.PointerReleased(toX, toY, shift, suspendSnap: suspendSnap);
        }

        public void Click(double x, double y) => Drag(x, y, x, y);

        public LinearGradientPaint Linear(int index) => Assert.IsType<LinearGradientPaint>(State.Document.Layers[0].Shapes[index].Appearance.Fill);

        public RadialGradientPaint Radial(int index) => Assert.IsType<RadialGradientPaint>(State.Document.Layers[0].Shapes[index].Appearance.Fill);

        // A horizontal gradient over the first shape only, laid with Ctrl so nothing snaps.
        public Fixture WithAcross()
        {
            State.SetSelection([State.Document.Layers[0].Shapes[0].Id]);
            Drag(100, 150, 200, 150);
            return this;
        }
    }

    private static void AssertPoint(double x, double y, BoxPoint point)
    {
        Assert.Equal(x, point.X, 6);
        Assert.Equal(y, point.Y, 6);
    }

    [Fact]
    public void Drag_WithSeveralShapes_SetsEveryOneRelativeToItsBox_AsOneStep()
    {
        var f = new Fixture();

        f.Drag(120, 130, 170, 130, suspendSnap: true);

        AssertPoint(0.2, 0.3, f.Linear(0).Start);
        AssertPoint(0.7, 0.3, f.Linear(0).End);
        AssertPoint(-1.8, 0.3, f.Linear(1).Start);
        Assert.Equal([new(0, Red), new(1, Red with { A = 0 })], f.Linear(1).Stops.ToArray());
        f.State.Undo();
        Assert.False(f.State.History.CanUndo);
    }

    [Fact]
    public void Drag_NearBoxPoints_SnapsToThem()
    {
        var f = new Fixture().WithAcross();

        f.Drag(100, 150, 103, 97);

        AssertPoint(0, 0, f.Linear(0).Start);
    }

    [Fact]
    public void Drag_WithShift_KeepsStepsOf45Degrees()
    {
        var f = new Fixture().WithAcross();

        f.Drag(200, 150, 190, 156, shift: true);

        Assert.Equal(0.5, f.Linear(0).End.Y, 6);
    }

    [Fact]
    public void DragHandle_ChangesThatShapeOnly()
    {
        var f = new Fixture();
        f.Drag(100, 150, 200, 150);
        var first = f.Linear(0);

        // Both lines lie on each other after the drag: the handle of the shape on top is taken.
        f.Drag(200, 150, 150, 120, suspendSnap: true);

        AssertPoint(-1.5, 0.2, f.Linear(1).End);
        Assert.Equal(first, f.Linear(0));
    }

    [Fact]
    public void Click_OnTheLine_AddsAStop_ThatCanBeDraggedAndDeleted()
    {
        var f = new Fixture().WithAcross();

        f.Click(150, 150);

        Assert.Equal([0, 0.5, 1], f.Linear(0).Stops.Select(stop => stop.Position));
        f.Drag(150, 150, 175, 130);
        Assert.Equal(0.75, f.Linear(0).Stops[1].Position, 6);
        f.Interaction.DeleteSelection();
        Assert.Equal(2, f.Linear(0).Stops.Length);
        f.Interaction.DeleteSelection();
        Assert.Equal(2, f.State.Document.Layers[0].Shapes.Length);
    }

    [Fact]
    public void Abort_DuringADrag_PutsTheGradientBack()
    {
        var f = new Fixture().WithAcross();
        var before = f.State.Document;

        f.Interaction.PointerPressed(200, 150);
        f.Interaction.PointerMoved(150, 120);
        f.Interaction.Abort();

        Assert.Same(before, f.State.Document);
    }

    [Fact]
    public void Drag_WithNothingSelected_SelectsTheShapeAndSetsIt()
    {
        var f = new Fixture(select: false);

        f.Drag(320, 150, 380, 150);

        Assert.Equal([f.State.Document.Layers[0].Shapes[1].Id], f.State.SelectedShapeIds.ToArray());
        Assert.IsType<LinearGradientPaint>(f.State.Document.Layers[0].Shapes[1].Appearance.Fill);
    }

    [Fact]
    public void RadialHandles_MoveTurnAndSetTheFocalPoint()
    {
        var f = new Fixture().WithAcross();
        var linear = f.Linear(0);
        var radial = new RadialGradientPaint { Stops = linear.Stops, Center = new(0.5, 0.5), AxisX = new(0.4, 0), AxisY = new(0, 0.2) };
        var shape = f.State.Document.Layers[0].Shapes[0];
        f.State.Preview(f.State.Document.UpdateShapes(new System.Collections.Generic.Dictionary<System.Guid, Shape>
        {
            [shape.Id] = shape with { Appearance = shape.Appearance with { Fill = radial } },
        }));

        // The end of the first axis, turned down: the second axis follows and keeps its length.
        f.Drag(190, 150, 150, 190, suspendSnap: true);
        AssertPoint(0, 0.4, f.Radial(0).AxisX);
        AssertPoint(-0.2, 0, f.Radial(0).AxisY);

        // The middle of the center is the focal point.
        f.Drag(150, 150, 150, 170, suspendSnap: true);
        Assert.Equal(0.5, f.Radial(0).Focal.X, 6);

        // Around it the center itself.
        f.Drag(155, 150, 165, 150, suspendSnap: true);
        AssertPoint(0.6, 0.5, f.Radial(0).Center);
    }

    [Fact]
    public void Drag_FlatStroke_WithTheStrokeSlot_MakesAStrokeGradient()
    {
        var f = new Fixture();
        f.State.GradientSlot = PaintSlot.Stroke;

        f.Drag(100, 150, 200, 150);

        Assert.IsType<LinearGradientPaint>(f.State.Document.Layers[0].Shapes[0].Appearance.Stroke);
        Assert.Equal((Paint)Red, f.State.Document.Layers[0].Shapes[0].Appearance.Fill);
    }
}
