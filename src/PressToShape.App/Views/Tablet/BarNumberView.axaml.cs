using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Material.Icons;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// A number of the settings bar. <see cref="Control.Tag"/> is its translated name, shown in the popup and on holding. The code-behind only forwards the drag of the slider
/// and attaches the behavior of the number fields to the popup.
/// </summary>
public partial class BarNumberView : UserControl
{
    public static readonly StyledProperty<MaterialIconKind> IconProperty =
        AvaloniaProperty.Register<BarNumberView, MaterialIconKind>(nameof(Icon));

    private bool _dragging;

    public BarNumberView()
    {
        InitializeComponent();

        NumberFieldBehavior.Attach(Popup);
        ValueSlider.AddHandler(PointerPressedEvent, (_, _) => Begin(), RoutingStrategies.Tunnel, handledEventsToo: true);
        ValueSlider.AddHandler(PointerReleasedEvent, (_, _) => End(), RoutingStrategies.Bubble, handledEventsToo: true);
        ValueSlider.PointerCaptureLost += (_, _) => End();
        ValueSlider.AddHandler(KeyDownEvent, (_, _) => Begin(), RoutingStrategies.Tunnel);
        ValueSlider.AddHandler(KeyUpEvent, (_, _) => End(), RoutingStrategies.Bubble, handledEventsToo: true);
        ValueSlider.PropertyChanged += OnSliderPropertyChanged;
    }

    /// <summary>What the bar shows in place of the name.</summary>
    public MaterialIconKind Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Closes the popup. A running drag ends.</summary>
    public void CloseFlyout()
    {
        End();
        ValueButton.Flyout?.Hide();
    }

    private BarNumberViewModel? Number => DataContext as BarNumberViewModel;

    // The values the slider gets from the view model are not the user's, so only those of a drag count.
    private void Begin()
    {
        if (!_dragging && Number is { } number)
        {
            _dragging = true;
            number.BeginDrag();
        }
    }

    private void End()
    {
        if (_dragging)
        {
            _dragging = false;
            Number?.EndDrag();
        }
    }

    private void OnSliderPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (_dragging && e.Property == RangeBase.ValueProperty && e.NewValue is double value)
        {
            Number?.Preview(Math.Round(value));
        }
    }
}
