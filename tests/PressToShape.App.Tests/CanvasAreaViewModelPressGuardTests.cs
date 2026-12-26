using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasAreaViewModelPressGuardTests
{
    // Claims every press while open, like a panel that closes itself.
    private sealed class FakeGuard : ICanvasPressGuard
    {
        public bool IsOpen { get; set; } = true;

        public int Dismissals { get; private set; }

        public bool Claims(Tool tool) => IsOpen;

        public void Dismiss()
        {
            Dismissals++;
            IsOpen = false;
        }
    }

    private static CanvasAreaViewModel Make(Tool tool, out EditorState state, out FakeGuard guard)
    {
        state = new EditorState(Document.Create("L")) { ActiveTool = tool };
        guard = new FakeGuard();
        return new CanvasAreaViewModel(state) { ViewportWidth = 2000, ViewportHeight = 1200, PressGuard = guard };
    }

    private static int ShapeCount(EditorState state) => state.Document.Layers.SelectMany(layer => layer.Shapes).Count();

    private static void Drag(CanvasAreaViewModel canvas, InputPointerType type)
    {
        canvas.PointerPressed(900, 500, inputType: type);
        canvas.PointerMoved(1000, 600);
        canvas.PointerReleased(1100, 700);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PointerPressed_Claimed_DismissesAtOnceAndDrawsNothing(bool pen)
    {
        var type = pen ? InputPointerType.Pen : InputPointerType.Mouse;
        var canvas = Make(Tool.Rectangle, out var state, out var guard);

        canvas.PointerPressed(900, 500, inputType: type);
        var dismissalsAtPress = guard.Dismissals;
        canvas.PointerMoved(1000, 600);
        canvas.PointerReleased(1100, 700);

        Assert.Equal(1, dismissalsAtPress);
        Assert.Equal(1, guard.Dismissals);
        Assert.Equal(0, ShapeCount(state));
        Assert.Empty(state.History.Steps);
        Assert.False(state.IsDragInProgress);
    }

    [Fact]
    public void PointerPressed_AfterAClaimedPress_Draws()
    {
        var canvas = Make(Tool.Rectangle, out var state, out _);
        Drag(canvas, InputPointerType.Mouse);

        Drag(canvas, InputPointerType.Mouse);

        Assert.Equal(1, ShapeCount(state));
    }

    [Fact]
    public void Cancel_AClaimedPress_TheNextPressDraws()
    {
        var canvas = Make(Tool.Rectangle, out var state, out _);
        canvas.PointerPressed(900, 500);

        canvas.Cancel();
        Drag(canvas, InputPointerType.Mouse);

        Assert.Equal(1, ShapeCount(state));
    }

    [Fact]
    public void Touch_Claimed_DismissesWhenTheFingerLiftsAndDrawsNothing()
    {
        var canvas = Make(Tool.Rectangle, out var state, out var guard);

        canvas.TouchPressed(1, 900, 500);
        canvas.TouchMoved(1, 1000, 600);
        var dismissalsWhileDown = guard.Dismissals;
        canvas.TouchReleased(1, 1100, 700);

        Assert.Equal(0, dismissalsWhileDown);
        Assert.Equal(1, guard.Dismissals);
        Assert.Equal(0, ShapeCount(state));
    }

    [Fact]
    public void Touch_ASecondFinger_DoesNotDismissAndDrawsNothing()
    {
        var canvas = Make(Tool.Rectangle, out var state, out var guard);

        canvas.TouchPressed(1, 900, 500);
        canvas.TouchPressed(2, 1100, 500);
        canvas.TouchMoved(2, 1300, 500);
        canvas.TouchReleased(2, 1300, 500);
        canvas.TouchReleased(1, 900, 500);

        Assert.Equal(0, guard.Dismissals);
        Assert.Equal(0, ShapeCount(state));
    }

    [Fact]
    public void Touch_CancelledBySystem_DoesNotDismiss_AndTheNextTouchIsClaimedAgain()
    {
        var canvas = Make(Tool.Rectangle, out _, out var guard);
        canvas.TouchPressed(1, 900, 500);

        canvas.TouchCancelled();
        var dismissalsAfterCancel = guard.Dismissals;
        canvas.TouchPressed(2, 900, 500);
        canvas.TouchReleased(2, 900, 500);

        Assert.Equal(0, dismissalsAfterCancel);
        Assert.Equal(1, guard.Dismissals);
    }

    [Fact]
    public void PointerPressed_Claimed_LeavesAPenPathInProgress()
    {
        var canvas = Make(Tool.Pen, out var state, out var guard);
        guard.IsOpen = false;
        canvas.PointerPressed(900, 500);
        canvas.PointerReleased(900, 500);
        var before = state.PenOverlay!.Nodes.Count;
        guard.IsOpen = true;

        canvas.PointerPressed(1100, 700);
        canvas.PointerReleased(1100, 700);

        Assert.Equal(before, state.PenOverlay!.Nodes.Count);
    }

    [Fact]
    public void ClaimsPress_DuringAColorPick_IsFalse()
    {
        var canvas = Make(Tool.Rectangle, out var state, out _);

        state.BeginColorPick(ColorPickTarget.Fill);

        Assert.False(canvas.ClaimsPress);
    }
}
