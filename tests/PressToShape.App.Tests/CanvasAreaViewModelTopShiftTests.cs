using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasAreaViewModelTopShiftTests
{
    private static (EditorState State, CanvasAreaViewModel Canvas) Create()
    {
        var state = new EditorState(Document.Create("L"));
        return (state, new CanvasAreaViewModel(state) { ViewportWidth = 1000, ViewportHeight = 800 });
    }

    [Theory]
    [InlineData(56)]
    [InlineData(-56)]
    public void ExpectTopShift_WithTheNewHeight_KeepsTheArtboardOnScreen(double shift)
    {
        var (state, canvas) = Create();
        state.SetPan(0, 30);
        var before = canvas.OriginY;

        canvas.ExpectTopShift(shift);
        canvas.ViewportHeight = 800 - shift;

        Assert.Equal(before, canvas.OriginY + shift, 6);
    }

    [Fact]
    public void ExpectTopShift_IsUsedOnce()
    {
        var (state, canvas) = Create();
        canvas.ExpectTopShift(56);
        canvas.ViewportHeight = 744;
        var pan = state.PanY;

        canvas.ViewportHeight = 700;

        Assert.Equal(pan, state.PanY);
    }

    [Fact]
    public void Pointer_PressThenRelease_IsDownOnlyInBetween()
    {
        var (_, canvas) = Create();

        canvas.PointerPressed(10, 10);
        Assert.True(canvas.IsPointerDown);

        canvas.PointerReleased(10, 10);
        Assert.False(canvas.IsPointerDown);
    }

    [Fact]
    public void Cancel_AfterAPress_IsNoLongerDown()
    {
        var (_, canvas) = Create();
        canvas.PointerPressed(10, 10);

        canvas.Cancel();

        Assert.False(canvas.IsPointerDown);
    }
}
