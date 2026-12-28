using System;
using System.Linq;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;

namespace PressToShape.App.Views.Editor;

public partial class CanvasAreaView : UserControl
{
    // The button that started the current pointer interaction. Further presses while it lasts are ignored.
    private MouseButton? _activeButton;
    private Guid? _editedTextAtPress;

    // The fingers that are down on the viewport. Each finger is its own pointer with its own capture.
    private readonly HashSet<int> _touches = [];
    private CanvasAreaViewModel? _observed;
    private TopLevel? _window;

    // Ticks the long press of a finger or a pen while a press is watched (the view model has no clock of its own to wait on).
    private readonly DispatcherTimer _longPressTimer = new() { Interval = System.TimeSpan.FromMilliseconds(50) };
    private IPointer? _watchedPointer;

    public CanvasAreaView()
    {
        InitializeComponent();

        // View-only concern: tell the view model how large the viewport is.
        Viewport.PropertyChanged += OnViewportPropertyChanged;

        // Mouse and keyboard are only forwarded: the view model decides what they do.
        Viewport.PointerPressed += OnViewportPointerPressed;
        Viewport.PointerMoved += OnViewportPointerMoved;
        Viewport.PointerReleased += OnViewportPointerReleased;
        Viewport.PointerCaptureLost += OnViewportPointerCaptureLost;
        Viewport.PointerExited += OnViewportPointerExited;
        Viewport.PointerWheelChanged += OnViewportPointerWheelChanged;
        Viewport.KeyDown += OnViewportKeyDown;

        // A drag out of a ruler makes a guide. The view only forwards the pointer, the view model decides.
        AttachRuler(HorizontalRuler, GuideOrientation.Horizontal);
        AttachRuler(VerticalRuler, GuideOrientation.Vertical);

        _longPressTimer.Tick += OnLongPressTick;
        AttachDrop();

        // The bars only report what the user did. The view model decides what that means.
        HorizontalBar.Scroll += (_, e) =>
        {
            if (DataContext is CanvasAreaViewModel viewModel)
            {
                viewModel.HorizontalScrollValue = e.NewValue;
            }
        };
        VerticalBar.Scroll += (_, e) =>
        {
            if (DataContext is CanvasAreaViewModel viewModel)
            {
                viewModel.VerticalScrollValue = e.NewValue;
            }
        };
    }

    /// <summary>Puts the keyboard focus on the canvas, or into the text that is being edited on it.</summary>
    internal void FocusCanvas()
    {
        if (DataContext is CanvasAreaViewModel { IsEditingText: true })
        {
            TextEditor.Box.Focus();
        }
        else
        {
            Viewport.Focus();
        }
    }

    private void OnViewportPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (DataContext is not CanvasAreaViewModel viewModel)
        {
            return;
        }

        var position = e.GetPosition(Viewport);
        var control = e.KeyModifiers.HasFlag(KeyModifiers.Control);
        var shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
        e.Handled = viewModel.Wheel(e.Delta.X, e.Delta.Y, control, shift, position.X, position.Y);
    }

    private void OnViewportPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _editedTextAtPress = (DataContext as CanvasAreaViewModel)?.EditedTextId;

        if (DataContext is CanvasAreaViewModel touchViewModel && e.Pointer.Type == PointerType.Touch)
        {
            // Focus makes the Delete key reach this panel. The view model decides what one or two fingers do.
            if (touchViewModel.TakesFocus(InputPointerType.Touch))
            {
                Viewport.Focus();
            }

            e.Pointer.Capture(Viewport);
            _touches.Add(e.Pointer.Id);
            var touchPosition = e.GetPosition(Viewport);
            touchViewModel.TouchPressed(e.Pointer.Id, touchPosition.X, touchPosition.Y);
            WatchLongPress(touchViewModel, e.Pointer);
            e.Handled = true;
            return;
        }

        var properties = e.GetCurrentPoint(Viewport).Properties;
        // The pointer capture does not tell whether a drag is running: a press on the empty area around the artboard has the
        // viewport itself as its source, so the pointer is captured to it before this handler runs.
        if (DataContext is not CanvasAreaViewModel viewModel || _activeButton is not null)
        {
            return;
        }

        // The right mouse button and the barrel button of a pen open the ring menu.
        if (properties.IsRightButtonPressed || properties.IsBarrelButtonPressed)
        {
            Viewport.Focus();
            var menuPosition = e.GetPosition(Viewport);
            viewModel.OpenContextMenu(menuPosition.X, menuPosition.Y, InputTypeOf(e.Pointer.Type));
            e.Handled = true;
            return;
        }

        if (!properties.IsLeftButtonPressed && !properties.IsMiddleButtonPressed)
        {
            return;
        }

        // Focus makes the Delete key reach this panel.
        if (properties.IsMiddleButtonPressed || viewModel.TakesFocus(InputTypeOf(e.Pointer.Type)))
        {
            Viewport.Focus();
        }

        e.Pointer.Capture(Viewport);
        var position = e.GetPosition(Viewport);
        if (properties.IsMiddleButtonPressed)
        {
            _activeButton = MouseButton.Middle;
            viewModel.MiddlePressed(position.X, position.Y);
        }
        else
        {
            _activeButton = MouseButton.Left;
            var alt = e.KeyModifiers.HasFlag(KeyModifiers.Alt);
            var shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            var suspendSnap = e.KeyModifiers.HasFlag(KeyModifiers.Control);
            // Quick dabs of the brush are two strokes, not a double click.
            if (e.ClickCount == 2 && !viewModel.IsStrokeTool && !properties.IsEraser)
            {
                viewModel.DoubleClick(position.X, position.Y, alt, shift, suspendSnap: suspendSnap);
            }
            else
            {
                viewModel.PointerPressed(position.X, position.Y, alt, shift, InputTypeOf(e.Pointer.Type), suspendSnap, PressureOf(e.Pointer, properties), properties.IsEraser);
                WatchLongPress(viewModel, e.Pointer);
            }
        }

        e.Handled = true;
    }

    private static InputPointerType InputTypeOf(PointerType type) => type switch
    {
        PointerType.Touch => InputPointerType.Touch,
        PointerType.Pen => InputPointerType.Pen,
        _ => InputPointerType.Mouse,
    };

    // Only a pen measures pressure. A mouse and a finger report a made-up value.
    private static double? PressureOf(IPointer pointer, PointerPointProperties properties) =>
        pointer.Type == PointerType.Pen ? properties.Pressure : null;

    // Starts the timer if the view model watches the press for a long press.
    private void WatchLongPress(CanvasAreaViewModel viewModel, IPointer pointer)
    {
        if (viewModel.IsWatchingLongPress)
        {
            _watchedPointer = pointer;
            _longPressTimer.Start();
        }
    }

    private void OnLongPressTick(object? sender, System.EventArgs e)
    {
        if (DataContext is not CanvasAreaViewModel { Ring: { } ring } viewModel)
        {
            _longPressTimer.Stop();
            return;
        }

        var wasOpen = ring.IsOpen;
        viewModel.Tick();
        if (!wasOpen && ring.IsOpen && _watchedPointer is { } pointer)
        {
            // The ring opened under the finger or the pen that is still down: from now on the ring gets that pointer.
            _activeButton = null;
            RingMenu.AdoptPointer(pointer);
        }

        if (!viewModel.IsWatchingLongPress)
        {
            _longPressTimer.Stop();
            _watchedPointer = null;
        }
    }

    private void OnViewportPointerMoved(object? sender, PointerEventArgs e)
    {
        if (DataContext is not CanvasAreaViewModel viewModel)
        {
            return;
        }

        var position = e.GetPosition(Viewport);
        if (e.Pointer.Type == PointerType.Touch)
        {
            if (_touches.Contains(e.Pointer.Id))
            {
                viewModel.TouchMoved(e.Pointer.Id, position.X, position.Y);
                e.Handled = true;
            }

            return;
        }

        if (e.Pointer.Captured == Viewport && viewModel.IsBrushing)
        {
            // Every recorded position counts for a stroke, also those between two move events.
            viewModel.BrushMoved([.. e.GetIntermediatePoints(Viewport)
                .Select(point => (point.Position.X, point.Position.Y, PressureOf(e.Pointer, point.Properties)))], e.KeyModifiers.HasFlag(KeyModifiers.Shift));
        }
        else if (e.Pointer.Captured == Viewport)
        {
            viewModel.PointerMoved(position.X, position.Y, e.KeyModifiers.HasFlag(KeyModifiers.Shift), e.KeyModifiers.HasFlag(KeyModifiers.Alt), e.KeyModifiers.HasFlag(KeyModifiers.Control));
        }
        else
        {
            viewModel.PointerHover(position.X, position.Y, e.Pointer.Type == PointerType.Pen ? InputPointerType.Pen : InputPointerType.Mouse,
                e.GetCurrentPoint(Viewport).Properties.IsEraser);
        }
    }

    private void OnViewportPointerExited(object? sender, PointerEventArgs e)
    {
        if (DataContext is CanvasAreaViewModel viewModel && e.Pointer.Captured != Viewport)
        {
            viewModel.PointerLeft();
        }
    }

    private void OnViewportPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (DataContext is CanvasAreaViewModel touchViewModel && e.Pointer.Type == PointerType.Touch)
        {
            // The finger is removed first, so that losing the capture below is not taken for a cancelled touch.
            if (_touches.Remove(e.Pointer.Id))
            {
                var touchPosition = e.GetPosition(Viewport);
                touchViewModel.TouchReleased(e.Pointer.Id, touchPosition.X, touchPosition.Y);
                e.Pointer.Capture(null);
                e.Handled = true;
                FocusTextOpenedSincePress(touchViewModel);
            }

            return;
        }

        if (DataContext is not CanvasAreaViewModel viewModel || e.Pointer.Captured != Viewport || e.InitialPressMouseButton != _activeButton)
        {
            return;
        }

        var position = e.GetPosition(Viewport);
        _activeButton = null;
        viewModel.PointerReleased(position.X, position.Y, e.KeyModifiers.HasFlag(KeyModifiers.Shift), e.KeyModifiers.HasFlag(KeyModifiers.Alt), e.KeyModifiers.HasFlag(KeyModifiers.Control));
        e.Pointer.Capture(null);
        e.Handled = true;
        FocusTextOpenedSincePress(viewModel);
    }

    // A pen or a finger gives the canvas the focus when it is lifted. That takes the focus from the editor of a text that the press
    // opened, which would end the editing at once: the editor takes it back.
    private void FocusTextOpenedSincePress(CanvasAreaViewModel viewModel)
    {
        if (viewModel.EditedTextId is { } id && id != _editedTextAtPress)
        {
            TextEditor.Box.Focus();
        }
    }

    // Also called after a normal release, where the drag has ended already and Cancel does nothing.
    private void OnViewportPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (DataContext is not CanvasAreaViewModel viewModel)
        {
            return;
        }

        if (e.Pointer.Type == PointerType.Touch)
        {
            // A finger that is still down lost the capture, so the system or another control took it away.
            if (_touches.Remove(e.Pointer.Id))
            {
                viewModel.TouchCancelled();
            }

            return;
        }

        _activeButton = null;
        viewModel.Cancel();
    }

    // The pointer that drags a guide out of a ruler. Other pointers are ignored while it lasts.
    private IPointer? _rulerPointer;

    private void AttachRuler(Control ruler, GuideOrientation orientation)
    {
        ruler.PointerPressed += (_, e) => OnRulerPressed(ruler, e, orientation);
        ruler.PointerMoved += OnRulerMoved;
        ruler.PointerReleased += OnRulerReleased;
        ruler.PointerCaptureLost += OnRulerCaptureLost;
    }

    private void OnRulerPressed(Control ruler, PointerPressedEventArgs e, GuideOrientation orientation)
    {
        if (DataContext is not CanvasAreaViewModel viewModel
            || _rulerPointer is not null
            || (e.Pointer.Type == PointerType.Touch && viewModel.PenOnly)
            || !e.GetCurrentPoint(ruler).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _rulerPointer = e.Pointer;
        e.Pointer.Capture(ruler);

        // The Escape key reaches the canvas, which cancels the drag.
        Viewport.Focus();
        viewModel.BeginGuideDrag(orientation);
        var position = e.GetPosition(Viewport);
        viewModel.GuidePointerMoved(position.X, position.Y);
        e.Handled = true;
    }

    private void OnRulerMoved(object? sender, PointerEventArgs e)
    {
        if (DataContext is CanvasAreaViewModel viewModel && e.Pointer == _rulerPointer)
        {
            var position = e.GetPosition(Viewport);
            viewModel.GuidePointerMoved(position.X, position.Y);
            e.Handled = true;
        }
    }

    private void OnRulerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (DataContext is not CanvasAreaViewModel viewModel || e.Pointer != _rulerPointer)
        {
            return;
        }

        _rulerPointer = null;
        var position = e.GetPosition(Viewport);
        viewModel.GuidePointerReleased(position.X, position.Y);
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    private void OnRulerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (DataContext is CanvasAreaViewModel viewModel && e.Pointer == _rulerPointer)
        {
            _rulerPointer = null;
            viewModel.GuidePointerReleased(0, 0, canceled: true);
        }
    }

    private void OnViewportKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not CanvasAreaViewModel viewModel)
        {
            return;
        }

        if (e.Key == Key.Delete)
        {
            viewModel.DeleteSelection();
            e.Handled = true;
            return;
        }

        var key = e.Key switch
        {
            Key.Left => CanvasKey.Left,
            Key.Right => CanvasKey.Right,
            Key.Up => CanvasKey.Up,
            Key.Down => CanvasKey.Down,
            Key.Escape => CanvasKey.Escape,
            Key.Enter => CanvasKey.Enter,
            Key.Apps => CanvasKey.ContextMenu,
            Key.F10 when e.KeyModifiers.HasFlag(KeyModifiers.Shift) => CanvasKey.ContextMenu,
            _ => (CanvasKey?)null,
        };

        // Only keys that changed something are handled, so other controls and shortcuts keep theirs.
        if (key is { } canvasKey && viewModel.KeyPressed(canvasKey, e.KeyModifiers.HasFlag(KeyModifiers.Shift)))
        {
            e.Handled = true;
        }
    }

    private void OnViewportPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BoundsProperty && DataContext is CanvasAreaViewModel viewModel)
        {
            viewModel.ViewportWidth = Viewport.Bounds.Width;
            viewModel.ViewportHeight = Viewport.Bounds.Height;
        }
    }

    // View-only concern: the Alt key switches the Zoom tool's cursor to zoom out. The window is listened to, so it also works while
    // the canvas does not have the focus, and handled events are included so that no other control can hide the key.
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _window = TopLevel.GetTopLevel(this);
        _window?.AddHandler(KeyDownEvent, OnWindowAltKey, RoutingStrategies.Tunnel, handledEventsToo: true);
        _window?.AddHandler(KeyUpEvent, OnWindowAltKey, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _longPressTimer.Stop();
        _window?.RemoveHandler(KeyDownEvent, OnWindowAltKey);
        _window?.RemoveHandler(KeyUpEvent, OnWindowAltKey);
        _window = null;

        base.OnDetachedFromVisualTree(e);
    }

    private void OnWindowAltKey(object? sender, KeyEventArgs e)
    {
        if ((e.Key is Key.LeftAlt or Key.RightAlt) && DataContext is CanvasAreaViewModel viewModel)
        {
            viewModel.IsAltHeld = e.RoutedEvent == KeyDownEvent;
        }
    }

    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_observed is not null)
        {
            _observed.PropertyChanged -= OnViewModelPropertyChanged;
            if (_observed.Ring is { } oldRing)
            {
                oldRing.PropertyChanged -= OnRingPropertyChanged;
            }
        }

        _touches.Clear();
        _observed = DataContext as CanvasAreaViewModel;
        if (_observed is { } viewModel)
        {
            // The area that grabs a handle for a finger comes from the theme, like every other size.
            if (this.TryFindResource("TouchHandleGrabSize", ActualThemeVariant, out var grabSize) && grabSize is double grab)
            {
                viewModel.TouchGrabSize = grab;
            }

            viewModel.ViewportWidth = Viewport.Bounds.Width;
            viewModel.ViewportHeight = Viewport.Bounds.Height;
            viewModel.PropertyChanged += OnViewModelPropertyChanged;
            if (viewModel.Ring is { } ring)
            {
                ring.PropertyChanged += OnRingPropertyChanged;
            }

            Viewport.Cursor = CursorFor(viewModel.CursorType);
        }
    }

    // View-only concern: the keyboard focus goes to the ring while it is open and back to the canvas when it closes, so that the arrow keys,
    // Enter and Escape reach the ring and the Delete key reaches the canvas again.
    private void OnRingPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(RingMenuViewModel.IsOpen) || sender is not RingMenuViewModel ring)
        {
            return;
        }

        if (ring.IsOpen)
        {
            Dispatcher.UIThread.Post(() => RingMenu.Focus(), DispatcherPriority.Input);
        }
        else if (RingMenu.IsFocused || RingMenu.IsKeyboardFocusWithin)
        {
            Viewport.Focus();
        }
    }

    // The cursor image that fits the screen scale of the window. Before the view is in a window the scale counts as 100%.
    private Cursor CursorFor(CanvasCursorType type) => CanvasCursors.For(type, TopLevel.GetTopLevel(this)?.RenderScaling ?? 1.0);

    // View-only concerns: the pointer shape follows the view model's cursor type, and the keyboard focus goes back to the canvas when the
    // editing of a text ends (the editor had it), so that the tool shortcuts and the Delete key reach the canvas again.
    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CanvasAreaViewModel.CursorType) && _observed is { } viewModel)
        {
            Viewport.Cursor = CursorFor(viewModel.CursorType);
        }
        else if (e.PropertyName == nameof(CanvasAreaViewModel.IsEditingText) && _observed is { IsEditingText: false } && TextEditor.Box.IsKeyboardFocusWithin)
        {
            Viewport.Focus();
        }
    }
}
