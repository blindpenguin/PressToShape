using System;
using System.Collections.Immutable;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PressToShape.App.Workspace;

/// <summary>The paint of a shape that the gradient controls and the Gradient tool work on.</summary>
internal enum PaintSlot
{
    Fill,
    Stroke,
}

internal sealed partial class EditorState
{
    /// <summary>Whether the gradient controls work on the fill or the stroke.</summary>
    [ObservableProperty] public partial PaintSlot GradientSlot { get; set; }

    /// <summary>The index of the selected gradient stop. It can be past the last one; readers clamp it.</summary>
    [ObservableProperty] public partial int SelectedStop { get; set; }

    /// <summary>
    /// The shape whose stop was last used on the canvas, or <c>null</c>. When the selected shapes have different stops, the controls work
    /// on this one.
    /// </summary>
    [ObservableProperty] public partial Guid? StopShapeId { get; set; }

    // The stop belonged to the old selection: Delete must not remove it from a shape that is selected again later.
    partial void OnSelectedShapeIdsChanged(ImmutableArray<Guid> value)
    {
        StopShapeId = null;
        CancelCrop();
        if (!value.IsEmpty && (value.Length > 1 || value[0] != BrushTargetId))
        {
            BrushTargetId = null;
        }
    }

    partial void OnGradientSlotChanged(PaintSlot value) => SelectedStop = 0;
}
