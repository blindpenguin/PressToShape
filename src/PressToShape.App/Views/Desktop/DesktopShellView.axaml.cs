using System;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;

namespace PressToShape.App.Views.Desktop;

public partial class DesktopShellView : UserControl
{
    // The columns of the content grid that hold the two panels.
    private const int PropertiesColumn = 1;
    private const int InspectorColumn = 5;

    private PanelPreferences? _panels;
    private double _inspectorWidth = PanelWidths.DefaultInspector;
    private double _widthBeforeMove;

    public DesktopShellView()
    {
        InitializeComponent();

        ContentGrid.SizeChanged += (_, _) => ApplyPanelWidths();
        Toolbox.SizeChanged += (_, _) => ApplyPanelWidths();
        Watch(PropertiesSplitter, PropertiesColumn, width =>
        {
            if (_panels is not null)
            {
                _panels.PropertiesWidth = width;
            }
        });
        Watch(InspectorSplitter, InspectorColumn, width => _inspectorWidth = width);
    }

    // The shortcuts only reach the shell while the focus is inside it, and nothing has the focus when the window opens.
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        Focus();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_panels is not null)
        {
            _panels.Changed -= OnPanelsChanged;
        }

        _panels = (DataContext as DesktopShellViewModel)?.Panels;
        if (_panels is not null)
        {
            _panels.Changed += OnPanelsChanged;
        }

        ApplyPanelWidths();
    }

    private void OnPanelsChanged(object? sender, EventArgs e)
    {
        // A panel that is about to disappear must not keep the keyboard focus, or the shortcuts would stop working.
        if (_panels is { ShowProperties: false } && PropertiesPanel.IsKeyboardFocusWithin)
        {
            Focus();
        }

        ApplyPanelWidths();
    }

    // Tells what width the user gave a column with its splitter. The window shrinking a column is not reported, so the wanted width stays.
    private void Watch(GridSplitter splitter, int column, Action<double> moved)
    {
        void Start() => _widthBeforeMove = ContentGrid.ColumnDefinitions[column].ActualWidth;

        void End()
        {
            var width = ContentGrid.ColumnDefinitions[column].ActualWidth;
            if (Math.Abs(width - _widthBeforeMove) >= 0.5)
            {
                moved(width);
                ApplyPanelWidths();
            }
        }

        splitter.AddHandler(Thumb.DragStartedEvent, (_, _) => Start(), handledEventsToo: true);
        splitter.AddHandler(Thumb.DragCompletedEvent, (_, _) => End(), handledEventsToo: true);
        splitter.AddHandler(KeyDownEvent, (_, _) => Start(), RoutingStrategies.Tunnel, handledEventsToo: true);
        splitter.AddHandler(KeyUpEvent, (_, _) =>
        {
            ContentGrid.UpdateLayout();
            End();
        }, handledEventsToo: true);
    }

    private void ApplyPanelWidths()
    {
        var total = ContentGrid.Bounds.Width;
        if (_panels is null || total <= 0)
        {
            return;
        }

        var shown = _panels.ShowProperties;
        PropertiesPanel.IsVisible = shown;
        PropertiesSplitter.IsVisible = shown;

        var available = total - Toolbox.Bounds.Width - WidthOf(InspectorSplitter) - (shown ? WidthOf(PropertiesSplitter) : 0);
        var (left, right) = PanelWidths.Fit(available, _panels.PropertiesWidth, _inspectorWidth, shown);

        // The limits also stop a splitter before the canvas gets too narrow.
        var room = available - PanelWidths.MinimumCanvas;
        SetColumn(PropertiesColumn, left, shown ? PanelWidths.Minimum : 0, shown ? Math.Clamp(room - right, left, PanelWidths.Maximum) : 0);
        SetColumn(InspectorColumn, right, PanelWidths.Minimum, Math.Clamp(room - left, right, PanelWidths.Maximum));
    }

    // The theme can give a splitter a minimum width above the one set in the view.
    private static double WidthOf(GridSplitter splitter) => Math.Max(splitter.Width, splitter.MinWidth);

    private void SetColumn(int index, double width, double minimum, double maximum)
    {
        var column = ContentGrid.ColumnDefinitions[index];
        column.MinWidth = 0;
        column.MaxWidth = Math.Max(minimum, maximum);
        column.MinWidth = minimum;
        column.Width = new GridLength(width);
    }

    /// <summary>
    /// Single-key tool shortcuts. The view only decides whether the key press is meant for the shell
    /// (no modifiers, no text field focused). The view model decides which tool it selects.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Handled || DataContext is not DesktopShellViewModel shell)
        {
            return;
        }

        // A text box keeps its own keys (select all, copy, paste, undo ...), so none of the shortcuts below run while one has focus.
        if (TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox)
        {
            return;
        }

        // The brush keys are matched by the typed character: many keyboards need AltGr for them, which can arrive as Ctrl+Alt.
        if (e.KeySymbol is "[" or "]" && e.KeyModifiers != KeyModifiers.Control && shell.Canvas.StepBrushWidth(e.KeySymbol == "]"))
        {
            e.Handled = true;
            return;
        }

        if (EditShortcut(shell, e.Key, e.KeyModifiers) is { } command)
        {
            if (command.CanExecute(null))
            {
                command.Execute(null);
            }

            e.Handled = true;
            return;
        }

        // The canvas handles these itself while it has the focus. From a panel they still mean the drawing.
        if (e.KeyModifiers == KeyModifiers.None && CanvasShortcut(shell, e.Key))
        {
            e.Handled = true;
            return;
        }

        if (e.KeyModifiers != KeyModifiers.None && e.KeyModifiers != KeyModifiers.Shift)
        {
            return;
        }

        if (e.KeySymbol is { Length: 1 } symbol && shell.Toolbox.TrySelectByKey(symbol[0]))
        {
            e.Handled = true;
        }
    }

    private static bool CanvasShortcut(DesktopShellViewModel shell, Key key)
    {
        switch (key)
        {
            case Key.Delete:
                shell.Canvas.DeleteSelection();
                return true;
            case Key.Escape:
                return shell.Canvas.KeyPressed(CanvasKey.Escape, shift: false);
            default:
                return false;
        }
    }

    // Undo, redo, clipboard, selection, group, arrange, rotate, flip, lock and hide shortcuts. They are handled here and not as key bindings, because a key binding would
    // also run while a text box has focus and take the key from it.
    private static ICommand? EditShortcut(DesktopShellViewModel shell, Key key, KeyModifiers modifiers) => (modifiers, key) switch
    {
        (KeyModifiers.Control, Key.Z) => shell.UndoCommand,
        (KeyModifiers.Control | KeyModifiers.Shift, Key.Z) => shell.RedoCommand,
        (KeyModifiers.Control, Key.Y) => shell.RedoCommand,
        (KeyModifiers.Control, Key.X) => shell.CutCommand,
        (KeyModifiers.Control, Key.C) => shell.CopyCommand,
        (KeyModifiers.Control, Key.V) => shell.PasteCommand,
        (KeyModifiers.Control | KeyModifiers.Shift, Key.V) => shell.PasteInPlaceCommand,
        (KeyModifiers.Control | KeyModifiers.Alt, Key.C) => shell.CopyAppearanceCommand,
        (KeyModifiers.Control | KeyModifiers.Alt, Key.V) => shell.PasteAppearanceCommand,
        (KeyModifiers.Control, Key.D) => shell.DuplicateCommand,
        (KeyModifiers.Control, Key.A) => shell.SelectAllCommand,
        (KeyModifiers.Control | KeyModifiers.Shift, Key.A) => shell.DeselectCommand,
        (KeyModifiers.Control, Key.G) => shell.GroupCommand,
        (KeyModifiers.Control | KeyModifiers.Shift, Key.G) => shell.UngroupCommand,
        (KeyModifiers.Control, Key.OemCloseBrackets) => shell.RotateClockwiseCommand,
        (KeyModifiers.Control, Key.OemOpenBrackets) => shell.RotateCounterclockwiseCommand,
        (KeyModifiers.Control | KeyModifiers.Shift, Key.H) => shell.FlipHorizontalCommand,
        (KeyModifiers.None, Key.Home) => shell.BringToFrontCommand,
        (KeyModifiers.None, Key.PageUp) => shell.BringForwardCommand,
        (KeyModifiers.None, Key.PageDown) => shell.SendBackwardCommand,
        (KeyModifiers.None, Key.End) => shell.SendToBackCommand,
        (KeyModifiers.Control, Key.D2) => shell.LockCommand,
        (KeyModifiers.Control | KeyModifiers.Alt, Key.D2) => shell.UnlockAllCommand,
        (KeyModifiers.Control, Key.D3) => shell.HideCommand,
        (KeyModifiers.Control | KeyModifiers.Alt, Key.D3) => shell.ShowAllCommand,
        _ => null,
    };
}
