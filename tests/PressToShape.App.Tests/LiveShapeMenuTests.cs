using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LiveShapeMenuTests
{
    private static MenuItemViewModel LiveMenu(DesktopShellViewModel shell) =>
        shell.MenuBar.Menus.Single(menu => menu.PlainHeader == "Path").Children.Single(item => item.PlainHeader == "Live Shape");

    private static DesktopShellViewModel Shell() => new(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

    private static (RectangleShape A, RectangleShape B) AddTwoSquares(DesktopShellViewModel shell)
    {
        var a = new RectangleShape { X = 0, Y = 0, Width = 100, Height = 100 };
        var b = new RectangleShape { X = 30, Y = 30, Width = 40, Height = 40 };
        shell.State.Document = shell.State.Document.AddShapes(shell.State.ActiveLayerId, [a, b]);
        return (a, b);
    }

    [Fact]
    public void DesktopPathMenu_HasTheLiveShapeSubmenuWithAllCommands()
    {
        var live = LiveMenu(Shell());

        Assert.Equal(["Make", "Add to", "Remove", "Expand", "Release"], live.Children.Select(item => item.PlainHeader));
        Assert.Equal(["Union", "Difference", "Intersection", "Exclusion"], live.Children[0].Children.Select(item => item.PlainHeader));
        Assert.Equal(["Union", "Difference", "Intersection", "Exclusion"], live.Children[1].Children.Select(item => item.PlainHeader));
    }

    [Fact]
    public void DesktopLiveShapeItems_NothingSelected_AreDisabledButShown()
    {
        var live = LiveMenu(Shell());

        Assert.All(live.Children[0].Children, item => Assert.False(item.IsEnabled));
        Assert.All(live.Children[1].Children, item => Assert.False(item.IsEnabled));
        Assert.False(live.Children[2].IsEnabled);
        Assert.False(live.Children[3].IsEnabled);
        Assert.False(live.Children[4].IsEnabled);
    }

    [Fact]
    public async Task DesktopLiveShapeItems_TwoSquaresSelected_MakeIsEnabledAndMakesTheLiveShape()
    {
        var shell = Shell();
        var (a, b) = AddTwoSquares(shell);
        shell.State.SetSelection([a.Id, b.Id]);
        var live = LiveMenu(shell);
        var difference = live.Children[0].Children[1];

        Assert.True(difference.IsEnabled);
        Assert.False(live.Children[1].Children[0].IsEnabled);

        await shell.MakeLiveDifferenceCommand.ExecuteAsync(null);

        var group = Assert.IsType<GroupShape>(Assert.Single(shell.State.Document.Layers[0].Shapes));
        Assert.True(group.IsLive);
        Assert.True(live.Children[3].IsEnabled);
        Assert.True(live.Children[4].IsEnabled);
        Assert.False(difference.IsEnabled);
    }

    [Fact]
    public void TabletPanel_HasTheSameLiveShapeCommands()
    {
        var shell = new ViewModels.Tablet.TabletShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), new ViewModels.Tablet.MessageDialogHost(), new FakeDrawingLibrary());

        var sections = shell.Actions.Tabs.SelectMany(tab => tab.Sections).Where(s => s.Title.StartsWith("Live Shape", System.StringComparison.Ordinal)).ToList();

        Assert.Equal(["Live Shape: Make", "Live Shape: Add to", "Live Shape"], sections.Select(s => s.Title));
        Assert.Equal(["Union", "Difference", "Intersection", "Exclusion"], sections[0].Actions.Select(action => action.Label));
        Assert.Equal(["Union", "Difference", "Intersection", "Exclusion"], sections[1].Actions.Select(action => action.Label));
        Assert.Equal(["Remove", "Expand", "Release"], sections[2].Actions.Select(action => action.Label));
    }

    [Fact]
    public void MenusWithoutLiveShapeCommands_ShowDisabledItems()
    {
        var disabled = LiveShapeMenuCommands.Disabled;

        Assert.False(disabled.MakeUnion.CanExecute(null));
        Assert.False(disabled.Release.CanExecute(null));
    }
}
