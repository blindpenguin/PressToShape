using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// What the handles of a mirror axis tell: their name on hover and while dragged, and the cursor.
internal sealed partial class CanvasAreaViewModel
{
    private MirrorHandle? _hoverMirror;

    private void SetMirrorHover(MirrorHandle? handle)
    {
        if (_hoverMirror != handle)
        {
            _hoverMirror = handle;
            OnPropertyChanged(nameof(Overlay));
            OnPropertyChanged(nameof(CursorType));
        }
    }

    private SelectionOverlay WithMirrorHint(SelectionOverlay overlay)
    {
        if ((_interaction.DraggedMirrorHandle ?? _hoverMirror) is not { } handle || overlay.MirrorHandles.Count == 0)
        {
            return overlay;
        }

        var name = handle.Type == MirrorHandleType.Move ? Localizer.N("Move mirror axis") : Localizer.N("Turn mirror axis");
        return overlay with { MirrorLabel = new ScreenLabel(new ScreenPoint(_pointerX + LabelOffset, _pointerY + LabelOffset), Translate(name)) };
    }

    private CanvasCursorType CursorForMirrorHandle(MirrorHandle handle)
    {
        if (handle.Type == MirrorHandleType.Turn)
        {
            return CanvasCursorType.Rotate;
        }

        // An axis moves across itself. At angle 0 it is vertical, so it moves left and right.
        return _interaction.CurrentMirror()?.Mirror is { } settings ? ResizeCursor(settings.Angle + 90 * handle.Axis) : CanvasCursorType.Arrow;
    }
}
