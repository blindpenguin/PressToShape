using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.Core.Masking;

namespace PressToShape.App.ViewModels.Editor;

// The commands of the Mask menu. Like a mirror, a mask group is worked on with Select.
internal partial class EditorShellViewModel
{
    public MaskMenuCommands MaskCommands { get; }

    internal Workspace.MaskEditor Masks { get; }

    [RelayCommand(CanExecute = nameof(CanMakeMask))]
    private Task MakeClippingMask() => WithSelectTool(() => Masks.MakeAsync(MaskType.Clipping));

    [RelayCommand(CanExecute = nameof(CanMakeMask))]
    private Task MakeOpacityMask() => WithSelectTool(() => Masks.MakeAsync(MaskType.Opacity));

    [RelayCommand(CanExecute = nameof(CanMakeMask))]
    private Task MakeClipGroup() => WithSelectTool(() => Masks.MakeAsync(MaskType.Base));

    [RelayCommand(CanExecute = nameof(CanAddToMask))]
    private Task AddToMask() => WithSelectTool(Masks.AddAsync);

    [RelayCommand(CanExecute = nameof(CanRemoveFromMask))]
    private Task RemoveFromMask() => WithSelectTool(Masks.RemoveAsync);

    [RelayCommand(CanExecute = nameof(CanReleaseMask))]
    private Task ReleaseMask() => WithSelectTool(Masks.ReleaseAsync);

    private bool CanMakeMask() => Masks.CanMake;

    private bool CanAddToMask() => Masks.CanAdd;

    private bool CanRemoveFromMask() => Masks.CanRemove;

    private bool CanReleaseMask() => Masks.CanChange;

    private void NotifyMaskCommands()
    {
        MakeClippingMaskCommand.NotifyCanExecuteChanged();
        MakeOpacityMaskCommand.NotifyCanExecuteChanged();
        MakeClipGroupCommand.NotifyCanExecuteChanged();
        AddToMaskCommand.NotifyCanExecuteChanged();
        RemoveFromMaskCommand.NotifyCanExecuteChanged();
        ReleaseMaskCommand.NotifyCanExecuteChanged();
    }
}
