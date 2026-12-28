using System;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// The on-screen Shift and Alt buttons count like the keys, for a pen or a mouse. A finger on the canvas gets neither.
internal sealed partial class CanvasAreaViewModel
{
    private InputPointerType _pressType;

    // Whether the press is one that a locked button is used up by: not a pan, a zoom or a press that something else claimed.
    private bool _isCanvasAction;

    // Where the drag last was and what the keyboard said, to draw it again when a button changes under a resting pen.
    private (double X, double Y, bool Shift, bool Alt, bool SuspendSnap, double? Pressure) _lastMove;

    private bool WithShift(bool key) => key || (_pressType != InputPointerType.Touch && _state.Modifiers.IsShift);

    private bool WithAlt(bool key) => key || (_pressType != InputPointerType.Touch && _state.Modifiers.IsAlt);

    private void OnModifiersChanged(object? sender, EventArgs e)
    {
        if (!IsPointerDown || !_isCanvasAction || _panning)
        {
            return;
        }

        var (x, y, shift, alt, suspendSnap, pressure) = _lastMove;
        IsAltHeld = WithAlt(alt);
        _interaction.ModifiersChanged(ToDocumentX(x), ToDocumentY(y), WithShift(shift), IsAltHeld, suspendSnap, pressure);
    }

    // Only an action that will also be ended may keep a hold that was cut off.
    private void BeginCanvasAction(ref bool shift, ref bool alt)
    {
        _isCanvasAction = _pressType != InputPointerType.Touch;
        if (_pressType == InputPointerType.Pen)
        {
            _state.Modifiers.ActionStarted();
            (shift, alt) = (WithShift(shift), WithAlt(alt));
            IsAltHeld = alt;
        }
    }

    private void DropCanvasAction()
    {
        if (_isCanvasAction)
        {
            _isCanvasAction = false;
            _state.Modifiers.ActionCancelled();
        }
    }

    private void EndCanvasAction()
    {
        if (_isCanvasAction)
        {
            _isCanvasAction = false;
            _state.Modifiers.ActionEnded();
        }
    }
}
