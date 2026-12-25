using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public class ExportServiceTests
{
    private readonly FakeFileStore _files = new();
    private readonly FakeFileDialogs _fileDialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly FakeExportDialogs _dialogs = new() { Format = ExportFormat.Jpeg };
    private readonly FailingExporter _exporter = new();
    private readonly EditorState _state = new();
    private readonly DocumentSession _session;
    private readonly DocumentFileService _service;

    public ExportServiceTests()
    {
        _session = new DocumentSession(_state);
        var settings = new MemorySettingsStore();
        _service = new DocumentFileService(_state, _session, new RecentFiles(settings, true), _files, _fileDialogs, _messages,
            FakeLocalizer.Create("en", null), new FakeTextMeasurer(), () => { }, export: new ExportServices(_dialogs, _exporter, settings));
    }

    [Fact]
    public async Task Export_Confirmed_WritesTheFileAndLeavesTheDocument()
    {
        var document = _state.Document;
        _fileDialogs.ExportAnswers.Enqueue("/out/picture");

        await _service.ExportAsync();

        Assert.Equal(new byte[] { 1, 2, 3 }, _files.Files["/out/picture.jpg"]);
        Assert.Equal("Untitled.jpg", Assert.Single(_fileDialogs.SuggestedExportNames));
        Assert.Equal(ExportFormat.Jpeg, Assert.Single(_fileDialogs.AskedFormats));
        Assert.Same(document, _state.Document);
        Assert.False(_session.IsDirty);
        Assert.Null(_session.Path);
    }

    [Fact]
    public async Task Export_DialogCancelled_AsksForNoFile()
    {
        _dialogs.Confirms = false;

        await _service.ExportAsync();

        Assert.Empty(_fileDialogs.SuggestedExportNames);
        Assert.Empty(_files.Files);
    }

    [Fact]
    public async Task Export_FileSelectionCancelled_MakesNothing()
    {
        await _service.ExportAsync();

        Assert.False(_exporter.Asked);
        Assert.Empty(_files.Files);
    }

    [Fact]
    public async Task Export_Fails_SaysSoAndWritesNothing()
    {
        _exporter.Fails = true;
        _fileDialogs.ExportAnswers.Enqueue("/out/picture");

        await _service.ExportAsync();

        Assert.Contains("picture.jpg", Assert.Single(_messages.Errors), StringComparison.Ordinal);
        Assert.Empty(_files.Files);
    }

    [Fact]
    public async Task Export_Svg_HasAWhiteBackgroundUnlessTransparent()
    {
        var dialogs = new FakeExportDialogs { Transparent = false };
        var exporter = dialogs.Services().Exporter;
        var document = Document.Create("Layer");

        var white = await exporter.ExportAsync(document, new ExportOptions(ExportFormat.Svg, 0, 0, false, 90), CancellationToken.None);
        var empty = await exporter.ExportAsync(document, new ExportOptions(ExportFormat.Svg, 0, 0, true, 90), CancellationToken.None);

        Assert.Contains("#ffffff", Encoding.UTF8.GetString(white), StringComparison.Ordinal);
        Assert.DoesNotContain("#ffffff", Encoding.UTF8.GetString(empty), StringComparison.Ordinal);
    }

    private sealed class FailingExporter : IDocumentExporter
    {
        public bool Fails { get; set; }

        public bool Asked { get; private set; }

        public Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default)
        {
            Asked = true;
            return Fails
                ? Task.FromException<byte[]>(new ExportFailedException(new InvalidOperationException()))
                : Task.FromResult<byte[]>([1, 2, 3]);
        }

        public Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default) =>
            Task.FromResult(new ExportPreview(null, 0));
    }
}
