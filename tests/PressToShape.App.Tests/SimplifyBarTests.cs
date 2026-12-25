using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class SimplifyBarTests
{
    private static (EditorState State, SimplifySession Session, CanvasAreaViewModel Canvas) Create()
    {
        var line = PathShape.Create([.. Enumerable.Range(0, 20).Select(i => new DocumentNode(i * 10, 100))]);
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [line]));
        state.SetSelection([line.Id]);
        var session = new SimplifySession(state);
        return (state, session, new CanvasAreaViewModel(state, localizer: FakeLocalizer.Create(), simplify: session));
    }

    [Fact]
    public async Task ViewModel_ShowsTheNodeCountAndThePreview()
    {
        var (state, session, canvas) = Create();
        var bar = canvas.SimplifyBar!;
        Assert.False(bar.IsVisible);

        await session.StartAsync();

        Assert.True(bar.IsVisible);
        Assert.Equal("Nodes: 20 → 2", bar.NodesText);
        Assert.Equal(15, bar.Strength, 0.001);
        Assert.Same(state.PreviewDocument, canvas.Document);

        bar.Strength = 80;

        Assert.Equal(0.8, session.Strength, 0.001);
    }

    [Fact]
    public async Task EscapeOnTheCanvas_ClosesTheBar()
    {
        var (state, session, canvas) = Create();
        await session.StartAsync();

        Assert.True(canvas.KeyPressed(CanvasKey.Escape, shift: false));

        Assert.False(session.IsOpen);
        Assert.Same(state.Document, canvas.Document);
    }

    [Fact]
    public void View_ShowsOverTheCanvas_AndEscapeOnItClosesIt() => HeadlessUi.Run(() =>
    {
        var (_, session, canvas) = Create();
        var view = new CanvasAreaView { DataContext = canvas };
        var window = new Window { Content = view, Width = 1200, Height = 900 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var bar = view.GetVisualDescendants().OfType<SimplifyBarView>().Single();
        Assert.False(bar.IsVisible);

        // A short path is simplified at once, without leaving the UI thread.
        Assert.True(session.StartAsync().IsCompleted);
        Dispatcher.UIThread.RunJobs();
        Assert.True(bar.IsVisible);
        var slider = bar.GetVisualDescendants().OfType<Slider>().Single();
        slider.Value = 60;
        Assert.Equal(0.6, session.Strength, 0.001);

        slider.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
        Dispatcher.UIThread.RunJobs();

        Assert.False(session.IsOpen);
        Assert.False(bar.IsVisible);
        window.Close();
    });
}
