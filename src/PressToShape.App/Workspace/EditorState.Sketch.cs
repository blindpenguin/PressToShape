using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PressToShape.App.Workspace;

// What changes while a sketch layer is active: it has its own tools, and no shape can be selected or added.
internal sealed partial class EditorState
{
    // The tool to return to on each type of layer.
    private Tool _shapeTool = Tool.Select;
    private Tool _sketchTool = Tool.Pencil;
    private bool _isSketchToolSet;

    /// <summary>The color and sizes of the sketch tools. Not the fill or stroke of shapes.</summary>
    public SketchPreferences Sketch { get; }

    /// <summary>The settings of the eraser and the knife.</summary>
    public CutPreferences Cut { get; }

    /// <summary>The pixels of a sketch layer while a stroke is drawn on it, or null.</summary>
    [ObservableProperty] public partial SketchPreview? SketchPreview { get; set; }

    /// <summary>Whether the active layer is a sketch layer, which holds pixels and no shapes.</summary>
    public bool IsSketchLayerActive => Document.Layers.FirstOrDefault(layer => layer.Id == ActiveLayerId)?.Sketch is not null;

    /// <summary>A command wanted to put shapes on a sketch layer and did nothing. The layout says why.</summary>
    public event EventHandler? ShapesRefused;

    /// <summary>A picture file is wanted as the reference of the active sketch layer. The shell picks and reads it.</summary>
    public event EventHandler? ReferenceRequested;

    public void RequestReference() => ReferenceRequested?.Invoke(this, EventArgs.Empty);

    /// <summary>Raises <see cref="ShapesRefused"/>.</summary>
    public void RefuseShapes() => ShapesRefused?.Invoke(this, EventArgs.Empty);

    /// <summary>A fill needed more memory than there is and did nothing. The layout says so.</summary>
    public event EventHandler? FillFailed;

    /// <summary>Raises <see cref="FillFailed"/>.</summary>
    public void ReportFillFailed() => FillFailed?.Invoke(this, EventArgs.Empty);

    partial void OnActiveLayerIdChanged(Guid value)
    {
        if (Placement is { } placement && placement.LayerId != value)
        {
            ConfirmPlacement();
        }

        FitToolToLayer();
    }

    private void FitToolToLayer()
    {
        // While the document changes, the active layer can be gone for a moment. The next one decides then.
        if (Document.Layers.All(layer => layer.Id != ActiveLayerId) || IsSketchLayerActive == _isSketchToolSet)
        {
            return;
        }

        _isSketchToolSet = !_isSketchToolSet;
        OnPropertyChanged(nameof(IsSketchLayerActive));
        if (_isSketchToolSet)
        {
            _shapeTool = ActiveTool;
            ClearSelection();
            EnteredGroupId = null;
            ActiveTool = _sketchTool;
        }
        else
        {
            _sketchTool = ActiveTool;
            ActiveTool = _shapeTool;
        }
    }
}
