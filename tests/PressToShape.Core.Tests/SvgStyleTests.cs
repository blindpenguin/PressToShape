using System.Xml.Linq;
using PressToShape.Core.IO.Svg;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class SvgStyleTests
{
    private static string? Resolve(string css, string element, string property)
    {
        var sheet = new SvgStyleSheet();
        sheet.Add(css);
        return SvgStyle.Empty.Child(sheet.Declared(XElement.Parse(element)))[property];
    }

    [Theory]
    [InlineData("<rect fill='red'/>", "red")]
    [InlineData("<rect fill='red' class='a'/>", "green")]
    [InlineData("<rect fill='red' class='a' id='b'/>", "blue")]
    [InlineData("<rect class='a' id='b' style='fill: black'/>", "black")]
    public void Declared_Weight_DecidesWhatHolds(string element, string expected) =>
        Assert.Equal(expected, Resolve("#b { fill: blue } .a { fill: green }", element, "fill"));

    [Fact]
    public void Declared_TypeRuleAndList_Apply() => Assert.Equal("2", Resolve("circle, rect.a { stroke-width: 2 }", "<rect class='x a'/>", "stroke-width"));

    [Fact]
    public void Declared_Important_BeatsTheStyleAttribute() =>
        Assert.Equal("red", Resolve("rect { fill: red !important }", "<rect style='fill:blue'/>", "fill"));

    [Fact]
    public void Add_WhatIsNotUnderstood_IsCountedAndSkipped()
    {
        var sheet = new SvgStyleSheet();

        sheet.Add("/* rect { } */ @import url(x); @media print { rect { fill: red } } g rect { fill: red } a:hover { fill: red } rect { fill: green }");

        Assert.Equal(4, sheet.Ignored);
        Assert.Equal("green", sheet.Declared(XElement.Parse("<rect/>"))["fill"]);
    }

    [Fact]
    public void Child_TakesOverInheritedPropertiesOnly()
    {
        var sheet = new SvgStyleSheet();
        var parent = SvgStyle.Empty.Child(sheet.Declared(XElement.Parse("<g fill='red' opacity='0.5' stroke='blue'/>")));

        var child = parent.Child(sheet.Declared(XElement.Parse("<rect stroke='inherit'/>")));

        Assert.Equal("red", child["fill"]);
        Assert.Equal("blue", child["stroke"]);
        Assert.Null(child["opacity"]);
    }
}
