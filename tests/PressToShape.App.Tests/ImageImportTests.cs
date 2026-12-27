using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class ImageImportTests
{
    // Takes the content as the picture, as long as its header is that of one.
    private sealed class FakeImporter : IPictureImporter
    {
        public Task<PictureImportResult> ImportAsync(byte[] file, CancellationToken cancellation = default) =>
            Task.FromResult(PictureData.TryCreate(file) is { } picture
                ? PictureImportResult.Success(picture)
                : PictureImportResult.Failure(PictureImportError.Unsupported));
    }

    private readonly EditorState _state = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly ImageImport _import;

    public ImageImportTests() => _import = new ImageImport(_state, new FakeImporter(), _messages, FakeLocalizer.Create());

    // The start of a PNG file of this size, with as much filler as asked for.
    internal static byte[] Png(int width, int height, int filler = 1)
    {
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        return [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. Chunk("IHDR"u8, header), .. Chunk("IDAT"u8, new byte[filler])];
    }

    private static byte[] Chunk(ReadOnlySpan<byte> type, byte[] data)
    {
        var chunk = new byte[data.Length + 12];
        BinaryPrimitives.WriteInt32BigEndian(chunk, data.Length);
        type.CopyTo(chunk.AsSpan(4));
        data.CopyTo(chunk, 8);
        return chunk;
    }

    private static PictureSource Source(string name, byte[] content) => new(name, () => Task.FromResult(content));

    private List<ImageShape> Images => _state.Document.Layers.SelectMany(layer => layer.Shapes).OfType<ImageShape>().ToList();

    [Fact]
    public async Task ImportAsync_SmallPicture_IsCenteredAtItsSizeAndSelected()
    {
        Assert.True(await _import.ImportAsync([Source("a.png", Png(200, 100))]));

        var image = Assert.Single(Images);
        Assert.Equal((500, 350, 200, 100), (image.X, image.Y, image.Width, image.Height));
        Assert.Equal(image.Id, Assert.Single(_state.SelectedShapeIds));
        Assert.Empty(_messages.Errors);
    }

    [Fact]
    public async Task ImportAsync_PictureLargerThanTheArtboard_IsScaledToFit()
    {
        await _import.ImportAsync([Source("a.png", Png(2400, 800))]);

        var image = Assert.Single(Images);
        Assert.Equal((0, 200, 1200, 400), (image.X, image.Y, image.Width, image.Height));
    }

    [Fact]
    public async Task ImportAsync_SeveralPictures_AreOffsetAndOneStep()
    {
        await _import.ImportAsync([Source("a.png", Png(200, 100)), Source("b.png", Png(200, 100))], (100, 100));

        Assert.Equal([(0d, 50d), (10d, 60d)], Images.Select(image => (image.X, image.Y)));
        Assert.Same(Images[0].Picture, Images[1].Picture);
        Assert.Equal(2, _state.SelectedShapeIds.Length);

        _state.Undo();

        Assert.Empty(Images);
    }

    [Fact]
    public async Task ImportAsync_SomeFail_ImportsTheRestAndNamesThem()
    {
        var missing = new PictureSource("gone.png", () => Task.FromException<byte[]>(new FileNotFoundException()));

        await _import.ImportAsync([Source("text.png", [1, 2, 3]), missing, Source("ok.png", Png(10, 10))]);

        Assert.Single(Images);
        var message = Assert.Single(_messages.Errors);
        Assert.Contains("text.png", message, StringComparison.Ordinal);
        Assert.Contains("gone.png", message, StringComparison.Ordinal);
        Assert.DoesNotContain("ok.png", message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ImportAsync_NothingImportable_LeavesTheDocument()
    {
        var before = _state.Document;

        Assert.False(await _import.ImportAsync([Source("text.png", [1, 2, 3])]));

        Assert.Same(before, _state.Document);
    }

    [Fact]
    public async Task ImportAsync_PastTheFileLimit_RefusesThePicture()
    {
        // Two of these fit into the 128 MB the content of a file may have, three do not.
        await _import.ImportAsync([Source("first.png", Png(10, 10, 45_000_000)), Source("second.png", Png(11, 11, 45_000_000)), Source("third.png", Png(12, 12, 45_000_000))]);

        Assert.Equal(2, Images.Count);
        Assert.Contains("third.png", Assert.Single(_messages.Errors), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task ImportAsync_LayerLockedOrHidden_DoesNothing(bool locked, bool hidden)
    {
        var layer = _state.Document.Layers[0];
        _state.Edit(PressToShape.Core.History.HistoryStepType.PasteShapes, document => document with { Layers = [layer with { IsLocked = locked, IsVisible = !hidden }] });

        Assert.False(_import.CanImport);
        Assert.False(await _import.ImportAsync([Source("a.png", Png(10, 10))]));
        Assert.Empty(Images);
    }

    [Fact]
    public async Task ImportAsync_WhileReading_IsBusyAndCountsAsADrag()
    {
        var content = new TaskCompletionSource<byte[]>();

        var importing = _import.ImportAsync([new PictureSource("a.png", () => content.Task)]);

        Assert.True(_import.IsBusy);
        Assert.True(_state.IsDragInProgress);
        Assert.False(_import.CanImport);
        content.SetResult(Png(10, 10));
        await importing;
        Assert.False(_import.IsBusy);
        Assert.False(_state.IsDragInProgress);
    }
}
