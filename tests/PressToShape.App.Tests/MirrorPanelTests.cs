using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Mirroring;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorPanelTests
{
    private static (MirrorFixture Fixture, MirrorPanelViewModel Panel) Create()
    {
        var fixture = new MirrorFixture();
        var panel = new MirrorPanelViewModel(fixture.State, fixture.Editor, FakeLocalizer.Create());
        fixture.Select();
        return (fixture, panel);
    }

    [Fact]
    public void Selection_Mirror_ShowsItsValues()
    {
        var (_, panel) = Create();

        Assert.True(panel.IsShown);
        Assert.True(panel.JoinHalves);
        Assert.False(panel.HasSecondAxis);
        Assert.Equal("100", panel.X.Text);
    }

    [Fact]
    public void X_Committed_IsOneStep()
    {
        var (fixture, panel) = Create();

        panel.X.Text = "130";
        panel.X.Commit();

        Assert.Equal(130, fixture.Settings.X);
        fixture.State.Undo();
        Assert.Equal(100, fixture.Settings.X);
        Assert.False(fixture.State.CanUndo);
    }

    [Fact]
    public void Switches_AndSwap_ChangeTheSettings()
    {
        var (fixture, panel) = Create();

        panel.JoinHalves = false;
        panel.SecondAxis = true;
        panel.SwapFirstCommand.Execute(null);

        Assert.False(fixture.Settings.JoinHalves);
        Assert.True(panel.HasSecondAxis);
        Assert.Equal(MirrorSide.Positive, fixture.Settings.Keep1);
    }
}
