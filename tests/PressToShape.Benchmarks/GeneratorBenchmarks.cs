using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.Benchmarks;

/// <summary>
/// One change of a generator as a drag makes it: new settings, the copies and the scene the canvas draws. The budget of the requirements:
/// 500 copies of a simple shape at least 30 times a second (33 ms), 2000 copies under 200 ms. The last case draws the most shapes a
/// generator can (2000 copies of a group of five).
/// </summary>
[MemoryDiagnoser]
public class GeneratorBenchmarks
{
    private Document _document = null!;
    private Guid _id;
    private GeneratorSettings _settings = null!;
    private double _spacing;

    [Params(500, 2_000, 10_000)]
    public int Shapes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var copies = Math.Min(Shapes, GeneratorSettings.MaxCopies);
        var perCopy = Shapes / copies;
        Shape Square(int i) => new RectangleShape { X = i * 12, Width = 10, Height = 10, Appearance = Appearance.Default };
        var source = perCopy == 1 ? Square(0) : new GroupShape { Children = [.. Enumerable.Range(0, perCopy).Select(Square)] };
        _settings = new GeneratorSettings
        {
            Columns = 50,
            Rows = copies / 50,
            Size = new Variation(100, 50, 10),
            Rotation = new Variation(0, 180, 20),
            Colors = [Color.FromRgb(255, 0, 0), Color.FromRgb(0, 0, 255)],
        };
        var generator = new GroupShape { Children = [source], Generator = _settings };
        var document = Document.Create("x");
        _document = document.AddShapes(document.Layers[0].Id, [generator]);
        _id = generator.Id;
        if (Change() != Shapes)
        {
            throw new InvalidOperationException("The generator does not draw the expected number of shapes.");
        }
    }

    [Benchmark(Description = "Change a setting and build the scene")]
    public int Change()
    {
        _spacing = _spacing >= 200 ? 100 : _spacing + 1;
        var changed = GeneratorOperations.SetSettings(_document, _id, _settings with { SpacingX = _spacing }).Document!;
        return CanvasScene.Build(changed, 100, 0, 0).Count;
    }

    // What one pointer move of a layout handle costs: the drag math, the new settings, the scene and the handles over it.
    [Benchmark(Description = "Drag a spacing handle")]
    public int DragHandle()
    {
        _spacing = _spacing >= 200 ? 100 : _spacing + 1;
        var start = (GroupShape)_document.FindShape(_id)!.Shape;
        var dragged = GeneratorHandles.Drag(start, GeneratorHandleType.SpacingX, 0, 0, _spacing - 100, 0, 100);
        var changed = GeneratorOperations.SetSettings(_document, _id, dragged).Document!;
        var overlay = SelectionOverlay.Build(changed, [_id], Tool.Select, 100, 0, 0);
        return CanvasScene.Build(changed, 100, 0, 0).Count + overlay.GeneratorHandles.Count;
    }
}
