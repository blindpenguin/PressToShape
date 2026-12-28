using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.Core.Brush;
using PressToShape.Core.Cutting;
using PressToShape.Core.Geometry;

namespace PressToShape.App.Workspace;

/// <summary>
/// The eraser, knife and scissors: the drag records a trail and shows it, and the release cuts. The document is not touched before the
/// release, so cancelling or aborting the drag leaves no trace.
/// </summary>
internal sealed partial class CanvasInteraction
{
    // How near an outline, in screen pixels, a click of the scissors must be at least.
    private const double ScissorsReachPixels = 6;

    private readonly List<BrushSample> _cutSamples = [];

    private Tool _cutTool;

    private bool _cutStraight;

    /// <summary>Whether the eraser, knife or scissors are pressed.</summary>
    public bool IsCutDragging => _drag == DragType.Cutting;

    /// <summary>The cut started by the last release, done for all but large drawings when the release returns.</summary>
    public Task LastCut { get; private set; } = Task.CompletedTask;

    private void PressWithCutTool(Tool tool, double x, double y, bool shift)
    {
        BeginDrag(DragType.Cutting, x, y);
        _cutTool = tool;
        _cutStraight = shift;
        _cutSamples.Add(new BrushSample(x, y, null));
        ShowCutTrail();
    }

    /// <summary>The pointer of an eraser or knife drag moved through these positions, in document units.</summary>
    public void CutMoved(IReadOnlyList<BrushSample> samples, bool shift = false)
    {
        if (!IsCutDragging || _cutTool == Tool.Scissors || !ContinueDrag())
        {
            return;
        }

        _isDragHeld = false;
        _cutStraight = shift;
        foreach (var sample in samples)
        {
            if (sample.X != _cutSamples[^1].X || sample.Y != _cutSamples[^1].Y)
            {
                _cutSamples.Add(sample);
            }
        }

        ShowCutTrail();
    }

    private bool IsCutStraight => _cutTool != Tool.Scissors && _cutStraight;

    private IReadOnlyList<(double X, double Y)> CutPoints()
    {
        if (IsCutStraight)
        {
            var start = (_cutSamples[0].X, _cutSamples[0].Y);
            return [start, StraightLine.End(start, (_cutSamples[^1].X, _cutSamples[^1].Y))];
        }

        return [.. _cutSamples.ConvertAll(sample => (sample.X, sample.Y))];
    }

    private void ShowCutTrail()
    {
        if (_cutTool != Tool.Scissors)
        {
            _state.CutTrail = new CutTrail(CutPoints(), _cutTool == Tool.Eraser ? _state.Cut.EraserWidth : 0);
        }
    }

    private void ReleaseCut(double x, double y, bool shift)
    {
        CutMoved([new BrushSample(x, y, null)], shift);
        var tool = _cutTool switch
        {
            Tool.Eraser => CutTool.Erase(CutPoints(), _state.Cut.EraserWidth / 2),
            Tool.Knife when IsCutStraight => CutTool.Slice(CutPoints()),
            Tool.Knife => CutTool.SmoothSlice(_cutSamples, _state.Brush.Smoothing, PixelSize),
            _ => CutTool.Break((_startX, _startY), Math.Max(ScissorsReachPixels, _slopPixels) * PixelSize),
        };
        EndDrag();
        LastCut = _state.CutAsync(tool);
    }
}
