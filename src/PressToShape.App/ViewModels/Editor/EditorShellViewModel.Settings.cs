using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The settings window of the shell.</summary>
internal abstract partial class EditorShellViewModel
{
    private bool _settingsOpen;
    private readonly PaletteSettingsServices? _paletteSettings;

    /// <summary>Whether the settings window can be opened: the platform has one, and none is open right now.</summary>
    private bool CanOpenSettings() => _settingsDialogs is not null && !_settingsOpen;

    /// <summary>Whether the settings have the autosave switch.</summary>
    protected virtual bool OffersAutosave => true;

    /// <summary>Opens the settings window on a copy of the settings. The values are applied only after OK.</summary>
    [RelayCommand(CanExecute = nameof(CanOpenSettings))]
    private async Task OpenSettingsAsync()
    {
        if (!CanOpenSettings())
        {
            return;
        }

        var viewModel = new SettingsViewModel(State.Snapping, _localizer, CultureInfo.CurrentUICulture, _showRulersByDefault, Autosave, _paletteSettings, State.Pen, _fileAssociation, _svgAssociation) { OffersAutosave = OffersAutosave };
        var accepted = false;
        viewModel.CloseRequested += (_, ok) => accepted = ok;

        _settingsOpen = true;
        OpenSettingsCommand.NotifyCanExecuteChanged();
        try
        {
            await _settingsDialogs!.ShowAsync(viewModel);
        }
        finally
        {
            _settingsOpen = false;
            OpenSettingsCommand.NotifyCanExecuteChanged();
        }

        if (accepted)
        {
            viewModel.Apply();
            await viewModel.SavePalettesAsync();
            await ApplyFileAssociationAsync(
                _fileAssociation, viewModel.OpenDrawingFiles,
                Localizer.N("PressToShape could not be set up to open .p2s files."), Localizer.N("The setup for opening .p2s files could not be removed."));
            await ApplyFileAssociationAsync(
                _svgAssociation, viewModel.OpenSvgFiles,
                Localizer.N("PressToShape could not be offered for .svg files."), Localizer.N("The offer for .svg files could not be removed."));
        }
    }

    // The system is only touched when the switch differs from what is registered. A failure shows the next time the window is opened.
    private async Task ApplyFileAssociationAsync(IFileAssociation? association, bool wanted, string notAdded, string notRemoved)
    {
        if (association is null || association.IsRegistered == wanted)
        {
            return;
        }

        if (wanted ? await association.RegisterAsync() : await association.UnregisterAsync())
        {
            return;
        }

        if (_messages is not null)
        {
            await _messages.ShowErrorAsync(_localizer.T(wanted ? notAdded : notRemoved));
        }
    }
}
