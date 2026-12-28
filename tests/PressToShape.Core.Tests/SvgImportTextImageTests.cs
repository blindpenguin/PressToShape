using System.Linq;
using System.Threading.Tasks;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class SvgImportTextImageTests
{
    private const string Href = "href='data:image/png;base64," + SvgReads.Png + "'";

    [Theory]
    [InlineData("start", 50)]
    [InlineData("middle", 44)]
    [InlineData("end", 38)]
    public async Task Read_Text_KeepsBaselineAndAnchor(string anchor, double x)
    {
        var text = await SvgReads.Single<TextShape>(
            $"<text x='50' y='40' font-size='10' text-anchor='{anchor}' font-family=\"'Noto Sans', serif\" font-weight='700'>\n  Hi\n</text>");

        Assert.Equal(("Hi", "Noto Sans", 10.0, true), (text.Text, text.FontFamily, text.FontSize, text.IsBold));
        SvgReads.Near(x, text.X);
        SvgReads.Near(30, text.Y);
    }

    [Fact]
    public async Task Read_TextLines_BecomeLineBreaksWithTheirSpacing()
    {
        var text = await SvgReads.Single<TextShape>("<text font-size='10'><tspan x='0' y='10'>one</tspan><tspan x='0' dy='24'>two</tspan></text>");

        Assert.Equal("one\ntwo", text.Text);
        SvgReads.Near(2, text.LineSpacing);
    }

    [Fact]
    public async Task Read_MixedStyles_BecomeTheFirstStyleWithANote()
    {
        var result = await SvgReads.Body("<text font-size='10'>a <tspan font-weight='bold'>b</tspan> c</text>");

        var text = Assert.IsType<TextShape>(result.Layers[0].Shapes[0]);
        Assert.Equal(("a b c", false), (text.Text, text.IsBold));
        Assert.Equal(1, result.Count(SvgNoteType.MixedTextStyle));
    }

    [Fact]
    public async Task Read_EmbeddedPicture_KeepsItsProportionsInTheBox()
    {
        var picture = await SvgReads.Single<ImageShape>($"<image x='10' y='10' width='40' height='40' {Href}/>");

        SvgReads.Box(picture, 10, 20, 40, 20);
        Assert.False(picture.IsFlipped);
    }

    [Fact]
    public async Task Read_MirroredPicture_IsFlipped()
    {
        var picture = await SvgReads.Single<ImageShape>($"<image width='4' height='2' transform='translate(4 0) scale(-1 1)' {Href}/>");

        Assert.True(picture.IsFlipped);
        SvgReads.Box(picture, 0, 0, 4, 2);
        SvgReads.Near(0, picture.Rotation % 360);
    }

    [Fact]
    public async Task Read_LinkedAndBrokenPictures_AreLeftOutAndNamed()
    {
        var result = await SvgReads.Body("<image href='../photo.jpg'/><image href='data:image/gif;base64,R0lGODlh'/>");

        Assert.Empty(result.Layers);
        Assert.Equal("../photo.jpg", Assert.Single(result.Notes.Single(note => note.Type == SvgNoteType.LinkedPicture).Details));
        Assert.Equal(1, result.Count(SvgNoteType.UnreadablePicture));
    }
}
