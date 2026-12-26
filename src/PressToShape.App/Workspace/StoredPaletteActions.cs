using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Loads a stored palette into the swatches of the drawing and stores the swatches as a palette.</summary>
internal sealed class StoredPaletteActions
{
    private readonly EditorState _state;
    private readonly IPaletteStore? _store;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly Func<string> _suggestedName;
    private readonly Action? _finishEditing;

    public StoredPaletteActions(EditorState state, IPaletteStore? store, IMessageDialogs messages, ILocalizer localizer, Func<string> suggestedName, Action? finishEditing = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _store = store;
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _suggestedName = suggestedName ?? throw new ArgumentNullException(nameof(suggestedName));
        _finishEditing = finishEditing;
    }

    /// <summary>Whether palettes can be stored on this device.</summary>
    public bool CanStore => _store is not null;

    /// <summary>The names of the palettes that can be loaded, the built-in one first.</summary>
    public IReadOnlyList<string> Names => [.. new PaletteLibrary(_store, _localizer).All.Select(palette => palette.Name)];

    /// <summary>
    /// Adds a palette to the library, and asks what to do if the name is taken. Returns false if the user cancels. The library is not saved.
    /// </summary>
    public static async Task<bool> AddAskingAsync(PaletteLibrary library, IMessageDialogs messages, string name, IReadOnlyCollection<Color> colors)
    {
        if (library.Add(name, colors))
        {
            return true;
        }

        if (library.Find(PaletteLibrary.CleanName(name)) is not { } taken)
        {
            return false;
        }

        return await messages.AskPaletteClashAsync(taken.Name, !taken.IsBuiltIn) switch
        {
            PaletteClashChoice.Replace => library.SetColors(taken.Name, colors),
            PaletteClashChoice.KeepBoth => library.Add(library.FreeName(name), colors),
            _ => false,
        };
    }

    /// <summary>Puts the colors of a stored palette into the swatches, as one undo step.</summary>
    public async Task LoadAsync(string name)
    {
        if (new PaletteLibrary(_store, _localizer).Find(name) is not { } palette)
        {
            return;
        }

        var replace = false;
        if (!_state.Document.Palette.IsEmpty)
        {
            var choice = await _messages.AskPaletteImportAsync(_localizer.T("Load palette"));
            if (choice == PaletteImportChoice.Cancel)
            {
                return;
            }

            replace = choice == PaletteImportChoice.Replace;
        }

        _finishEditing?.Invoke();
        _state.Edit(
            HistoryStepType.LoadPalette,
            document => replace ? document.ReplacePalette(palette.Colors) : document.AddSwatches(palette.Colors));
    }

    /// <summary>Asks for a name and stores the swatches under it.</summary>
    public async Task SaveAsync()
    {
        var colors = _state.Document.Palette;
        if (colors.IsEmpty || !CanStore)
        {
            return;
        }

        var name = await _messages.AskPaletteNameAsync(_localizer.T("Save palette"), _suggestedName());
        if (name is null)
        {
            return;
        }

        var library = new PaletteLibrary(_store, _localizer);
        if (!await AddAskingAsync(library, _messages, name, colors))
        {
            return;
        }

        try
        {
            library.Save();
        }
        catch (IOException)
        {
            await _messages.ShowErrorAsync(_localizer.T("The palettes could not be saved."));
        }
    }
}
