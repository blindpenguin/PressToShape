using System;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class GradientFileTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private static readonly LinearGradientPaint Linear = new()
    {
        Stops = [new(0, Red), new(0.25, Red with { A = 10 }), new(1, Red)],
        Start = new(0.1, 0),
        End = new(1, 1.5),
    };

    private static readonly RadialGradientPaint Radial = new()
    {
        Stops = [new(0, Red), new(1, Red with { A = 0 })],
        Center = new(0.5, 0.5),
        AxisX = new(0.4, 0.1),
        AxisY = new(-0.1, 0.3),
        Focal = new(0.3, -0.2),
    };

    private static byte[] Written(Paint fill, Paint stroke)
    {
        var document = Document.Create("Layer");
        var shape = new RectangleShape { Width = 10, Height = 10, Appearance = Appearance.Default with { Fill = fill, Stroke = stroke } };
        return ProjectFile.Write(document with { Layers = [document.Layers[0] with { Shapes = [shape] }] });
    }

    [Fact]
    public void Write_Gradients_ReadBack()
    {
        var shape = ProjectFile.Read(Written(Linear, Radial)).Document!.Layers[0].Shapes[0];

        Assert.Equal(Linear, shape.Appearance.Fill);
        Assert.Equal(Radial, shape.Appearance.Stroke);
    }

    [Fact]
    public void Write_FlatColors_HasNoGradientEntry() =>
        Assert.DoesNotContain("Gradient", Encoding.UTF8.GetString(Written(Red, Red)), StringComparison.Ordinal);

    [Theory]
    [InlineData("\"linear\"", "\"conic\"")]
    [InlineData("\"position\": 0.25", "\"position\": 2")]
    [InlineData("\"end\": [", "\"other\": [")]
    [InlineData("\"fill\": null", "\"fill\": \"#000000ff\"")]
    [InlineData("\"#ff00000a\"", "\"red\"")]
    public void Read_BrokenGradient_Fails(string find, string replacement)
    {
        var json = ProjectFileContent.Json(Written(Linear, Red));
        Assert.Contains(find, json, StringComparison.Ordinal);

        Assert.False(ProjectFile.Read(ProjectFileContent.Pack(json.Replace(find, replacement, StringComparison.Ordinal))).Succeeded);
    }
}
