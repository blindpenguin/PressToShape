using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// The Width tool: a handle changes the width at its point, the point moves along its line, and a drag that starts on the line makes a new
// point. A rectangle or an ellipse is converted, and a shape without a stroke gets one, by the first change, so all of it is one step.
internal sealed partial class CanvasInteraction
{
    // The path as it was at the press, ready to be edited: converted and with a stroke.
    private PathShape? _widthPath;
    private WidthHit _widthHit;
    private WidthPointRef? _widthSelectionAtPress;
    private HistoryStepType _widthStep;

    /// <summary>Whether a width point or handle is being dragged.</summary>
    public bool IsWidthDragging => _drag == DragType.Width;

    private void PressWithWidthTool(double x, double y, bool shift, InputPointerType inputType)
    {
        var grab = inputType == InputPointerType.Touch ? WidthHandles.TouchGrabSize : WidthHandles.GrabSize;
        var hit = WidthHandles.Hit(EditablePathsOnScreen(), x, y, _state.ZoomPercent, grab, HandleLayout);
        if (hit.Type == WidthHitType.None && LeafAt(x, y) is { } leaf && !_state.SelectedShapeIds.Contains(leaf.Id))
        {
            if (shift)
            {
                _state.ToggleSelected(leaf.Id);
            }
            else
            {
                _state.SelectOnly(leaf.Id);
            }

            hit = WidthHandles.Hit(EditablePathsOnScreen(), x, y, _state.ZoomPercent, grab, HandleLayout);
        }

        if (hit.Type == WidthHitType.None)
        {
            if (LeafAt(x, y) is null)
            {
                _state.SelectedWidthPoint = null;
                if (!shift)
                {
                    _state.ClearSelection();
                }
            }

            return;
        }

        if (_state.Document.FindShape(hit.Ref.ShapeId)?.Shape is not { } shape || EditablePath.For(shape) is not { } path)
        {
            return;
        }

        _widthSelectionAtPress = _state.SelectedWidthPoint;
        _state.SelectedWidthPoint = hit.Type == WidthHitType.Line ? null : hit.Ref;
        _widthPath = _state.WithStroke(path);
        _widthHit = hit;
        _startDocument = _state.Document;
        BeginDrag(DragType.Width, x, y);
    }

    private void ShowWidthDrag(double x, double y)
    {
        if (_startDocument is not { } original || _widthPath is not { } path)
        {
            return;
        }

        var (_, sub, index) = _widthHit.Ref;
        var line = EditablePath.AsOnScreen(path).ToDocumentSubPaths()[sub];
        var width = WidthHandles.StrokeWidthOf(path);
        var result = path;
        int? selected = null;
        switch (_widthHit.Type)
        {
            case WidthHitType.Point:
                // The pointer may be a few pixels off the point: keep that distance so the point does not jump.
                var (center, _) = WidthHandles.At(line, line.Widths[index].Position);
                var (position, _) = WidthHandles.Nearest(line, x + center.X - _startX, y + center.Y - _startY);
                (result, var moved) = WidthEditing.Move(path, sub, index, position);
                selected = moved;
                _widthStep = HistoryStepType.MoveWidthPoint;
                break;
            case WidthHitType.Handle:
                var (_, across) = WidthHandles.At(line, line.Widths[index].Position);
                var outward = (((x - _startX) * across.X) + ((y - _startY) * across.Y)) * _widthHit.Side;
                result = WidthEditing.SetFactor(path, sub, index, line.Widths[index].Factor + (2 * outward / width));
                _widthStep = HistoryStepType.ChangeWidth;
                break;
            case WidthHitType.Line when line.Widths.Length < WidthPoint.MaxPerSubPath:
                (result, var added) = Created(path, line, x, y, width);
                selected = added;
                _widthStep = HistoryStepType.AddWidthPoint;
                break;
        }

        var document = ReferenceEquals(result, path) ? original : original.UpdateShapes(new Dictionary<Guid, Shape> { [result.Id] = result });
        if (!ReferenceEquals(document, _state.Document))
        {
            _state.Preview(document);
        }

        // Only now: whoever follows the selection reads the point from the document.
        if (selected is { } at)
        {
            _state.SelectedWidthPoint = _widthHit.Ref with { Index = at };
        }
    }

    // A new point at the place of the press. It starts with the width the line has there; moving away from the line makes it wider.
    private (PathShape Path, int Index) Created(PathShape path, DocumentSubPath line, double x, double y, double width)
    {
        var position = _widthHit.Position;
        var segments = PathShape.SegmentsOf(line);
        var lengths = new ArcLengths(segments);
        var factor = WidthProfile.Of(line.Widths, lengths, line.IsClosed).FactorAt(lengths.LengthAt(position));
        var (center, across) = WidthHandles.At(line, position);

        // The side of the line the press was on; a press on its middle takes the side the drag goes to.
        var pressed = ((_startX - center.X) * across.X) + ((_startY - center.Y) * across.Y);
        var drag = ((x - _startX) * across.X) + ((y - _startY) * across.Y);
        var side = Math.Abs(pressed) * _state.ZoomPercent / 100 >= 1 ? Math.Sign(pressed) : Math.Sign(drag);

        return WidthEditing.Add(path, _widthHit.Ref.SubPath, position, factor + (2 * drag * side / width));
    }
}
