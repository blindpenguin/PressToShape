using System;
using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Benchmarks;

/// <summary>
/// How long the result of a live shape takes: four overlapping wavy outlines with the same number of curved nodes each, combined in the
/// four modes (the first is the bottom, then Add, Subtract, Exclude). The 200 node case is the budget of the requirements (under 200 ms
/// for a live shape of normal size); the larger sizes show whether <see cref="BooleanEngine.BackgroundNodeLimit"/> also fits a fold of more than
/// two operands. Total nodes are four times the parameter. The result of a live shape is remembered for one instance, so every run
/// computes a new shape.
/// </summary>
[MemoryDiagnoser]
public class LiveShapeBenchmarks
{
    private Outline[] _outlines = null!;
    private PathShape[] _children = null!;

    [Params(200, 5_000, 17_500, 25_000)]
    public int NodesPerChild { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var offsets = new (double X, double Y, PathOperationType Operation)[]
        {
            (0, 0, PathOperationType.Union),
            (60, 40, PathOperationType.Union),
            (20, 70, PathOperationType.Difference),
            (80, 10, PathOperationType.Exclusion),
        };
        _outlines = offsets.Select(o => Wavy(o.X, o.Y)).ToArray();
        _children = offsets.Select(o => PathShape.Create(Nodes(o.X, o.Y), isClosed: true) with { LiveOperation = o.Operation }).ToArray();

        // A benchmark of a fold that returns nothing would measure nothing.
        var result = LiveShapeGeometry.ComputeNow(NewShape());
        if (result.Path is null)
        {
            throw new InvalidOperationException("The live shape has an empty result.");
        }
    }

    [Benchmark(Description = "Live shape result (four children)")]
    public int Result() => LiveShapeGeometry.ComputeNow(NewShape()).Path!.SubPaths.Length;

    [Benchmark(Description = "Fold only (four operands)")]
    public int FoldOnly() =>
        BooleanEngine.Compute(
            [
                (PathOperationType.Union, _outlines[0]),
                (PathOperationType.Union, _outlines[1]),
                (PathOperationType.Difference, _outlines[2]),
                (PathOperationType.Exclusion, _outlines[3]),
            ],
            default).Count;

    private GroupShape NewShape() => new() { IsLive = true, Children = [.. _children] };

    private Outline Wavy(double centerX, double centerY) =>
        new([new DocumentSubPath(Nodes(centerX, centerY), isClosed: true)], FillRule.NonZero);

    // Smooth curved nodes around a wavy circle of radius about 100, so the operands cross many times.
    private List<DocumentNode> Nodes(double centerX, double centerY)
    {
        var points = Enumerable.Range(0, NodesPerChild).Select(i =>
        {
            var angle = 2 * Math.PI * i / NodesPerChild;
            var radius = 100 * (1 + 0.15 * Math.Sin(9 * angle));
            return (X: centerX + radius * Math.Cos(angle), Y: centerY + radius * Math.Sin(angle));
        }).ToList();

        var nodes = new List<DocumentNode>(points.Count);
        for (var i = 0; i < points.Count; i++)
        {
            var previous = points[(i - 1 + points.Count) % points.Count];
            var next = points[(i + 1) % points.Count];
            var point = points[i];
            var dx = (next.X - previous.X) / 6;
            var dy = (next.Y - previous.Y) / 6;
            nodes.Add(new DocumentNode(point.X, point.Y, point.X - dx, point.Y - dy, point.X + dx, point.Y + dy, NodeType.Smooth));
        }

        return nodes;
    }
}
