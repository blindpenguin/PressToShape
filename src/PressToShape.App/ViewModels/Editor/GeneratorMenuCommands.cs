using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the items of the Generator menu do. A command is disabled while it cannot run.</summary>
internal sealed record GeneratorMenuCommands(
    ICommand Make,
    ICommand Add,
    ICommand Remove,
    ICommand Shuffle,
    ICommand Expand,
    ICommand Release)
{
    /// <summary>Commands that can never run, for a menu that has no real ones.</summary>
    public static GeneratorMenuCommands Disabled { get; } = CreateDisabled();

    private static GeneratorMenuCommands CreateDisabled()
    {
        ICommand None() => new RelayCommand(() => { }, () => false);
        return new GeneratorMenuCommands(None(), None(), None(), None(), None(), None());
    }
}
