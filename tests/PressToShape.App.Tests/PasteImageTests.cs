using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class PasteImageTests
{
    // Like the system clipboard: the last write replaces the content.
    private sealed class FakeClipboard : ISystemClipboard
    {
        public List<PictureSource> Pictures { get; } = [];

        public List<string> Markers { get; } = [];

        public Task WriteMarkerAsync(string id)
        {
            Markers.Add(id);
            Pictures.Clear();
            return Task.CompletedTask;
        }

        public Task<bool> WriteTextAsync(string text) => throw new System.NotSupportedException();

        public Task<bool> HasPictureAsync() => Task.FromResult(Pictures.Count > 0);

        public Task<IReadOnlyList<PictureSource>> ReadPicturesAsync() => Task.FromResult<IReadOnlyList<PictureSource>>([.. Pictures]);

        public void CopyPicture() => Pictures.Add(new PictureSource("shot.png", () => Task.FromResult(ImageImportTests.Png(100, 50))));
    }

    private sealed class Importer : IPictureImporter
    {
        public Task<PictureImportResult> ImportAsync(byte[] file, System.Threading.CancellationToken cancellation = default) =>
            Task.FromResult(PictureImportResult.Success(PictureData.TryCreate(file)!));
    }

    private readonly FakeClipboard _clipboard = new();
    private readonly DesktopShellViewModel _shell;

    public PasteImageTests() => _shell = new DesktopShellViewModel(
        new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create() with { SystemClipboard = _clipboard, PictureImporter = new Importer() });

    private List<Shape> Shapes => _shell.State.Document.Layers.SelectMany(layer => layer.Shapes).ToList();

    private void CopyRectangle()
    {
        var box = new RectangleShape { Width = 10, Height = 10 };
        _shell.State.Edit(HistoryStepType.DrawRectangle, document => document.AddShapes(_shell.State.ActiveLayerId, [box]));
        _shell.State.SetSelection([box.Id]);
        _shell.CopyCommand.Execute(null);
    }

    [Fact]
    public void Copy_WritesAMarkerOfItsOwn()
    {
        CopyRectangle();
        _shell.CopyCommand.Execute(null);

        Assert.Equal(2, _clipboard.Markers.Distinct().Count());
    }

    [Fact]
    public async Task Paste_PictureCopiedAfterTheObjects_ImportsIt()
    {
        CopyRectangle();
        _clipboard.CopyPicture();

        await _shell.PasteCommand.ExecuteAsync(null);

        Assert.IsType<ImageShape>(Shapes[^1]);
        Assert.Equal(2, Shapes.Count);
    }

    [Fact]
    public async Task Paste_ObjectsCopiedAfterThePicture_PastesThem()
    {
        _clipboard.CopyPicture();
        CopyRectangle();

        await _shell.PasteCommand.ExecuteAsync(null);

        Assert.All(Shapes, shape => Assert.IsType<RectangleShape>(shape));
        Assert.Equal(2, Shapes.Count);
    }

    [Fact]
    public async Task Paste_NothingCopiedButAPicture_IsEnabledAfterRefreshAndImports()
    {
        Assert.False(_shell.PasteCommand.CanExecute(null));
        _clipboard.CopyPicture();

        await _shell.RefreshClipboardAsync();

        Assert.True(_shell.PasteCommand.CanExecute(null));
        Assert.True(_shell.PasteInPlaceCommand.CanExecute(null));
        await _shell.PasteInPlaceCommand.ExecuteAsync(null);
        Assert.IsType<ImageShape>(Assert.Single(Shapes));
    }
}
