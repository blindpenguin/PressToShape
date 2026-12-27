using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.Sketching;
using SkiaSharp;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchImportTests
{
    // A red picture of 40 by 20 pixels.
    private static readonly byte[] Red = RedPng();

    private static byte[] RedPng()
    {
        using var bitmap = new SKBitmap(40, 20);
        bitmap.Erase(SKColors.Red);
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private sealed class FakeImporter : IPictureImporter
    {
        public Task<PictureImportResult> ImportAsync(byte[] file, CancellationToken cancellation = default) =>
            Task.FromResult(PictureData.TryCreate(file) is { } picture
                ? PictureImportResult.Success(picture)
                : PictureImportResult.Failure(PictureImportError.Unsupported));
    }

    private readonly EditorState _state = new(Document.Create("Layer 1").ResizeArtboard(200, 100, 0, 0));
    private readonly FakeMessageDialogs _messages = new();
    private readonly ImageImport _import;

    public SketchImportTests()
    {
        _import = new ImageImport(_state, new FakeImporter(), _messages, FakeLocalizer.Create());
        new LayerEditor(_state, FakeLocalizer.Create()).AddSketch();
    }

    private static PictureSource Source(byte[] bytes) => new("red.png", () => Task.FromResult(bytes));

    private static int Alpha(Document document, int x, int y) => document.Layers[0].Sketch!.Raster.Tiles.TryGetValue(new TilePosition(x / 128, y / 128), out var tile)
        ? tile.Pixels[((y % 128) * 128 + x % 128) * 4 + 3]
        : 0;

    [Fact]
    public async Task Import_OnASketchLayer_FloatsInTheMiddle()
    {
        Assert.True(await _import.ImportAsync([Source(Red)]));

        var floating = _state.Placement!.Floating;
        Assert.Equal((80, 40, 40, 20), (floating.X, floating.Y, floating.Width, floating.Height));
        Assert.Equal(0, Alpha(_state.Document, 100, 50));
        Assert.Empty(_messages.Errors);
    }

    [Fact]
    public async Task Import_Confirmed_BecomesPixels()
    {
        await _import.ImportAsync([Source(Red)]);

        _state.PlaceAndContinue();

        Assert.Equal(255, Alpha(_state.Document, 100, 50));
        Assert.Equal(HistoryStepType.ImportImage, _state.History.Steps[^1]);
    }

    [Fact]
    public async Task Import_Cancelled_LeavesTheSketch()
    {
        var before = _state.Document;
        await _import.ImportAsync([Source(Red)], (20, 20));

        _state.CancelPlacement();

        Assert.Null(_state.Placement);
        Assert.Same(before, _state.Document);
    }

    [Fact]
    public async Task Import_TwoPictures_ArePlacedOneAfterAnother()
    {
        await _import.ImportAsync([Source(Red), Source(Red)], (20, 20));

        _state.PlaceAndContinue();
        Assert.NotNull(_state.Placement);
        _state.PlaceAndContinue();

        Assert.Null(_state.Placement);
        Assert.Equal([HistoryStepType.AddLayer, HistoryStepType.ImportImage, HistoryStepType.ImportImage], _state.History.Steps);
    }

    [Fact]
    public async Task Snapshot_WhilePicturesWait_KeepsAllOfThem()
    {
        await _import.ImportAsync([Source(Red), Source(Red)], (20, 20));

        var saved = TextEditResult.Snapshot(_state, measurer: null);

        // The second picture lies a step to the right and below the first.
        var second = 20 + (int)ImageImport.Offset;
        Assert.Equal(255, Alpha(saved, 2, 12));
        Assert.Equal(255, Alpha(saved, second + 19, second + 9));
    }

    [Fact]
    public async Task Tap_Outside_WithThePencil_PlacesAndDrawsNothing()
    {
        var interaction = new CanvasInteraction(_state);
        _state.ActiveTool = Tool.Pencil;
        await _import.ImportAsync([Source(Red)]);

        interaction.PointerPressed(10, 90);
        interaction.PointerReleased(10, 90);

        Assert.Null(_state.Placement);
        Assert.Equal(0, Alpha(_state.Document, 10, 90));
    }

    [Fact]
    public async Task Import_OfAPictureThatCannotBeDecoded_SaysSo()
    {
        Assert.False(await _import.ImportAsync([Source(ImageImportTests.Png(10, 10))]));

        Assert.Null(_state.Placement);
        Assert.Single(_messages.Errors);
    }
}
