using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class OffArtboardDrawingTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    [Fact]
    public void Interaction_DragFullyOffTheArtboard_CreatesTheShape()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Rectangle };
        var interaction = new CanvasInteraction(state);

        interaction.PointerPressed(-300, -300);
        interaction.PointerMoved(-200, -200);
        interaction.PointerReleased(-200, -200);

        Assert.Single(state.Document.Layers[0].Shapes);
    }

    [Theory]
    [InlineData(30, 30)] // above and left of the artboard
    [InlineData(600, 30)] // above it
    [InlineData(300, 300)] // on it
    public void View_DragOffTheArtboard_CreatesTheShape(double x, double y) => HeadlessUi.Run(() =>
    {
        var shell = new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var view = new DesktopShellView { DataContext = shell };
        var window = new Window { Width = 1440, Height = 900, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        shell.State.ActiveTool = Tool.Rectangle;
        var viewport = view.GetVisualDescendants().OfType<CanvasAreaView>().Single().FindControl<Panel>("Viewport")!;
        var start = viewport.TranslatePoint(new Point(x, y), window)!.Value;

        window.MouseDown(start, MouseButton.Left);
        window.MouseMove(start + new Point(60, 40), RawInputModifiers.LeftMouseButton);
        window.MouseUp(start + new Point(60, 40), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Single(shell.State.Document.Layers[0].Shapes);

        window.Close();
    });
}
