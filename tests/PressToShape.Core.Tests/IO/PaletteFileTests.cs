using System.Linq;
using System.Text;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class PaletteFileTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Green = Color.FromRgb(0, 255, 0);
    private static readonly Color Glass = new(0x10, 0x20, 0x30, 0x40);

    [Fact]
    public void Read_Gpl_SkipsHeaderLinesAndNames()
    {
        var result = Read("GIMP Palette\nName: My colors\nColumns: 4\n# comment\n\n255   0   0\tBright red\n0 255 0\n");

        Assert.Equal(PaletteReadError.None, result.Error);
        Assert.Equal([Red, Green], result.Colors.ToArray());
    }

    [Fact]
    public void Read_HexWithByteOrderMarkCrLfAndHash_ReadsColorsAndAlpha()
    {
        var result = Read("\uFEFFff0000\r\n#00FF00\r\n\r\n10203040\r\n");

        Assert.Equal([Red, Green, Glass], result.Colors.ToArray());
    }

    [Fact]
    public void Read_RepeatedColor_KeepsFirstOccurrence()
    {
        var result = Read("ff0000\n00ff00\nFF0000FF\n");

        Assert.Equal([Red, Green], result.Colors.ToArray());
    }

    [Theory]
    [InlineData("ff0000\nnope\n", 2)]
    [InlineData("ff000\n", 1)]
    [InlineData("\nff0000 red\n", 2)]
    [InlineData("GIMP Palette\n255 0\n", 2)]
    [InlineData("GIMP Palette\n#\n256 0 0\n", 3)]
    [InlineData("GIMP Palette\n-1 0 0\n", 2)]
    [InlineData("\u0089PNG\r\n\u001a\n\0\0", 1)]
    public void Read_BadLine_ReturnsItsNumber(string content, int line)
    {
        var result = Read(content);

        Assert.Equal(PaletteReadError.BadLine, result.Error);
        Assert.Equal(line, result.Line);
        Assert.Empty(result.Colors);
    }

    [Theory]
    [InlineData("")]
    [InlineData("\n\n")]
    [InlineData("GIMP Palette\nName: empty\n")]
    public void Read_NoColors_ReturnsError(string content) => Assert.Equal(PaletteReadError.NoColors, Read(content).Error);

    [Fact]
    public void Read_DistinctColorLimit_AcceptsTheLimitAndRefusesOneMore()
    {
        var limit = string.Concat(Enumerable.Range(0, PaletteFile.MaxColors).Select(i => $"{i:x2}0000\n"));

        Assert.Equal(PaletteFile.MaxColors, Read(limit + "000000\n").Colors.Length);
        Assert.Equal(PaletteReadError.TooManyColors, Read(limit + "000001\n").Error);
    }

    [Fact]
    public void Read_TooManyBytes_ReturnsError() =>
        Assert.Equal(PaletteReadError.TooLarge, PaletteFile.Read(new byte[PaletteFile.MaxBytes + 1]).Error);

    [Fact]
    public void Write_Gpl_DropsAlphaAndKeepsNameOnOneLine()
    {
        var text = Encoding.UTF8.GetString(PaletteFile.Write([Red, Glass], PaletteFormat.Gpl, "my\r\ncolors"));

        Assert.Equal("GIMP Palette\nName: my colors\n#\n255   0   0\n 16  32  48\n", text);
    }

    [Fact]
    public void Write_Hex_WritesAlphaOnlyForTransparentColors()
    {
        var text = Encoding.UTF8.GetString(PaletteFile.Write([Red, Glass], PaletteFormat.Hex, "unused"));

        Assert.Equal("ff0000\n10203040\n", text);
    }

    [Theory]
    [InlineData(PaletteFormat.Gpl)]
    [InlineData(PaletteFormat.Hex)]
    public void Write_ThenRead_GivesTheSameColors(PaletteFormat format)
    {
        var result = PaletteFile.Read(PaletteFile.Write([Red, Green], format, "name"));

        Assert.Equal([Red, Green], result.Colors.ToArray());
    }

    private static PaletteReadResult Read(string content) => PaletteFile.Read(Encoding.UTF8.GetBytes(content));

    [Theory]
    [InlineData("GIMP Palette\nName: My colors\n0 0 0\n", "My colors")]
    [InlineData("GIMP Palette\n0 0 0\n", null)]
    [InlineData("000000\n", null)]
    public void Read_GplName_IsReturned(string content, string? name) =>
        Assert.Equal(name, PaletteFile.Read(System.Text.Encoding.UTF8.GetBytes(content)).Name);
}
