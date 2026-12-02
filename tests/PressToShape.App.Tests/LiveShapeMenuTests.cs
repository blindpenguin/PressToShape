using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LiveShapeMenuTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    private static MenuItemViewModel LiveMenu(DesktopShellViewModel shell) =>
        shell.MenuBar.Menus.Single(menu => menu.PlainHeader == "Path").Children.Single(item => item.PlainHeader == "Live Shape");

    private static DesktopShellViewModel Shell() => new(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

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
    public void TabletPathSubmenu_HasTheSameLiveShapeSubmenu()
    {
        var shell = new TestShell();
        var menu = new OverflowMenuViewModel(
            FakeLocalizer.Create(),
            new FileMenuCommands(new SwitchableCommand(true), new SwitchableCommand(true), new SwitchableCommand(true), new SwitchableCommand(true), new SwitchableCommand(true), _ => new SwitchableCommand(true)),
            shell.EditCommandsForTests,
            shell.ObjectCommandsForTests,
            shell.PathCommandsForTests,
            null,
            shell.LiveShapeCommands);

        var live = menu.Items.Single(item => item.PlainHeader == "Path").Children.Single(item => item.PlainHeader == "Live Shape");

        Assert.Equal(["Make", "Add to", "Remove", "Expand", "Release"], live.Children.Select(item => item.PlainHeader));
        Assert.Equal(4, live.Children[0].Children.Count);
    }

    [Fact]
    public void MenusWithoutLiveShapeCommands_ShowDisabledItems()
    {
        var disabled = LiveShapeMenuCommands.Disabled;

        Assert.False(disabled.MakeUnion.CanExecute(null));
        Assert.False(disabled.Release.CanExecute(null));
    }
}
