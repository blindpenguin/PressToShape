using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>One palette of the list of the Palettes page.</summary>
internal sealed record PaletteItem(string Name, IReadOnlyList<Color> Colors, bool IsBuiltIn, bool IsDefault);

/// <summary>
/// The Palettes page of the settings. It edits its own copy of the stored palettes, which <see cref="SaveAsync"/> writes after OK. Cancel
/// just drops the copy.
/// </summary>
internal sealed partial class PalettesSettingsPageViewModel : LocalizedViewModel
{
    private readonly PaletteSettingsServices _services;
    private readonly PaletteLibrary _library;

    public PalettesSettingsPageViewModel(PaletteSettingsServices services, ILocalizer localizer)
        : base(localizer)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
        _library = new PaletteLibrary(services.Store, localizer);
        Show(_library.Default.Name);
    }

    public bool HasChanges => _library.HasChanges;

    [ObservableProperty]
    public partial IReadOnlyList<PaletteItem> Items { get; private set; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SetDefaultCommand), nameof(RenameCommand), nameof(DuplicateCommand), nameof(DeleteCommand), nameof(RemoveColorCommand))]
    [NotifyPropertyChangedFor(nameof(CanAddColor), nameof(CanChangeColor))]
    public partial PaletteItem? Selected { get; set; }

    /// <summary>The place of the selected color in the selected palette, or -1.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveColorCommand))]
    [NotifyPropertyChangedFor(nameof(SelectedColor), nameof(CanChangeColor))]
    public partial int SelectedColorIndex { get; set; } = -1;

    public Color? SelectedColor =>
        Selected is { } palette && SelectedColorIndex >= 0 && SelectedColorIndex < palette.Colors.Count ? palette.Colors[SelectedColorIndex] : null;

    public bool CanAddColor => Selected is { IsBuiltIn: false };

    public bool CanChangeColor => CanAddColor && SelectedColor is not null;

    private bool HasSelection => Selected is not null;

    private bool CanSetDefault => Selected is { IsDefault: false };

    /// <summary>Adds the color to the selected palette and selects it. A color the palette has is only selected.</summary>
    public void AddColor(Color color)
    {
        if (CanAddColor && Selected is { } palette)
        {
            ShowColors(palette.Name, [.. palette.Colors, color], color);
        }
    }

    /// <summary>Gives the selected color another value. A value the palette has already is only selected, so that no swatch disappears.</summary>
    public void ChangeColor(Color color)
    {
        if (!CanChangeColor || Selected is not { } palette)
        {
            return;
        }

        var colors = palette.Colors.ToList();
        if (!colors.Contains(color))
        {
            colors[SelectedColorIndex] = color;
        }

        ShowColors(palette.Name, colors, color);
    }

    [RelayCommand(CanExecute = nameof(CanChangeColor))]
    private void RemoveColor()
    {
        if (Selected is { } palette)
        {
            var colors = palette.Colors.ToList();
            colors.RemoveAt(SelectedColorIndex);
            _library.SetColors(palette.Name, colors);
            Show(palette.Name);
        }
    }

    [RelayCommand(CanExecute = nameof(CanSetDefault))]
    private void SetDefault()
    {
        if (Selected is { } palette && _library.SetDefault(palette.Name))
        {
            Show(palette.Name);
        }
    }

    [RelayCommand(CanExecute = nameof(CanAddColor))]
    private async Task RenameAsync()
    {
        if (Selected is not { } palette
            || await _services.Messages.AskPaletteNameAsync(Localizer.T("Rename palette"), palette.Name) is not { } name)
        {
            return;
        }

        if (_library.Rename(palette.Name, name))
        {
            Show(PaletteLibrary.CleanName(name));
        }
        else
        {
            await _services.Messages.ShowErrorAsync(Format(Localizer.T("A palette named “{0}” already exists."), PaletteLibrary.CleanName(name)));
        }
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Duplicate()
    {
        if (Selected is { } palette && _library.Duplicate(palette.Name) is { } copy)
        {
            Show(copy);
        }
    }

    [RelayCommand(CanExecute = nameof(CanAddColor))]
    private void Delete()
    {
        if (Selected is { } palette && _library.Delete(palette.Name))
        {
            Show(_library.Default.Name);
        }
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        string? path;
        try
        {
            path = await _services.Dialogs.PickPaletteToOpenAsync();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await _services.Messages.ShowErrorAsync(Localizer.T("The file dialog could not be used."));
            return;
        }

        if (path is null)
        {
            return;
        }

        var fileName = DocumentFileService.FileName(path);
        PaletteReadResult result;
        try
        {
            result = PaletteFile.Read(await _services.Files.ReadAllBytesAsync(path, PaletteFile.MaxBytes));
        }
        catch (InvalidDataException)
        {
            await ShowImportErrorAsync(fileName, Localizer.T("The file is too large."));
            return;
        }
        catch (Exception ex) when (DocumentFileService.IsFileFailure(ex))
        {
            await ShowImportErrorAsync(fileName, Localizer.T("The file could not be read."));
            return;
        }
        finally
        {
            _services.Files.Release(path);
        }

        if (result.Error != PaletteReadError.None)
        {
            await ShowImportErrorAsync(fileName, PaletteFileService.ReasonOf(Localizer, result));
            return;
        }

        var name = PaletteLibrary.CleanName(result.Name) is { Length: > 0 } written ? written : PaletteLibrary.CleanName(Path.GetFileNameWithoutExtension(fileName));
        if (name.Length == 0)
        {
            name = Localizer.T("Untitled");
        }

        if (await StoredPaletteActions.AddAskingAsync(_library, _services.Messages, name, result.Colors))
        {
            // After Keep both the new palette is the last one, after Replace it has the name.
            Show(_library.All.Last().Colors.SequenceEqual(result.Colors) ? _library.All.Last().Name : name);
        }
    }

    /// <summary>Makes the built-in palette the default. No palette is deleted.</summary>
    public void RestoreDefaults()
    {
        _library.SetDefault(_library.BuiltIn.Name);
        Show(Selected?.Name ?? _library.BuiltIn.Name);
    }

    /// <summary>Writes the changes, and says so if that fails.</summary>
    public async Task SaveAsync()
    {
        try
        {
            _library.Save();
        }
        catch (IOException)
        {
            await _services.Messages.ShowErrorAsync(Localizer.T("The palettes could not be saved."));
        }
    }

    private void ShowColors(string name, IReadOnlyList<Color> colors, Color select)
    {
        _library.SetColors(name, colors);
        Show(name);
        SelectedColorIndex = Selected!.Colors.ToList().IndexOf(select);
    }

    // The list is made anew after every change, and the palette with this name is selected.
    private void Show(string name)
    {
        var standard = _library.Default.Name;
        SelectedColorIndex = -1;
        Items = [.. _library.All.Select(palette => new PaletteItem(palette.Name, palette.Colors, palette.IsBuiltIn, palette.Name == standard))];
        Selected = Items.FirstOrDefault(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)) ?? Items[0];
        OnPropertyChanged(nameof(HasChanges));
    }

    private Task ShowImportErrorAsync(string fileName, string reason) =>
        _services.Messages.ShowErrorAsync(Format(Localizer.T("Could not import “{0}”. {1}"), fileName, reason));

    private string Format(string pattern, params object[] arguments) => string.Format(Localizer.Culture, pattern, arguments);
}
