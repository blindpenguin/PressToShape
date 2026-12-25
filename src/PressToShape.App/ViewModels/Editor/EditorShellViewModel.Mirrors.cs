using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

// The commands of the Mirror menu. Like a generator, a mirror is worked on with Select.
internal partial class EditorShellViewModel
{
    public MirrorMenuCommands MirrorCommands { get; }

    internal Workspace.MirrorEditor Mirrors { get; }

    [RelayCommand(CanExecute = nameof(CanMakeMirror))]
    private Task MakeMirror() => WithSelectTool(Mirrors.MakeAsync);

    [RelayCommand(CanExecute = nameof(CanMakeMirror))]
    private Task MakeCenteredMirror() => WithSelectTool(Mirrors.MakeCenteredAsync);

    [RelayCommand(CanExecute = nameof(CanAddToMirror))]
    private Task AddToMirror() => WithSelectTool(Mirrors.AddAsync);

    [RelayCommand(CanExecute = nameof(CanRemoveFromMirror))]
    private Task RemoveFromMirror() => WithSelectTool(Mirrors.RemoveAsync);

    [RelayCommand(CanExecute = nameof(CanChangeMirror))]
    private Task SwapMirrorFirst() => SwapMirror(0);

    [RelayCommand(CanExecute = nameof(CanSwapMirrorSecond))]
    private Task SwapMirrorSecond() => SwapMirror(1);

    [RelayCommand(CanExecute = nameof(CanChangeMirror))]
    private Task ExpandMirror() => WithSelectTool(Mirrors.ExpandAsync);

    [RelayCommand(CanExecute = nameof(CanChangeMirror))]
    private Task ReleaseMirror() => WithSelectTool(Mirrors.ReleaseAsync);

    private Task SwapMirror(int axis) => WithSelectTool(() =>
    {
        Mirrors.SwapSide(axis);
        return Task.CompletedTask;
    });

    private bool CanMakeMirror() => Mirrors.CanMake;

    private bool CanAddToMirror() => Mirrors.CanAdd;

    private bool CanRemoveFromMirror() => Mirrors.CanRemove;

    private bool CanChangeMirror() => Mirrors.CanChange;

    private bool CanSwapMirrorSecond() => Mirrors.CanSwapSecond;

    private void NotifyMirrorCommands()
    {
        MakeMirrorCommand.NotifyCanExecuteChanged();
        MakeCenteredMirrorCommand.NotifyCanExecuteChanged();
        AddToMirrorCommand.NotifyCanExecuteChanged();
        RemoveFromMirrorCommand.NotifyCanExecuteChanged();
        SwapMirrorFirstCommand.NotifyCanExecuteChanged();
        SwapMirrorSecondCommand.NotifyCanExecuteChanged();
        ExpandMirrorCommand.NotifyCanExecuteChanged();
        ReleaseMirrorCommand.NotifyCanExecuteChanged();
    }
}
