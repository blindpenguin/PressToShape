using System;
using System.Collections.Generic;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the items of the palette menu do. A command is disabled while it cannot run.</summary>
/// <param name="Load">Loads the stored palette whose name is the parameter.</param>
/// <param name="StoredNames">The names for the Load submenu, read when the menu opens.</param>
internal sealed record PaletteMenuCommands(ICommand Import, ICommand Export, ICommand Load, ICommand Save, Func<IReadOnlyList<string>> StoredNames)
{
    /// <summary>Commands that can never run, for a menu that has no real ones.</summary>
    public static PaletteMenuCommands Disabled { get; } = CreateDisabled();

    private static PaletteMenuCommands CreateDisabled()
    {
        ICommand None() => new RelayCommand(() => { }, () => false);
        return new PaletteMenuCommands(None(), None(), None(), None(), () => []);
    }
}
