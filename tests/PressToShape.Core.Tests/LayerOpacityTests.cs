using System;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.Core.Tests;

public class LayerOpacityTests
{
    [Fact]
    public void Opacity_NewLayer_IsOne() => Assert.Equal(1, new Layer().Opacity);

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    [InlineData(double.NaN)]
    public void Opacity_OutOfRange_Throws(double opacity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Layer { Opacity = opacity });

    [Fact]
    public void SetOpacity_SameValue_ReturnsTheSameDocument()
    {
        var document = Document.Create("L");

        Assert.Same(document, LayerOperations.SetOpacity(document, document.Layers[0].Id, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.4)]
    [InlineData(1)]
    public void WriteThenRead_KeepsTheOpacity(double opacity)
    {
        var document = Faded(opacity);

        var result = ProjectFile.Read(ProjectFile.Write(document));

        Assert.True(result.Succeeded, result.Detail);
        Assert.Equal(opacity, result.Document!.Layers[0].Opacity);
    }

    [Fact]
    public void Write_OpaqueLayer_HasNoOpacityEntry() =>
        Assert.DoesNotContain("\"opacity\"", ProjectFileContent.Json(ProjectFile.Write(Document.Create("L"))), StringComparison.Ordinal);

    [Theory]
    [InlineData(1, false)]
    [InlineData(0.25, true)]
    public void SvgExport_FadedLayerOnly_GetsAGroupOpacity(double opacity, bool written)
    {
        var svg = Encoding.UTF8.GetString(SvgExport.ToUtf8(Faded(opacity), new FakeTextMeasurer()));

        Assert.Equal(written, svg.Contains("opacity=\"0.25\"", StringComparison.Ordinal));
    }

    private static Document Faded(double opacity)
    {
        var document = Document.Create("L");
        return LayerOperations.SetOpacity(document, document.Layers[0].Id, opacity);
    }
}
