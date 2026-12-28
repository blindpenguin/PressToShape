using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class ToolMenuViewModelTests
{
    private static ToolMenuViewModel Make(out TestShell shell, out FavoriteToolsViewModel floating)
    {
        shell = new TestShell();
        var favorites = new ToolFavorites(new MemorySettingsStore());
        var panel = new TabletPanelViewModel(shell.Inspector, shell.LocalizerForTests);
        var colors = new SettingsBarViewModel(shell.State, shell.Inspector.Properties, panel, new CanvasAreaViewModel(shell.State, localizer: FakeLocalizer.Create()));
        floating = new FavoriteToolsViewModel(shell.Toolbox, shell.State, favorites);
        return new ToolMenuViewModel(shell.Toolbox, shell.State, favorites, shell.LocalizerForTests, colors);
    }

    private static ToolMenuEntry Entry(ToolMenuViewModel menu, Tool tool) =>
        menu.Groups.SelectMany(group => group.Entries).Single(entry => entry.Tool.Definition.Tool == tool);

    [Fact]
    public void Groups_AtFirst_AreTheFiveGroupsWithTheFavoritesMarked()
    {
        var menu = Make(out _, out _);

        Assert.Equal(["Select", "Draw", "Cut", "Shapes and text", "Color and view"], menu.Groups.Select(group => group.Title));
        Assert.True(Entry(menu, Tool.Pen).IsPinned);
        Assert.False(Entry(menu, Tool.Text).IsPinned);
        Assert.False(menu.IsOpen);
    }

    [Fact]
    public void SearchText_KeepsOnlyMatchingNames_IgnoringCase()
    {
        var menu = Make(out _, out _);

        menu.SearchText = "SEL";

        Assert.Equal([Tool.Select, Tool.DirectSelect], menu.Groups.SelectMany(group => group.Entries).Select(entry => entry.Tool.Definition.Tool));
        Assert.False(menu.HasNoMatch);
    }

    [Fact]
    public void SearchText_WithoutAMatch_SaysSo()
    {
        var menu = Make(out _, out _);

        menu.SearchText = "laser";

        Assert.Empty(menu.Groups);
        Assert.True(menu.HasNoMatch);
    }

    [Fact]
    public void Pick_OutsideEditMode_SelectsTheToolAndCloses()
    {
        var menu = Make(out var shell, out _);
        menu.ToggleOpenCommand.Execute(null);
        menu.SearchText = "text";

        menu.PickCommand.Execute(Entry(menu, Tool.Text));

        Assert.Equal(Tool.Text, shell.State.ActiveTool);
        Assert.Equal(ToolDefinitions.Get(Tool.Text).Icon, menu.ActiveIcon);
        Assert.False(menu.IsOpen);
        Assert.Equal(string.Empty, menu.SearchText);
    }

    [Fact]
    public void Pick_InEditMode_PinsWithoutSelectingOrClosing()
    {
        var menu = Make(out var shell, out var floating);
        var before = shell.State.ActiveTool;
        menu.ToggleOpenCommand.Execute(null);
        menu.ToggleEditCommand.Execute(null);

        menu.PickCommand.Execute(Entry(menu, Tool.Text));

        Assert.Equal(before, shell.State.ActiveTool);
        Assert.True(menu.IsOpen);
        Assert.True(Entry(menu, Tool.Text).IsPinned);
        Assert.Equal(Tool.Text, floating.Items[^1].Definition.Tool);
    }

    [Fact]
    public void Pick_ASeventhFavorite_SaysThatSixIsTheMost_UntilTheMenuCloses()
    {
        var menu = Make(out _, out var floating);
        menu.ToggleOpenCommand.Execute(null);
        menu.ToggleEditCommand.Execute(null);
        foreach (var tool in new[] { Tool.Text, Tool.Zoom, Tool.Hand })
        {
            menu.PickCommand.Execute(Entry(menu, tool));
        }

        Assert.True(menu.IsFull);
        Assert.Equal(ToolFavorites.Limit, floating.Items.Count);

        menu.ToggleOpenCommand.Execute(null);

        Assert.False(menu.IsFull);
        Assert.False(menu.IsEditing);
    }

    [Fact]
    public void SketchLayer_ShowsItsGroupsAndItsFavorites()
    {
        var menu = Make(out var shell, out var floating);

        new LayerEditor(shell.State, FakeLocalizer.Create()).AddSketch();

        Assert.Equal(["Sketch", "View"], menu.Groups.Select(group => group.Title));
        Assert.Equal([Tool.Pencil, Tool.SketchEraser, Tool.Fill, Tool.Lasso], floating.Items.Select(item => item.Definition.Tool));
    }
}
