using System;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// The drag of a layout handle of the one selected generator (Select tool). Every move is computed from the settings at the press, and the
// release records one history step.
internal sealed partial class CanvasInteraction
{
    private Guid _generatorId;
    private GeneratorSettings? _generatorStart;
    private GeneratorHandleType _generatorHandle;
    private (double X, double Y) _generatorGrabOffset;

    /// <summary>Whether a layout handle of a generator is being dragged.</summary>
    public bool IsGeneratorDragging => _drag == DragType.Generator;

    // Starts the drag if the press hits a layout handle. They are tested before the resize handles and the shapes. Returns false when
    // nothing was hit, and the caller goes on with its own press.
    private bool TryBeginGeneratorDrag(double x, double y, InputPointerType inputType)
    {
        if (SelectionQueries.SelectedSelectable(_state.Document, _state.SelectedShapeIds) is not [GroupShape { Generator: { } settings } generator])
        {
            return false;
        }

        var grab = inputType == InputPointerType.Touch ? RadiusHandles.TouchGrabSize : RadiusHandles.GrabSize;
        if (GeneratorHandles.Hit(settings, x, y, _state.ZoomPercent, grab) is not { } handle)
        {
            return false;
        }

        _startDocument = _state.Document;
        _generatorId = generator.Id;
        _generatorStart = settings;
        _generatorHandle = handle;

        // The pointer may be a few pixels off the handle's center: keep that distance so the value does not jump.
        _generatorGrabOffset = GeneratorHandles.GrabOffset(settings, handle, x, y, _state.ZoomPercent);
        BeginDrag(DragType.Generator, x, y);
        return true;
    }

    private void ShowGeneratorDrag(double x, double y)
    {
        if (_startDocument is null || _generatorStart is null)
        {
            return;
        }

        // A press without a move leaves the document as it was, without rounding noise.
        if (x == _startX && y == _startY)
        {
            _state.Preview(_startDocument);
            return;
        }

        var settings = GeneratorHandles.Drag(_generatorStart, _generatorHandle, x, y, _generatorGrabOffset, _state.ZoomPercent);
        if (GeneratorOperations.SetSettings(_startDocument, _generatorId, settings) is { Succeeded: true, Document: { } document })
        {
            _state.Preview(document);
        }
    }
}
