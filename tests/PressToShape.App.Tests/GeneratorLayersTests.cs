using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorLayersTests
{
    [Fact]
    public void Row_Generator_HasItsOwnNameAndCannotBeUngrouped()
    {
        var generator = new GroupShape { Children = [new RectangleShape { Width = 10, Height = 10 }], Generator = new GeneratorSettings() };
        var document = Document.Create("Layer");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        var editor = new ObjectEditor(state);
        var list = new LayersViewModel(state, editor, FakeLocalizer.Create());
        state.SetSelection([generator.Id]);

        var row = list.Rows.Single(r => r.Id == generator.Id);

        Assert.Equal("Generator 1", row.Name);
        Assert.True(row.IsGenerator);
        Assert.True(row.HasChildren);
        Assert.False(editor.CanUngroup);
    }
}
