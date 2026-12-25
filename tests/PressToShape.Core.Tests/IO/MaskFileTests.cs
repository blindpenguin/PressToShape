using System;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class MaskFileTests
{
    private static RectangleShape Box(double x) => new() { X = x, Width = 10, Height = 10 };

    private static Document With(Shape shape)
    {
        var document = Document.Create("Layer");
        return document with { Layers = [document.Layers[0] with { Shapes = [shape] }] };
    }

    private static string Json(Document document) => ProjectFileContent.Json(ProjectFile.Write(document));

    private static Document Masked(MaskSettings settings) => With(new GroupShape
    {
        Children = [Box(0), Box(5)],
        Mask = settings,
        Appearance = Appearance.Default with { Opacity = 0.5 },
        Name = "Cut",
    });

    [Theory]
    [InlineData(MaskType.Clipping, false, true)]
    [InlineData(MaskType.Opacity, true, false)]
    public void Write_MaskGroup_ReadsBack(MaskType type, bool invert, bool linked)
    {
        var settings = new MaskSettings { Type = type, Invert = invert, IsLinked = linked };

        var result = ProjectFile.Read(ProjectFile.Write(Masked(settings)));

        var group = Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[0]);
        Assert.Equal(settings, group.Mask);
        Assert.Equal(0.5, group.Appearance.Opacity);
        Assert.Equal("Cut", group.Name);
        Assert.Equal(2, group.Children.Length);
    }

    [Fact]
    public void Write_PlainGroup_HasNoMaskEntry() =>
        Assert.DoesNotContain("\"mask\"", Json(With(new GroupShape { Children = [Box(0), Box(5)] })), StringComparison.Ordinal);

    [Theory]
    [InlineData("\"clipping\"", "\"other\"")]
    [InlineData("\"invert\": false,", "")]
    [InlineData("\"mask\": {", "\"live\": true, \"mask\": {")]
    public void Read_BrokenMask_Fails(string find, string replacement)
    {
        var json = Json(Masked(new MaskSettings()));
        Assert.Contains(find, json, StringComparison.Ordinal);

        var result = ProjectFile.Read(Encoding.UTF8.GetBytes(json.Replace(find, replacement, StringComparison.Ordinal)));

        Assert.False(result.Succeeded);
    }
}
