using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Desktop;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>What one heading of a tab holds. The title is looked up with the localizer each time, so it follows the language.</summary>
internal sealed record ActionsSectionDefinition(Func<ILocalizer, string> Title, params MenuItemViewModel[] Items);

/// <summary>One tab of the actions panel: its title and its headings with their buttons.</summary>
internal sealed partial class ActionsTabViewModel : LocalizedViewModel
{
    private readonly Func<ILocalizer, string> _title;

    public ActionsTabViewModel(ILocalizer localizer, Func<ILocalizer, string> title, Action close, params ActionsSectionDefinition[] sections)
        : base(localizer)
    {
        _title = title ?? throw new ArgumentNullException(nameof(title));
        ArgumentNullException.ThrowIfNull(close);
        ArgumentNullException.ThrowIfNull(sections);

        Sections = sections.Select(section => new ActionsSectionViewModel(localizer, section, this, close)).ToArray();
    }

    public string Title => MenuItemViewModel.RemoveMnemonic(_title(Localizer));

    /// <summary>Whether this is the tab that the panel shows. Set by the panel.</summary>
    [ObservableProperty]
    public partial bool IsCurrent { get; set; }

    public IReadOnlyList<ActionsSectionViewModel> Sections { get; }

    /// <summary>The buttons of all headings, in the order they are shown.</summary>
    public IEnumerable<ActionViewModel> Actions => Sections.SelectMany(section => section.Actions);
}

/// <summary>A heading of a tab with its buttons.</summary>
internal sealed class ActionsSectionViewModel : LocalizedViewModel
{
    private readonly Func<ILocalizer, string> _title;

    public ActionsSectionViewModel(ILocalizer localizer, ActionsSectionDefinition definition, ActionsTabViewModel tab, Action close)
        : base(localizer)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(tab);

        _title = definition.Title;
        Actions = definition.Items.Select(item => new ActionViewModel(localizer, item, tab, this, close)).ToArray();
    }

    public string Title => MenuItemViewModel.RemoveMnemonic(_title(Localizer));

    public IReadOnlyList<ActionViewModel> Actions { get; }
}

/// <summary>
/// One button of the actions panel. It takes its text, availability and check state from a menu item. Its command closes the panel and
/// then runs the command of the item, so that a dialog opens with the panel already gone.
/// </summary>
internal sealed class ActionViewModel : LocalizedViewModel
{
    private readonly MenuItemViewModel _item;
    private readonly ActionsTabViewModel _tab;
    private readonly ActionsSectionViewModel _section;

    public ActionViewModel(ILocalizer localizer, MenuItemViewModel item, ActionsTabViewModel tab, ActionsSectionViewModel section, Action close)
        : base(localizer)
    {
        _item = item ?? throw new ArgumentNullException(nameof(item));
        _tab = tab ?? throw new ArgumentNullException(nameof(tab));
        _section = section ?? throw new ArgumentNullException(nameof(section));
        ArgumentNullException.ThrowIfNull(close);

        var command = new RelayCommand(
            () =>
            {
                close();
                _item.Command?.Execute(null);
            },
            () => _item.IsEnabled);
        Command = command;

        // The buttons live as long as the shell, so this subscription is never removed.
        _item.PropertyChanged += (_, e) => OnItemChanged(command, e);
    }

    /// <summary>The menu item that gives the button its text, availability and check state.</summary>
    public MenuItemViewModel Item => _item;

    public string Label => _item.PlainHeader;

    /// <summary>The label, with the heading in front where the tab has the same label twice (Union and the other operations).</summary>
    public string AccessibleName => _tab.Actions.Count(action => action.Label == Label) > 1 ? $"{_section.Title}: {Label}" : Label;

    public bool IsCheckable => _item.IsCheckable;

    public bool IsChecked => _item.IsChecked;

    public IRelayCommand Command { get; }

    private void OnItemChanged(RelayCommand command, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(MenuItemViewModel.IsEnabled) or null or "")
        {
            command.NotifyCanExecuteChanged();
        }

        if (e.PropertyName is nameof(MenuItemViewModel.IsChecked) or null or "")
        {
            OnPropertyChanged(nameof(IsChecked));
        }
    }
}
