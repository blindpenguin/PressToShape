using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Benchmarks;

/// <summary>What a drag of a width point costs: the stroke pieces of a wavy line, computed anew for every move.</summary>
[MemoryDiagnoser]
public class WidthStrokeBenchmarks
{
    private DocumentSubPath _line = null!;
    private readonly Appearance _appearance = new() { Stroke = Color.FromRgb(0, 0, 0), StrokeWidth = 8 };

    [Params(20, 100)]
    public int Nodes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var nodes = Enumerable.Range(0, Nodes).Select(i =>
        {
            var y = 40 * Math.Sin(i);
            return new DocumentNode(i * 20, y, (i * 20) - 7, y, (i * 20) + 7, y, NodeType.Smooth);
        }).ToList();
        _line = new DocumentSubPath(nodes) { Widths = [.. Enumerable.Range(0, 10).Select(i => new WidthPoint(i * (Nodes - 1) / 10.0, 1 + (i % 3)))] };
    }

    [Benchmark(Description = "Pieces")]
    public int Pieces() => StrokeOutliner.Pieces([_line], _appearance).Count;
}
