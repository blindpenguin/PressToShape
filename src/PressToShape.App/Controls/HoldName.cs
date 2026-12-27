using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

/// <summary>
/// Shows the name of a button with only an icon while it is held down, for screens without hover. The name is the tool tip of the button,
/// and holding does not run the button. It watches the presses of a whole bar rather than of each button, so that a greyed out button,
/// which gets no input itself, tells its name too.
/// </summary>
public sealed class HoldName
{
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(50);

    private readonly Control _root;
    private readonly LongPressTracker _tracker = new();
    private readonly DispatcherTimer _timer;
    private Control? _target;
    private Control? _shown;
    private IPointer? _pointer;

    private HoldName(Control root)
    {
        _root = root;
        _timer = new DispatcherTimer(TickInterval, DispatcherPriority.Input, (_, _) => Tick());
        _timer.Stop();
        root.AddHandler(InputElement.PointerPressedEvent, OnPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        root.AddHandler(InputElement.PointerMovedEvent, OnMoved, RoutingStrategies.Tunnel, handledEventsToo: true);
        root.AddHandler(InputElement.PointerReleasedEvent, (_, _) => End(), RoutingStrategies.Tunnel, handledEventsToo: true);
        root.DetachedFromVisualTree += (_, _) => End();
    }

    /// <summary>The time source. Tests replace it so they need no real time.</summary>
    internal Func<long> Clock { get; set; } = () => Environment.TickCount64;

    public static HoldName Attach(Control root) => new(root);

    /// <summary>One tick of the timer. Public to the tests only.</summary>
    internal void Tick()
    {
        if (!_tracker.Tick(Clock()) || _target is not { } target)
        {
            return;
        }

        _timer.Stop();
        // A button that loses the pointer is not pressed anymore, so letting go does not click it.
        _pointer?.Capture(null);
        _shown = target;
        ToolTip.SetIsOpen(target, true);
    }

    private void OnPressed(object? sender, PointerPressedEventArgs e)
    {
        End();
        var point = e.GetPosition(_root);
        _target = _root.GetVisualDescendants().OfType<Button>().FirstOrDefault(button =>
            button.IsEffectivelyVisible && ToolTip.GetTip(button) is not null
            && button.TranslatePoint(default, _root) is { } corner && new Rect(corner, button.Bounds.Size).Contains(point));
        if (_target is not null)
        {
            _pointer = e.Pointer;
            _tracker.Press(point.X, point.Y, Clock());
            _timer.Start();
        }
    }

    private void OnMoved(object? sender, PointerEventArgs e)
    {
        var point = e.GetPosition(_root);
        _tracker.Move(point.X, point.Y);
    }

    private void End()
    {
        _tracker.Release();
        _timer.Stop();
        _target = null;
        if (_shown is { } shown)
        {
            _shown = null;
            ToolTip.SetIsOpen(shown, false);
        }
    }
}
