using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

/// <summary>A number with an arrow button on each side, centered on the point it is placed at.</summary>
public partial class CountStepperView : UserControl
{
    private TopLevel? _window;
    private bool _shift;

    public CountStepperView()
    {
        InitializeComponent();

        // View-only concern: the place in the canvas is the center of the stepper, whatever size it has.
        SizeChanged += (_, e) => RenderTransform = new TranslateTransform(-e.NewSize.Width / 2, -e.NewSize.Height / 2);

        foreach (var button in new[] { Decrease, Increase })
        {
            var increase = button == Increase;

            // Before the button's own handling, which counts for the first time on the press.
            button.AddHandler(PointerPressedEvent, OnArrowPressed, RoutingStrategies.Tunnel);
            button.AddHandler(PointerCaptureLostEvent, (_, _) => EndHold(), handledEventsToo: true);
            button.Click += (_, _) => (DataContext as CountStepperViewModel)?.Step(increase, _shift);
        }
    }

    // Nothing that happens on the stepper is meant for the canvas below it.
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        e.Handled = true;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // The window, not the button: an arrow that reaches its limit is disabled and gets no release any more.
        _window = TopLevel.GetTopLevel(this);
        _window?.AddHandler(PointerReleasedEvent, OnWindowReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _window?.RemoveHandler(PointerReleasedEvent, OnWindowReleased);
        _window = null;
        EndHold();
        base.OnDetachedFromVisualTree(e);
    }

    private void OnArrowPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);

        // Escape reaches the canvas.
        this.FindAncestorOfType<CanvasAreaView>()?.FocusCanvas();
        Canvas?.Steppers.BeginHold();
    }

    private void OnWindowReleased(object? sender, PointerReleasedEventArgs e) => EndHold();

    private void EndHold()
    {
        _shift = false;
        Canvas?.Steppers.EndHold();
    }

    private CanvasAreaViewModel? Canvas => this.FindAncestorOfType<CanvasAreaView>()?.DataContext as CanvasAreaViewModel;
}
