using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasAreaViewModelSideShiftTests
{
    private static (EditorState State, CanvasAreaViewModel Canvas) Create()
    {
        var state = new EditorState(Document.Create("L"));
        return (state, new CanvasAreaViewModel(state) { ViewportWidth = 1000, ViewportHeight = 800 });
    }

    [Theory]
    [InlineData(64)]
    [InlineData(-64)]
    public void ExpectLeftShift_WithTheNewWidth_KeepsTheArtboardOnScreen(double shift)
    {
        var (state, canvas) = Create();
        state.SetPan(30, 0);
        var before = canvas.OriginX;

        canvas.ExpectLeftShift(shift);
        canvas.ViewportWidth = 1000 - shift;

        Assert.Equal(before, canvas.OriginX + shift, 6);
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
    public void ExpectLeftShift_IsUsedOnce()
    {
        var (state, canvas) = Create();
        canvas.ExpectLeftShift(64);
        canvas.ViewportWidth = 936;
        var pan = state.PanX;

        canvas.ViewportWidth = 900;

        Assert.Equal(pan, state.PanX);
    }

    [Fact]
    public void ExpectLeftShift_ArtboardPannedFarLeft_MovesItBackIntoView()
    {
        var (state, canvas) = Create();
        state.SetPan(-100_000, 0);
        var before = canvas.OriginX;

        canvas.ExpectLeftShift(64);
        canvas.ViewportWidth = 936;

        // In place it would be 64 further left in the area. The limit lets it go only as far as before.
        Assert.Equal(before, canvas.OriginX, 6);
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
