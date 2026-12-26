using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class ActionsPanelViewModelTests
{
    /// <summary>A panel on a real tablet shell, with every command group of the shell.</summary>
    private static ActionsPanelViewModel OnShell(out TabletShellViewModel shell, ILocalizer? localizer = null)
    {
        shell = new TabletShellViewModel(new FakeShutdown(), localizer ?? FakeLocalizer.Create(), TestFileServices.Create(), new MessageDialogHost(), new FakeDrawingLibrary());
        return shell.Actions;
    }

    private static ActionViewModel Find(ActionsPanelViewModel panel, int tab, string label) =>
        panel.Tabs[tab].Actions.First(a => a.Label == label);

    [Fact]
    public void Tabs_AreTheSixTabsInOrder()
    {
        var panel = OnShell(out _);

        Assert.Equal(["File", "Edit", "Object", "Path", "Shapes & Masks", "Patterns"], panel.Tabs.Select(t => t.Title));
    }

    [Theory]
    [InlineData(0, "Document: New|Save a Copy…|Import Image…|Export…|Document Settings…;App: Preferences…;Language: English|Deutsch")]
    [InlineData(1, "Clipboard: Cut|Copy|Paste|Paste in Place|Copy Appearance|Paste Appearance|Duplicate|Delete;Selection: Select All|Deselect")]
    [InlineData(2, "Group: Group|Ungroup;Arrange: Bring to Front|Bring Forward|Send Backward|Send to Back;Move to layer: To Layer Above|To Layer Below;Lock and hide: Lock|Unlock All|Hide|Show All")]
    [InlineData(3, "Convert: Convert Object to Path|Convert Text to Path|Stroke to Path;Boolean: Union|Difference|Intersection|Exclusion;Combine: Combine|Break Apart;Edit path: Reverse Direction|Simplify")]
    [InlineData(4, "Live Shape: Make: Union|Difference|Intersection|Exclusion;Live Shape: Add to: Union|Difference|Intersection|Exclusion;Live Shape: Remove|Expand|Release;Mask: Make Clipping Mask|Make Opacity Mask|Clip to Bottom Shape|Add to Mask|Remove from Mask|Release Mask")]
    [InlineData(5, "Generator: Make Generator|Add to Generator|Remove from Generator|Shuffle|Expand Generator|Release Generator|Generator Bar;Mirror: Mirror|Mirror at Center|Add to Mirror|Remove from Mirror|Swap Side (Axis 1)|Swap Side (Axis 2)|Expand Mirror|Release Mirror")]
    public void Tab_HasTheHeadingsAndCommandsInOrder(int tab, string expected)
    {
        var panel = OnShell(out _);

        var actual = string.Join(";", panel.Tabs[tab].Sections.Select(s => $"{s.Title}: {string.Join("|", s.Actions.Select(a => a.Label))}"));

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Buttons_RunTheCommandsTheyAreNamedAfter()
    {
        var commands = Enumerable.Range(0, 50).Select(_ => new SwitchableCommand(true)).ToArray();
        var next = 0;
        SwitchableCommand Next(Dictionary<string, SwitchableCommand> map, string label) => map[label] = commands[next++];

        var map = new Dictionary<string, SwitchableCommand>();
        var other = new SwitchableCommand(true);
        var files = new FileMenuCommands(Next(map, "0:New"), other, other, other, Next(map, "0:Export…"), Next(map, "0:Document Settings…"), _ => other, other);
        var saveCopy = Next(map, "0:Save a Copy…");
        var edit = new EditMenuCommands(Next(map, "1:Cut"), Next(map, "1:Copy"), Next(map, "1:Paste"), Next(map, "1:Paste in Place"), Next(map, "1:Copy Appearance"), Next(map, "1:Paste Appearance"), Next(map, "1:Duplicate"), Next(map, "1:Delete"), Next(map, "1:Select All"), Next(map, "1:Deselect"));
        var unused = new SwitchableCommand(false);
        var objects = new ObjectMenuCommands(Next(map, "2:Group"), Next(map, "2:Ungroup"), Next(map, "2:Bring to Front"), Next(map, "2:Bring Forward"), Next(map, "2:Send Backward"), Next(map, "2:Send to Back"), Next(map, "2:Lock"), Next(map, "2:Unlock All"), Next(map, "2:Hide"), Next(map, "2:Show All"), unused, unused, unused, unused, unused, unused, unused, unused, unused, unused, unused, unused, ObjectMenuCommands.Disabled.CropImage);
        var paths = new PathMenuCommands(Next(map, "3:Union"), Next(map, "3:Difference"), Next(map, "3:Intersection"), Next(map, "3:Exclusion"), Next(map, "3:Combine"), Next(map, "3:Break Apart"), Next(map, "3:Convert Object to Path"), Next(map, "3:Reverse Direction"), Next(map, "3:Convert Text to Path"), Next(map, "3:Stroke to Path"), Next(map, "3:Simplify"));
        var panel = new ActionsPanelViewModel(FakeLocalizer.Create(), files, edit, objects, paths, saveCopy: saveCopy);

        foreach (var (key, command) in map)
        {
            var parts = key.Split(':', 2);
            Find(panel, int.Parse(parts[0], CultureInfo.InvariantCulture), parts[1]).Command.Execute(null);

            Assert.True(command.Executions == 1, key);
        }
    }

    [Fact]
    public void Toggle_OpensAndCloses()
    {
        var panel = OnShell(out _);

        panel.ToggleCommand.Execute(null);
        Assert.True(panel.IsOpen);

        panel.ToggleCommand.Execute(null);
        Assert.False(panel.IsOpen);
    }

    [Fact]
    public void Reopening_ShowsTheTabThatWasUsedLast()
    {
        var panel = OnShell(out _);
        Assert.Same(panel.Tabs[0], panel.CurrentTab);

        panel.ToggleCommand.Execute(null);
        panel.SelectTabCommand.Execute(panel.Tabs[3]);
        panel.Close();
        panel.ToggleCommand.Execute(null);

        Assert.Same(panel.Tabs[3], panel.CurrentTab);
        Assert.Equal([false, false, false, true, false, false], panel.Tabs.Select(t => t.IsCurrent));
    }

    [Fact]
    public void RunningACommand_ClosesThePanel()
    {
        var panel = OnShell(out _);
        panel.ToggleCommand.Execute(null);

        Find(panel, 1, "Select All").Command.Execute(null);

        Assert.False(panel.IsOpen);
    }

    [Fact]
    public void ChoosingALanguage_SwitchesAndMarksIt_AndTranslatesTheTexts()
    {
        var german = new Dictionary<string, string> { ["_File"] = "_Datei", ["Document"] = "Dokument" };
        var localizer = FakeLocalizer.Create("en", german);
        var panel = OnShell(out _, localizer);

        Find(panel, 0, "Deutsch").Command.Execute(null);

        Assert.Equal("de", localizer.LanguageCode);
        Assert.True(Find(panel, 0, "Deutsch").IsChecked);
        Assert.False(Find(panel, 0, "English").IsChecked);
        Assert.Equal("Datei", panel.Tabs[0].Title);
        Assert.Equal("Dokument", panel.Tabs[0].Sections[0].Title);
    }

    [Fact]
    public void GeneratorBar_ShowsItsSwitch_AndChangesIt()
    {
        var bar = new GeneratorBarPreferences(new MemorySettingsStore());
        var none = new SwitchableCommand(false);
        var files = new FileMenuCommands(none, none, none, none, none, none, _ => none, none);
        var edit = new EditMenuCommands(none, none, none, none, none, none, none, none, none, none);
        var panel = new ActionsPanelViewModel(FakeLocalizer.Create(), files, edit, ObjectMenuCommands.Disabled, PathMenuCommands.Disabled, bar: bar);
        var before = bar.ShowBar;

        Find(panel, 5, "Generator Bar").Command.Execute(null);

        Assert.Equal(!before, bar.ShowBar);
        Assert.Equal(bar.ShowBar, Find(panel, 5, "Generator Bar").IsChecked);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new ActionsPanelViewModel(null!, null!, null!, null!, null!));
    }
}
