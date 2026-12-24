using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class MenuBarViewModelTransformTests
{
    private static readonly string[] CommandNames =
    [
        "rotate cw", "rotate ccw", "flip h", "flip v", "align left", "align center", "align right", "align top", "align middle", "align bottom",
        "distribute h", "distribute v",
    ];

    private static (MenuBarViewModel Menu, Dictionary<string, SwitchableCommand> Commands) Create()
    {
        var commands = CommandNames.ToDictionary(name => name, _ => new SwitchableCommand(false));
        var none = new SwitchableCommand(false);
        var localizer = FakeLocalizer.Create();
        var objects = new ObjectMenuCommands(
            none, none, none, none, none, none, none, none, none, none,
            commands["rotate cw"], commands["rotate ccw"], commands["flip h"], commands["flip v"],
            commands["align left"], commands["align center"], commands["align right"], commands["align top"], commands["align middle"], commands["align bottom"],
            commands["distribute h"], commands["distribute v"]);
        var state = new EditorState();
        var menu = new MenuBarViewModel(
            state,
            new NoShutdown(),
            localizer,
            _ => { },
            new PanelPreferences(new MemorySettingsStore()),
            () => { },
            new FileMenuCommands(none, none, none, none, none, _ => none),
            new EditMenuCommands(none, none, none, none, none, none, none, none),
            objects,
            new LayerMenuCommands(new LayerEditor(state, localizer)),
            new PathMenuCommands(none, none, none, none, none, none),
            new RecentFiles(new MemorySettingsStore()),
            none,
            none);
        return (menu, commands);
    }

    private static string Clean(string header) => header.Replace("_", string.Empty);

    private static MenuItemViewModel Find(MenuBarViewModel menu, string header) =>
        menu.Menus.SelectMany(m => new[] { m }.Concat(m.Descendants())).Single(item => Clean(item.Header) == header);

    [Theory]
    [InlineData("Rotate 90° Clockwise", "rotate cw", "Ctrl+]")]
    [InlineData("Rotate 90° Counterclockwise", "rotate ccw", "Ctrl+[")]
    [InlineData("Flip Horizontal", "flip h", "Ctrl+Shift+H")]
    [InlineData("Flip Vertical", "flip v", null)]
    [InlineData("Align Left", "align left", null)]
    [InlineData("Align Center", "align center", null)]
    [InlineData("Align Right", "align right", null)]
    [InlineData("Align Top", "align top", null)]
    [InlineData("Align Middle", "align middle", null)]
    [InlineData("Align Bottom", "align bottom", null)]
    [InlineData("Distribute Horizontally", "distribute h", null)]
    [InlineData("Distribute Vertically", "distribute v", null)]
    public void ObjectMenu_TransformAndAlignItems_RunTheirCommandAndFollowItsState(string header, string command, string? gesture)
    {
        var (menu, commands) = Create();
        var item = Find(menu, header);

        Assert.Equal(gesture, item.Gesture);
        Assert.False(item.IsEnabled);

        commands[command].Set(true);
        item.Command!.Execute(null);

        Assert.True(item.IsEnabled);
        Assert.Equal(1, commands[command].Executions);
    }

    [Fact]
    public void ObjectMenu_AlignSubmenu_HasTheSixAlignAndTheTwoDistributeItems()
    {
        var (menu, _) = Create();

        var align = Find(menu, "Align");

        Assert.Equal(
            new[]
            {
                "Align Left", "Align Center", "Align Right", "Align Top", "Align Middle", "Align Bottom", "-", "Distribute Horizontally", "Distribute Vertically",
            },
            align.Children.Select(item => item.IsSeparator ? "-" : Clean(item.Header)));
    }

    [Fact]
    public void ObjectMenu_AlignSubmenu_SitsRightAfterTransform()
    {
        var (menu, _) = Create();

        var objectMenu = menu.Menus.Single(m => Clean(m.Header) == "Object");

        Assert.Equal(["Transform", "Align", "Arrange"], objectMenu.Children.Take(3).Select(item => Clean(item.Header)));
    }

    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }
}
