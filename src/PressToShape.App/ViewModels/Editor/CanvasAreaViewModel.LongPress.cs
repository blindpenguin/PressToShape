using System.Collections.Immutable;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// The long press of a finger or a pen opens the ring menu, or with the node tools picks a node one by one. The view ticks the clock while a press is watched, because nothing else
// tells the view model that time has passed.
internal sealed partial class CanvasAreaViewModel
{
    private readonly LongPressTracker _longPress = new();
    private double _longPressX;
    private double _longPressY;
    private InputPointerType _longPressType;

    // The held node, and the picked nodes as they were before the press replaced them.
    private NodeRef? _longPressNode;
    private ImmutableDictionary<NodeRef, int> _picksBeforePress = ImmutableDictionary<NodeRef, int>.Empty;

    /// <summary>Whether a press may still become a long press, so the view keeps calling <see cref="Tick"/>.</summary>
    public bool IsWatchingLongPress => _longPress.IsWatching;

    private long ElapsedMilliseconds => (long)_time.GetElapsedTime(_clockStart).TotalMilliseconds;

    /// <summary>
    /// Time passed. When a finger or a pen has stayed down long enough without moving, the action the press started is undone and the ring
    /// menu opens at the press. The release that follows is no tap.
    /// </summary>
    public void Tick()
    {
        if (!_longPress.IsWatching || !_longPress.Tick(ElapsedMilliseconds))
        {
            return;
        }

        _doubleTap.Reset();

        if (_longPressNode is { } node)
        {
            AbortAction();
            _interaction.ToggleHeldNode(node, _picksBeforePress);
            return;
        }

        // With the eyedropper a long press takes the whole paint and opens no menu.
        if (PickHeldPaint())
        {
            return;
        }

        if (_interaction.HasPendingPick)
        {
            _interaction.PickPendingPaint();
            return;
        }

        AbortAction();
        OpenContextMenu(_longPressX, _longPressY, _longPressType);
    }

    // Only a finger or a pen can long press, with the Select tool or on a node with a node tool, and not while the ring is open or a color
    // is picked.
    private void WatchLongPress(double screenX, double screenY, InputPointerType inputType)
    {
        _longPress.Cancel();
        _longPressNode = null;

        // In crop mode a finger may rest on a handle before it drags.
        if (_state.Crop is not null)
        {
            return;
        }

        var picks = _state.ActiveTool == Tool.Eyedropper || _state.ColorPick is ColorPickTarget.Fill or ColorPickTarget.Stroke;
        if (inputType == InputPointerType.Mouse)
        {
            return;
        }

        if (!picks)
        {
            if (Ring is not { IsOpen: false } || _state.ColorPick != ColorPickTarget.None)
            {
                return;
            }

            _longPressNode = _interaction.NodeAt(ToDocumentX(screenX), ToDocumentY(screenY), inputType);
            _picksBeforePress = _state.NodePicks;
            if (_longPressNode is null && _state.ActiveTool != Tool.Select)
            {
                return;
            }
        }

        (_longPressX, _longPressY, _longPressType) = (screenX, screenY, inputType);
        _longPress.Press(screenX, screenY, ElapsedMilliseconds);
    }
}
