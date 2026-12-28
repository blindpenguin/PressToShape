using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class SvgImportCommandTests
{
    private readonly EditorState _state = new(Document.Create("Layer 1"));
    private readonly FakeMessageDialogs _messages = new();
    private readonly ImageImport _import;

    public SvgImportCommandTests()
    {
        var localizer = FakeLocalizer.Create();
        var pictures = new PictureImporter();
        _import = new ImageImport(_state, pictures, _messages, localizer, new SvgLoader(new FakeTextMeasurer(), pictures, localizer));
    }

    private static PictureSource Svg(string name, string body) => new(name, () => Task.FromResult(Encoding.UTF8.GetBytes(
        $"<svg xmlns='http://www.w3.org/2000/svg' xmlns:i='http://www.inkscape.org/namespaces/inkscape' width='50' height='50'>{body}</svg>")));

    private const string TwoLayers = "<g i:groupmode='layer' i:label='Ink'><rect x='7' width='5' height='5'/></g>" +
        "<g i:groupmode='layer' i:label='Layer 1'><rect width='5' height='5'/></g>";

    [Fact]
    public async Task Import_Svg_AddsItsLayersAboveTheActiveOneInOneStep()
    {
        var before = _state.Document;

        var added = await _import.ImportAsync([Svg("a.svg", TwoLayers)]);

        Assert.True(added);
        Assert.Equal(["Layer 1", "Ink", "Layer 2"], _state.Document.Layers.Select(layer => layer.Name));
        Assert.Equal(7, Assert.IsType<RectangleShape>(_state.Document.Layers[1].Shapes[0]).X);
        Assert.Equal((before.ArtboardWidth, before.ArtboardHeight), (_state.Document.ArtboardWidth, _state.Document.ArtboardHeight));
        Assert.Equal(_state.Document.Layers[2].Id, _state.ActiveLayerId);
        _state.Undo();
        Assert.Same(before, _state.Document);
    }

    [Fact]
    public async Task Import_SvgAndAFileThatIsNothing_ImportsTheOneAndNamesTheOther()
    {
        var added = await _import.ImportAsync([new("x.txt", () => Task.FromResult("text"u8.ToArray())), Svg("a.svg", TwoLayers)]);

        Assert.True(added);
        Assert.Equal(3, _state.Document.Layers.Length);
        Assert.Contains("x.txt", Assert.Single(_messages.Errors), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Import_SvgWithLeftOutParts_TellsOnceForTheFile()
    {
        await _import.ImportAsync([Svg("a.svg", "<rect width='5' height='5' filter='url(#f)'/>")]);

        Assert.Contains("a.svg", Assert.Single(_messages.Errors), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Import_RefusedSvg_LeavesTheDrawing()
    {
        var before = _state.Document;

        var added = await _import.ImportAsync([new("big.svg", () => Task.FromResult("<svg width='99999' height='1'/>"u8.ToArray()))]);

        Assert.False(added);
        Assert.Same(before, _state.Document);
        Assert.Contains("big.svg", Assert.Single(_messages.Errors), StringComparison.Ordinal);
    }
}
