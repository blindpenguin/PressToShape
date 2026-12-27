using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchLayerTests
{
    private readonly EditorState _state = new(Document.Create("Layer 1"));
    private readonly LayerEditor _layers;
    private int _refused;

    public SketchLayerTests()
    {
        _layers = new LayerEditor(_state, FakeLocalizer.Create());
        _state.ShapesRefused += (_, _) => _refused++;
    }

    private Layer Active => _state.Document.Layers.Single(layer => layer.Id == _state.ActiveLayerId);

    private void DrawRectangle() =>
        _state.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(_state.ActiveLayerId, new RectangleShape { Width = 10, Height = 10 }));

    [Fact]
    public void AddSketch_PutsAnActiveSketchLayerAtTheBottom_AsOneStep()
    {
        _layers.AddSketch();

        Assert.Equal(["Sketch 1", "Layer 1"], _state.Document.Layers.Select(layer => layer.Name));
        Assert.NotNull(Active.Sketch);
        Assert.Equal("Sketch 1", Active.Name);
        Assert.Equal([HistoryStepType.AddLayer], _state.History.Steps);
    }

    [Fact]
    public void CanDraw_SketchLayerActive_IsFalse()
    {
        _layers.AddSketch();

        Assert.False(_state.CanDraw);
    }

    [Fact]
    public void Paste_OnASketchLayer_ChangesNothingAndSaysWhy()
    {
        DrawRectangle();
        var editor = new SelectionEditor(_state);
        editor.SelectAll();
        editor.Copy();
        _layers.AddSketch();
        var before = _state.Document;

        editor.Paste(inPlace: false);

        Assert.Same(before, _state.Document);
        Assert.Equal(1, _refused);
    }

    [Fact]
    public void MoveSelection_ToASketchLayer_ChangesNothingAndSaysWhy()
    {
        _layers.AddSketch();
        _state.ActiveLayerId = _state.Document.Layers[1].Id;
        DrawRectangle();
        new SelectionEditor(_state).SelectAll();
        var before = _state.Document;

        Assert.False(_layers.CanMoveSelectionDown);
        _layers.MoveSelectionToLayer(_state.Document.Layers[0].Id);

        Assert.Same(before, _state.Document);
        Assert.Equal(1, _refused);
    }

    [Fact]
    public void LayerRow_OfASketchLayer_IsMarked()
    {
        var rows = new LayersViewModel(_state, new ObjectEditor(_state), FakeLocalizer.Create());

        rows.AddSketchLayerCommand.Execute(null);

        var row = rows.Rows.Single(row => row.IsSketch);
        Assert.False(row.IsShapeLayer);
    }

    // A refused import never reads a picture.
}
