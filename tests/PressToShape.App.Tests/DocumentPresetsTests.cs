using System;
using System.Linq;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class DocumentPresetsTests
{
    [Fact]
    public void Groups_Table_HasTheAgreedGroupsAndSizes()
    {
        var table = DocumentPresets.Groups.ToDictionary(g => g.Name, g => g.Presets.Select(p => (p.Name, p.Width, p.Height)).ToArray());

        Assert.Equal(["Paper", "Screen", "Square", "Device"], DocumentPresets.Groups.Select(g => g.Name));
        Assert.Equal(
            [
                ("A0", 3179d, 4494d), ("A1", 2245d, 3179d), ("A2", 1587d, 2245d), ("A3", 1123d, 1587d), ("A4", 794d, 1123d), ("A5", 559d, 794d),
                ("A6", 397d, 559d), ("A7", 280d, 397d), ("A8", 197d, 280d), ("B4", 945d, 1334d), ("B5", 665d, 945d), ("B6", 472d, 665d),
                ("DL", 416d, 831d), ("C5", 612d, 866d), ("C6", 431d, 612d), ("SRA3", 1209d, 1701d), ("Letter", 816d, 1056d),
            ],
            table["Paper"]);
        Assert.Equal([("HD", 1280d, 720d), ("Full HD", 1920d, 1080d), ("4K", 3840d, 2160d)], table["Screen"]);
        Assert.Equal([("Square 1024", 1024d, 1024d), ("Square 512", 512d, 512d), ("Square 64", 64d, 64d)], table["Square"]);
        Assert.Equal([("Phone", 1080d, 1920d), ("Tablet", 2560d, 1600d)], table["Device"]);
    }

    [Fact]
    public void Groups_EveryPreset_HasAValidSize()
    {
        var presets = DocumentPresets.Groups.SelectMany(g => g.Presets).ToList();

        Assert.All(presets, p => Assert.True(DocumentSize.IsValidPx(p.Width) && DocumentSize.IsValidPx(p.Height)));
    }

    [Fact]
    public void Groups_Names_AreUnique()
    {
        var names = DocumentPresets.Groups.SelectMany(g => g.Presets).Select(p => p.Name).ToList();

        Assert.Equal(names.Count, names.Distinct().Count());
    }

    [Theory]
    [InlineData("A0", 841, 1189)]
    [InlineData("A4", 210, 297)]
    [InlineData("A8", 52, 74)]
    [InlineData("B4", 250, 353)]
    [InlineData("B5", 176, 250)]
    [InlineData("B6", 125, 176)]
    [InlineData("DL", 110, 220)]
    [InlineData("C5", 162, 229)]
    [InlineData("C6", 114, 162)]
    [InlineData("SRA3", 320, 450)]
    public void Groups_IsoPaper_IsTheMillimeterSizeAt96DpiRounded(string name, double widthMm, double heightMm)
    {
        var preset = DocumentPresets.Groups.SelectMany(g => g.Presets).Single(p => p.Name == name);

        Assert.Equal(Math.Round(DocumentSize.ToPx(widthMm, SizeUnit.Mm)), preset.Width);
        Assert.Equal(Math.Round(DocumentSize.ToPx(heightMm, SizeUnit.Mm)), preset.Height);
    }
}
