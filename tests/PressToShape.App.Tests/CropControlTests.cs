using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class CropControlTests
{
    [Fact]
    public void Bar_IsShownInCropModeAndItsButtonsEndIt() => HeadlessUi.Run(() =>
    {
        var state = new EditorState();
        var image = new ImageShape { Picture = PictureData.TryCreate(ImageImportTests.Png(200, 100))!, Width = 200, Height = 100 };
        state.Edit(HistoryStepType.ImportImage, document => document.AddShapes(state.ActiveLayerId, [image]));
        state.SetSelection([image.Id]);
        var view = new CropBarView { DataContext = new CropBarViewModel(state, FakeLocalizer.Create()) };
        var window = new Window { Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        Assert.False(view.IsVisible);

        state.BeginCrop();
        Dispatcher.UIThread.RunJobs();
        var buttons = view.GetVisualDescendants().OfType<Button>().ToList();

        Assert.True(view.IsVisible);
        Assert.Equal(["Confirm", "Cancel"], buttons.Select(button => (string)button.Content!));

        state.SetCropFrame(new ImageCrop(0, 0, 0.5, 1));
        buttons[0].Command!.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.False(view.IsVisible);
        Assert.Equal(100, state.Document.FindShape(image.Id)!.Shape.Width);
        window.Close();
    });
}
