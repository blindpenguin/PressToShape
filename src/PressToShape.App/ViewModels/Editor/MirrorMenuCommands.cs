using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the items of the Mirror menu do. A command is disabled while it cannot run.</summary>
internal sealed record MirrorMenuCommands(
    ICommand Make,
    ICommand MakeCentered,
    ICommand Add,
    ICommand Remove,
    ICommand SwapFirst,
    ICommand SwapSecond,
    ICommand Expand,
    ICommand Release)
{
    /// <summary>Commands that can never run, for a menu that has no real ones.</summary>
    public static MirrorMenuCommands Disabled { get; } = CreateDisabled();

    private static MirrorMenuCommands CreateDisabled()
    {
        ICommand None() => new RelayCommand(() => { }, () => false);
        return new MirrorMenuCommands(None(), None(), None(), None(), None(), None(), None(), None());
    }
}
