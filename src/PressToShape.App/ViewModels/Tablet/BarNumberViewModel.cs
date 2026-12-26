using System;
using System.ComponentModel;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// A number of the floating bar: a button with the value, which opens a popup with a slider and the field to type it. The slider covers
/// the practical range; a typed value has the range of the field.
/// </summary>
internal sealed class BarNumberViewModel : ViewModelBase
{
    private readonly PropertiesViewModel _properties;
    private readonly SliderTargetType _target;
    private readonly string _unit;

    // The value under the slider while it moves. Some settings change nothing until it is let go.
    private double? _dragged;

    public BarNumberViewModel(PropertiesViewModel properties, NumberFieldViewModel field, SliderTargetType target, double minimum, double maximum, string unit)
    {
        _properties = properties ?? throw new ArgumentNullException(nameof(properties));
        Field = field ?? throw new ArgumentNullException(nameof(field));
        _target = target;
        Minimum = minimum;
        Maximum = maximum;
        _unit = unit;

        // The bar lives as long as the shell, so the subscription is never removed.
        Field.PropertyChanged += OnFieldChanged;
    }

    public NumberFieldViewModel Field { get; }

    public double Minimum { get; }

    public double Maximum { get; }

    public double SliderValue => Math.Clamp(_dragged ?? Field.Value ?? Minimum, Minimum, Maximum);

    /// <summary>What the button shows: the value with its unit, or a dash for different values.</summary>
    public string Display => Field.IsMixed ? "–" : Field.Value is { } value ? Field.Format(_dragged ?? value) + _unit : string.Empty;

    public void BeginDrag() => _properties.BeginSliderDrag(_target);

    public void Preview(double value)
    {
        _dragged = value;
        _properties.PreviewSlider(value);
        NotifyValue();
    }

    public void EndDrag()
    {
        _properties.EndSliderDrag();
        _dragged = null;
        NotifyValue();
    }

    private void OnFieldChanged(object? sender, PropertyChangedEventArgs e) => NotifyValue();

    private void NotifyValue()
    {
        OnPropertyChanged(nameof(SliderValue));
        OnPropertyChanged(nameof(Display));
    }
}
