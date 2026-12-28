using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>
/// One stroke of the pencil or the eraser on the active sketch layer. While it is drawn the canvas shows <see cref="EditorState.SketchPreview"/>
/// and the document stays as it is; <see cref="Finish"/> records the stroke as one step.
/// </summary>
[SuppressMessage("Design", "CA1001", Justification = "Finish and Abandon dispose the fields, and every drag ends with one of them.")]
internal sealed class SketchInteraction
{
    private readonly EditorState _state;
    private SketchSession? _session;
    private SketchStroke? _stroke;
    private Guid _layerId;
    private HistoryStepType _step;
    private readonly List<BrushSample> _samples = [];
    private bool _erase;
    private bool _straight;

    public SketchInteraction(EditorState state)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
    }

    /// <summary>Whether the active layer is a sketch layer that can be painted on: shown and not locked.</summary>
    public bool CanPaint => Active() is not null;

    /// <summary>Starts a stroke here. Returns false, and does nothing, unless <see cref="CanPaint"/>.</summary>
    public bool TryBegin(double x, double y, double? pressure, bool erase = false, bool straight = false)
    {
        Abandon();
        if (Active() is not { } active)
        {
            return false;
        }

        _layerId = active.Id;
        _erase = erase || _state.ActiveTool == Tool.SketchEraser;
        _step = _erase ? HistoryStepType.EraseSketch : HistoryStepType.DrawSketch;
        _straight = straight;
        _samples.Clear();
        _samples.Add(new BrushSample(x, y, pressure));
        Paint(active.Sketch!.Raster);
        return true;
    }

    /// <summary>The pointer moved through these positions, in document units. With <paramref name="straight"/> the line is straight.</summary>
    public void MoveTo(IReadOnlyList<BrushSample> samples, bool straight = false)
    {
        if (_stroke is null || _state.SketchPreview is not { } preview)
        {
            return;
        }

        _samples.AddRange(samples);
        if (straight || _straight)
        {
            _straight = straight;
            Repaint();
            return;
        }

        foreach (var sample in samples)
        {
            _stroke.MoveTo(sample.X, sample.Y, sample.Pressure);
        }

        Show(preview.Raster);
    }

    /// <summary>Turns the line straight, or back into the freehand one, while the pointer rests.</summary>
    public void SetStraight(bool straight)
    {
        if (_stroke is not null && _straight != straight)
        {
            _straight = straight;
            Repaint();
        }
    }

    /// <summary>Ends the line and records it, if it changed anything.</summary>
    public void Finish()
    {
        if (_stroke is null || _session is null)
        {
            return;
        }

        _stroke.End();
        var raster = _session.Commit();
        var (layerId, step) = (_layerId, _step);
        Abandon();

        Record(layerId, raster, step);
    }

    /// <summary>
    /// Fills the area at this position with the sketch color, as one step. Without enough memory the drawing stays as it is and the state
    /// reports it.
    /// </summary>
    public void Fill(double x, double y)
    {
        if (Active() is not { Sketch: { } sketch } active)
        {
            return;
        }

        try
        {
            using var session = new SketchSession(sketch.Raster, _state.Document.ArtboardWidth, _state.Document.ArtboardHeight);
            if (FloodFill.Fill(session, x, y, _state.Sketch.Color))
            {
                Record(active.Id, session.Commit(), HistoryStepType.FillSketch);
            }
        }
        catch (OutOfMemoryException)
        {
            // Nothing was recorded, and what the fill held is free again.
            _state.ReportFillFailed();
        }
    }

    /// <summary>Lets the pixels inside the outline float, to move, resize, turn or delete them.</summary>
    public void Cut(IReadOnlyList<(double X, double Y)> outline)
    {
        if (Active() is not { Sketch: { } sketch } active)
        {
            return;
        }

        using var session = new SketchSession(sketch.Raster, _state.Document.ArtboardWidth, _state.Document.ArtboardHeight);
        if (SketchSelection.Cut(session, outline) is { } floating)
        {
            _state.BeginPlacement(new Placement(active.Id, sketch.Raster, session.Commit(), floating, floating, HistoryStepType.MoveSketchSelection));
        }
    }

    private void Repaint()
    {
        if (Active() is { Sketch: { } sketch } active && active.Id == _layerId)
        {
            Paint(sketch.Raster);
        }
    }

    // Paints the whole line on the layer's picture as it was before the stroke.
    private void Paint(SketchRaster raster)
    {
        _stroke?.Dispose();
        _session?.Dispose();
        _session = new SketchSession(raster, _state.Document.ArtboardWidth, _state.Document.ArtboardHeight);
        _stroke = _erase
            ? new EraserBrush(_session, _state.Sketch.EraserSize / raster.UnitsPerPixel)
            : new PencilBrush(_session, _state.Sketch.Color, _state.Sketch.PencilSize / raster.UnitsPerPixel);

        var first = _samples[0];
        if (_straight)
        {
            // One even line with the pressure of the pen as it is now.
            var last = _samples[^1];
            var end = StraightLine.End((first.X, first.Y), (last.X, last.Y));
            _stroke.Begin(first.X, first.Y, last.Pressure);
            _stroke.MoveTo(end.X, end.Y, last.Pressure);
            _stroke.End();
        }
        else
        {
            _stroke.Begin(first.X, first.Y, first.Pressure);
            foreach (var sample in _samples.Skip(1))
            {
                _stroke.MoveTo(sample.X, sample.Y, sample.Pressure);
            }
        }

        Show(raster);
    }

    /// <summary>Drops a stroke in progress without a trace. Does nothing without one.</summary>
    public void Abandon()
    {
        _stroke?.Dispose();
        _session?.Dispose();
        (_stroke, _session) = (null, null);
        _state.SketchPreview = null;
    }

    private Layer? Active() =>
        _state.Document.Layers.FirstOrDefault(layer => layer.Id == _state.ActiveLayerId) is { Sketch: not null, IsVisible: true, IsLocked: false } layer
            ? layer
            : null;

    private void Record(Guid layerId, SketchRaster raster, HistoryStepType step)
    {
        if (_state.Document.Layers.FirstOrDefault(layer => layer.Id == layerId)?.Sketch is { } sketch && !ReferenceEquals(sketch.Raster, raster))
        {
            _state.Edit(step, document => document.UpdateLayer(layerId, layer => layer with { Sketch = sketch with { Raster = raster } }));
        }
    }

    // Only the tiles painted since the last time are copied, so the cost of a movement does not grow with the line.
    private void Show(SketchRaster before)
    {
        var changes = _session!.TakeTouched().Select(position => new KeyValuePair<TilePosition, SketchTile?>(position, _session.Tile(position))).ToList();
        _state.SketchPreview = new SketchPreview(_layerId, changes.Count == 0 ? before : before.With(changes));
    }
}
