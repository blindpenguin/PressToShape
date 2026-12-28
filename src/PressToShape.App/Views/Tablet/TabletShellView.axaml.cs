using System;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The root of the tablet layout. The code-behind has view-only jobs that need the platform, the keyboard or the pointer: it hands the Back button to the
/// view model (after closing an open menu of the status bar, which only the view knows about), it closes the side panel when the canvas is touched,
/// it closes the tool menu and the actions panel on a press outside them or on Escape,
/// it fades the favorite tools near a stroke, and it keeps
/// the layout above the on-screen keyboard. Avalonia already keeps the content out from under the system bars, and the keyboard
/// does not resize the view but only reports the area it covers (found on the device), so the bottom margin is set here.
/// </summary>
public partial class TabletShellView : UserControl
{
    private readonly BackRequestGuard _backGuard = new();
    private readonly DispatcherTimer _autosaveTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private TopLevel? _topLevel;
    private TabletShellViewModel? _shell;

    public TabletShellView()
    {
        InitializeComponent();

        // The touch sizes are a dictionary in Theme.axaml, copied into this root's resources. The class "touch" is set in the XAML.
        TouchSizes.ApplyTo(this);

        Loaded += OnLoaded;
        SizeChanged += OnSizeChanged;
        _autosaveTimer.Tick += OnAutosaveTick;

        ActionsBackdrop.PointerPressed += OnActionsBackdropPressed;
        ToolMenuBackdrop.PointerPressed += OnToolMenuBackdropPressed;
        SettingsBarCell.PropertyChanged += OnSettingsBarCellChanged;
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);

        // A menu or a flyout that closed a moment ago was closed by the Escape half of a Back key press, see BackRequestGuard.
        StatusBarView.MenuClosed += (_, _) => _backGuard.NoteClosed(Environment.TickCount64);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_shell is not null)
        {
            _shell.Canvas.PropertyChanged -= OnCanvasChanged;
            _shell.ToolMenu.PropertyChanged -= OnToolMenuChanged;
        }

        _shell = DataContext as TabletShellViewModel;
        if (_shell is not null)
        {
            _shell.Canvas.PropertyChanged += OnCanvasChanged;
            _shell.ToolMenu.PropertyChanged += OnToolMenuChanged;
        }
    }

    // Upright, only the message shows. An open list or picker would float above it, so it closes.
    private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        var upright = e.NewSize.Height > e.NewSize.Width;
        if (upright && !PortraitLayer.IsVisible)
        {
            foreach (var button in this.GetVisualDescendants().OfType<Button>())
            {
                button.Flyout?.Hide();
            }
        }

        PortraitLayer.IsVisible = upright;
    }

    // The favorite buttons make way for a stroke or a drag that comes near.
    private void OnCanvasChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CanvasAreaViewModel.PressPosition)
            && CanvasArea.GetVisualDescendants().OfType<DocumentCanvasControl>().FirstOrDefault() is { } canvas)
        {
            FavoritesView.FadeNear(_shell?.Canvas.PressPosition, canvas);
        }
    }

    // The keyboard of the search field must not stay when the menu goes.
    private void OnToolMenuChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ToolMenuViewModel.IsOpen) && _shell?.ToolMenu.IsOpen == false
            && MenuView.GetVisualDescendants().OfType<TextBox>().Any(box => box.IsFocused))
        {
            Focus();
        }
    }

    // The gallery is shown once the layout is there. A failure is reported by the view model, so nothing escapes this handler.
    private async void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TabletShellViewModel shell)
        {
            await shell.TryStartAsync();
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
            // A finger that is still on a button when the app goes away is never reported as lifted.
            (DataContext as TabletShellViewModel)?.ModifierButtons.Clear();
            (DataContext as TabletShellViewModel)?.FlushAutosave();
        }
    }

    // The Back button. The event is handled so Android does not leave first. A menu of the status bar is closed first and nothing else happens; otherwise the
    // view model decides (close a dialog, or the panel, ask about unsaved changes, or leave).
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

    // The settings bar appears or goes: the canvas keeps the artboard where it is. Before the canvas has a size, nothing moves.
    private void OnSettingsBarCellChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BoundsProperty && DataContext is TabletShellViewModel { Canvas.ViewportHeight: > 0 } shell)
        {
            var (before, after) = e.GetOldAndNewValue<Rect>();
            shell.Canvas.ExpectTopShift(after.Height - before.Height);
        }
    }

    private void OnToolMenuBackdropPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is TabletShellViewModel shell)
        {
            shell.ToolMenu.Close();
            e.Handled = true;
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
        if (e.Key == Key.Escape && DataContext is TabletShellViewModel { ToolMenu.IsOpen: true } choosing)
        {
            choosing.ToolMenu.Close();
            _backGuard.NoteClosed(Environment.TickCount64);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && DataContext is TabletShellViewModel { Actions.IsOpen: true } shell)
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
