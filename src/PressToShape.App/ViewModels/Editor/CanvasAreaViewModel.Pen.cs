using System;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// "Draw with the pen only": a finger does nothing when it lands. It is remembered, and if it turns out to be a tap, the tap happens when it
// lifts. A finger that drags starts nothing, so it can change nothing.
internal sealed partial class CanvasAreaViewModel
{
    private bool _fingerHeld;

    /// <summary>Asks at the first pen touch. Without one the question is never asked.</summary>
    public PenQuestion? PenQuestion { get; set; }

    /// <summary>Whether fingers leave the drawing alone.</summary>
    public bool PenOnly => _state.Pen.PenOnly;

    /// <summary>
    /// Whether the canvas takes the focus for a press. Not for a press that does nothing else, and not for a finger that leaves a typed text
    /// alone: losing the focus ends the typing, which changes the drawing.
    /// </summary>
    public bool TakesFocus(InputPointerType inputType) =>
        !ClaimsPress
        && !(inputType == InputPointerType.Pen && PenQuestion?.WouldAsk == true)
        && !(inputType == InputPointerType.Touch && PenOnly && _state.TextEdit is not null);

    // The Hand tool only moves the view, so its finger works as always. A pick from the canvas with it does not move.
    private bool HoldsFingers => PenOnly && (_state.ActiveTool != Tool.Hand || _state.ColorPick != ColorPickTarget.None);

    private void HoldFinger(double screenX, double screenY)
    {
        _fingerHeld = true;
        (_touchPressX, _touchPressY, _touchMoved) = (screenX, screenY, false);
        WatchLongPress(screenX, screenY, InputPointerType.Touch);
    }

    private void MoveFinger(double screenX, double screenY)
    {
        _touchMoved |= Math.Abs(screenX - _touchPressX) > DoubleTapDetector.MaxDistance || Math.Abs(screenY - _touchPressY) > DoubleTapDetector.MaxDistance;
        if (_touchMoved)
        {
            _longPress.Cancel();
        }
    }

    private void ForgetFinger()
    {
        _fingerHeld = false;
        _longPress.Cancel();
    }

    private void ReleaseFinger()
    {
        var longPressed = _longPress.ConsumeFired();
        ForgetFinger();
        if (longPressed || _touchMoved)
        {
            _doubleTap.Reset();
            return;
        }

        if (ClaimsPress)
        {
            _doubleTap.Reset();
            PressGuard!.Dismiss();
            return;
        }

        if (FingerTapActs())
        {
            // A click without a move: it can select, zoom or pick, and it can reshape nothing.
            PointerPressed(_touchPressX, _touchPressY, inputType: InputPointerType.Touch);
            PointerReleased(_touchPressX, _touchPressY);
            CountTap(_touchPressX, _touchPressY);
        }
    }

    // Not while a text is typed or an image is cropped, which a click would end, and not in the middle of a drag of the pen.
    private bool FingerTapActs() =>
        _state.TextEdit is null
        && _state.Crop is null
        && !_state.IsDragInProgress
        && (_state.ColorPick != ColorPickTarget.None
            || _state.ActiveTool is Tool.Select or Tool.DirectSelect or Tool.Node or Tool.Zoom or Tool.Eyedropper);

    // A long press of a held finger with the eyedropper or during a pick: the press was not passed on yet, so it happens now.
    private bool PickHeldPaint()
    {
        if (!_fingerHeld || (_state.ActiveTool != Tool.Eyedropper && _state.ColorPick == ColorPickTarget.None))
        {
            return false;
        }

        var (x, y) = (ToDocumentX(_touchPressX), ToDocumentY(_touchPressY));
        _interaction.PointerPressed(x, y, false, InputPointerType.Touch, false);
        _interaction.PickPendingPaint();
        _interaction.PointerReleased(x, y, false, false, false);
        return true;
    }
}
