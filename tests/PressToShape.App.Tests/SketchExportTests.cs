using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchExportTests
{
    private static ExportViewModel Dialog(Document document) =>
        new(FakeLocalizer.Create(), new MemorySettingsStore(), new DocumentExporter(new PressToShape.Core.Tests.FakeTextMeasurer()), document);

    private static Document WithSketch()
    {
        var state = new EditorState(Document.Create("Layer 1"));
        new LayerEditor(state, FakeLocalizer.Create()).AddSketch();
        return state.Document;
    }

    [Fact]
    public void Options_ByDefault_LeaveSketchesOut()
    {
        var dialog = Dialog(WithSketch());

        Assert.True(dialog.ShowsIncludeSketches);
        Assert.False(dialog.Options.IncludeSketches);
    }

    [Theory]
    [InlineData((int)ExportFormat.Png)]
    [InlineData((int)ExportFormat.Jpeg)]
    [InlineData((int)ExportFormat.Webp)]
    [InlineData((int)ExportFormat.Svg)]
    [InlineData((int)ExportFormat.Pdf)]
    public void Options_Ticked_IncludeSketchesInEveryFormat(int format)
    {
        var dialog = Dialog(WithSketch());
        dialog.FormatIndex = format;

        dialog.IncludeSketches = true;

        Assert.True(dialog.Options.IncludeSketches);
    }

    [Fact]
    public void Dialog_WithoutASketch_HidesTheOption() => Assert.False(Dialog(Document.Create("Layer 1")).ShowsIncludeSketches);
}
