using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using PressToShape.App.Workspace;
using AvaloniaColor = Avalonia.Media.Color;
using CoreColor = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Controls;

/// <summary>
/// A text field for a color in hex. It shows <see cref="Color"/>, and takes a typed color on Enter or when it is left. An entry that is no
/// color, and Escape, bring back the shown color.
/// </summary>
internal sealed class HexColorBox : TextBox
{
    public static readonly StyledProperty<AvaloniaColor> ColorProperty =
        AvaloniaProperty.Register<HexColorBox, AvaloniaColor>(nameof(Color), defaultBindingMode: BindingMode.TwoWay);

    public HexColorBox() => ShowColor();

    /// <summary>Raised when the user confirmed a color with Enter, also when it is the one already shown.</summary>
    public event EventHandler? Chosen;

    public AvaloniaColor Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(TextBox);

    /// <summary>Takes the typed color. Returns false, and shows the color again, if the text is no color.</summary>
    public bool Commit()
    {
        var valid = HexColor.TryParse(Text, out var color);
        if (valid)
        {
            Color = AvaloniaColor.FromArgb(color.A, color.R, color.G, color.B);
        }

        ShowColor();
        return valid;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ColorProperty)
        {
            ShowColor();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            if (Commit())
            {
                Chosen?.Invoke(this, EventArgs.Empty);
            }

            e.Handled = true;
            return;
        }

        if (e.Key == Key.Escape)
        {
            // Not handled, so the key still closes the picker.
            ShowColor();
        }

        base.OnKeyDown(e);
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        Commit();
    }

    private void ShowColor() => Text = HexColor.Format(new CoreColor(Color.R, Color.G, Color.B, Color.A));
}
