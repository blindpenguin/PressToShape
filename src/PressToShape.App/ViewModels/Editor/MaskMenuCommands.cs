using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the items of the Mask menu do. A command is disabled while it cannot run.</summary>
internal sealed record MaskMenuCommands(
    ICommand MakeClipping,
    ICommand MakeOpacity,
    ICommand MakeClipGroup,
    ICommand Add,
    ICommand Remove,
    ICommand Release)
{
    /// <summary>Commands that can never run, for a menu that has no real ones.</summary>
    public static MaskMenuCommands Disabled { get; } = CreateDisabled();

    private static MaskMenuCommands CreateDisabled()
    {
        ICommand None() => new RelayCommand(() => { }, () => false);
        return new MaskMenuCommands(None(), None(), None(), None(), None(), None());
    }
}
