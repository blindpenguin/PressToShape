using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Views.Tablet;

/// <summary>The tabbed panel of the tablet layout, with an icon for each tab. All state is in the inspector view model.</summary>
public partial class TabletPanelView : UserControl
{
    private TabletPanelViewModel? _panel;

    public TabletPanelView()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_panel is not null)
        {
            _panel.PropertyChanged -= OnPanelChanged;
        }

        _panel = DataContext as TabletPanelViewModel;
        if (_panel is not null)
        {
            _panel.PropertyChanged += OnPanelChanged;
            PrepareWhenIdle();
        }
    }

    private void OnPanelChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(TabletPanelViewModel.OpenTab):
                DropFocus();
                break;
            case nameof(TabletPanelViewModel.IsPrepareRequested):
                PrepareWhenIdle();
                break;
        }
    }

    // A hidden view keeps the focus, and with it the on-screen keyboard would stay.
    private void DropFocus()
    {
        var focus = TopLevel.GetTopLevel(this)?.FocusManager;
        if (focus?.GetFocusedElement() is Avalonia.Visual focused && this.IsVisualAncestorOf(focused))
        {
            focus.Focus(null);
        }
    }

    // Background priority runs after layout and rendering: first the drawing is shown, then the panel is laid out unseen, then hidden again.
    private void PrepareWhenIdle()
    {
        if (_panel is not { IsPrepareRequested: true } panel)
        {
            return;
        }

        Dispatcher.UIThread.Post(
            () =>
            {
                panel.BeginPrepare();
                Dispatcher.UIThread.Post(panel.EndPrepare, DispatcherPriority.Background);
            },
            DispatcherPriority.Background);
    }
}
