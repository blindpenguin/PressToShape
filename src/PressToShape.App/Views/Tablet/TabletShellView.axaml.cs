using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The root of the tablet layout. The code-behind has view-only jobs that need the platform, the keyboard or the pointer: it hands the Back button to the
/// view model (after closing an open menu of the status bar, which only the view knows about), it closes the side panel when the canvas is touched,
/// it closes the actions panel on a press outside it or on Escape, and it keeps
/// the layout above the on-screen keyboard. Avalonia already keeps the content out from under the system bars, and the keyboard
/// does not resize the view but only reports the area it covers (found on the device), so the bottom margin is set here.
/// </summary>
public partial class TabletShellView : UserControl
{
    private readonly BackRequestGuard _backGuard = new();
    private readonly DispatcherTimer _autosaveTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private TopLevel? _topLevel;
    private TabletToolColumnViewModel? _column;

    public TabletShellView()
    {
        InitializeComponent();

        // The touch sizes are a dictionary in Theme.axaml, copied into this root's resources. The class "touch" is set in the XAML.
        TouchSizes.ApplyTo(this);

        Loaded += OnLoaded;
        _autosaveTimer.Tick += OnAutosaveTick;

        ActionsBackdrop.PointerPressed += OnActionsBackdropPressed;
        SideBarCell.PropertyChanged += OnSideBarCellChanged;
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);

        // A menu or a flyout that closed a moment ago was closed by the Escape half of a Back key press, see BackRequestGuard.
        StatusBarView.MenuClosed += (_, _) => _backGuard.NoteClosed(Environment.TickCount64);
    }

    // The gallery is shown once the layout is there. A failure is reported by the view model, so nothing escapes this handler.
    private async void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TabletShellViewModel shell)
        {
            await shell.TryStartAsync();
        }
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_column is not null)
        {
            _column.PropertyChanged -= OnColumnChanged;
        }

        _column = (DataContext as TabletShellViewModel)?.Column;
        if (_column is not null)
        {
            _column.PropertyChanged += OnColumnChanged;
        }
    }

    private void OnColumnChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TabletToolColumnViewModel.HasOpenFlyout) && _column is { HasOpenFlyout: false })
        {
            _backGuard.NoteClosed(Environment.TickCount64);
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _autosaveTimer.Start();
        if (Application.Current?.TryGetFeature<IActivatableLifetime>() is { } activatable)
        {
            activatable.Deactivated += OnDeactivated;
            activatable.Activated += OnActivated;
        }

        _topLevel = TopLevel.GetTopLevel(this);
        if (_topLevel is null)
        {
            return;
        }

        _topLevel.BackRequested += OnBackRequested;
        OnActivated(this, new ActivatedEventArgs(ActivationKind.Background));
        if (_topLevel.InputPane is { } inputPane)
        {
            inputPane.StateChanged += OnInputPaneStateChanged;
            UpdateKeyboardGap();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _autosaveTimer.Stop();
        if (Application.Current?.TryGetFeature<IActivatableLifetime>() is { } activatable)
        {
            activatable.Deactivated -= OnDeactivated;
            activatable.Activated -= OnActivated;
        }

        if (_topLevel is not null)
        {
            _topLevel.BackRequested -= OnBackRequested;
            if (_topLevel.InputPane is { } inputPane)
            {
                inputPane.StateChanged -= OnInputPaneStateChanged;
            }

            _topLevel = null;
        }

        base.OnDetachedFromVisualTree(e);
    }

    // The view model reports its own failures, so nothing escapes this handler.
    private async void OnAutosaveTick(object? sender, EventArgs e)
    {
        if (DataContext is TabletShellViewModel shell)
        {
            await shell.AutosaveTickAsync();
        }
    }

    // Another app may have copied a picture meanwhile.
    private void OnActivated(object? sender, ActivatedEventArgs e) => _ = (DataContext as TabletShellViewModel)?.RefreshClipboardAsync();

    // Android may end an app in the background without another word.
    private void OnDeactivated(object? sender, ActivatedEventArgs e)
    {
        if (e.Kind == ActivationKind.Background)
        {
            (DataContext as TabletShellViewModel)?.FlushAutosave();
        }
    }

    // The Back button. The event is handled so Android does not leave first. A menu of the status bar is closed first and nothing else happens; otherwise the
    // view model decides (close a dialog, a tool flyout or the panel, ask about unsaved changes, or leave).
    private async void OnBackRequested(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TabletShellViewModel shell)
        {
            e.Handled = true;
            if (_backGuard.ConsumeIfSamePress(Environment.TickCount64))
            {
                return;
            }

            if (StatusBarView.TryCloseMenu())
            {
                return;
            }

            await shell.TryRequestBackAsync();
        }
    }

    // The side bar appears or goes: the canvas keeps the artboard where it is. Before the canvas has a width, nothing moves.
    private void OnSideBarCellChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BoundsProperty && DataContext is TabletShellViewModel { Canvas.ViewportWidth: > 0 } shell)
        {
            var (before, after) = e.GetOldAndNewValue<Rect>();
            shell.Canvas.ExpectLeftShift(after.Width - before.Width);
        }
    }

    private void OnActionsBackdropPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is TabletShellViewModel shell)
        {
            shell.Actions.Close();
            e.Handled = true;
        }
    }

    // Escape closes the actions panel, or ends crop mode, before the canvas sees the key.
    private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && DataContext is TabletShellViewModel { Actions.IsOpen: true } shell)
        {
            shell.Actions.Close();
            _backGuard.NoteClosed(Environment.TickCount64);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && DataContext is TabletShellViewModel cropping && cropping.Canvas.CropBar?.TryCancel() == true)
        {
            // The back request of the same press must not go on to leave the drawing.
            _backGuard.NoteClosed(Environment.TickCount64);
            e.Handled = true;
        }
    }

    // The padding is the area of the system bars. In fullscreen the navigation bar comes back under the keyboard, so it can change while
    // the keyboard is open.
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PaddingProperty)
        {
            UpdateKeyboardGap();
        }
    }

    private void OnInputPaneStateChanged(object? sender, Avalonia.Controls.Platform.InputPaneStateEventArgs e) => UpdateKeyboardGap();

    private void UpdateKeyboardGap()
    {
        if (_topLevel?.InputPane is not { } inputPane || this.TranslatePoint(new Point(0, Bounds.Height - Padding.Bottom), _topLevel) is not { } bottom)
        {
            return;
        }

        var isOpen = inputPane.State == Avalonia.Controls.Platform.InputPaneState.Open;
        LayoutRoot.Margin = new Thickness(0, 0, 0, KeyboardInset.Gap(isOpen, bottom.Y, inputPane.OccludedRect.Y));
    }
}
