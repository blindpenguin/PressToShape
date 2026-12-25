using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// What the Group, Arrange, Lock, Hide, Transform and Align items of the Object menu do. A command is disabled while it would change nothing,
/// and while a drag, a text edit or a background computation is in progress (the transform and align commands).
/// </summary>
internal sealed record ObjectMenuCommands(
    ICommand Group,
    ICommand Ungroup,
    ICommand BringToFront,
    ICommand BringForward,
    ICommand SendBackward,
    ICommand SendToBack,
    ICommand Lock,
    ICommand UnlockAll,
    ICommand Hide,
    ICommand ShowAll,
    ICommand RotateClockwise,
    ICommand RotateCounterclockwise,
    ICommand FlipHorizontal,
    ICommand FlipVertical,
    ICommand AlignLeft,
    ICommand AlignCenter,
    ICommand AlignRight,
    ICommand AlignTop,
    ICommand AlignMiddle,
    ICommand AlignBottom,
    ICommand DistributeHorizontally,
    ICommand DistributeVertically,
    ICommand CropImage)
{
    /// <summary>Commands that can never run, for a view that has no real ones (a test, or a caller that does not offer the Object menu commands).</summary>
    public static ObjectMenuCommands Disabled { get; } = CreateDisabled();

    private static ObjectMenuCommands CreateDisabled()
    {
        ICommand None() => new RelayCommand(() => { }, () => false);
        return new ObjectMenuCommands(
            None(), None(), None(), None(), None(), None(), None(), None(), None(), None(),
            None(), None(), None(), None(), None(), None(), None(), None(), None(), None(), None(), None(), None());
    }
}
