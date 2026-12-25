using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Tablet;
using Xunit;

namespace PressToShape.App.Tests;

public class ActionsTabViewModelTests
{
    private static ActionViewModel Single(ILocalizer localizer, MenuItemViewModel item, System.Action? close = null) =>
        new ActionsTabViewModel(localizer, l => l.T("_Edit"), close ?? (() => { }), new ActionsSectionDefinition(l => l.T("Clipboard"), item))
            .Actions.Single();

    [Fact]
    public void Command_WhenRun_ClosesBeforeItRunsTheItem()
    {
        var localizer = FakeLocalizer.Create();
        var command = new SwitchableCommand(true);
        var executionsAtClose = -1;
        var action = Single(localizer, MenuItemViewModel.Item(localizer, "_Copy", null, command), () => executionsAtClose = command.Executions);

        action.Command.Execute(null);

        Assert.Equal(0, executionsAtClose);
        Assert.Equal(1, command.Executions);
    }

    [Fact]
    public void Command_WhenTheItemCannotRun_CannotRun()
    {
        var localizer = FakeLocalizer.Create();
        var action = Single(localizer, MenuItemViewModel.Item(localizer, "_Copy", null, new SwitchableCommand(false)));

        Assert.False(action.Command.CanExecute(null));
    }

    [Fact]
    public void Command_WhenAvailabilityChanges_RaisesCanExecuteChanged()
    {
        var localizer = FakeLocalizer.Create();
        var command = new SwitchableCommand(false);
        var action = Single(localizer, MenuItemViewModel.Item(localizer, "_Copy", null, command));
        var raised = 0;
        action.Command.CanExecuteChanged += (_, _) => raised++;

        command.Set(true);

        Assert.Equal(1, raised);
        Assert.True(action.Command.CanExecute(null));
    }

    [Fact]
    public void IsChecked_WhenTheItemIsRefreshed_Follows()
    {
        var localizer = FakeLocalizer.Create();
        var isChecked = false;
        var item = MenuItemViewModel.Toggle(localizer, "Generator _Bar", null, new SwitchableCommand(true), () => isChecked);
        var action = Single(localizer, item);
        var changed = new List<string?>();
        action.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        isChecked = true;
        item.RefreshChecked();

        Assert.True(action.IsCheckable);
        Assert.True(action.IsChecked);
        Assert.Contains(nameof(ActionViewModel.IsChecked), changed);
    }

    [Fact]
    public void Texts_WhenTheLanguageChanges_AreTranslatedWithoutMnemonics()
    {
        var localizer = FakeLocalizer.Create("en", new Dictionary<string, string> { ["_Edit"] = "_Bearbeiten", ["Clipboard"] = "Zwischenablage", ["_Copy"] = "_Kopieren" });
        var tab = new ActionsTabViewModel(localizer, l => l.T("_Edit"), () => { }, new ActionsSectionDefinition(l => l.T("Clipboard"), MenuItemViewModel.Item(localizer, "_Copy")));

        localizer.SetLanguage("de");

        Assert.Equal("Bearbeiten", tab.Title);
        Assert.Equal("Zwischenablage", tab.Sections.Single().Title);
        Assert.Equal("Kopieren", tab.Actions.Single().Label);
    }

    [Fact]
    public void AccessibleName_WhenTheTabHasTheLabelTwice_StartsWithTheHeading()
    {
        var localizer = FakeLocalizer.Create();
        var tab = new ActionsTabViewModel(
            localizer,
            l => l.T("Shapes & Masks"),
            () => { },
            new ActionsSectionDefinition(l => l.T("Live Shape: Make"), MenuItemViewModel.Item(localizer, "_Union")),
            new ActionsSectionDefinition(l => l.T("Live Shape: Add to"), MenuItemViewModel.Item(localizer, "_Union"), MenuItemViewModel.Item(localizer, "_Remove")));

        Assert.Equal(["Live Shape: Make: Union", "Live Shape: Add to: Union", "Remove"], tab.Actions.Select(a => a.AccessibleName));
    }
}
