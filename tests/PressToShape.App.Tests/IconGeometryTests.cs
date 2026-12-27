using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace PressToShape.App.Tests;

public sealed partial class IconGeometryTests
{
    // The icons are filled with the non-zero rule: where two figures of opposite direction overlap, they cancel and leave a hole.
    [Fact]
    public void OwnIcons_AllFigures_RunClockwise()
    {
        using var stream = typeof(IconGeometryTests).Assembly.GetManifestResourceStream("Icons.axaml")!;
        var icons = XDocument.Load(stream).Root!.Elements().Where(element => element.Name.LocalName == "StreamGeometry").ToList();

        var wrong = new List<string>();
        foreach (var icon in icons)
        {
            var name = icon.Attributes().Single(attribute => attribute.Name.LocalName == "Key").Value;
            var figures = icon.Value.Split('M', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToList();
            // Only commands whose points say which way they run.
            Assert.DoesNotContain("A", icon.Value, StringComparison.Ordinal);
            wrong.AddRange(figures.Where(figure => DoubleArea(figure) < 0).Select(figure => $"{name}: M{figure.Trim()}"));
        }

        Assert.NotEmpty(icons);
        Assert.Empty(wrong);
    }

    // Twice the signed area of the polygon through all points, control points included: positive is clockwise on the screen.
    private static double DoubleArea(string figure)
    {
        var values = Number().Matches(figure).Select(match => double.Parse(match.Value, CultureInfo.InvariantCulture)).ToList();
        var points = values.Chunk(2).Select(pair => (X: pair[0], Y: pair[1])).ToList();
        return points.Select((point, index) => (point, next: points[(index + 1) % points.Count]))
            .Sum(edge => edge.point.X * edge.next.Y - edge.next.X * edge.point.Y);
    }

    [GeneratedRegex(@"-?\d+(\.\d+)?")]
    private static partial Regex Number();
}
