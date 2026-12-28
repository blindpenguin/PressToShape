using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

/// <summary>Applies a <see cref="CutTool"/> to the shapes of a document.</summary>
public static partial class CutOperations
{
    /// <summary>
    /// The document after the cut. The eraser and the knife take the selected objects (with the members of a selected group), or, without
    /// a selection, everything they reach. The scissors take the topmost outline under their point. Hidden and locked objects stay as they
    /// are, and so do text, pictures, live shapes and generators, whose types are reported.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="tool">What cuts.</param>
    /// <param name="selectedIds">The selected objects. Not used by the scissors.</param>
    /// <param name="newId">Gives the id of each new piece.</param>
    /// <param name="cancellationToken">Checked between the shapes.</param>
    public static CutResult Apply(
        Document document, CutTool tool, IReadOnlyCollection<Guid> selectedIds, Func<Guid> newId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(tool);
        ArgumentNullException.ThrowIfNull(selectedIds);
        ArgumentNullException.ThrowIfNull(newId);

        var run = new Run(tool, tool.Type == CutType.Break ? [] : selectedIds.ToHashSet(), newId, cancellationToken);
        try
        {
            var layers = document.Layers.ToArray();

            // The scissors stop at the first outline, so the topmost one is looked at first.
            foreach (var index in run.Order(layers.Length))
            {
                var layer = layers[index];
                if (!layer.IsVisible || layer.Sketch is not null)
                {
                    continue;
                }

                var shapes = run.Shapes(layer.Shapes, tool, isSelected: false, layer.IsLocked);
                if (shapes != layer.Shapes)
                {
                    layers[index] = layer with { Shapes = shapes };
                }
            }

            var changed = run.PieceIds.Count > 0 || run.IsRemoved;
            return new CutResult(
                changed ? document with { Layers = [.. layers] } : document,
                [.. run.PieceIds],
                [.. run.Skipped.Order()]);
        }
        catch (ArgumentException)
        {
            // A piece would pass a limit of a path, or a number left the finite range.
            return new CutResult(document, [], [], IsFailed: true);
        }
    }

    private sealed partial class Run(CutTool tool, HashSet<Guid> selected, Func<Guid> newId, CancellationToken cancellationToken)
    {
        // Set by the scissors once they met an outline, or something in front of the outlines.
        private bool _isDone;

        public List<Guid> PieceIds { get; } = [];

        public HashSet<CutSkippedType> Skipped { get; } = [];

        public bool IsRemoved { get; private set; }

        public IEnumerable<int> Order(int count)
        {
            var indices = Enumerable.Range(0, count);
            return tool.Type == CutType.Break ? indices.Reverse() : indices;
        }

        public ImmutableArray<Shape> Shapes(ImmutableArray<Shape> shapes, CutTool cutter, bool isSelected, bool isLocked)
        {
            var results = new IReadOnlyList<Shape>?[shapes.Length];
            foreach (var index in Order(shapes.Length))
            {
                results[index] = Cut(shapes[index], cutter, isSelected, isLocked);
            }

            return results.All(result => result is null)
                ? shapes
                : [.. results.SelectMany((result, index) => result ?? [shapes[index]])];
        }

        // The shapes that take the place of this one, or null if it stays as it is.
        private IReadOnlyList<Shape>? Cut(Shape shape, CutTool cutter, bool isSelected, bool isLocked, bool isOne = false)
        {
            cancellationToken.ThrowIfCancellationRequested();
            isLocked |= shape.IsLocked;
            if (_isDone || !shape.IsVisible || !IsNear(shape, cutter))
            {
                return null;
            }

            isSelected |= selected.Contains(shape.Id);
            var isWanted = selected.Count == 0 || isSelected;
            switch (shape)
            {
                case TextShape:
                    Skip(CutSkippedType.Text, shape, cutter, isWanted && !isLocked);
                    return null;
                case ImageShape:
                    Skip(CutSkippedType.Picture, shape, cutter, isWanted && !isLocked);
                    return null;
                case GroupShape { IsLive: true }:
                    Skip(CutSkippedType.LiveShape, shape, cutter, isWanted && !isLocked);
                    return null;
                case GroupShape { Generator: not null }:
                    Skip(CutSkippedType.Generator, shape, cutter, isWanted && !isLocked);
                    return null;
                case GroupShape group:
                    return Group(group, cutter, isSelected, isLocked);
                default:
                    return isWanted ? Leaf(shape, cutter, isLocked, isOne) : null;
            }
        }

        private IReadOnlyList<Shape>? Group(GroupShape group, CutTool cutter, bool isSelected, bool isLocked)
        {
            if (group.Mask is not null)
            {
                return MaskGroup(group, cutter, isSelected, isLocked);
            }

            var inside = group.Mirror is { } mirror ? MirrorFold.Apply(cutter, mirror) : cutter;
            var cut = Shapes(group.Children, inside, isSelected, isLocked);
            if (cut == group.Children)
            {
                return null;
            }

            IsRemoved |= cut.IsEmpty;
            return cut.IsEmpty ? [] : [group with { Children = cut }];
        }

        private IReadOnlyList<Shape>? MaskGroup(GroupShape group, CutTool cutter, bool isSelected, bool isLocked)
        {
            var members = group.ContentChildren;
            var content = Shapes(members, cutter, isSelected, isLocked);

            // The mask is cut only when it is selected itself, and it stays one object: a group has only one mask.
            var maskCut = selected.Contains(group.MaskChild.Id) ? Cut(group.MaskChild, cutter, isSelected: true, isLocked, isOne: true) : null;
            if (content == members && maskCut is null)
            {
                return null;
            }

            var isBase = group.Mask!.Type == Masking.MaskType.Base;
            var mask = maskCut is null ? group.MaskChild : maskCut.Count > 0 ? maskCut[0] : null;
            if (content.IsEmpty)
            {
                IsRemoved = true;
                return isBase && mask is not null ? [mask] : [];
            }

            if (mask is null)
            {
                return [group with { Mask = null, Children = content }];
            }

            return [group with { Children = isBase ? content.Insert(0, mask) : content.Add(mask) }];
        }

        private IReadOnlyList<Shape>? Leaf(Shape shape, CutTool cutter, bool isLocked, bool isOne)
        {
            if ((shape as PathShape ?? ShapeConversion.ToPath(shape)) is not { } path)
            {
                return null;
            }

            var turned = path.WithRotationApplied();
            if (cutter.Type == CutType.Break)
            {
                // Whatever is under the point stops the scissors, also if it cannot be cut there.
                if (!turned.ToDocumentSubPaths().Any(line => cutter.Points.Any(point => LineCut.Distance(line, point) <= cutter.Radius)))
                {
                    return null;
                }

                _isDone = true;
            }

            if (isLocked)
            {
                return null;
            }

            var objects = cutter.Type != CutType.Break && path.Appearance.Fill is not null
                ? AreaCut.Cut(turned, cutter, cancellationToken)
                : cutter.Gap > 0 ? Framed(turned, cutter)
                : Lines(turned, cutter);
            if (objects is null)
            {
                return null;
            }

            if (objects.Count == 0)
            {
                IsRemoved = true;
                return [];
            }

            if (isOne)
            {
                objects = [[.. objects.SelectMany(subPaths => subPaths)]];
            }

            return [.. objects.Select((subPaths, i) => Piece(path, turned, subPaths, i == 0 ? path.Id : newId(), i == 0))];
        }

        // The objects a path cut along its outlines becomes: the first one holds what was not cut and the longest piece of every line.
        private static List<IReadOnlyList<DocumentSubPath>>? Lines(PathShape path, CutTool cutter)
        {
            var kept = new List<DocumentSubPath>();
            var split = new List<IReadOnlyList<DocumentSubPath>>();
            var isReached = false;
            var subPaths = path.ToDocumentSubPaths();
            var nearest = cutter.Type == CutType.Break ? Nearest(subPaths, cutter) : default;
            for (var i = 0; i < subPaths.Count; i++)
            {
                var pieces = cutter.Type != CutType.Break ? LineCut.Cut(subPaths[i], cutter)
                    : i == nearest.Line ? LineCut.Cut(subPaths[i], CutTool.Break(nearest.Point, cutter.Radius))
                    : null;
                if (pieces is null)
                {
                    kept.Add(subPaths[i]);
                    continue;
                }

                isReached = true;
                var longest = pieces.MaxBy(Length);
                if (longest is not null)
                {
                    kept.Add(longest);
                    split.AddRange(pieces.Where(piece => piece != longest).Select(piece => (IReadOnlyList<DocumentSubPath>)[piece]));
                }
            }

            if (!isReached)
            {
                return null;
            }

            if (kept.Count > 0)
            {
                split.Insert(0, kept);
            }

            return split;
        }

        private static (int Line, (double X, double Y) Point) Nearest(IReadOnlyList<DocumentSubPath> lines, CutTool cutter)
        {
            var found = Enumerable.Range(0, lines.Count)
                .SelectMany(line => cutter.Points.Select(point => (Line: line, Point: point, Distance: LineCut.Distance(lines[line], point))))
                .MinBy(candidate => candidate.Distance);
            return (found.Line, found.Point);
        }

        private static double Length(DocumentSubPath line) => new ArcLengths(PathShape.SegmentsOf(line)).Total;

        private PathShape Piece(PathShape path, PathShape turned, IReadOnlyList<DocumentSubPath> subPaths, Guid id, bool isFirst)
        {
            var made = PathShape.Create(subPaths, path.FillRule);
            var oldBox = path.Bounds;
            var appearance = path.Appearance with
            {
                Fill = GradientRebase.Apply(path.Appearance.Fill, oldBox, path.Rotation, made.Bounds),
                Stroke = GradientRebase.Apply(path.Appearance.Stroke, oldBox, path.Rotation, made.Bounds),
            };
            PieceIds.Add(id);
            return turned with
            {
                Id = id,
                Number = isFirst ? path.Number : 0,
                X = made.X,
                Y = made.Y,
                Width = made.Width,
                Height = made.Height,
                SubPaths = made.SubPaths,
                Rotation = 0,
                Appearance = appearance,
            };
        }

        // Text, pictures, live shapes and generators are reported when the tool reaches their box.
        private void Skip(CutSkippedType type, Shape shape, CutTool cutter, bool isWanted)
        {
            var box = shape.Bounds;
            var (centerX, centerY) = (box.X + (box.Width / 2), box.Y + (box.Height / 2));
            var corners = new[] { (box.X, box.Y), (box.X + box.Width, box.Y), (box.X + box.Width, box.Y + box.Height), (box.X, box.Y + box.Height) }
                .Select(corner =>
                {
                    var (dx, dy) = PointMath.Rotate(corner.Item1 - centerX, corner.Item2 - centerY, shape.Rotation);
                    return new DocumentNode(centerX + dx, centerY + dy);
                })
                .ToList();
            var edge = new DocumentSubPath(corners, isClosed: true);
            var isReached = cutter.Points.Any(point => shape.Contains(point.X, point.Y))
                || (box.Width > 0 && box.Height > 0 && LineCut.Cut(edge, cutter) is not null);
            if (!isReached)
            {
                return;
            }

            if (cutter.Type == CutType.Break)
            {
                _isDone = true;
            }
            else if (isWanted)
            {
                Skipped.Add(type);
            }
        }

        // Whether the tool comes near the box at all, so that far shapes cost nothing.
        private static bool IsNear(Shape shape, CutTool cutter)
        {
            var box = shape.RotatedBounds;
            var reach = cutter.Radius + 1;
            return cutter.Lines.Any(line =>
                line.Count > 0
                && line.Min(point => point.X) <= box.X + box.Width + reach && line.Max(point => point.X) >= box.X - reach
                && line.Min(point => point.Y) <= box.Y + box.Height + reach && line.Max(point => point.Y) >= box.Y - reach);
        }
    }
}
