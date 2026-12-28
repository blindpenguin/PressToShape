using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class SvgImportTests
{
    private const string Rect = "<rect width='1' height='1'/>";

    private static byte[] Zip(byte[] data)
    {
        using var result = new MemoryStream();
        using (var zip = new GZipStream(result, CompressionLevel.Fastest, leaveOpen: true))
        {
            zip.Write(data);
        }

        return result.ToArray();
    }

    [Theory]
    [InlineData("width='200' height='100'", 200, 100)]
    [InlineData("width='2in' height='1in' viewBox='0 0 20 10'", 192, 96)]
    [InlineData("viewBox='0 0 30 40'", 30, 40)]
    [InlineData("width='100%' height='100%' viewBox='0 0 30 40'", 30, 40)]
    [InlineData("width='60' viewBox='0 0 30 40'", 60, 80)]
    public async Task Read_PageSize_ComesFromSizeOrViewBox(string size, double width, double height)
    {
        var result = await SvgReads.Body(Rect, size);

        Assert.Equal((width, height), (result.Page.Width, result.Page.Height));
    }

    [Fact]
    public async Task Read_ViewBox_ScalesTheContent()
    {
        var result = await SvgReads.Body("<rect x='10' y='10' width='5' height='5'/>", "width='200' height='200' viewBox='10 10 20 20'");

        SvgReads.Box(result.Layers[0].Shapes[0], 0, 0, 50, 50);
    }

    [Fact]
    public async Task ToDocument_WithoutAPage_FitsTheContent()
    {
        var result = await SvgReads.Body("<rect x='-10' y='20' width='30' height='40'/>", string.Empty);

        var document = result.ToDocument("Layer 1");

        Assert.Equal((30, 40), (document.ArtboardWidth, document.ArtboardHeight));
        SvgReads.Box(document.Layers[0].Shapes[0], 0, 0, 30, 40);
        Assert.Equal(1, document.Layers[0].Shapes[0].Number);
    }

    [Fact]
    public async Task Read_InkscapeLayersAndLooseShapes_KeepTheirOrder()
    {
        var result = await SvgReads.Read(
            "<svg xmlns='http://www.w3.org/2000/svg' xmlns:i='http://www.inkscape.org/namespaces/inkscape' " +
            "xmlns:s='http://sodipodi.sourceforge.net/DTD/sodipodi-0.0.dtd' width='9' height='9'>" + Rect +
            "<g i:groupmode='layer' i:label='Ink' opacity='0.5' style='display:none' s:insensitive='true'>" + Rect + "</g></svg>");

        Assert.Equal(["Layer 1", "Ink"], result.Layers.Select(layer => layer.Name));
        var ink = result.Layers[1];
        Assert.Equal((false, true, 0.5), (ink.IsVisible, ink.IsLocked, ink.Opacity));
    }

    [Fact]
    public async Task Read_GroupsAndHidden_AreKept()
    {
        var group = await SvgReads.Single<GroupShape>(
            "<g opacity='0.25'><rect width='1' height='1' display='none'/><g/><rect width='1' height='1' visibility='hidden'/></g>");

        Assert.Equal(0.25, group.Appearance.Opacity);
        Assert.Equal([false, false], group.Children.Select(child => child.IsVisible));
    }

    [Fact]
    public async Task Read_Compressed_IsTheSameAsPlain()
    {
        var plain = Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg' width='9' height='9'>" + Rect + "</svg>");

        var result = await SvgImport.ReadAsync(Zip(plain), SvgReads.Options());

        Assert.Null(result.Error);
        Assert.True(SvgImport.IsSvg(Zip(plain)));
        Assert.True(SvgImport.IsSvg(plain));
        Assert.False(SvgImport.IsSvg("PK not xml"u8.ToArray()));
        Assert.False(SvgImport.IsSvg("<html/>"u8.ToArray()));
    }

    [Theory]
    [InlineData("not xml", SvgImportError.NotSvg)]
    [InlineData("<html/>", SvgImportError.NotSvg)]
    [InlineData("<svg xmlns='http://www.w3.org/2000/svg' width='20000' height='5'/>", SvgImportError.PageTooLarge)]
    public async Task Read_Unreadable_GivesAnError(string text, SvgImportError error) => Assert.Equal(error, (await SvgReads.Read(text)).Error);

    [Fact]
    public async Task Read_EntityBombOrExternalEntity_LoadsNothing()
    {
        var bomb = "<!DOCTYPE svg [<!ENTITY a 'aaaaaaaaaa'><!ENTITY b '&a;&a;&a;&a;&a;&a;&a;&a;&a;&a;'><!ENTITY c '&b;&b;&b;&b;&b;&b;&b;&b;&b;&b;'>" +
            "<!ENTITY d '&c;&c;&c;&c;&c;&c;&c;&c;&c;&c;'><!ENTITY e '&d;&d;&d;&d;&d;&d;&d;&d;&d;&d;'><!ENTITY f '&e;&e;&e;&e;&e;&e;&e;&e;&e;&e;'>" +
            "<!ENTITY g '&f;&f;&f;&f;&f;&f;&f;&f;&f;&f;'>]><svg xmlns='http://www.w3.org/2000/svg'><title>&g;</title></svg>";
        var external = "<!DOCTYPE svg [<!ENTITY x SYSTEM 'file:///etc/hostname'>]><svg xmlns='http://www.w3.org/2000/svg' width='9' height='9'><text>&x;</text></svg>";

        Assert.Equal(SvgImportError.NotSvg, (await SvgReads.Read(bomb)).Error);
        var read = await SvgReads.Read(external);
        Assert.True(read.Error is not null || read.Layers.IsEmpty);
    }

    [Fact]
    public async Task Read_DeepNesting_GivesAnError()
    {
        var deep = string.Concat(Enumerable.Repeat("<g>", 100)) + Rect + string.Concat(Enumerable.Repeat("</g>", 100));
        var bottomless = string.Concat(Enumerable.Repeat("<g>", 50_000)) + string.Concat(Enumerable.Repeat("</g>", 50_000));

        Assert.Equal(SvgImportError.TooDeep, (await SvgReads.Body(deep)).Error);
        Assert.NotNull((await SvgReads.Body(bottomless)).Error);
    }

    [Fact]
    public async Task Read_TooMany_GivesAnError()
    {
        var objects = string.Concat(Enumerable.Repeat(Rect, SvgImport.MaxObjects + 1));
        var nodes = $"<polyline points='{string.Concat(Enumerable.Repeat("1 1 ", SvgImport.MaxNodes + 1))}'/>";
        var tooLarge = new byte[SvgImport.MaxBytes + 1];

        Assert.Equal(SvgImportError.TooManyObjects, (await SvgReads.Body(objects)).Error);
        Assert.Equal(SvgImportError.TooManyNodes, (await SvgReads.Body(nodes)).Error);
        Assert.Equal(SvgImportError.TooLarge, (await SvgImport.ReadAsync(tooLarge, SvgReads.Options())).Error);
        Assert.Equal(SvgImportError.TooLarge, (await SvgImport.ReadAsync(Zip(tooLarge), SvgReads.Options())).Error);
    }

    [Fact]
    public async Task Read_UseThatHoldsItself_Ends()
    {
        var result = await SvgReads.Body("<g id='a'><use href='#a'/><rect width='1' height='1'/></g>");

        Assert.Null(result.Error);
        Assert.Equal(1, result.Count(SvgNoteType.DamagedElement));
    }

    [Fact]
    public async Task Read_UsesThatMultiplyEachOther_GiveAnError()
    {
        var body = "<defs><rect id='u0' width='1' height='1'/>" +
            string.Concat(Enumerable.Range(1, 12).Select(i => $"<g id='u{i}'>" + string.Concat(Enumerable.Repeat($"<use href='#u{i - 1}'/>", 10)) + "</g>")) +
            "</defs><use href='#u12'/>";

        Assert.Equal(SvgImportError.TooManyObjects, (await SvgReads.Body(body)).Error);
    }

    [Fact]
    public async Task Read_WhatCannotBeShown_IsNoted()
    {
        var result = await SvgReads.Body(
            "<style>g rect { fill: red }</style><rect width='1' height='1' filter='url(#f)' marker-end='url(#m)'/><foreignObject/><animate/>");

        Assert.Equal(1, result.Count(SvgNoteType.Filter));
        Assert.Equal(1, result.Count(SvgNoteType.Marker));
        Assert.Equal(1, result.Count(SvgNoteType.StyleRule));
        Assert.Equal(2, result.Count(SvgNoteType.UnsupportedElement));
    }
}
