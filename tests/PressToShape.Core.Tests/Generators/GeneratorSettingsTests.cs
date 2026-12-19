using System;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorSettingsTests
{
    [Fact]
    public void Constructor_Default_IsAPlainGrid()
    {
        var settings = new GeneratorSettings();

        Assert.Equal(GeneratorLayoutType.Grid, settings.Layout);
        Assert.Equal(3, settings.Columns);
        Assert.Equal(3, settings.Rows);
        Assert.Equal(Variation.Constant(100), settings.Size);
        Assert.Empty(settings.Colors);
    }

    [Fact]
    public void Init_ValueOutsideRange_Throws()
    {
        var settings = new GeneratorSettings();

        Assert.ThrowsAny<ArgumentException>(() => settings with { Columns = 0 });
        Assert.ThrowsAny<ArgumentException>(() => settings with { CircleCount = GeneratorSettings.MaxCopies + 1 });
        Assert.ThrowsAny<ArgumentException>(() => settings with { SpacingX = double.NaN });
        Assert.ThrowsAny<ArgumentException>(() => settings with { Opacity = new Variation(100, 101) });
        Assert.ThrowsAny<ArgumentException>(() => settings with { Size = new Variation(1, 1, -1) });
        Assert.ThrowsAny<ArgumentException>(() => settings with { Layout = (GeneratorLayoutType)99 });
        Assert.ThrowsAny<ArgumentException>(() => settings with { Colors = [.. Enumerable.Repeat(Color.FromRgb(1, 2, 3), 65)] });
        Assert.ThrowsAny<ArgumentException>(() => settings with { Colors = default(ImmutableArray<Color>) });
    }

    [Fact]
    public void Value_SameInput_IsAlwaysTheSameNumber()
    {
        // Fixed expectations: a change of the function would change the look of saved documents.
        Assert.Equal(0.13870941014555427, GeneratorRandom.Value(0, 0, 0), 15);
        Assert.Equal(0.4175580595044027, GeneratorRandom.Value(1, 2, 3), 15);
    }

    [Fact]
    public void Value_DifferentSeedCopyOrChannel_Differs()
    {
        var values = new[]
        {
            GeneratorRandom.Value(1, 1, 1),
            GeneratorRandom.Value(2, 1, 1),
            GeneratorRandom.Value(1, 2, 1),
            GeneratorRandom.Value(1, 1, 2),
        };

        Assert.Equal(values.Length, values.Distinct().Count());
        Assert.All(values, value => Assert.InRange(value, 0, 1));
    }
}
