using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the items of the Live Shape submenu do. A command is disabled while it cannot run.</summary>
internal sealed record LiveShapeMenuCommands(
    ICommand MakeUnion,
    ICommand MakeDifference,
    ICommand MakeIntersection,
    ICommand MakeExclusion,
    ICommand AddUnion,
    ICommand AddDifference,
    ICommand AddIntersection,
    ICommand AddExclusion,
    ICommand Remove,
    ICommand Expand,
    ICommand Release)
{
    /// <summary>Eleven commands that can never run, for a menu that has no real ones (a test, or a caller that does not offer live shapes).</summary>
    public static LiveShapeMenuCommands Disabled { get; } = CreateDisabled();

    private static LiveShapeMenuCommands CreateDisabled()
    {
        ICommand None() => new RelayCommand(() => { }, () => false);
        return new LiveShapeMenuCommands(None(), None(), None(), None(), None(), None(), None(), None(), None(), None(), None());
    }
}
