using System;
using PressToShape.App.Workspace;
using System.Collections.Generic;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class BrushTargetTests
{
    private static PathShape Line(double y) => PathShape.Create([new DocumentNode(0, y), new DocumentNode(100, y)]);

    private static (EditorState State, Guid Line, Guid Other) Create()
    {
        var (line, other) = (Line(10), Line(50));
        var document = Document.Create("L");
        var layer = document.Layers[0].Id;
        var state = new EditorState(document.AddShape(layer, line).AddShape(layer, other)) { ActiveTool = Tool.Brush };
        state.BrushTargetId = line.Id;
        return (state, line.Id, other.Id);
    }

    [Fact]
    public void Target_WithNothingSelected_IsTheLineOfTheLastStroke()
    {
        var (state, line, _) = Create();

        Assert.Equal(line, state.BrushTarget?.Id);
    }

    [Fact]
    public void Target_WithASelectedLine_IsThatLine_AndTheLastOneIsForgotten()
    {
        var (state, _, other) = Create();

        state.SelectOnly(other);

        Assert.Equal(other, state.BrushTarget?.Id);
        Assert.Null(state.BrushTargetId);
    }

    [Fact]
    public void Target_SwitchedOff_IsNone()
    {
        var (state, _, _) = Create();

        state.Brush.ExtendStrokes = false;

        Assert.Null(state.BrushTarget);
    }

    [Theory]
    [InlineData(nameof(Tool.Hand))]
    [InlineData(nameof(Tool.Zoom))]
    [InlineData(nameof(Tool.Select))]
    public void Target_AfterChoosingAToolAndBack_IsKept(string tool)
    {
        var (state, line, _) = Create();

        state.ActiveTool = Enum.Parse<Tool>(tool);
        state.ActiveTool = Tool.Brush;

        Assert.Equal(line, state.BrushTarget?.Id);
    }

    [Fact]
    public void Target_DeletedOrDocumentReplaced_IsForgotten()
    {
        var (state, line, _) = Create();
        state.Edit(HistoryStepType.DrawBrush, document => document.RemoveShapes(new HashSet<Guid> { line }));
        var afterDelete = state.BrushTargetId;
        var (second, _, _) = Create();
        second.ReplaceDocument(second.Document);

        Assert.Null(afterDelete);
        Assert.Null(second.BrushTargetId);
    }

    [Fact]
    public void Target_Locked_IsNone()
    {
        var (state, line, _) = Create();

        state.UpdateLayer(state.ActiveLayerId, layer => layer with { IsLocked = true }, HistoryStepType.LockLayer);

        Assert.Null(state.BrushTarget);
    }
}
