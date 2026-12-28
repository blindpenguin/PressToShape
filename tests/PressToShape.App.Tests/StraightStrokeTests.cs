using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class StraightStrokeTests
{
    private readonly EditorState _state = new(Document.Create("Layer 1"));
    private readonly CanvasInteraction _interaction;

    public StraightStrokeTests()
    {
        _interaction = new CanvasInteraction(_state);
        _state.ActiveTool = Tool.Brush;
        _state.Brush.Smoothing = 0;
        _state.Brush.TaperEnds = false;
    }

    private PathShape Line => Assert.IsType<PathShape>(Assert.Single(_state.Document.Layers[^1].Shapes));

    private (double X, double Y)[] Ends()
    {
        var nodes = Line.ToDocumentSubPaths()[0].Nodes;
        return [(Math.Round(nodes[0].X, 1), Math.Round(nodes[0].Y, 1)), (Math.Round(nodes[^1].X, 1), Math.Round(nodes[^1].Y, 1))];
    }

    // Down and up again on the way, ending a little below the level of the start.
    private void Wave(bool shift)
    {
        _interaction.PointerPressed(100, 100, shift, pressure: 0.3);
        _interaction.PointerMoved(200, 180, shift, pressure: 0.9);
        _interaction.PointerMoved(300, 104, shift, pressure: 0.5);
    }

    [Fact]
    public void Brush_WithShift_DrawsALevelLineOfTheSetWidth()
    {
        Wave(shift: true);
        _interaction.PointerReleased(300, 104, shift: true);

        var ends = Ends();
        Assert.Equal((100, 100), ends[0]);
        Assert.Equal(100, ends[1].Y);
        Assert.Equal(2, Line.ToDocumentSubPaths()[0].Nodes.Count);
        Assert.Empty(Line.ToDocumentSubPaths()[0].Widths);
    }

    [Fact]
    public void Brush_ShiftReleasedBeforeThePenLifts_BringsTheFreehandLineBack()
    {
        Wave(shift: true);
        _interaction.ModifiersChanged(300, 104, shift: false, alt: false, suspendSnap: false, pressure: 0.5);
        _interaction.PointerReleased(300, 104);

        Assert.True(Line.Bounds.Height > 50);
    }

    [Fact]
    public void Brush_ShiftPressedDuringTheStroke_StraightensAllOfIt()
    {
        Wave(shift: false);
        _interaction.ModifiersChanged(300, 104, shift: true, alt: false, suspendSnap: false, pressure: 0.5);
        _interaction.PointerReleased(300, 104, shift: true);

        Assert.True(Line.Bounds.Height < 1);
    }

    [Fact]
    public void Brush_StraightFromTheEndOfALine_CarriesItOn()
    {
        Wave(shift: true);
        _interaction.PointerReleased(300, 104, shift: true);
        var id = Line.Id;

        _interaction.PointerPressed(300, 100, shift: true);
        _interaction.PointerMoved(400, 101, shift: true);
        _interaction.PointerReleased(400, 101, shift: true);

        Assert.Equal(id, Line.Id);
        Assert.Equal((400, 100), Ends()[1]);
    }

    [Theory]
    [InlineData(nameof(Tool.Eraser))]
    [InlineData(nameof(Tool.Knife))]
    public void Cut_WithShift_ShowsAStraightTrail(string tool)
    {
        _state.ActiveTool = Enum.Parse<Tool>(tool);

        Wave(shift: true);

        Assert.Equal([(100, 100), (300.04, 100)], _state.CutTrail!.Points.Select(point => (Math.Round(point.X, 2), Math.Round(point.Y, 2))));
        _interaction.ModifiersChanged(300, 104, shift: false, alt: false, suspendSnap: false, pressure: null);
        Assert.Equal(3, _state.CutTrail.Points.Count);
    }
}
