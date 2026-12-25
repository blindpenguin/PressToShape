using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class MirrorCenteredTests
{
    [Fact]
    public async Task MakeCenteredAsync_Selection_PutsTheAxisInTheMiddleOfTheArtboard()
    {
        var eye = new EllipseShape { X = 100, Y = 50, Width = 40, Height = 20 };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [eye]));
        var editor = new MirrorEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        state.SetSelection([eye.Id]);

        await editor.MakeCenteredAsync();

        var mirror = Assert.IsType<GroupShape>(Assert.Single(state.Document.Layers[0].Shapes));
        Assert.Equal(state.ArtboardWidth / 2, mirror.Mirror!.X);
        Assert.Equal(state.ArtboardWidth - 100, mirror.RotatedBounds.X + mirror.RotatedBounds.Width, 6);
    }
}
