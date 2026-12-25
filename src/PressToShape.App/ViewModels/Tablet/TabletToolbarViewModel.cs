using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using Material.Icons;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// The compact toolbar of the tablet layout: the gallery button, the name of the drawing, undo and redo,
/// Duplicate and Delete, the icons that open the panel, the zoom, and the "..." button. Everything else of the desktop toolbar and
/// menu bar is in the actions panel that it opens.
/// </summary>
internal sealed class TabletToolbarViewModel : ViewModelBase
{
    private readonly EditorShellViewModel _shell;

    public TabletToolbarViewModel(
        ILocalizer localizer,
        EditorShellViewModel shell,
        ICommand undo,
        ICommand redo,
        ActionsPanelViewModel actions,
        TabletPanelViewModel panel,
        ICommand gallery)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(undo);
        ArgumentNullException.ThrowIfNull(redo);
        _shell = shell ?? throw new ArgumentNullException(nameof(shell));
        Actions = actions ?? throw new ArgumentNullException(nameof(actions));
        ArgumentNullException.ThrowIfNull(panel);

        GalleryButton = new ToolbarButtonViewModel(localizer, N("Gallery"), MaterialIconKind.ViewGridOutline, gallery ?? throw new ArgumentNullException(nameof(gallery)));
        UndoButton = new ToolbarButtonViewModel(localizer, N("Undo"), MaterialIconKind.Undo, undo);
        RedoButton = new ToolbarButtonViewModel(localizer, N("Redo"), MaterialIconKind.Redo, redo);
        DuplicateButton = new ToolbarButtonViewModel(localizer, N("Duplicate"), MaterialIconKind.ContentCopy, shell.DuplicateCommand);
        DeleteButton = new ToolbarButtonViewModel(localizer, N("Delete"), MaterialIconKind.TrashCanOutline, shell.DeleteCommand);
        PanelButtons =
        [
            new PanelButtonViewModel(localizer, InspectorTab.Properties, N("Properties"), MaterialIconKind.TuneVariant, panel),
            new PanelButtonViewModel(localizer, InspectorTab.Layers, N("Layers"), MaterialIconKind.LayersOutline, panel),
            new PanelButtonViewModel(localizer, InspectorTab.History, N("History"), MaterialIconKind.History, panel),
        ];

        // The toolbar lives as long as the shell, so these subscriptions are never removed.
        _shell.PropertyChanged += OnShellChanged;
    }

    /// <summary>The name of the open drawing.</summary>
    public string DocumentTitle => _shell.DocumentName;

    /// <summary>Saves the drawing and shows the gallery.</summary>
    public ToolbarButtonViewModel GalleryButton { get; }

    public ToolbarButtonViewModel UndoButton { get; }

    public ToolbarButtonViewModel RedoButton { get; }

    /// <summary>Duplicates the selection. Enabled only while something is selected.</summary>
    public ToolbarButtonViewModel DuplicateButton { get; }

    /// <summary>Deletes the selection (one undo step). Enabled only while something is selected.</summary>
    public ToolbarButtonViewModel DeleteButton { get; }

    /// <summary>The icons that open the panel: Properties, Layers, History.</summary>
    public IReadOnlyList<PanelButtonViewModel> PanelButtons { get; }

    /// <summary>The actions panel that the "..." button opens.</summary>
    public ActionsPanelViewModel Actions { get; }

    private void OnShellChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorShellViewModel.DocumentName) or null or "")
        {
            OnPropertyChanged(nameof(DocumentTitle));
        }
    }
}
