using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GradientToolTests
{
    [Fact]
    public void Overlay_WithTheGradientTool_HasOutlinesButNoSelectionHandles()
    {
        var rectangle = new RectangleShape { Width = 100, Height = 100 };
        var document = Document.Create("L");
        document = document.AddShapes(document.Layers[0].Id, [rectangle]);

        var overlay = SelectionOverlay.Build(document, [rectangle.Id], Tool.Gradient, 100, 0, 0);

        Assert.Single(overlay.Outlines);
        Assert.Empty(overlay.Handles);
        Assert.Empty(overlay.RadiusHandles);
        Assert.Null(overlay.Box);
    }
}
