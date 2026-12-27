using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using CoreColor = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Views.Editor;

/// <summary>
/// The Properties tab. The code-behind only forwards: the number fields (shared with the contextual bar of the tablet layout), the pickers' open and close (see <see cref="ColorPickerView"/>),
/// the palette swatches (with the Shift state), and the opacity slider's drag. Every decision is in <see cref="PropertiesViewModel"/>.
/// </summary>
public partial class PropertiesView : UserControl
{
    // Button.Click has no key state: the strip remembers whether Shift was down when the pointer went down on a swatch.
    private bool _shiftOnSwatch;

    private PropertiesViewModel? _watched;

    public PropertiesView()
    {
        InitializeComponent();

        PaletteStrip.AddHandler(PointerPressedEvent, OnSwatchPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);

        // A number field commits when it is left or Enter is pressed, and goes back to the shown value on Escape.
        NumberFieldBehavior.Attach(this);

        OpacitySlider.AddHandler(PointerPressedEvent, OnOpacityPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        OpacitySlider.AddHandler(PointerReleasedEvent, OnOpacityReleased, RoutingStrategies.Bubble, handledEventsToo: true);
        OpacitySlider.PointerCaptureLost += OnOpacityCaptureLost;
        OpacitySlider.KeyDown += OnOpacityKeyDown;
        OpacitySlider.KeyUp += OnOpacityKeyUp;
        OpacitySlider.PropertyChanged += OnOpacitySliderPropertyChanged;
    }

    private PropertiesViewModel? Properties => DataContext as PropertiesViewModel;

    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_watched is not null)
        {
            _watched.PropertyChanged -= OnPropertiesChanged;
        }

        _watched = Properties;
        if (_watched is not null)
        {
            _watched.PropertyChanged += OnPropertiesChanged;
        }

        RevealLater();
    }

    private void OnPropertiesChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PropertiesViewModel.SectionToReveal))
        {
            RevealLater();
        }
    }

    // A panel that has just opened is not laid out yet, so the section is brought into sight after the layout.
    private void RevealLater()
    {
        if (Properties?.SectionToReveal is null)
        {
            return;
        }

        Dispatcher.UIThread.Post(
            () =>
            {
                Control? section = Properties?.SectionToReveal switch
                {
                    PropertiesSection.Brush => BrushSection,
                    PropertiesSection.Text => TextSection,
                    PropertiesSection.Appearance => AppearanceSection,
                    PropertiesSection.Node => NodeSection,
                    _ => null,
                };
                if (section is not null)
                {
                    section.BringIntoView();
                    Properties!.SectionToReveal = null;
                }
            },
            DispatcherPriority.Background);
    }

    private void OnFillFlyoutOpened(object? sender, System.EventArgs e) => FillPicker.Open();

    private void OnFillFlyoutClosed(object? sender, System.EventArgs e)
    {
        FillPicker.Close();
        CanvasFocus.RestoreAfterFlyout(FillSwatchButton);
    }

    // The stored palettes can change at any time, in the settings or with Save, so the submenu is filled when the menu opens. A name is shown
    // in a text block, because an underscore in a plain header would be taken as an access key.
    private void OnPaletteMenuOpening(object? sender, System.EventArgs e)
    {
        if (sender is MenuFlyout menu && menu.Items[0] is MenuItem load && Properties?.Palette.Commands is { } commands)
        {
            load.ItemsSource = commands.StoredNames()
                .Select(name => new MenuItem { Header = new TextBlock { Text = name }, Command = commands.Load, CommandParameter = name })
                .ToList();
        }
    }

    private void OnPaletteMenuClosed(object? sender, System.EventArgs e) => CanvasFocus.RestoreAfterFlyout(PaletteMenuButton);

    private void OnFillCloseRequested(object? sender, System.EventArgs e) => FillSwatchButton.Flyout?.Hide();

    private void OnFillNoneClick(object? sender, RoutedEventArgs e) => Properties?.Fill.ToggleNone();

    private void OnSketchFlyoutOpened(object? sender, System.EventArgs e) => SketchPicker.Open();

    private void OnSketchFlyoutClosed(object? sender, System.EventArgs e)
    {
        SketchPicker.Close();
        CanvasFocus.RestoreAfterFlyout(SketchSwatchButton);
    }

    private void OnSketchCloseRequested(object? sender, System.EventArgs e) => SketchSwatchButton.Flyout?.Hide();

    private void OnStrokeFlyoutOpened(object? sender, System.EventArgs e) => StrokePicker.Open();

    private void OnStrokeFlyoutClosed(object? sender, System.EventArgs e)
    {
        StrokePicker.Close();
        CanvasFocus.RestoreAfterFlyout(StrokeSwatchButton);
    }

    private void OnStrokeCloseRequested(object? sender, System.EventArgs e) => StrokeSwatchButton.Flyout?.Hide();

    private void OnStrokeNoneClick(object? sender, RoutedEventArgs e) => Properties?.Stroke.ToggleNone();

    private void OnOpacityPressed(object? sender, PointerPressedEventArgs e) => Properties?.BeginOpacityDrag();

    private void OnOpacityReleased(object? sender, PointerReleasedEventArgs e) => Properties?.EndOpacityDrag();

    private void OnOpacityCaptureLost(object? sender, PointerCaptureLostEventArgs e) => Properties?.EndOpacityDrag();

    private void OnOpacityKeyDown(object? sender, KeyEventArgs e) => Properties?.BeginOpacityDrag();

    private void OnOpacityKeyUp(object? sender, KeyEventArgs e) => Properties?.EndOpacityDrag();

    private void OnOpacitySliderPropertyChanged(object? sender, Avalonia.AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Avalonia.Controls.Primitives.RangeBase.ValueProperty && e.NewValue is double value)
        {
            Properties?.PreviewOpacity(value);
        }
    }

    private void OnSwatchPointerPressed(object? sender, PointerPressedEventArgs e) =>
        _shiftOnSwatch = e.KeyModifiers.HasFlag(KeyModifiers.Shift);

    private void OnSwatchClick(object? sender, RoutedEventArgs e)
    {
        var toStroke = _shiftOnSwatch;
        _shiftOnSwatch = false;
        if (ColorOf(sender) is { } color)
        {
            Properties?.Palette.Apply(color, toStroke);
        }
    }

    private void OnRemoveSwatchClick(object? sender, RoutedEventArgs e)
    {
        if (ColorOf(sender) is { } color)
        {
            Properties?.Palette.RemoveSwatch(color);
        }
    }

    private static CoreColor? ColorOf(object? sender) => (sender as Control)?.DataContext is CoreColor color ? color : null;
}
