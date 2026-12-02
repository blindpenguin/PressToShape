using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>Rotate 90°, flip, align and distribute. The Object menu, the toolbar, the Properties panel and the keyboard shortcuts use these commands.</summary>
internal abstract partial class EditorShellViewModel
{
    [RelayCommand(CanExecute = nameof(CanTransform))]
    private void RotateClockwise() => Editor.RotateQuarter(clockwise: true);

    [RelayCommand(CanExecute = nameof(CanTransform))]
    private void RotateCounterclockwise() => Editor.RotateQuarter(clockwise: false);

    [RelayCommand(CanExecute = nameof(CanTransform))]
    private void FlipHorizontal() => Editor.Flip(FlipAxis.Horizontal);

    [RelayCommand(CanExecute = nameof(CanTransform))]
    private void FlipVertical() => Editor.Flip(FlipAxis.Vertical);

    [RelayCommand(CanExecute = nameof(CanAlign))]
    private void AlignLeft() => Editor.AlignSelection(AlignType.Left);

    [RelayCommand(CanExecute = nameof(CanAlign))]
    private void AlignCenter() => Editor.AlignSelection(AlignType.Center);

    [RelayCommand(CanExecute = nameof(CanAlign))]
    private void AlignRight() => Editor.AlignSelection(AlignType.Right);

    [RelayCommand(CanExecute = nameof(CanAlign))]
    private void AlignTop() => Editor.AlignSelection(AlignType.Top);

    [RelayCommand(CanExecute = nameof(CanAlign))]
    private void AlignMiddle() => Editor.AlignSelection(AlignType.Middle);

    [RelayCommand(CanExecute = nameof(CanAlign))]
    private void AlignBottom() => Editor.AlignSelection(AlignType.Bottom);

    [RelayCommand(CanExecute = nameof(CanDistribute))]
    private void DistributeHorizontally() => Editor.DistributeSelection(DistributeAxis.Horizontal);

    [RelayCommand(CanExecute = nameof(CanDistribute))]
    private void DistributeVertically() => Editor.DistributeSelection(DistributeAxis.Vertical);

    // A drag, a text edit and a boolean computation in the background own the selected shapes for a moment, so these commands wait.
    private bool TransformsAllowed() =>
        !State.IsDragInProgress && State.TextEdit is null && !PathEditing.IsBusy && !LiveShapes.IsBusy;

    private bool CanTransform() => TransformsAllowed() && Editor.CanTransform;

    private bool CanAlign() => TransformsAllowed() && Editor.CanAlign;

    private bool CanDistribute() => TransformsAllowed() && Editor.CanDistribute;

    private void NotifyTransformCommands()
    {
        RotateClockwiseCommand.NotifyCanExecuteChanged();
        RotateCounterclockwiseCommand.NotifyCanExecuteChanged();
        FlipHorizontalCommand.NotifyCanExecuteChanged();
        FlipVerticalCommand.NotifyCanExecuteChanged();
        AlignLeftCommand.NotifyCanExecuteChanged();
        AlignCenterCommand.NotifyCanExecuteChanged();
        AlignRightCommand.NotifyCanExecuteChanged();
        AlignTopCommand.NotifyCanExecuteChanged();
        AlignMiddleCommand.NotifyCanExecuteChanged();
        AlignBottomCommand.NotifyCanExecuteChanged();
        DistributeHorizontallyCommand.NotifyCanExecuteChanged();
        DistributeVerticallyCommand.NotifyCanExecuteChanged();
    }
}
