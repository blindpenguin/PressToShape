using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.IO;
using PressToShape.Core.Sketching;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchFileTests
{
    private const string TooLarge = "Could not save “big.p2s”. The drawing is too large.";

    // A sketch layer that has this many tiles, all with the same pixels.
    private static Document Sketched(int tiles)
    {
        var pixels = new byte[SketchTile.ByteCount];
        pixels[3] = 255;
        var tile = new SketchTile(pixels);
        var raster = SketchRaster.ForArtboard(100, 100).With(
            Enumerable.Range(0, tiles).Select(i => new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(i, 0), tile)));
        return Document.Create("Layer").AddLayer(new Layer { Name = "Sketch", Sketch = new SketchContent { Raster = raster } });
    }

    // One tile more than a file may hold.
    private static Document Oversized() => Sketched((int)(ProjectFile.MaxSketchBytes / SketchTile.ByteCount) + 1);

    private static (DocumentFileService Service, EditorState State, FakeFileStore Files, FakeFileDialogs Dialogs, FakeMessageDialogs Messages) Setup()
    {
        var state = new EditorState(Document.Create("Layer"));
        var files = new FakeFileStore();
        var dialogs = new FakeFileDialogs();
        var messages = new FakeMessageDialogs();
        var service = new DocumentFileService(
            state, new DocumentSession(state), new RecentFiles(new MemorySettingsStore()), files, dialogs, messages, FakeLocalizer.Create(), () => { });
        return (service, state, files, dialogs, messages);
    }

    [Fact]
    public async Task SaveAs_DrawingOverTheLimit_WritesNothingAndSaysWhy()
    {
        var (service, state, files, dialogs, messages) = Setup();
        state.Edit(HistoryStepType.AddLayer, _ => Oversized());
        dialogs.SaveAnswers.Enqueue("/big.p2s");

        var saved = await service.SaveAsAsync();

        Assert.False(saved);
        Assert.Empty(files.Files);
        Assert.Equal([TooLarge], messages.Errors);
    }

    [Fact]
    public async Task Open_DamagedSketch_OpensAndSaysSo()
    {
        var (service, state, files, dialogs, messages) = Setup();
        var stream = new MemoryStream();
        stream.Write(ProjectFile.Write(Sketched(1)));
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, leaveOpen: true))
        {
            archive.Entries.Single(entry => entry.FullName.StartsWith("sketch/", System.StringComparison.Ordinal)).Delete();
        }

        files.Files["/damaged.p2s"] = stream.ToArray();
        dialogs.OpenAnswers.Enqueue("/damaged.p2s");

        await service.OpenAsync();

        Assert.Equal(2, state.Document.Layers.Length);
        Assert.Equal(["Parts of a sketch could not be read and are empty."], messages.Errors);
    }

    [Fact]
    public async Task DrawingSaver_DrawingOverTheLimit_KeepsTheStoredOneAndSaysWhy()
    {
        var state = new EditorState(Document.Create("Layer"));
        var library = new FakeDrawingLibrary();
        var messages = new FakeMessageDialogs();
        var saver = new DrawingSaver(state, library, new FakeTextMeasurer(), new ManualTimeProvider(), messages, FakeLocalizer.Create());
        saver.Start(null, "Untitled");
        state.Edit(HistoryStepType.AddLayer, _ => Oversized());

        var saved = await saver.SaveNowAsync();

        Assert.False(saved);
        Assert.Empty(library.Drawings);
        Assert.Equal(["The drawing is too large to be saved. The last saved version is kept."], messages.Errors);
    }
}
