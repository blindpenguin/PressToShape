using System;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Mirroring;

public class MirrorFileTests
{
    private static Document With(MirrorSettings settings)
    {
        var document = Document.Create("Layer");
        var mirror = new GroupShape
        {
            Children = [new RectangleShape { Width = 10, Height = 10 }],
            Mirror = settings,
            Appearance = Appearance.Default with { Opacity = 0.5 },
        };
        return document.AddShapes(document.Layers[0].Id, [mirror]);
    }

    private static string Json(Document document) => Encoding.UTF8.GetString(ProjectFile.Write(document));

    [Fact]
    public void Read_WrittenMirror_IsTheSame()
    {
        var settings = new MirrorSettings { X = 5, Y = 6, Angle = 30, SecondAxis = true, JoinHalves = false, Keep1 = MirrorSide.Negative };

        var loaded = (GroupShape)ProjectFile.Read(ProjectFile.Write(With(settings))).Document!.Layers[0].Shapes[0];

        Assert.Equal(settings, loaded.Mirror);
        Assert.Equal(0.5, loaded.Appearance.Opacity);
    }

    [Theory]
    [InlineData("\"keep1\": \"positive\"", "\"keep1\": \"left\"")]
    [InlineData("\"x\": 5,", "")]
    [InlineData("\"angle\": 30", "\"angle\": \"a\"")]
    [InlineData("\"angle\": 30", "\"angle\": 1e999")]
    public void Read_CorruptMirror_Fails(string from, string to)
    {
        var json = Json(With(new MirrorSettings { X = 5, Angle = 30 }));
        Assert.Contains(from, json, StringComparison.Ordinal);

        var result = ProjectFile.Read(Encoding.UTF8.GetBytes(json.Replace(from, to, StringComparison.Ordinal)));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void ToUtf8_Mirror_WritesAGroupWithTheResult()
    {
        var svg = Encoding.UTF8.GetString(SvgExport.ToUtf8(With(new MirrorSettings { X = 30 }), new FakeTextMeasurer()));

        Assert.Contains("opacity=\"0.5\"", svg, StringComparison.Ordinal);
        Assert.Equal(2, svg.Split("<rect x=").Length - 1);
    }
}
