using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using PressToShape.App.Workspace;
using AvaloniaColor = Avalonia.Media.Color;
using CoreColor = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Views.Editor;

/// <summary>
/// The color area with its tabs and the hex field: the part that every place that edits a color shares. The swatch tab shows
/// <see cref="Swatches"/>. Without swatches to show (<c>null</c>) there is no such tab.
/// </summary>
public partial class ColorEditorView : UserControl
{
    public static readonly StyledProperty<string> LabelProperty = AvaloniaProperty.Register<ColorEditorView, string>(nameof(Label), string.Empty);

    public static readonly StyledProperty<IReadOnlyList<CoreColor>?> SwatchesProperty =
        AvaloniaProperty.Register<ColorEditorView, IReadOnlyList<CoreColor>?>(nameof(Swatches));

    // The tabs of the stock color view: color area, swatches, numbers.
    private const int SwatchTab = 1;

    public ColorEditorView()
    {
        InitializeComponent();

        Picker.ColorChanged += (_, e) => ColorChanged?.Invoke(this, e.NewColor);
        Picker.PropertyChanged += (_, e) =>
        {
            if (e.Property == ColorView.SelectedIndexProperty)
            {
                ShowSwatches();
            }
        };

        // Enter in the picker confirms its color. The picker raises no change when that is the color it already holds.
        Picker.AddHandler(KeyDownEvent, OnPickerKeyDown, RoutingStrategies.Bubble, handledEventsToo: true);
        HexBox.Chosen += (_, _) => Chosen?.Invoke(this, HexBox.Color);
        ShowSwatches();
    }

    public event EventHandler<AvaloniaColor>? ColorChanged;

    /// <summary>Raised when the user confirmed a color with Enter.</summary>
    public event EventHandler<AvaloniaColor>? Chosen;

    public AvaloniaColor Color
    {
        get => Picker.Color;
        set => Picker.Color = value;
    }

    /// <summary>The accessible name of the color view.</summary>
    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public IReadOnlyList<CoreColor>? Swatches
    {
        get => GetValue(SwatchesProperty);
        set => SetValue(SwatchesProperty, value);
    }

    /// <summary>Takes a color that is typed in the hex field and not yet confirmed.</summary>
    public void Commit() => HexBox.Commit();

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SwatchesProperty)
        {
            ShowSwatches();
        }
    }

    // The theme gives the color view its stock colors when the view is loaded, so they are replaced again then.
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        ShowSwatches();
    }

    private void ShowSwatches()
    {
        if (Picker is null)
        {
            return;
        }

        Picker.IsColorPaletteVisible = Swatches is not null;
        Picker.PaletteColors = Swatches?.Select(CoreColorConverter.ToAvalonia).ToList() ?? [];
        NoSwatches.IsVisible = Swatches is { Count: 0 } && Picker.SelectedIndex == SwatchTab;
    }

    private void OnPickerKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Chosen?.Invoke(this, Picker.Color);
        }
    }
}
