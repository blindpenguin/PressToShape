using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.Core.Images;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

// Reading SVG in the tests of the import.
internal static class SvgReads
{
    // A PNG of 4 by 2 pixels.
    public const string Png = "iVBORw0KGgoAAAANSUhEUgAAAAQAAAACCAIAAADwyuo0AAAAEElEQVQI12P8z4AATEhsBgAZNQED0EYliAAAAABJRU5ErkJggg==";

    public static SvgImportOptions Options() =>
        new(new FakeTextMeasurer(), (bytes, _) => Task.FromResult(PictureData.TryCreate(bytes)), 16384, "Layer 1");

    public static Task<SvgImportResult> Read(string svg) => SvgImport.ReadAsync(Encoding.UTF8.GetBytes(svg), Options());

    public static Task<SvgImportResult> Body(string body, string size = "width='100' height='100'") =>
        Read($"<svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' {size}>{body}</svg>");

    public static async Task<T> Single<T>(string body)
        where T : Shape
    {
        var result = await Body(body);
        Assert.Null(result.Error);
        return Assert.IsType<T>(Assert.Single(Assert.Single(result.Layers).Shapes));
    }

    public static int Count(this SvgImportResult result, SvgNoteType type) => result.Notes.Where(note => note.Type == type).Sum(note => note.Count);

    public static void Near(double expected, double actual) => Assert.True(Math.Abs(expected - actual) < 0.01, $"Expected {expected}, got {actual}");

    public static void Box(Shape shape, double x, double y, double width, double height)
    {
        Near(x, shape.X);
        Near(y, shape.Y);
        Near(width, shape.Width);
        Near(height, shape.Height);
    }
}
