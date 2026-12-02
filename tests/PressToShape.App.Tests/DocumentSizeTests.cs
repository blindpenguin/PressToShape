using System;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class DocumentSizeTests
{
    [Theory]
    [InlineData(100, SizeUnit.Px, 100)]
    [InlineData(1, SizeUnit.In, 96)]
    [InlineData(25.4, SizeUnit.Mm, 96)]
    public void ToPx_Value_ConvertsAt96Dpi(double value, SizeUnit unit, double expected)
    {
        Assert.Equal(expected, DocumentSize.ToPx(value, unit), 9);
    }

    [Theory]
    [InlineData(96, SizeUnit.In, 1)]
    [InlineData(96, SizeUnit.Mm, 25.4)]
    [InlineData(50, SizeUnit.Px, 50)]
    public void FromPx_Value_ConvertsAt96Dpi(double px, SizeUnit unit, double expected)
    {
        Assert.Equal(expected, DocumentSize.FromPx(px, unit), 9);
    }

    [Theory]
    [InlineData(SizeUnit.Px)]
    [InlineData(SizeUnit.Mm)]
    [InlineData(SizeUnit.In)]
    public void ToPxFromPx_RoundTrip_GivesTheSameValue(SizeUnit unit)
    {
        Assert.Equal(123.456, DocumentSize.FromPx(DocumentSize.ToPx(123.456, unit), unit), 9);
    }

    [Fact]
    public void ToPx_UnknownUnit_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DocumentSize.ToPx(1, (SizeUnit)99));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(0.99, false)]
    [InlineData(1, true)]
    [InlineData(16384, true)]
    [InlineData(16384.01, false)]
    [InlineData(double.NaN, false)]
    [InlineData(double.PositiveInfinity, false)]
    [InlineData(-5, false)]
    public void IsValidPx_Value_FollowsTheLimits(double px, bool expected)
    {
        Assert.Equal(expected, DocumentSize.IsValidPx(px));
    }
}
