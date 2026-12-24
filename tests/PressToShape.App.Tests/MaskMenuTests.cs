using System.Linq;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskMenuTests
{
    private static readonly string[] Names =
        ["Make Clipping Mask", "Make Opacity Mask", "Clip to Bottom Shape", "Add to Mask", "Remove from Mask", "Release Mask"];

    private sealed class NoShutdown : Services.IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    [Fact]
    public void MakeClippingMaskCommand_FollowsTheSelectionAndRuns()
    {
        var shell = new TestShell();
        var boxes = new[] { new RectangleShape { Width = 40, Height = 40 }, new RectangleShape { Width = 20, Height = 20 } };
        shell.State.Edit(Core.History.HistoryStepType.DrawRectangle, document => document.AddShapes(shell.State.ActiveLayerId, boxes));
        Assert.False(shell.MaskCommands.MakeClipping.CanExecute(null));
        shell.State.SetSelection([boxes[0].Id, boxes[1].Id]);
        Assert.True(shell.MaskCommands.MakeClipping.CanExecute(null));

        shell.MaskCommands.MakeClipping.Execute(null);

        Assert.Equal(Tool.Select, shell.State.ActiveTool);
        Assert.True(shell.MaskCommands.Release.CanExecute(null));
        Assert.False(shell.MaskCommands.Add.CanExecute(null));
    }

    [Fact]
    public void ObjectMenu_HasTheMaskCommands()
    {
        var shell = new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

        var menu = shell.MenuBar.Menus.Single(item => item.PlainHeader == "Object").Children.Single(item => item.PlainHeader == "Mask");

        Assert.Equal(Names, menu.Children.Where(item => item.Command is not null).Select(item => item.PlainHeader));
    }

    [Fact]
    public void TabletOverflow_HasTheSameCommands()
    {
        var shell = new ViewModels.Tablet.TabletShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), new ViewModels.Tablet.MessageDialogHost());

        var menu = shell.OverflowMenu.Items.Single(item => item.PlainHeader == "Mask");

        Assert.Equal(Names, menu.Children.Select(item => item.PlainHeader));
    }
}
