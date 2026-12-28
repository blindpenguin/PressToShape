using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The settings bar of the tablet, under the app bar. The code-behind closes every popup when the bar is about something else. Every decision is in <see cref="SettingsBarViewModel"/>.
/// </summary>
public partial class SettingsBarView : UserControl
{
    private SettingsBarViewModel? _bar;

    public SettingsBarView()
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

        _bar = DataContext as SettingsBarViewModel;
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
}
