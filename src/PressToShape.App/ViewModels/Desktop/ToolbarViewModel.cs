using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using Material.Icons;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Desktop;

/// <summary>
/// The toolbar groups from the mockup, left to right: file actions, history, tool toggles,
/// horizontal alignment, transform buttons, vertical alignment, other actions. Position and size are edited in the Properties tab.
/// Undo and Redo, the transform, align and distribute buttons work, the other buttons are disabled for now. The Select and Node toggles are wired to the active tool.
/// </summary>
internal sealed class ToolbarViewModel : ViewModelBase
{
    private readonly EditorState _state;

    public ToolbarViewModel(EditorState state, ILocalizer localizer, ICommand undo, ICommand redo, ObjectMenuCommands objects)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(undo);
        ArgumentNullException.ThrowIfNull(redo);
        ArgumentNullException.ThrowIfNull(objects);
        _state = state ?? throw new ArgumentNullException(nameof(state));

        FileActions =
        [
            Button(localizer, N("New"), MaterialIconKind.FileOutline),
            Button(localizer, N("Open"), MaterialIconKind.FolderOpenOutline),
            Button(localizer, N("Save"), MaterialIconKind.ContentSaveOutline),
        ];
        HistoryActions =
        [
            Button(localizer, N("Undo"), MaterialIconKind.Undo, undo),
            Button(localizer, N("Redo"), MaterialIconKind.Redo, redo),
        ];
        HorizontalAlignActions =
        [
            Button(localizer, N("Align Left"), MaterialIconKind.AlignHorizontalLeft, objects.AlignLeft),
            Button(localizer, N("Align Center"), MaterialIconKind.AlignHorizontalCenter, objects.AlignCenter),
            Button(localizer, N("Align Right"), MaterialIconKind.AlignHorizontalRight, objects.AlignRight),
        ];
        TransformActions =
        [
            Button(localizer, N("Rotate 90°"), MaterialIconKind.RotateRight, objects.RotateClockwise),
            Button(localizer, N("Flip Horizontal"), MaterialIconKind.FlipHorizontal, objects.FlipHorizontal),
        ];
        VerticalAlignActions =
        [
            Button(localizer, N("Align Top"), MaterialIconKind.AlignVerticalTop, objects.AlignTop),
            Button(localizer, N("Align Middle"), MaterialIconKind.AlignVerticalCenter, objects.AlignMiddle),
            Button(localizer, N("Align Bottom"), MaterialIconKind.AlignVerticalBottom, objects.AlignBottom),
        ];
        OtherActions =
        [
            Button(localizer, N("Distribute horizontally"), MaterialIconKind.DistributeHorizontalCenter, objects.DistributeHorizontally),
            Button(localizer, N("Distribute vertically"), MaterialIconKind.DistributeVerticalCenter, objects.DistributeVertically),
            Button(localizer, N("Export"), MaterialIconKind.ExportVariant),
        ];

        _state.PropertyChanged += OnStateChanged;
    }

    public IReadOnlyList<ToolbarButtonViewModel> FileActions { get; }

    public IReadOnlyList<ToolbarButtonViewModel> HistoryActions { get; }

    public IReadOnlyList<ToolbarButtonViewModel> HorizontalAlignActions { get; }

    public IReadOnlyList<ToolbarButtonViewModel> TransformActions { get; }

    public IReadOnlyList<ToolbarButtonViewModel> VerticalAlignActions { get; }

    public IReadOnlyList<ToolbarButtonViewModel> OtherActions { get; }

    /// <summary>Two-way for the Select toggle. Unchecking has no effect, because one tool is always active.</summary>
    public bool IsSelectToolActive
    {
        get => _state.ActiveTool == Tool.Select;
        set => SetTool(Tool.Select, value, nameof(IsSelectToolActive));
    }

    /// <summary>Two-way for the Node toggle. Unchecking has no effect, because one tool is always active.</summary>
    public bool IsNodeToolActive
    {
        get => _state.ActiveTool == Tool.Node;
        set => SetTool(Tool.Node, value, nameof(IsNodeToolActive));
    }

    private static ToolbarButtonViewModel Button(ILocalizer localizer, string name, MaterialIconKind icon, ICommand? command = null) =>
        new(localizer, name, icon, command);

    private void SetTool(Tool tool, bool isChecked, string propertyName)
    {
        if (isChecked)
        {
            _state.ActiveTool = tool;
        }
        else
        {
            // Keep the toggle checked if it is still the active tool.
            OnPropertyChanged(propertyName);
        }
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EditorState.ActiveTool):
                OnPropertyChanged(nameof(IsSelectToolActive));
                OnPropertyChanged(nameof(IsNodeToolActive));
                break;
        }
    }
}
