using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using CoreColor = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Views.Editor;

/// <summary>
/// The content of a fill or stroke picker flyout. The host calls <see cref="Open"/> and <see cref="Close"/> with the flyout and hides it
/// on <see cref="CloseRequested"/>. Every decision is in <see cref="PropertiesViewModel"/> and its color fields.
/// </summary>
public partial class ColorPickerView : UserControl
{
    public static readonly StyledProperty<bool> ShowNoneProperty = AvaloniaProperty.Register<ColorPickerView, bool>(nameof(ShowNone));

    public static readonly StyledProperty<string> LabelProperty = AvaloniaProperty.Register<ColorPickerView, string>(nameof(Label), string.Empty);

    // Kept from Open: a closed flyout takes its content out of the tree, and with it the data context, before the host is told.
    private PropertiesViewModel? _properties;

    public ColorPickerView()
    {
        InitializeComponent();

        // Enter in the picker confirms its color. The picker raises no change when that is the color it already holds.
        Picker.AddHandler(KeyDownEvent, OnPickerKeyDown, RoutingStrategies.Bubble, handledEventsToo: true);
        HexBox.Chosen += (_, _) => Field?.Choose(CoreColorConverter.ToCore(HexBox.Color));
    }

    /// <summary>Raised when the flyout must be hidden before the next action.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Whether the picker edits the stroke. Otherwise it edits the fill.</summary>
    public bool IsStroke { get; set; }

    /// <summary>Whether the picker offers "None". The Properties panel has a check box for it instead.</summary>
    public bool ShowNone
    {
        get => GetValue(ShowNoneProperty);
        set => SetValue(ShowNoneProperty, value);
    }

    /// <summary>The accessible name of the color view.</summary>
    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    private ColorFieldViewModel? Field => IsStroke ? _properties?.Stroke : _properties?.Fill;

    /// <summary>The flyout opened: shows the color of the field and begins the edit.</summary>
    public void Open()
    {
        _properties = DataContext as PropertiesViewModel;
        if (Field is { } field)
        {
            Picker.Color = CoreColorConverter.ToAvalonia(field.Color);
            field.BeginEdit();
        }
    }

    /// <summary>The flyout closed: takes a typed color and ends the edit.</summary>
    public void Close()
    {
        HexBox.Commit();
        Field?.EndEdit();
    }

    private void OnPickerKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Field?.Choose(CoreColorConverter.ToCore(Picker.Color));
        }
    }

    private void OnColorChanged(object? sender, ColorChangedEventArgs e) => Field?.Update(CoreColorConverter.ToCore(e.NewColor));

    private void OnAddToPaletteClick(object? sender, RoutedEventArgs e) => _properties?.Palette.AddSwatch(CoreColorConverter.ToCore(Picker.Color));

    // The flyout closes first, which ends the picker edit, then the field or the canvas takes over.
    private void OnNoneClick(object? sender, RoutedEventArgs e)
    {
        var field = Field;
        CloseRequested?.Invoke(this, EventArgs.Empty);
        field?.SetNone();
    }

    private void OnPickClick(object? sender, RoutedEventArgs e)
    {
        var properties = _properties;
        CloseRequested?.Invoke(this, EventArgs.Empty);
        properties?.StartPick(IsStroke ? ColorPickTarget.Stroke : ColorPickTarget.Fill);
    }

    // A recent color is chosen in the open picker, so it is previewed and recorded like any other pick of the picker.
    private void OnRecentClick(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.DataContext is CoreColor color)
        {
            Picker.Color = CoreColorConverter.ToAvalonia(color);
            Field?.Choose(color);
        }
    }
}
