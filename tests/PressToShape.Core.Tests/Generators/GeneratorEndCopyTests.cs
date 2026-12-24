using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorEndCopyTests
{
    private static GeneratorCopies.Result Of(GeneratorSettings settings, bool visible = true) => GeneratorCopies.Of(new GroupShape
    {
        Children = [new RectangleShape { Width = 10, Height = 20, IsVisible = visible }],
        Generator = settings,
    });

    [Fact]
    public void Of_ByCopyNumber_ReportsTheFirstAndTheLastCopy()
    {
        var result = Of(new GeneratorSettings { Size = new Variation(100, 50) });

        Assert.Equal((0, 0.0, 1.0), (result.First!.Value.Index, result.First.Value.Progress, result.First.Value.Scale));
        Assert.Equal((8, 1.0, 0.5), (result.Last!.Value.Index, result.Last.Value.Progress, result.Last.Value.Scale));
        Assert.Equal((10, 20), (result.Last.Value.SourceWidth, result.Last.Value.SourceHeight));
    }

    [Fact]
    public void Of_ByDistance_ReportsTheInnermostAndAnOutermostCopy()
    {
        var result = Of(new GeneratorSettings { ProgressBy = ProgressType.Distance });

        Assert.Equal((4, 0.0), (result.First!.Value.Index, result.First.Value.Progress));
        Assert.Equal((8, 1.0), (result.Last!.Value.Index, result.Last.Value.Progress));
    }

    [Fact]
    public void Of_ByDistance_WithEveryCopyEquallyFar_StillReportsTwoCopies()
    {
        var result = Of(new GeneratorSettings { Columns = 2, Rows = 2, ProgressBy = ProgressType.Distance });

        Assert.NotEqual(result.First!.Value.Index, result.Last!.Value.Index);
    }

    [Fact]
    public void Of_OneCopy_HasOnlyAFirstOne()
    {
        var result = Of(new GeneratorSettings { Columns = 1, Rows = 1 });

        Assert.NotNull(result.First);
        Assert.Null(result.Last);
    }

    [Fact]
    public void Of_WithoutAVisibleSource_HasNeither()
    {
        var result = Of(new GeneratorSettings(), visible: false);

        Assert.Null(result.First);
        Assert.Null(result.Last);
    }

    [Fact]
    public void Of_AtTheCopyLimit_ReportsTheLastCopyThatIsDrawn()
    {
        var result = Of(new GeneratorSettings { Columns = 100, Rows = 100 });

        Assert.Equal(result.Copies.Length - 1, result.Last!.Value.Index);
    }
}
