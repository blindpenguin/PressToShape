using System;
using System.Collections.Generic;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class TabletPanelViewModelTests
{
    private static TabletPanelViewModel Make(out TestShell shell, Dictionary<string, string>? german = null)
    {
        shell = new TestShell(FakeLocalizer.Create(german: german));
        return new TabletPanelViewModel(shell.Inspector, shell.LocalizerForTests);
    }

    [Fact]
    public void New_IsClosedAndShowsNoTab()
    {
        var panel = Make(out _);

        Assert.False(panel.IsOpen);
        Assert.Null(panel.OpenTab);
        Assert.False(panel.IsShown);
    }

    [Fact]
    public void Toggle_WhenClosed_OpensTheTab()
    {
        var panel = Make(out var shell);

        panel.Toggle(InspectorTab.Layers);

        Assert.True(panel.IsOpen);
        Assert.Equal(InspectorTab.Layers, panel.OpenTab);
        Assert.Equal(InspectorTab.Layers, panel.OpenTab);
        Assert.Equal(InspectorTab.Layers, shell.Inspector.SelectedTab);
    }

    [Fact]
    public void Toggle_TheOpenTab_ClosesThePanel()
    {
        var panel = Make(out _);
        panel.Toggle(InspectorTab.Properties);

        panel.Toggle(InspectorTab.Properties);

        Assert.False(panel.IsOpen);
        Assert.False(panel.IsShown);
    }

    [Fact]
    public void Toggle_AnotherTab_SwitchesTheContentAndStaysOpen()
    {
        var panel = Make(out var shell);
        panel.Toggle(InspectorTab.Properties);

        panel.Toggle(InspectorTab.History);

        Assert.True(panel.IsOpen);
        Assert.Equal(InspectorTab.History, panel.OpenTab);
    }

    [Fact]
    public void Open_WhenClosed_OpensTheTab()
    {
        var panel = Make(out var shell);

        panel.Open(InspectorTab.Properties);

        Assert.True(panel.IsOpen);
        Assert.Equal(InspectorTab.Properties, panel.OpenTab);
        Assert.Equal(InspectorTab.Properties, shell.Inspector.SelectedTab);
    }

    [Fact]
    public void Open_AnotherTab_Switches()
    {
        var panel = Make(out var shell);
        panel.Toggle(InspectorTab.History);

        panel.Open(InspectorTab.Properties);

        Assert.Equal(InspectorTab.Properties, panel.OpenTab);
    }

    [Fact]
    public void Open_TheOpenTab_KeepsItOpen()
    {
        var panel = Make(out _);
        panel.Open(InspectorTab.Properties);

        panel.Open(InspectorTab.Properties);

        Assert.True(panel.IsOpen);
        Assert.Equal(InspectorTab.Properties, panel.OpenTab);
    }

    [Fact]
    public void Title_FollowsTheTabAndTheLanguage()
    {
        var panel = Make(out var shell, new Dictionary<string, string> { ["Layers"] = "Ebenen" });
        Assert.Equal(string.Empty, panel.Title);

        panel.Toggle(InspectorTab.Layers);
        Assert.Equal("Layers", panel.Title);

        shell.LocalizerForTests.SetLanguage("de");
        Assert.Equal("Ebenen", panel.Title);
    }

    [Fact]
    public void PropertyChanged_IsRaisedForOpenStateContentAndTitle()
    {
        var panel = Make(out _);
        var changed = new List<string?>();
        panel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        panel.Toggle(InspectorTab.History);

        Assert.Contains(nameof(TabletPanelViewModel.IsOpen), changed);
        Assert.Contains(nameof(TabletPanelViewModel.ShowsProperties), changed);
        Assert.Contains(nameof(TabletPanelViewModel.Title), changed);
    }

    [Fact]
    public void Close_AppliesAFieldThatIsStillBeingTypedIn()
    {
        var panel = Make(out var shell);
        var rectangle = shell.AddAndSelectRectangle(x: 100);
        panel.Toggle(InspectorTab.Properties);
        var x = shell.Inspector.Properties.X;
        x.IsEditing = true;
        x.Text = "150";

        panel.Close();

        Assert.False(panel.IsOpen);
        Assert.False(x.IsEditing);
        Assert.Equal(150, ((Core.Shapes.RectangleShape)shell.State.History.Current.FindShape(rectangle.Id)!.Shape).X);
    }

    [Fact]
    public void Close_WhenNothingIsBeingTypedIn_ChangesNothing()
    {
        var panel = Make(out var shell);
        shell.AddAndSelectRectangle(x: 100);
        panel.Toggle(InspectorTab.Properties);
        var steps = shell.State.History.CurrentIndex;

        panel.Close();

        Assert.Equal(steps, shell.State.History.CurrentIndex);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        var shell = new TestShell();

        Assert.Throws<ArgumentNullException>(() => new TabletPanelViewModel(null!, shell.LocalizerForTests));
        Assert.Throws<ArgumentNullException>(() => new TabletPanelViewModel(shell.Inspector, null!));
    }

    [Theory]
    [InlineData(nameof(Tool.Pen), true)]
    [InlineData(nameof(Tool.Brush), true)]
    [InlineData(nameof(Tool.Rectangle), true)]
    [InlineData(nameof(Tool.Ellipse), true)]
    [InlineData(nameof(Tool.Text), true)]
    [InlineData(nameof(Tool.Select), false)]
    [InlineData(nameof(Tool.DirectSelect), false)]
    [InlineData(nameof(Tool.Node), false)]
    [InlineData(nameof(Tool.Width), false)]
    [InlineData(nameof(Tool.Gradient), false)]
    [InlineData(nameof(Tool.Eyedropper), false)]
    [InlineData(nameof(Tool.Hand), false)]
    [InlineData(nameof(Tool.Zoom), false)]
    public void Claims_WhileOpen_OnlyWithToolsThatAdd(string tool, bool claims)
    {
        var panel = Make(out _);
        panel.Open(InspectorTab.Layers);

        Assert.Equal(claims, panel.Claims(Enum.Parse<Tool>(tool)));
    }

    [Fact]
    public void Claims_WhileClosed_IsFalse()
    {
        var panel = Make(out _);

        Assert.False(panel.Claims(Tool.Rectangle));
    }

    [Fact]
    public void Dismiss_ClosesThePanel()
    {
        var panel = Make(out _);
        panel.Open(InspectorTab.Properties);

        ((ICanvasPressGuard)panel).Dismiss();

        Assert.False(panel.IsOpen);
    }

    [Fact]
    public void RequestPrepare_BuildsOnlyOnce()
    {
        var panel = Make(out _);
        panel.RequestPrepare();
        panel.BeginPrepare();
        var shownWhilePreparing = panel.ShowsProperties && panel.IsShown && !panel.IsOpen;
        panel.EndPrepare();

        panel.RequestPrepare();
        panel.BeginPrepare();

        Assert.True(shownWhilePreparing);
        Assert.False(panel.IsPrepareRequested);
        Assert.False(panel.IsShown);
    }

    [Fact]
    public void Open_WhilePreparing_EndsItAndShowsOnlyThatTab()
    {
        var panel = Make(out _);
        panel.RequestPrepare();
        panel.BeginPrepare();

        panel.Open(InspectorTab.Layers);

        Assert.False(panel.IsPreparing);
        Assert.False(panel.ShowsProperties);
        Assert.True(panel.ShowsLayers);
    }
}
