using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Editor;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The color buttons beside the tool menu button of the tablet. The code-behind opens and closes the color pickers, as the panel
/// does. Which buttons show is decided in <see cref="SettingsBarViewModel"/>.
/// </summary>
public partial class ToolColorsView : UserControl
{
    private SettingsBarViewModel? _bar;

    public ToolColorsView()
    {
        InitializeComponent();
        Names = HoldName.Attach(this);
    }

    /// <summary>Holding a color button shows its name.</summary>
    internal HoldName Names { get; }

    /// <summary>Closes an open color picker.</summary>
    public void ClosePickers()
    {
        foreach (var button in this.GetLogicalDescendants().OfType<Button>())
        {
            button.Flyout?.Hide();
        }
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_bar is not null)
        {
            _bar.ContextChanged -= OnContextChanged;
        }

        _bar = DataContext as SettingsBarViewModel;
        if (_bar is not null)
        {
            _bar.ContextChanged += OnContextChanged;
        }
    }

    private void OnContextChanged(object? sender, EventArgs e) => ClosePickers();

    private static ColorPickerView? PickerOf(object? sender) => (sender as Flyout)?.Content as ColorPickerView;

    private void OnColorFlyoutOpened(object? sender, EventArgs e) => PickerOf(sender)?.Open();

    private void OnColorFlyoutClosed(object? sender, EventArgs e) => PickerOf(sender)?.Close();

    private void OnColorCloseRequested(object? sender, EventArgs e)
    {
        foreach (var button in this.GetLogicalDescendants().OfType<Button>())
        {
            if (button.Flyout is Flyout { Content: var content } && ReferenceEquals(content, sender))
            {
                button.Flyout.Hide();
            }
        }
    }
}
