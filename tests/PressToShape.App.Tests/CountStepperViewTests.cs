using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Material.Icons;
using Material.Icons.Avalonia;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class CountStepperViewTests
{
    private static (Window Window, EditorState State, CanvasAreaViewModel Canvas, CountStepperView Below) Show(int count)
    {
        var settings = new GeneratorSettings { Layout = GeneratorLayoutType.Circle, CircleCount = count, StartRadius = 50, EndRadius = 50, OriginX = 600, OriginY = 400 };
        var generator = new GroupShape { Children = [new RectangleShape { X = -5, Y = -5, Width = 10, Height = 10 }], Generator = settings };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        var canvas = new CanvasAreaViewModel(state);
        var view = new CanvasAreaView { DataContext = canvas };
        var window = new Window { Content = view, Width = 1200, Height = 900 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var below = view.GetVisualDescendants().OfType<CountStepperView>().First(v => v.IsVisible);
        return (window, state, canvas, below);
    }

    private static Point CenterOf(CountStepperView stepper, string name, Window window)
    {
        var button = stepper.GetVisualDescendants().OfType<RepeatButton>().Single(b => b.Name == name);
        return button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
    }

    private static int Count(EditorState state) => ((GroupShape)state.Document.Layers[0].Shapes[0]).Generator!.CircleCount;

    [Fact]
    public void Click_OnAnArrow_ChangesTheCountKeepsTheSelectionAndIsOneStep() => HeadlessUi.Run(() =>
    {
        var (window, state, _, below) = Show(12);
        var at = CenterOf(below, "Increase", window);

        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(13, Count(state));
        Assert.Single(state.SelectedShapeIds);
        Assert.False(state.IsDragInProgress);
        state.Undo();
        Assert.Equal(12, Count(state));
        window.Close();
    });

    // Without it every repeat of a held arrow would be a step of its own.
    [Fact]
    public void Press_OnAnArrow_HoldsUntilTheRelease() => HeadlessUi.Run(() =>
    {
        var (window, state, _, below) = Show(12);
        var at = CenterOf(below, "Increase", window);

        window.MouseDown(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        // Counted at once, so that the release adds nothing to what was held.
        Assert.Equal(13, Count(state));
        Assert.True(state.IsDragInProgress);
        Assert.False(state.CanUndo);
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        Assert.False(state.IsDragInProgress);
        Assert.Equal(13, Count(state));
        window.Close();
    });

    // The icons come from a style of the application, so the view is given the same styles.
    [Fact]
    public void Arrows_HaveTheirIcons() => HeadlessUi.Run(() =>
    {
        var (window, _, _, below) = Show(12);

        var icons = below.GetVisualDescendants().OfType<RepeatButton>()
            .ToDictionary(b => b.Name!, b => b.GetVisualDescendants().OfType<MaterialIcon>().Single().Kind);

        Assert.Equal(MaterialIconKind.ChevronLeft, icons["Decrease"]);
        Assert.Equal(MaterialIconKind.ChevronRight, icons["Increase"]);
        window.Close();
    });

    [Fact]
    public void Release_AfterTheArrowReachedItsLimit_EndsTheHold() => HeadlessUi.Run(() =>
    {
        var (window, state, _, below) = Show(2);
        var at = CenterOf(below, "Decrease", window);

        window.MouseDown(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(1, Count(state));
        Assert.False(state.IsDragInProgress);
        Assert.True(state.CanUndo);
        window.Close();
    });

    [Fact]
    public void Press_OnTheNumber_DoesNotReachTheCanvas() => HeadlessUi.Run(() =>
    {
        var (window, state, _, below) = Show(12);
        var number = below.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "Number");
        var at = number.TranslatePoint(new Point(number.Bounds.Width / 2, number.Bounds.Height / 2), window)!.Value;

        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Single(state.SelectedShapeIds);
        window.Close();
    });
}
