using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;
using AutomationProperties = Avalonia.Automation.AutomationProperties;

namespace PressToShape.App.Tests;

// Only what bindings and view models cannot show: the real view's enabled states and the Shift state of a swatch click.
[Collection(HeadlessUi.CollectionName)]
public class PropertiesViewColorTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private static (Window Window, PropertiesView View, EditorState State, PropertiesViewModel Properties) Show(Document? document = null)
    {
        var state = new EditorState(document ?? Document.Create("L"));
        var properties = new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create());
        var view = new PropertiesView { DataContext = properties };
        var window = new Window { Width = 400, Height = 900, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (window, view, state, properties);
    }

    private static T Named<T>(PropertiesView view, string name) where T : Control =>
        view.GetVisualDescendants().OfType<T>().First(control => control.Name == name);

    private static TextBox TextBoxNamed(PropertiesView view, string automationName) =>
        view.GetVisualDescendants().OfType<TextBox>().First(box => AutomationProperties.GetName(box) == automationName);

    [Fact]
    public void Swatches_HaveACheckerboardBehindTheColor() => HeadlessUi.Run(() =>
    {
        var (window, view, _, _) = Show(Document.Create("L").AddSwatch(Color.FromRgb(255, 0, 0) with { A = 0 }));

        var boards = view.GetVisualDescendants().OfType<Border>()
            .Where(border => border.Classes.Contains("swatch") || border.Classes.Contains("smallSwatch"))
            .Where(border => border.Child is Border);

        Assert.NotEmpty(boards);
        Assert.All(boards, board => Assert.IsType<Avalonia.Media.DrawingBrush>(board.Background));

        window.Close();
    });

    [Fact]
    public void NothingSelected_ColorControlsAndStrokeWidthAreEnabled_OpacityIsNot() => HeadlessUi.Run(() =>
    {
        var (window, view, _, _) = Show();

        Assert.True(Named<Button>(view, "FillSwatchButton").IsEnabled);
        Assert.True(Named<Button>(view, "StrokeSwatchButton").IsEnabled);
        Assert.True(TextBoxNamed(view, "Stroke width").IsEnabled);
        Assert.False(Named<Slider>(view, "OpacitySlider").IsEnabled);

        window.Close();
    });

    [Fact]
    public void ShiftClickOnASwatch_AppliesItToTheStroke_AndAPlainClickToTheFill() => HeadlessUi.Run(() =>
    {
        var document = Document.Create("L").AddSwatch(Red);
        var (window, view, state, _) = Show(document);
        var shape = new RectangleShape { Width = 10, Height = 10 };
        state.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(state.ActiveLayerId, shape));
        state.SelectOnly(shape.Id);
        Dispatcher.UIThread.RunJobs();
        var swatch = Named<ItemsControl>(view, "PaletteStrip").GetVisualDescendants().OfType<Button>().Single();
        var center = swatch.TranslatePoint(new Point(swatch.Bounds.Width / 2, swatch.Bounds.Height / 2), window)!.Value;

        window.MouseDown(center, MouseButton.Left, RawInputModifiers.Shift);
        window.MouseUp(center, MouseButton.Left, RawInputModifiers.Shift);
        var afterShift = state.Document.FindShape(shape.Id)!.Shape.Appearance;
        Assert.Equal(Red, afterShift.Stroke);
        Assert.Equal(Appearance.Default.Fill, afterShift.Fill);

        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Assert.Equal(Red, state.Document.FindShape(shape.Id)!.Shape.Appearance.Fill);

        window.Close();
    });

    // The picker has no template (and no size) unless the app includes the ColorPicker theme, which FluentTheme does not do.
    [Fact]
    public void TheApp_IncludesTheColorPickerTheme()
    {
        var xaml = System.IO.File.ReadAllText(RepoPaths.Combine("src/PressToShape.App/PressToShapeApp.axaml"));

        Assert.Contains("avares://Avalonia.Controls.ColorPicker/Themes/Fluent/Fluent.xaml", xaml, System.StringComparison.Ordinal);
    }

    [Fact]
    public void TheColorPicker_WithTheAppsStyles_HasASize() => HeadlessUi.Run(() =>
    {
        var picker = new ColorView { IsAlphaVisible = true, IsHexInputVisible = true };
        var window = new Window { Width = 400, Height = 900, Content = new StackPanel { Children = { picker } } };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.True(picker.Bounds.Height > 100, $"The ColorView is {picker.Bounds.Height} high.");

        window.Close();
    });

    // The picker raises no change when the chosen color is the one it already holds, so Enter in the picker counts as the choice.
    [Fact]
    public void EnterInThePicker_OnAShapeWithoutStroke_AppliesTheShownColor() => HeadlessUi.Run(() =>
    {
        var (window, view, state, _) = Show();
        var shape = new RectangleShape { Width = 10, Height = 10, Appearance = new Appearance { Stroke = null } };
        state.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(state.ActiveLayerId, shape));
        state.SetSelection([shape.Id]);
        Dispatcher.UIThread.RunJobs();
        var swatch = Named<Button>(view, "StrokeSwatchButton");
        swatch.Flyout!.ShowAt(swatch);
        Dispatcher.UIThread.RunJobs();
        var picker = ((ColorPickerView)((Flyout)swatch.Flyout).Content!).FindControl<ColorEditorView>("Editor")!.FindControl<ColorView>("Picker")!;

        picker.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
        swatch.Flyout.Hide();
        Dispatcher.UIThread.RunJobs();

        Assert.NotNull(state.Document.Layers[0].Shapes[0].Appearance.Stroke);
        window.Close();
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TypedHexColor_IsAppliedAsOneStep_ByEnterOrByClosingThePicker(bool enter) => HeadlessUi.Run(() =>
    {
        var (window, view, state, _) = Show();
        var shape = new RectangleShape { Width = 10, Height = 10, Appearance = new Appearance { Stroke = null } };
        state.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(state.ActiveLayerId, shape));
        state.SetSelection([shape.Id]);
        Dispatcher.UIThread.RunJobs();
        var steps = state.History.Steps.Count;
        var swatch = Named<Button>(view, "StrokeSwatchButton");
        swatch.Flyout!.ShowAt(swatch);
        Dispatcher.UIThread.RunJobs();
        var box = ((ColorPickerView)((Flyout)swatch.Flyout).Content!).FindControl<ColorEditorView>("Editor")!.FindControl<PressToShape.App.Controls.HexColorBox>("HexBox")!;

        box.Text = "00ff00";
        if (enter)
        {
            box.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
        }

        swatch.Flyout.Hide();
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(Color.FromRgb(0, 255, 0), state.Document.Layers[0].Shapes[0].Appearance.Stroke!.FlatColor);
        Assert.Equal(steps + 1, state.History.Steps.Count);
        window.Close();
    });
}
