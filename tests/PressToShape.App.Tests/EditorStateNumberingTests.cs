using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class EditorStateNumberingTests
{
    private static int[] Numbers(EditorState state) => [.. state.Document.Layers[0].Shapes.Select(shape => shape.Number)];

    private static Document Add(Document document, Shape shape) =>
        document.UpdateLayer(document.Layers[0].Id, layer => layer with { Shapes = layer.Shapes.Add(shape) });

    [Fact]
    public void Edit_NewShapes_AreNumberedAndKeptByUndoAndRedo()
    {
        var state = new EditorState();

        state.Edit(HistoryStepType.DrawRectangle, document => Add(document, new RectangleShape()));
        state.Edit(HistoryStepType.DrawRectangle, document => Add(document, new RectangleShape()));
        state.Undo();
        state.Redo();

        Assert.Equal([1, 2], Numbers(state));
    }

    [Fact]
    public void Commit_PreviewedShape_IsNumberedThen()
    {
        var state = new EditorState();

        state.Preview(Add(state.Document, new RectangleShape()));
        var duringDrag = Numbers(state);
        state.Commit(HistoryStepType.DrawRectangle);

        Assert.Equal([0], duringDrag);
        Assert.Equal([1], Numbers(state));
    }

    [Fact]
    public void ReplaceDocument_UnnumberedShapes_AreNumbered()
    {
        var state = new EditorState();

        state.ReplaceDocument(Add(Add(Document.Create("Layer 1"), new EllipseShape()), new EllipseShape()));

        Assert.Equal([1, 2], Numbers(state));
        Assert.False(state.CanUndo);
    }
}
