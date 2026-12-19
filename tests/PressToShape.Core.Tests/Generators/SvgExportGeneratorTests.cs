using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class SvgExportGeneratorTests
{
    [Fact]
    public void ToUtf8_Generator_WritesEveryCopyAndNoSource()
    {
        var document = Document.Create("Layer");
        var generator = new GroupShape
        {
            Children = [new RectangleShape { Width = 10, Height = 10 }],
            Generator = new GeneratorSettings { Columns = 2, Rows = 2, OriginX = 200, OriginY = 200 },
            Appearance = Appearance.Default with { Opacity = 0.5 },
        };

        var svg = XDocument.Parse(Encoding.UTF8.GetString(SvgExport.ToUtf8(document.AddShapes(document.Layers[0].Id, [generator]), new FakeTextMeasurer())).TrimStart('\uFEFF'));

        var rectangles = svg.Descendants().Where(e => e.Name.LocalName == "rect" && e.Attribute("width")?.Value == "10").ToList();
        Assert.Equal(4, rectangles.Count);
        Assert.Equal("0.5", rectangles[0].Parent!.Attribute("opacity")?.Value);
        Assert.DoesNotContain(rectangles, r => r.Attribute("x")!.Value == "0");
    }
}
