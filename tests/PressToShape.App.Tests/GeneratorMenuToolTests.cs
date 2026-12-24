using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorMenuToolTests
{
    private sealed class NoShutdown : Services.IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    // Right after drawing, the shape is selected while the drawing tool is still chosen.
    [Theory]
    [InlineData(nameof(Tool.Rectangle))]
    [InlineData(nameof(Tool.Pen))]
    public void MakeGenerator_WithADrawingTool_SwitchesToSelect(string tool)
    {
        var shell = new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var state = shell.State;
        state.ActiveTool = System.Enum.Parse<Tool>(tool);
        var shape = new RectangleShape { Width = 10, Height = 10 };
        state.Preview(state.Document.AddShapes(state.ActiveLayerId, [shape]));
        state.SetSelection([shape.Id]);

        shell.MakeGeneratorCommand.Execute(null);

        Assert.Equal(Tool.Select, state.ActiveTool);
        Assert.IsType<GroupShape>(Assert.Single(state.Document.Layers[0].Shapes));
        Assert.Single(state.SelectedShapeIds);
    }
}
