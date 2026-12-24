using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.Benchmarks;

/// <summary>
/// One change of a mirror as a drag of its axis makes it: new settings, the joined result and the scene the canvas draws. The budget of
/// the requirements: 500 source nodes at least 30 times a second (33 ms). The last case is the largest mirror a document may hold.
/// </summary>
[MemoryDiagnoser]
public class MirrorBenchmarks
{
    private const int NodesPerShape = 100;

    private Document _document = null!;
    private Guid _id;
    private MirrorSettings _settings = null!;
    private double _offset;

    [Params(500, 100_000)]
    public int Nodes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        // Closed zigzags that all cross the axis, so every one is split and joined.
        Shape Source(int index) => PathShape.Create(
            [.. Enumerable.Range(0, NodesPerShape).Select(node => new DocumentNode(
                node * 100.0 / NodesPerShape, index * 20 + (node % 2 == 0 ? 0 : 5) + (node == NodesPerShape - 1 ? 10 : 0)))],
            isClosed: true);
        _settings = new MirrorSettings { X = 50, Y = 0 };
        var mirror = new GroupShape { Children = [.. Enumerable.Range(0, Nodes / NodesPerShape).Select(Source)], Mirror = _settings };
        var document = Document.Create("x");
        _document = document.AddShapes(document.Layers[0].Id, [mirror]);
        _id = mirror.Id;
        if (Change() < Nodes / NodesPerShape)
        {
            throw new InvalidOperationException("The mirror does not draw its shapes.");
        }
    }

    [Benchmark(Description = "Move the axis and build the scene")]
    public int Change()
    {
        _offset = _offset >= 20 ? 0 : _offset + 1;
        var changed = MirrorOperations.SetSettings(_document, _id, _settings with { X = 40 + _offset }).Document!;
        return CanvasScene.Build(changed, 100, 0, 0).Count;
    }
}
