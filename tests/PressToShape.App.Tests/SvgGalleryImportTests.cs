using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class SvgGalleryImportTests
{
    private readonly FakeDrawingLibrary _library = new();
    private readonly FakeFileStore _files = new();
    private readonly FakeFileDialogs _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly GalleryViewModel _gallery;

    public SvgGalleryImportTests()
    {
        var localizer = FakeLocalizer.Create();
        _gallery = new GalleryViewModel(
            localizer, _library, _files, _dialogs, _messages, new(), new FakeThumbnails(),
            (_, _) => Task.CompletedTask, () => Task.CompletedTask,
            svg: new SvgLoader(new FakeTextMeasurer(), new PictureImporter(), localizer));
    }

    private static byte[] Svg(string body) =>
        Encoding.UTF8.GetBytes($"<svg xmlns='http://www.w3.org/2000/svg' width='40' height='30'>{body}</svg>");

    private Document Drawing(string name) =>
        ProjectFile.Read(_library.Read(_library.List().Single(entry => entry.Name == name).Id)).Document!;

    [Fact]
    public async Task Import_Svg_MakesADrawingNamedAfterTheFile()
    {
        _files.Files["/in/logo.svg"] = Svg("<rect width='5' height='5'/>");
        _dialogs.ImportAnswers.Enqueue(["/in/logo.svg"]);

        await _gallery.ImportCommand.ExecuteAsync(null);

        var drawing = Drawing("logo");
        Assert.Equal((40, 30), (drawing.ArtboardWidth, drawing.ArtboardHeight));
        Assert.Single(drawing.Layers[0].Shapes);
        Assert.Empty(_messages.Errors);
    }

    [Fact]
    public async Task AddSharedDrawing_SvgWithLeftOutParts_IsAddedAndTold()
    {
        var added = await _gallery.AddSharedDrawingAsync(new SharedDrawing("icon.svg", Svg("<rect width='5' height='5' filter='url(#f)'/>")));

        Assert.Equal("icon", added?.Name);
        Assert.Contains("icon.svg", Assert.Single(_messages.Errors), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AddSharedDrawing_RefusedSvg_AddsNothing()
    {
        var added = await _gallery.AddSharedDrawingAsync(new SharedDrawing("big.svg", "<svg width='99999' height='1'/>"u8.ToArray()));

        Assert.Null(added);
        Assert.Empty(_library.List());
        Assert.Single(_messages.Errors);
    }
}
