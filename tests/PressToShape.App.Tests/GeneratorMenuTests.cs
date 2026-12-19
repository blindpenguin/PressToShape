using System.Linq;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorMenuTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    private static DesktopShellViewModel Shell() => new(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

    private static MenuItemViewModel[] Items(DesktopShellViewModel shell) =>
        [.. shell.MenuBar.Menus.Single(menu => menu.PlainHeader == "Generator").Children.Where(item => item.Command is not null)];

    [Fact]
    public void GeneratorMenu_HasAllCommands() =>
        Assert.Equal(
            ["Make Generator", "Add to Generator", "Remove from Generator", "Shuffle", "Expand Generator", "Release Generator"],
            Items(Shell()).Select(item => item.PlainHeader));

    [Fact]
    public void GeneratorMenu_EnablementFollowsTheSelection()
    {
        var shell = Shell();
        var square = new RectangleShape { Width = 10, Height = 10 };
        shell.State.Document = shell.State.Document.AddShapes(shell.State.ActiveLayerId, [square]);
        var items = Items(shell);
        Assert.All(items, item => Assert.False(item.Command!.CanExecute(null)));

        shell.State.SetSelection([square.Id]);
        Assert.True(items[0].Command!.CanExecute(null));

        items[0].Command!.Execute(null);
        Assert.False(items[0].Command!.CanExecute(null));
        Assert.True(items[3].Command!.CanExecute(null));
        Assert.True(items[5].Command!.CanExecute(null));
    }
}
