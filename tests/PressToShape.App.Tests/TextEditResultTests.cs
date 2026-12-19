using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public class TextEditResultTests
{
    private static TextShape Text(string content) => new() { X = 10, Y = 10, Width = 60, Height = 12, Text = content, FontSize = 10 };

    private static EditorState State(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return new EditorState(document.AddShapes(document.Layers[0].Id, shapes));
    }

    private static TextShape[] Texts(Document document) => [.. document.Layers.SelectMany(l => l.Shapes).OfType<TextShape>()];

    [Fact]
    public void Snapshot_DuringDrag_LeavesThePreviewOut()
    {
        var state = State();
        var recorded = state.Document;
        state.Preview(recorded.WithArtboardSize(10, 10));

        Assert.Same(recorded, TextEditResult.Snapshot(state, null));
    }

    [Fact]
    public void Snapshot_NewTextTyped_ContainsItWithoutAStep()
    {
        var state = State();
        state.TextEdit = new TextEditSession(Text(string.Empty), isNew: true);
        state.TextEdit.SetContent("Hi");

        var snapshot = TextEditResult.Snapshot(state, new FakeTextMeasurer());

        Assert.Equal("Hi", Assert.Single(Texts(snapshot)).Text);
        Assert.Empty(Texts(state.Document));
        Assert.False(state.CanUndo);
        Assert.NotNull(state.TextEdit);
    }

    [Fact]
    public void Snapshot_ExistingTextChanged_HasTheNewContent()
    {
        var text = Text("Old");
        var state = State(text);
        state.TextEdit = new TextEditSession(text, isNew: false);
        state.TextEdit.SetContent("New");

        Assert.Equal("New", Assert.Single(Texts(TextEditResult.Snapshot(state, null))).Text);
    }

    [Fact]
    public void Snapshot_ExistingTextEmptied_RemovesIt()
    {
        var text = Text("Old");
        var state = State(text);
        state.TextEdit = new TextEditSession(text, isNew: false);
        state.TextEdit.SetContent(string.Empty);

        Assert.Empty(Texts(TextEditResult.Snapshot(state, null)));
    }

    [Fact]
    public void Snapshot_UnchangedText_IsTheRecordedDocument()
    {
        var text = Text("Old");
        var state = State(text);
        state.TextEdit = new TextEditSession(text, isNew: false);

        Assert.Same(state.History.Current, TextEditResult.Snapshot(state, null));
    }
}
