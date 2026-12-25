using System.Linq;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorMenuTests
{
    [Fact]
    public void MakeMirrorCommand_FollowsTheSelectionAndRuns()
    {
        var shell = new TestShell();
        Assert.False(shell.MirrorCommands.Make.CanExecute(null));
        var square = MirrorFixture.Square;
        shell.State.Edit(Core.History.HistoryStepType.DrawRectangle, document => document.AddShape(shell.State.ActiveLayerId, square));
        shell.State.Select(square.Id);
        shell.State.ActiveTool = Tool.Rectangle;
        shell.State.Select(square.Id);
        Assert.True(shell.MirrorCommands.Make.CanExecute(null));

        shell.MirrorCommands.Make.Execute(null);

        Assert.Equal(Tool.Select, shell.State.ActiveTool);
        Assert.True(shell.MirrorCommands.Expand.CanExecute(null));
        Assert.True(shell.MirrorCommands.SwapFirst.CanExecute(null));
        Assert.False(shell.MirrorCommands.SwapSecond.CanExecute(null));
    }

    private static readonly string[] Names =
        ["Mirror", "Add to Mirror", "Remove from Mirror", "Swap Side (Axis 1)", "Swap Side (Axis 2)", "Expand Mirror", "Release Mirror"];

    [Fact]
    public void MirrorMenu_HasAllCommands()
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

        var menu = shell.MenuBar.Menus.Single(item => item.PlainHeader == "Mirror");

        Assert.Equal([Names[0], "Mirror at Center", .. Names[1..]], menu.Children.Where(item => item.Command is not null).Select(item => item.PlainHeader));
        Assert.Contains(shell.Toolbar.TransformActions, button => button.Name == "Mirror");
    }

    [Fact]
    public void TabletPanel_HasTheSameCommands()
    {
        var shell = new ViewModels.Tablet.TabletShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), new ViewModels.Tablet.MessageDialogHost(), new FakeDrawingLibrary());

        var section = shell.Actions.Tabs.SelectMany(tab => tab.Sections).Single(s => s.Title == "Mirror");

        Assert.Equal([Names[0], "Mirror at Center", .. Names[1..]], section.Actions.Select(action => action.Label));
    }
}
