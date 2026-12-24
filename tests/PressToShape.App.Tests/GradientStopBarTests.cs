using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class GradientStopBarTests
{
    // A bar 214 wide with stops of 14: the gradient runs from 7 to 207.
    private static void WithBar(System.Action<Window, GradientViewModel, EditorState> test) => HeadlessUi.Run(() =>
    {
        var box = new RectangleShape { Width = 20, Height = 20 };
        var document = Document.Create("L");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [box]));
        state.SetSelection([box.Id]);
        var viewModel = new GradientViewModel(state, FakeLocalizer.Create("en"));
        viewModel.SetType(PaintSlot.Fill, PaintType.Linear);

        var bar = new GradientStopBar { DataContext = viewModel, Width = 214, Height = 28 };
        var window = new Window { Content = bar, Width = 214, Height = 28 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            test(window, viewModel, state);
        }
        finally
        {
            window.Close();
        }

        return true;
    });

    [Fact]
    public void Press_BetweenStops_AddsOne_AndDraggingMovesIt() => WithBar((window, viewModel, state) =>
    {
        window.MouseDown(new Point(107, 14), MouseButton.Left);
        window.MouseMove(new Point(157, 14), RawInputModifiers.LeftMouseButton);
        window.MouseUp(new Point(157, 14), MouseButton.Left);

        Assert.Equal([0, 0.75, 1], viewModel.Stops.Select(stop => stop.Position));
        Assert.Equal(1, viewModel.SelectedStop);
    });

    [Fact]
    public void Keys_MoveAndDeleteTheSelectedStop() => WithBar((window, viewModel, state) =>
    {
        window.MouseDown(new Point(107, 14), MouseButton.Left);
        window.MouseUp(new Point(107, 14), MouseButton.Left);

        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.Shift);

        Assert.Equal(0.6, viewModel.Stops[1].Position, 6);
        window.KeyPressQwerty(PhysicalKey.Delete, RawInputModifiers.None);
        window.KeyPressQwerty(PhysicalKey.Delete, RawInputModifiers.None);
        Assert.Equal(2, viewModel.Stops.Length);
    });

    [Fact]
    public void AddStop_AtTheLimit_DoesNothing() => WithBar((window, viewModel, state) =>
    {
        while (viewModel.CanAddStop())
        {
            viewModel.AddStop(0.5);
        }

        viewModel.AddStop(0.2);

        Assert.Equal(GradientPaint.MaxStops, viewModel.Stops.Length);
    });
}
