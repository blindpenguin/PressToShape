using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PressToShape.App.Services;
using PressToShape.App.ViewModels;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

// The shortcut page of the manual must list exactly the shortcuts the menu shows and the tool keys.
public class ShortcutPageTests
{
    [Fact]
    public void MenuTable_HasExactlyTheMenuShortcuts()
    {
        var help = new HelpServices(new FakeUriLauncher(), new AvaloniaAboutDialogs(() => null));
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), help);

        var expected = shell.MenuBar.Menus.SelectMany(menu => Shortcuts(menu, string.Empty)).Order(StringComparer.Ordinal);

        Assert.Equal(expected, Table("menu"));
    }

    [Fact]
    public void ToolTable_HasExactlyTheToolKeys()
    {
        var expected = ToolDefinitions.All
            .Where(tool => tool.ShortcutKey is not null)
            .Select(tool => $"{tool.Name} | {tool.ShortcutKey}")
            .Order(StringComparer.Ordinal);

        Assert.Equal(expected, Table("tools"));
    }

    private static IEnumerable<string> Shortcuts(MenuItemViewModel item, string parent)
    {
        var path = parent + item.Header.Replace("_", string.Empty, StringComparison.Ordinal);
        if (item.Gesture is { } gesture)
        {
            yield return $"{path} | {gesture}";
        }

        foreach (var child in item.Children.SelectMany(child => Shortcuts(child, path + " > ")))
        {
            yield return child;
        }
    }

    // The rows "| name | `key` |" between the marker of a table and the end marker, without the two header lines.
    private static IEnumerable<string> Table(string name)
    {
        var lines = File.ReadAllLines(Path.Combine(RepoPaths.Root, "docs", "manual", "shortcuts.md"));
        var rows = lines
            .SkipWhile(line => line != $"<!-- shortcuts:{name} -->")
            .Skip(1)
            .TakeWhile(line => line != "<!-- /shortcuts -->")
            .Where(line => line.StartsWith('|'))
            .Skip(2)
            .Select(line => line.Split('|', StringSplitOptions.RemoveEmptyEntries).Select(cell => cell.Trim().Trim('`')))
            .Select(cells => string.Join(" | ", cells));
        return rows.Order(StringComparer.Ordinal);
    }
}
