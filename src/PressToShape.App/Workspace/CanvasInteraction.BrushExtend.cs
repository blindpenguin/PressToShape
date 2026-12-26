using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// A brush stroke that starts at an end of the target line carries it on, and one that starts shortly before an end and runs towards
/// it replaces the rest. While it is drawn, the old part stands as the draft and only the new part is the stroke.
/// </summary>
internal sealed partial class CanvasInteraction
{
    // How close to an end or to the line a press counts, in screen pixels.
    private const double MouseExtendPixels = 8;
    private const double ExtendPixels = 16;

    // How far before an end a redraw can start, and how far the pointer goes before it is decided, in screen pixels.
    private const double BackReachPixels = 40;
    private const double DecidePixels = 12;

    // The distance over which the stroke eases over to the pen, in press reaches.
    private const double EaseReaches = 4;

    // Running towards the end means within 60 degrees of the direction of the line.
    private const double TowardsEnd = 0.5;

    // The line the press can carry on, as it was at the press, and where.
    private PathShape? _extendTarget;
    private BrushExtendHit? _extendHit;

    // Set while the stroke carries the line on: the part that stays, and how the new part is made.
    private DocumentSubPath? _extendBase;
    private BrushOptions? _extendOptions;

    // Where the pen went down, and how far that is from where the line is cut.
    private BrushSample _extendPress;
    private (double X, double Y) _extendOffset;

    private double ExtendReach => ReachOf(_pressType);

    private double ReachOf(InputPointerType type) => (type == InputPointerType.Mouse ? MouseExtendPixels : ExtendPixels) * PixelSize;

    /// <summary>
    /// The two ends of the line a stroke can carry on, in document units, and which of them a press at the pointer would carry on
    /// (0 the first, 1 the last, -1 none). Null without such a line.
    /// </summary>
    public ((double X, double Y) Start, (double X, double Y) End, int Near)? BrushEnds((double X, double Y)? pointer, InputPointerType type)
    {
        if (_state.BrushTarget is not { } target || !_state.CanDraw)
        {
            return null;
        }

        var line = OnScreen(target);
        var (first, last) = (line.Nodes[0], line.Nodes[^1]);
        var reach = ReachOf(type);
        var near = pointer is var (x, y) && PathExtension.Find(line, x, y, reach, reach, BackReachPixels * PixelSize) is { } hit
            ? hit.AtStart ? 0 : 1
            : -1;
        return ((first.X, first.Y), (last.X, last.Y), near);
    }

    private static DocumentSubPath OnScreen(PathShape path) => EditablePath.AsOnScreen(path).ToDocumentSubPaths()[0];

    private void FindExtension(PathShape? target, double x, double y)
    {
        _extendTarget = target;
        _extendHit = target is null
            ? null
            : PathExtension.Find(OnScreen(target), x, y, ExtendReach, ExtendReach, BackReachPixels * PixelSize);
    }

    // An end is carried on as soon as the pointer moves. A tail waits for the direction.
    private void DecideExtension()
    {
        if (_extendOptions is not null || _extendHit is not { } hit || !_brushMoved)
        {
            return;
        }

        if (hit.IsTail)
        {
            var (first, latest) = (_brushSamples[0], _brushSamples[^1]);
            var distance = PointMath.Distance(first.X, first.Y, latest.X, latest.Y);
            if (distance < DecidePixels * PixelSize)
            {
                return;
            }

            var along = (((latest.X - first.X) * hit.Direction.X) + ((latest.Y - first.Y) * hit.Direction.Y)) / distance;
            if (along < TowardsEnd)
            {
                _extendHit = null;
                return;
            }
        }

        StartExtension(hit);
    }

    private void StartExtension(BrushExtendHit hit)
    {
        var target = _extendTarget!;
        var width = Math.Max(target.Appearance.StrokeWidth, BrushPreferences.MinWidth);
        var trimmed = PathExtension.Trim(OnScreen(target), hit);
        _extendBase = PathExtension.JoinReady(trimmed, width);
        _extendOptions = new BrushOptions(width, _state.Brush.TaperEnds, _state.Brush.UsePressure, PathExtension.JoinFactor(trimmed, width));

        _extendPress = _brushSamples[0];
        _extendOffset = (hit.Point.X - _extendPress.X, hit.Point.Y - _extendPress.Y);
        _brushPreview = new BrushPreview(_extendOptions.Value, _state.Brush.Smoothing, PixelSize, BrushCloseDistance);
        _brushPreview.Add(Eased(_brushSamples));
        _state.BrushContinuedId = target.Id;
        _state.Draft = ExtensionDraft();
    }

    // The new part starts exactly where the old line is cut and eases over to the pen, so a press beside it leaves no jog.
    private IReadOnlyList<BrushSample> Eased(IReadOnlyList<BrushSample> samples)
    {
        if (_extendOptions is null)
        {
            return samples;
        }

        var length = EaseReaches * ExtendReach;
        return [.. samples.Select(sample =>
        {
            var share = Math.Max(0, 1 - (PointMath.Distance(_extendPress.X, _extendPress.Y, sample.X, sample.Y) / length));
            return sample with { X = sample.X + (_extendOffset.X * share), Y = sample.Y + (_extendOffset.Y * share) };
        })];
    }

    // The part of the old line that stays, shown in its place while the new part is drawn.
    private PathShape ExtensionDraft() => WithReflections(PathShape.Create([_extendBase!], _extendTarget!.FillRule) with
    {
        Appearance = _extendTarget.Appearance,
    });

    // False if the line is gone or changed meanwhile, so the stroke becomes a line of its own.
    private bool TryReleaseExtension(double x, double y)
    {
        var target = _extendTarget!;
        var options = _extendOptions!.Value;
        if (_state.Document.FindShape(target.Id) is not { IsEffectivelyLocked: false, IsEffectivelyVisible: true } location
            || !ReferenceEquals(location.Shape, target)
            || BrushStrokes.Line(Eased(_brushSamples), options, _state.Brush.Smoothing, PixelSize, BrushCloseDistance) is not { } part)
        {
            return false;
        }

        var line = PathExtension.Combine(_extendBase!, part, options.Width);
        Shape? joined = null;
        var reach = ExtendReach;
        var start = line.Nodes[0];
        if (PointMath.Distance(x, y, start.X, start.Y) <= reach)
        {
            line = PathExtension.Close(line, options.Width);
        }
        else if (LineEndingAt(location, x, y, reach) is var (other, atStart))
        {
            joined = other;
            line = PathExtension.Join(line, OnScreen(other), atStart, other.Appearance.StrokeWidth / options.Width, options.Width);
        }

        var shape = PathShape.Create([line], target.FillRule) with
        {
            Id = target.Id,
            Appearance = target.Appearance,
            Name = target.Name,
            IsVisible = target.IsVisible,
            IsLocked = target.IsLocked,
        };
        EndDrag();
        _state.Edit(HistoryStepType.DrawBrush, document =>
        {
            var updated = document.UpdateShapes(new Dictionary<Guid, Shape> { [shape.Id] = shape });
            return joined is null ? updated : updated.RemoveShapes(new HashSet<Guid> { joined.Id });
        });
        _state.BrushTargetId = shape.Id;
        return true;
    }

    // The nearest other line with an end at the point, from the same layer and group, that can be seen and changed.
    private static (PathShape Line, bool AtStart)? LineEndingAt(ShapeLocation target, double x, double y, double reach)
    {
        IEnumerable<Shape> siblings = target.Parent?.Children ?? target.Layer.Shapes;
        var ends = siblings.OfType<PathShape>()
            .Where(path => path.Id != target.Shape.Id && path.IsVisible && !path.IsLocked && PathExtension.IsSimpleOpen(path))
            .SelectMany(path =>
            {
                var nodes = OnScreen(path).Nodes;
                return new[]
                {
                    (Line: path, AtStart: true, Distance: PointMath.Distance(x, y, nodes[0].X, nodes[0].Y)),
                    (Line: path, AtStart: false, Distance: PointMath.Distance(x, y, nodes[^1].X, nodes[^1].Y)),
                };
            })
            .Where(end => end.Distance <= reach)
            .OrderBy(end => end.Distance)
            .ToList();
        return ends.Count > 0 ? (ends[0].Line, ends[0].AtStart) : null;
    }

    private void ClearExtension()
    {
        (_extendTarget, _extendHit, _extendBase, _extendOptions) = (null, null, null, null);
        _state.BrushContinuedId = null;
    }
}
