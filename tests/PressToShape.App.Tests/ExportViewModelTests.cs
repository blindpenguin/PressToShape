using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class ExportViewModelTests
{
    private readonly MemorySettingsStore _settings = new();
    private readonly FakeExporter _exporter = new();
    private readonly List<TaskCompletionSource> _delays = [];

    private ExportViewModel Create(double width = 200, double height = 100) => new(
        FakeLocalizer.Create("en", null), _settings, _exporter, Document.Create("Layer").WithArtboardSize(width, height), Delay);

    // Waits until the test lets it pass, so no test depends on time.
    private Task Delay(TimeSpan time, CancellationToken cancellation)
    {
        var source = new TaskCompletionSource();
        cancellation.Register(() => source.TrySetCanceled(cancellation));
        _delays.Add(source);
        return source.Task;
    }

    [Fact]
    public void Start_NothingSaved_OffersPngOfTheArtboardOnWhite()
    {
        var dialog = Create();

        Assert.Equal(new ExportOptions(ExportFormat.Png, 200, 100, false, 90), dialog.Options);
        Assert.Equal(["PNG", "JPEG", "WebP", "SVG", "PDF"], dialog.Formats);
    }

    [Theory]
    [InlineData((int)ExportFormat.Png, true, true, false)]
    [InlineData((int)ExportFormat.Jpeg, true, false, true)]
    [InlineData((int)ExportFormat.Webp, true, true, true)]
    [InlineData((int)ExportFormat.Svg, false, true, false)]
    [InlineData((int)ExportFormat.Pdf, false, true, false)]
    public void Format_ShowsItsOptions(int type, bool size, bool transparent, bool quality)
    {
        var format = (ExportFormat)type;
        var dialog = Create();

        dialog.FormatIndex = (int)format;

        Assert.Equal((size, transparent, quality), (dialog.ShowsSize, dialog.ShowsTransparent, dialog.ShowsQuality));
    }

    [Fact]
    public void Options_Jpeg_IsNeverTransparent()
    {
        var dialog = Create();
        dialog.Transparent = true;

        dialog.FormatIndex = (int)ExportFormat.Jpeg;

        Assert.False(dialog.Options.Transparent);
    }

    [Fact]
    public void TypingASide_SetsTheOtherInProportion()
    {
        var dialog = Create();

        dialog.WidthText = "333";

        Assert.Equal("167", dialog.HeightText);
    }

    [Fact]
    public void SizeAboveTheLimit_IsBroughtDownToFit()
    {
        var dialog = Create(3000, 1500);

        Assert.False(dialog.UseFactorCommand.CanExecute("4"));
        dialog.WidthText = "20000";

        Assert.Equal((8192, 4096), (dialog.Width, dialog.Height));
        dialog.Normalize();
        Assert.Equal("8192", dialog.WidthText);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("12.5")]
    public void InvalidSize_BlocksExportOfPicturesOnly(string text)
    {
        var dialog = Create();

        dialog.WidthText = text;

        Assert.False(dialog.ExportCommand.CanExecute(null));
        dialog.FormatIndex = (int)ExportFormat.Pdf;
        Assert.True(dialog.ExportCommand.CanExecute(null));
    }

    [Fact]
    public void Export_RemembersTheChoices_CancelDoesNot()
    {
        var first = Create();
        first.FormatIndex = (int)ExportFormat.Webp;
        first.UseFactorCommand.Execute("2");
        first.Transparent = true;
        first.Quality = 55;
        first.ExportCommand.Execute(null);

        var second = Create();
        second.FormatIndex = (int)ExportFormat.Svg;
        second.CancelCommand.Execute(null);

        Assert.True(first.IsConfirmed);
        Assert.False(second.IsConfirmed);
        Assert.Equal(new ExportOptions(ExportFormat.Webp, 400, 200, true, 55), Create().Options);
    }

    [Theory]
    [InlineData("\"text\"")]
    [InlineData("{\"format\":\"Gif\",\"scale\":-1,\"transparent\":1,\"quality\":500}")]
    [InlineData("{\"format\":7}")]
    public void Start_InvalidSetting_UsesTheDefaults(string json)
    {
        _settings.Current.Export = JsonSerializer.Deserialize<JsonElement>(json);

        Assert.Equal(new ExportOptions(ExportFormat.Png, 200, 100, false, 90), Create().Options);
    }

    [Fact]
    public async Task Preview_AfterTheOptionsRest_ShowsTheFileSize()
    {
        var dialog = Create();
        dialog.Start();
        Assert.Equal(PreviewState.Updating, dialog.State);
        Assert.Empty(_exporter.Previews);

        _delays[^1].SetResult();
        await dialog.Preview;

        Assert.Equal(PreviewState.Ready, dialog.State);
        Assert.Equal("File size: 2 KB", dialog.StatusText);
    }

    [Fact]
    public async Task Preview_OptionChanged_ReplacesTheWaitingOne()
    {
        var dialog = Create();
        dialog.Start();
        var first = dialog.Preview;

        dialog.FormatIndex = (int)ExportFormat.Jpeg;
        _delays[^1].SetResult();
        await first;
        await dialog.Preview;

        Assert.Equal(ExportFormat.Jpeg, Assert.Single(_exporter.Previews).Format);
    }

    [Fact]
    public async Task Preview_Fails_SaysSoAndExportStaysPossible()
    {
        _exporter.Failure = new ExportFailedException(new InvalidOperationException());
        var dialog = Create();
        dialog.Start();

        _delays[^1].SetResult();
        await dialog.Preview;

        Assert.Equal("No preview available.", dialog.StatusText);
        Assert.True(dialog.ExportCommand.CanExecute(null));
    }

    [Fact]
    public async Task Stop_CancelsTheWaitingPreview()
    {
        var dialog = Create();
        dialog.Start();

        dialog.Stop();
        await dialog.Preview;
        dialog.Transparent = true;

        Assert.Empty(_exporter.Previews);
        Assert.Single(_delays);
    }

    private sealed class FakeExporter : IDocumentExporter
    {
        public List<ExportOptions> Previews { get; } = [];

        public Exception? Failure { get; set; }

        public Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default) =>
            Task.FromResult(Array.Empty<byte>());

        public Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default)
        {
            Previews.Add(options);
            return Failure is null ? Task.FromResult(new ExportPreview(null, 2048)) : Task.FromException<ExportPreview>(Failure);
        }
    }
}
