using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class LayerOpacityRenderTests
{
    // The headless tests draw without pixels, so this only checks that faded layers, one with a faded shape, can be drawn.
    [Fact]
    public void Render_FadedLayers_DoesNotThrow() => HeadlessUi.Run(() =>
    {
        var document = Document.Create("L");
        var layer = document.Layers[0].Id;
        document = document.AddShape(layer, new RectangleShape { Width = 50, Height = 50 }).SetLayerOpacity(layer, 0.5);
        var control = new DocumentCanvasControl { Document = document, Width = 400, Height = 300 };
        var window = new Window { Content = control, Width = 400, Height = 300 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        using var bitmap = new RenderTargetBitmap(new PixelSize(400, 300));
        bitmap.Render(control);
        window.Close();
    });

    [Fact]
    public void LayersView_SliderValueChange_WithoutADrag_ChangesNothing() => HeadlessUi.Run(() =>
    {
        var state = new EditorState(Document.Create("L"));
        var view = new LayersView { DataContext = new LayersViewModel(state, new ObjectEditor(state), FakeLocalizer.Create()) };
        var window = new Window { Content = view, Width = 320, Height = 400 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        view.FindControl<Slider>("LayerOpacitySlider")!.Value = 30;

        Assert.Equal(1, state.Document.Layers[0].Opacity);
        window.Close();
    });
}
