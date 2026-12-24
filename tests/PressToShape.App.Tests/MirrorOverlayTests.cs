using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorOverlayTests
{
    private static SelectionOverlay Overlay(MirrorFixture fixture, Tool tool = Tool.Select) =>
        SelectionOverlay.Build(fixture.State.Document, fixture.State.SelectedShapeIds, tool, 100, 0, 0, enteredGroupId: fixture.State.EnteredGroupId);

    [Fact]
    public void Build_NothingSelected_HasNoAxes() => Assert.Empty(Overlay(new MirrorFixture()).MirrorAxes);

    [Fact]
    public void Build_SelectedMirror_HasAxisAndHandles()
    {
        var fixture = new MirrorFixture();
        fixture.Select();

        var overlay = Overlay(fixture);

        Assert.Single(overlay.MirrorAxes);
        Assert.Equal(2, overlay.MirrorHandles.Count);
    }

    [Fact]
    public void Build_EnteredMirrorWithDrawingTool_HasAxisWithoutHandles()
    {
        var fixture = new MirrorFixture();
        fixture.Enter();

        var overlay = Overlay(fixture, Tool.Rectangle);

        Assert.Single(overlay.MirrorAxes);
        Assert.Empty(overlay.MirrorHandles);
    }

    [Fact]
    public void PointerHover_AxisHandle_NamesIt()
    {
        var fixture = new MirrorFixture();
        fixture.Select();
        var view = new CanvasAreaViewModel(fixture.State);
        var handle = view.Overlay.MirrorHandles.First(h => h.Type == MirrorHandleType.Turn);

        view.PointerHover(handle.Center.X, handle.Center.Y);

        Assert.Equal("Turn mirror axis", view.Overlay.MirrorLabel?.Text);
        Assert.Equal(CanvasCursorType.Rotate, view.CursorType);
    }
}
