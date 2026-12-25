using System;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.IO;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public sealed class StrokeStyleTests
{
    [Fact]
    public void Appearance_NewShape_HasFlatCapsAndSharpJoins()
    {
        Assert.Equal(StrokeCapType.Flat, Appearance.Default.StrokeCap);
        Assert.Equal(StrokeJoinType.Sharp, Appearance.Default.StrokeJoin);
    }

    [Fact]
    public void Appearance_UndefinedCapOrJoin_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Appearance.Default with { StrokeCap = (StrokeCapType)7 });
        Assert.Throws<ArgumentOutOfRangeException>(() => Appearance.Default with { StrokeJoin = (StrokeJoinType)7 });
    }

    [Theory]
    [InlineData(StrokeCapType.Flat, StrokeJoinType.Sharp)]
    [InlineData(StrokeCapType.Round, StrokeJoinType.Round)]
    [InlineData(StrokeCapType.Square, StrokeJoinType.Bevel)]
    public void ProjectFile_CapAndJoin_SurviveARoundTrip(StrokeCapType cap, StrokeJoinType join)
    {
        var document = DocumentWith(Appearance.Default with { StrokeCap = cap, StrokeJoin = join });

        var loaded = ProjectFile.Read(ProjectFile.Write(document)).Document;

        var appearance = loaded!.Layers[0].Shapes.Single().Appearance;
        Assert.Equal(cap, appearance.StrokeCap);
        Assert.Equal(join, appearance.StrokeJoin);
    }

    [Fact]
    public void ProjectFile_Defaults_AreNotWritten()
    {
        var json = ProjectFileContent.Json(ProjectFile.Write(DocumentWith(Appearance.Default)));

        Assert.DoesNotContain("strokeCap", json, StringComparison.Ordinal);
        Assert.DoesNotContain("strokeJoin", json, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("\"round\"", "\"pointed\"")]
    [InlineData("\"bevel\"", "\"miter\"")]
    public void ProjectFile_UnknownCapOrJoin_IsInvalid(string written, string broken)
    {
        var bytes = ProjectFile.Write(DocumentWith(Appearance.Default with { StrokeCap = StrokeCapType.Round, StrokeJoin = StrokeJoinType.Bevel }));
        var json = ProjectFileContent.Json(bytes).Replace(written, broken, StringComparison.Ordinal);

        var result = ProjectFile.Read(ProjectFileContent.Pack(json));

        Assert.Equal(ProjectFileError.InvalidValue, result.Error);
    }

    [Theory]
    [InlineData(StrokeCapType.Flat, StrokeJoinType.Sharp, null, null, "10")]
    [InlineData(StrokeCapType.Round, StrokeJoinType.Round, "round", "round", null)]
    [InlineData(StrokeCapType.Square, StrokeJoinType.Bevel, "square", "bevel", null)]
    public void SvgExport_CapAndJoin_AreWritten(StrokeCapType cap, StrokeJoinType join, string? linecap, string? linejoin, string? miterLimit)
    {
        var rect = Exported(Appearance.Default with { StrokeCap = cap, StrokeJoin = join });

        Assert.Equal(linecap, (string?)rect.Attribute("stroke-linecap"));
        Assert.Equal(linejoin, (string?)rect.Attribute("stroke-linejoin"));
        Assert.Equal(miterLimit, (string?)rect.Attribute("stroke-miterlimit"));
    }

    [Fact]
    public void SvgExport_NoStroke_HasNoCapOrJoinAttributes()
    {
        var rect = Exported(Appearance.Default with { Stroke = null, StrokeCap = StrokeCapType.Round });

        Assert.DoesNotContain(rect.Attributes(), attribute => attribute.Name.LocalName.StartsWith("stroke-", StringComparison.Ordinal));
    }

    private static XElement Exported(Appearance appearance)
    {
        var bytes = SvgExport.ToUtf8(DocumentWith(appearance), new FakeTextMeasurer());
        return XDocument.Parse(Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF')).Descendants().Single(element => element.Name.LocalName == "rect" && element.Attribute("x") is not null);
    }

    private static Appearance Styled => Appearance.Default with { StrokeCap = StrokeCapType.Square, StrokeJoin = StrokeJoinType.Bevel, Dash = StrokeDash.Custom(3, 2) };

    [Fact]
    public void ToPath_Shape_KeepsCapAndJoin()
    {
        var shape = new RectangleShape { Id = Guid.NewGuid(), Width = 10, Height = 10, Appearance = Styled };

        var path = ShapeConversion.ToPath(shape);

        Assert.Equal(Styled, path!.Appearance);
    }

    [Fact]
    public void GeneratorCopies_Source_KeepsCapAndJoin()
    {
        var source = new RectangleShape { Id = Guid.NewGuid(), Width = 10, Height = 10, Appearance = Styled };
        var generator = new GroupShape { Children = [source], Generator = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 20 } };

        var copies = GeneratorCopies.Of(generator).Copies.SelectMany(copy => copy).ToList();

        Assert.All(copies, copy => Assert.Equal(Styled, copy.Appearance));
        Assert.NotEmpty(copies);
    }

    [Fact]
    public void MirrorGeometry_Source_KeepsCapAndJoin()
    {
        var source = new RectangleShape { Id = Guid.NewGuid(), Width = 10, Height = 10, Appearance = Styled };
        var mirror = new GroupShape { Children = [source], Mirror = new MirrorSettings { X = 30 } };

        var shapes = MirrorGeometry.Of(mirror).Shapes;

        Assert.All(shapes, shape => Assert.Equal(Styled, shape.Appearance));
        Assert.NotEmpty(shapes);
    }

    public static TheoryData<StrokeDash> Dashes => [StrokeDash.Solid, StrokeDash.Dashed, StrokeDash.Dotted, StrokeDash.DashDot, StrokeDash.Custom(7.5, 0.1)];

    [Theory]
    [MemberData(nameof(Dashes))]
    public void ProjectFile_Dash_SurvivesARoundTrip(StrokeDash dash)
    {
        var loaded = ProjectFile.Read(ProjectFile.Write(DocumentWith(Appearance.Default with { Dash = dash }))).Document;

        Assert.Equal(dash, loaded!.Layers[0].Shapes.Single().Appearance.Dash);
    }

    [Fact]
    public void ProjectFile_Solid_WritesNoDashEntries()
    {
        var json = ProjectFileContent.Json(ProjectFile.Write(DocumentWith(Appearance.Default)));

        Assert.DoesNotContain("strokeDash", json, StringComparison.Ordinal);
        Assert.DoesNotContain("dashLength", json, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("\"custom\"", "\"wavy\"")]
    [InlineData("\"dashLength\"", "\"other\"")]
    [InlineData("\"gapLength\"", "\"other\"")]
    public void ProjectFile_BrokenDash_IsInvalid(string written, string broken)
    {
        var bytes = ProjectFile.Write(DocumentWith(Appearance.Default with { Dash = StrokeDash.Custom(3, 2) }));
        var json = ProjectFileContent.Json(bytes).Replace(written, broken, StringComparison.Ordinal);

        var result = ProjectFile.Read(ProjectFileContent.Pack(json));

        Assert.Equal(ProjectFileError.InvalidValue, result.Error);
    }

    [Theory]
    [InlineData(StrokeDashType.Dashed, "8 4", null)]
    [InlineData(StrokeDashType.Dotted, "0 6", "round")]
    [InlineData(StrokeDashType.DashDot, "8 4 2 4", null)]
    public void SvgExport_Dash_IsWrittenInStrokeWidths(StrokeDashType type, string pattern, string? linecap)
    {
        var dash = type switch
        {
            StrokeDashType.Dashed => StrokeDash.Dashed,
            StrokeDashType.Dotted => StrokeDash.Dotted,
            _ => StrokeDash.DashDot,
        };

        var rect = Exported(Appearance.Default with { StrokeWidth = 2, Dash = dash });

        Assert.Equal(pattern, (string?)rect.Attribute("stroke-dasharray"));
        Assert.Equal(linecap, (string?)rect.Attribute("stroke-linecap"));
    }

    [Fact]
    public void SvgExport_Solid_HasNoDashArray() => Assert.Null(Exported(Appearance.Default).Attribute("stroke-dasharray"));

    private static Document DocumentWith(Appearance appearance)
    {
        var shape = new RectangleShape { Id = Guid.NewGuid(), Width = 10, Height = 10, Appearance = appearance };
        var document = Document.Create("Layer 1");
        return document.AddShape(document.Layers[0].Id, shape);
    }
}
