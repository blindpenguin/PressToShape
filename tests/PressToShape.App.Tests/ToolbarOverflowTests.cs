using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class ToolbarOverflowTests
{
    [Theory]
    [InlineData(324, 3)] // exactly all, without room for the button
    [InlineData(323, 2)]
    [InlineData(250, 2)] // 32 + 102 + 102 = 236
    [InlineData(236, 2)]
    [InlineData(235, 1)]
    [InlineData(10, 0)]
    [InlineData(double.PositiveInfinity, 3)]
    public void CountFitting_Width_KeepsTheFirstGroups(double available, int expected)
    {
        Assert.Equal(expected, ToolbarOverflow.CountFitting([100, 100, 120], 2, available, 32));
    }

    [Fact]
    public void CountFitting_NoGroups_IsZero()
    {
        Assert.Equal(0, ToolbarOverflow.CountFitting([], 2, 100, 32));
    }
}
