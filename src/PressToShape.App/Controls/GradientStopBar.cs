using System;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Controls;

/// <summary>
/// The stops of a gradient on a bar. A press on a stop selects it and drags it, a press elsewhere adds one. With the keyboard: left and
/// right move the selected stop (with Shift by 10 percent), up and down select, Insert adds and Delete removes. The data context is a
/// <see cref="GradientViewModel"/>.
/// </summary>
internal sealed class GradientStopBar : Control
{
    public static readonly StyledProperty<double> StopSizeProperty = AvaloniaProperty.Register<GradientStopBar, double>(nameof(StopSize), 14);

    public static readonly StyledProperty<IBrush?> OutlineProperty = AvaloniaProperty.Register<GradientStopBar, IBrush?>(nameof(Outline));

    public static readonly StyledProperty<IBrush?> SelectedOutlineProperty = AvaloniaProperty.Register<GradientStopBar, IBrush?>(nameof(SelectedOutline));

    public static readonly StyledProperty<IBrush?> CheckerProperty = AvaloniaProperty.Register<GradientStopBar, IBrush?>(nameof(Checker));

    private GradientViewModel? _viewModel;
    private bool _dragging;

    static GradientStopBar()
    {
        FocusableProperty.OverrideDefaultValue<GradientStopBar>(true);
        AffectsRender<GradientStopBar>(StopSizeProperty, OutlineProperty, SelectedOutlineProperty, CheckerProperty);
    }

    /// <summary>The diameter of a stop.</summary>
    public double StopSize
    {
        get => GetValue(StopSizeProperty);
        set => SetValue(StopSizeProperty, value);
    }

    public IBrush? Outline
    {
        get => GetValue(OutlineProperty);
        set => SetValue(OutlineProperty, value);
    }

    public IBrush? SelectedOutline
    {
        get => GetValue(SelectedOutlineProperty);
        set => SetValue(SelectedOutlineProperty, value);
    }

    /// <summary>Drawn behind the gradient and the stops, so that transparent colors show as such.</summary>
    public IBrush? Checker
    {
        get => GetValue(CheckerProperty);
        set => SetValue(CheckerProperty, value);
    }

    // The bar leaves half a stop at each end, so the outer stops are not cut off.
    private double BarWidth => Math.Max(1, Bounds.Width - StopSize);

    /// <summary>Where the stop at the position is drawn.</summary>
    public double XOf(double position) => StopSize / 2 + position * BarWidth;

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        // Drawn all over, so that a press anywhere in the control arrives.
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        if (_viewModel is not { HasStops: true } viewModel)
        {
            return;
        }

        var brush = new ImmutableLinearGradientBrush(
            [.. viewModel.Stops.Select(stop => new ImmutableGradientStop(stop.Position, DocumentCanvasControl.ToAvalonia(stop.Color)))],
            startPoint: new RelativePoint(0, 0, RelativeUnit.Relative),
            endPoint: new RelativePoint(1, 0, RelativeUnit.Relative));
        var bar = new Rect(StopSize / 2, (Bounds.Height - StopSize) / 2, BarWidth, StopSize);
        context.DrawRectangle(Checker, null, bar);
        context.DrawRectangle(brush, new Pen(Outline), bar);

        for (var i = 0; i < viewModel.Stops.Length; i++)
        {
            var selected = i == viewModel.SelectedStop;
            var stop = viewModel.Stops[i];
            var center = new Point(XOf(stop.Position), Bounds.Height / 2);
            context.DrawEllipse(Checker, null, center, StopSize / 2 + 1, StopSize / 2 + 1);
            context.DrawEllipse(
                new ImmutableSolidColorBrush(DocumentCanvasControl.ToAvalonia(stop.Color)),
                new Pen(selected ? SelectedOutline : Outline, selected ? 3 : 1),
                center,
                StopSize / 2 + 1,
                StopSize / 2 + 1);
        }
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        Observe(DataContext as GradientViewModel);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Observe(DataContext as GradientViewModel);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Observe(null);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_viewModel is not { HasStops: true } viewModel || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        Focus();
        var x = e.GetPosition(this).X;
        var nearest = Enumerable.Range(0, viewModel.Stops.Length).MinBy(i => Math.Abs(XOf(viewModel.Stops[i].Position) - x));
        if (Math.Abs(XOf(viewModel.Stops[nearest].Position) - x) <= StopSize)
        {
            viewModel.SelectedStop = nearest;
        }
        else
        {
            viewModel.AddStop(PositionAt(x));
        }

        _dragging = true;
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_dragging && _viewModel is { } viewModel)
        {
            viewModel.MoveStop(viewModel.SelectedStop, PositionAt(e.GetPosition(this).X), preview: true);
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        EndDrag();
        e.Pointer.Capture(null);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        EndDrag();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (_viewModel is not { HasStops: true } viewModel)
        {
            return;
        }

        var index = viewModel.SelectedStop;
        var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 0.1 : 0.01;
        switch (e.Key)
        {
            case Key.Left:
                viewModel.MoveStop(index, viewModel.Stops[index].Position - step);
                break;
            case Key.Right:
                viewModel.MoveStop(index, viewModel.Stops[index].Position + step);
                break;
            case Key.Up:
                viewModel.SelectedStop = Math.Min(index + 1, viewModel.Stops.Length - 1);
                break;
            case Key.Down:
                viewModel.SelectedStop = Math.Max(index - 1, 0);
                break;
            case Key.Insert:
                // Halfway to the next stop, or to the previous one from the last.
                var other = index + 1 < viewModel.Stops.Length ? index + 1 : index - 1;
                viewModel.AddStop((viewModel.Stops[index].Position + viewModel.Stops[other].Position) / 2);
                break;
            case Key.Delete:
                viewModel.DeleteStop();
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private double PositionAt(double x) => Math.Clamp((x - StopSize / 2) / BarWidth, 0, 1);

    private void EndDrag()
    {
        if (_dragging)
        {
            _dragging = false;
            _viewModel?.Commit();
        }
    }

    private void Observe(GradientViewModel? viewModel)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnViewModelChanged;
        }

        _viewModel = viewModel;
        if (viewModel is not null)
        {
            viewModel.PropertyChanged += OnViewModelChanged;
        }

        InvalidateVisual();
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e) => InvalidateVisual();
}
