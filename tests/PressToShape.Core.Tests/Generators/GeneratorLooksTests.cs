using System;
using System.Linq;
using PressToShape.Core.Generators;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorLooksTests
{
    private static readonly GeneratorLookType[] All = Enum.GetValues<GeneratorLookType>();

    [Theory]
    [InlineData(GeneratorLookType.FadeOut)]
    [InlineData(GeneratorLookType.Shrink)]
    [InlineData(GeneratorLookType.Twist)]
    [InlineData(GeneratorLookType.Jumble)]
    public void Apply_ThenRemove_GoesBackToTheStart(GeneratorLookType look)
    {
        var plain = new GeneratorSettings();

        var applied = GeneratorLooks.Apply(plain, look);

        Assert.False(GeneratorLooks.IsActive(plain, look));
        Assert.True(GeneratorLooks.IsActive(applied, look));
        Assert.Equal(plain, GeneratorLooks.Remove(applied, look));
    }

    [Fact]
    public void Apply_AllLooks_StackAndResetRemovesThem()
    {
        var plain = new GeneratorSettings();

        var all = All.Aggregate(plain, GeneratorLooks.Apply);

        Assert.All(All, look => Assert.True(GeneratorLooks.IsActive(all, look)));
        Assert.Equal(new Variation(100, 30, 20), all.Size);
        Assert.Equal(new Variation(0, 180, 30), all.Rotation);
        Assert.Equal(new Variation(100, 15), all.Opacity);
        Assert.Equal(25, all.PositionJitter);
        Assert.Equal(plain, GeneratorLooks.Reset(all with { FlipShare = 10 }));
    }

    [Fact]
    public void Apply_Jumble_OnACircle_UsesTheArcBetweenTwoCopies()
    {
        var circle = new GeneratorSettings { Layout = GeneratorLayoutType.Circle, CircleCount = 4, StartRadius = 100, EndRadius = 100 };

        var jumbled = GeneratorLooks.Apply(circle, GeneratorLookType.Jumble);

        Assert.Equal(100 * Math.PI / 2 / 4, jumbled.PositionJitter, 9);
    }

    [Fact]
    public void Apply_Jumble_OnAScatter_SetsNoJitterAndIsActive()
    {
        var scatter = new GeneratorSettings { Layout = GeneratorLayoutType.Scatter };

        var jumbled = GeneratorLooks.Apply(scatter, GeneratorLookType.Jumble);

        Assert.Equal(0, jumbled.PositionJitter);
        Assert.True(GeneratorLooks.IsActive(jumbled, GeneratorLookType.Jumble));
    }

    [Fact]
    public void IsActive_AfterTheValueWasChanged_IsFalse()
    {
        var faded = GeneratorLooks.Apply(new GeneratorSettings(), GeneratorLookType.FadeOut);

        Assert.False(GeneratorLooks.IsActive(faded with { Opacity = new Variation(100, 40) }, GeneratorLookType.FadeOut));
    }
}
