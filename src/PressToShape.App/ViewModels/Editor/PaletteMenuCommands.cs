using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the items of the palette menu do. A command is disabled while it cannot run.</summary>
internal sealed record PaletteMenuCommands(ICommand Import, ICommand Export)
{
    /// <summary>Commands that can never run, for a menu that has no real ones.</summary>
    public static PaletteMenuCommands Disabled { get; } = CreateDisabled();

    private static PaletteMenuCommands CreateDisabled()
    {
        ICommand None() => new RelayCommand(() => { }, () => false);
        return new PaletteMenuCommands(None(), None());
    }
}
