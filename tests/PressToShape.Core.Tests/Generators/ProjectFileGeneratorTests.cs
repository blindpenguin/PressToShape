using System;
using System.Linq;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class ProjectFileGeneratorTests
{
    private static Document With(GeneratorSettings settings)
    {
        var document = Document.Create("Layer");
        var generator = new GroupShape
        {
            Children = [new RectangleShape { Width = 10, Height = 10 }],
            Generator = settings,
            Appearance = Appearance.Default with { Opacity = 0.5 },
        };
        return document.AddShapes(document.Layers[0].Id, [generator]);
    }

    private static string Json(Document document) => ProjectFileContent.Json(ProjectFile.Write(document));

    [Fact]
    public void Read_WrittenGenerator_IsTheSame()
    {
        var settings = new GeneratorSettings
        {
            Layout = GeneratorLayoutType.Scatter,
            OriginX = 5,
            OriginY = 6,
            Angle = 30,
            Mirrored = true,
            ScatterCount = 20,
            Area = ScatterAreaType.Ellipse,
            Size = new Variation(100, 20, 5),
            Colors = [Color.FromRgb(1, 2, 3), new Color(4, 5, 6, 7)],
            ColorMode = ColorModeType.Gradient,
            Seed = -9,
        };

        var loaded = (GroupShape)ProjectFile.Read(ProjectFile.Write(With(settings))).Document!.Layers[0].Shapes[0];

        Assert.Equal(settings with { Colors = loaded.Generator!.Colors }, loaded.Generator);
        Assert.Equal(settings.Colors.ToArray(), loaded.Generator.Colors.ToArray());
        Assert.Equal(0.5, loaded.Appearance.Opacity);
    }

    [Theory]
    [InlineData("\"columns\":4", "\"columns\":0")]
    [InlineData("\"columns\":4", "\"columns\":100000")]
    [InlineData("\"columns\":4", "\"columns\":\"x\"")]
    [InlineData("\"columns\":4", "\"layout\":\"Spiral\"")]
    [InlineData("\"columns\":4", "\"size\":[1,2]")]
    [InlineData("\"columns\":4", "\"colors\":[\"red\"]")]
    [InlineData("\"originX\":0", "\"originX\":null")]
    public void Read_CorruptSetting_Fails(string find, string replacement)
    {
        var json = Json(With(new GeneratorSettings { Columns = 4 }));
        var compact = System.Text.Json.Nodes.JsonNode.Parse(json)!.ToJsonString();
        Assert.Contains(find, compact);

        var result = ProjectFile.Read(Encoding.UTF8.GetBytes(compact.Replace(find, replacement)));

        Assert.Null(result.Document);
    }

    [Fact]
    public void Write_DefaultEntries_AreLeftOut() => Assert.DoesNotContain("columns", Json(With(new GeneratorSettings())));
}
