using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Editor;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The floating bar of the tablet. The code-behind opens and closes the color pickers, as the panel does, and closes every popup when
/// the bar is about something else. Every decision is in <see cref="FloatingBarViewModel"/>.
/// </summary>
public partial class FloatingBarView : UserControl
{
    private FloatingBarViewModel? _bar;

    public FloatingBarView()
    {
        InitializeComponent();
        Names = HoldName.Attach(this);
    }

    /// <summary>Holding a button of the bar shows its name.</summary>
    internal HoldName Names { get; }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_bar is not null)
        {
            _bar.ContextChanged -= OnContextChanged;
        }

        _bar = DataContext as FloatingBarViewModel;
        if (_bar is not null)
        {
            _bar.ContextChanged += OnContextChanged;
        }
    }

    private void OnContextChanged(object? sender, EventArgs e)
    {
        foreach (var number in this.GetLogicalDescendants().OfType<BarNumberView>())
        {
            number.CloseFlyout();
        }

        foreach (var button in this.GetLogicalDescendants().OfType<Button>())
        {
            button.Flyout?.Hide();
        }
    }

    // Posted: Click comes before the command, and a button in a closed popup has no command anymore.
    private void OnMergeChosen(object? sender, RoutedEventArgs e) => Dispatcher.UIThread.Post(() => OnContextChanged(sender, EventArgs.Empty));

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
