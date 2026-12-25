using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Tablet;
using Xunit;

namespace PressToShape.App.Tests;

// A user must not meet a menu entry that does nothing: these walk the menus of the real shells.
public class MenuCompletenessTests
{
    // Not a command but a note, shown while there are no recent files.
    private const string NoRecentFiles = "(No recent files)";

    private static IReadOnlyList<MenuItemViewModel> DesktopMenus() =>
        new DesktopShellViewModel(
            new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), new HelpServices(new FakeUriLauncher(), new AvaloniaAboutDialogs(() => null))).MenuBar.Menus;

    private static IReadOnlyList<MenuItemViewModel> TabletMenu() =>
        new TabletShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), new MessageDialogHost()).OverflowMenu.Items;

    private static IEnumerable<MenuItemViewModel> All(IEnumerable<MenuItemViewModel> items) =>
        items.SelectMany(item => All(item.Children).Prepend(item));

    private static void AssertEveryEntryDoesSomething(IReadOnlyList<MenuItemViewModel> menus)
    {
        var dead = All(menus)
            .Where(item => !item.IsSeparator && item.Children.Count == 0 && item.Command is null && item.PlainHeader != NoRecentFiles)
            .Select(item => item.PlainHeader);

        Assert.Empty(dead);
    }

    private static void AssertNoStraySeparators(IReadOnlyList<MenuItemViewModel> items)
    {
        Assert.False(items[0].IsSeparator);
        Assert.False(items[^1].IsSeparator);
        Assert.DoesNotContain(items.Zip(items.Skip(1)), pair => pair.First.IsSeparator && pair.Second.IsSeparator);
        foreach (var item in items.Where(item => item.Children.Count > 0))
        {
            AssertNoStraySeparators(item.Children);
        }
    }

    [Fact]
    public void DesktopMenuBar_EveryEntry_HasACommand() => AssertEveryEntryDoesSomething(DesktopMenus());

    [Fact]
    public void TabletOverflowMenu_EveryEntry_HasACommand() => AssertEveryEntryDoesSomething(TabletMenu());

    [Fact]
    public void DesktopMenuBar_HasNoStraySeparators() => AssertNoStraySeparators(DesktopMenus());

    [Fact]
    public void TabletOverflowMenu_HasNoStraySeparators() => AssertNoStraySeparators(TabletMenu());
}
