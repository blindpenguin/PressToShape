using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class SvgLoaderTests
{
    private static SvgLoader Loader() => new(new FakeTextMeasurer(), new PictureImporter(), FakeLocalizer.Create());

    [Theory]
    [InlineData("<svg xmlns='http://www.w3.org/2000/svg'/>", true)]
    [InlineData("  \n<?xml version='1.0'?><svg/>", false)]
    [InlineData("<?xml version='1.0'?>\n<svg/>", true)]
    [InlineData("<html/>", false)]
    [InlineData("a < b", false)]
    [InlineData(null, false)]
    public void IsSvgText_Text_TellsWhetherItIsSvg(string? text, bool expected) => Assert.Equal(expected, SvgLoader.IsSvgText(text));

    [Fact]
    public async Task ReadAsync_File_ReadsItsShapes()
    {
        var bytes = Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg' width='10' height='10'><rect width='5' height='5'/></svg>");

        var result = await Loader().ReadAsync(bytes);

        Assert.Null(result.Error);
        Assert.Single(Assert.Single(result.Layers).Shapes);
    }

    [Fact]
    public void MessageOf_NoNotes_IsNull() => Assert.Null(Loader().MessageOf([], "a.svg"));

    [Fact]
    public void MessageOf_Notes_IsOneMessageWithCountsAndNames()
    {
        var message = Loader().MessageOf(
            [new SvgNote(SvgNoteType.Filter, 3, []), new SvgNote(SvgNoteType.LinkedPicture, 2, ["a.png", "b.png"])], "a.svg");

        Assert.Equal("Some things in “a.svg” were left out or changed:\n\nFilters were left out (3).\nLinked pictures were left out: a.png, b.png", message);
    }

    [Fact]
    public void MessageOf_PastedText_SaysSo() =>
        Assert.StartsWith("Some things in the pasted SVG", Loader().MessageOf([new SvgNote(SvgNoteType.Filter, 1, [])], null), StringComparison.Ordinal);

    [Fact]
    public void ReasonOf_EveryError_HasItsOwnText() =>
        Assert.Equal(Enum.GetValues<SvgImportError>().Length, Enum.GetValues<SvgImportError>().Select(Loader().ReasonOf).Distinct().Count());
}
