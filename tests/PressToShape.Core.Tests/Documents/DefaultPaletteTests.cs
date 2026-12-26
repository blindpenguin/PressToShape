using System.Linq;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class DefaultPaletteTests
{
    [Fact]
    public void Colors_BuiltIn_Are32DistinctOpaqueColors()
    {
        var colors = DefaultPalette.Colors;

        Assert.Equal(32, colors.Length);
        Assert.Equal(32, colors.Distinct().Count());
        Assert.All(colors, color => Assert.Equal(255, color.A));
    }
}
