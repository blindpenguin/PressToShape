using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchSettingsTests
{
    [Fact]
    public void SketchPreferences_AreKept()
    {
        var store = new MemorySettingsStore();
        var preferences = new SketchPreferences(store) { Color = new Color(1, 2, 3, 200), PencilSize = 7, EraserSize = 80 };

        var loaded = new SketchPreferences(store);

        Assert.Equal(preferences.Color, loaded.Color);
        Assert.Equal((7, 80), (loaded.PencilSize, loaded.EraserSize));
    }

    [Fact]
    public void SketchPreferences_WithoutStoredValues_AreGraphiteWithTheDefaultSizes()
    {
        var preferences = new SketchPreferences(new MemorySettingsStore());

        Assert.Equal(SketchPreferences.DefaultColor, preferences.Color);
        Assert.Equal((4, 30), (preferences.PencilSize, preferences.EraserSize));
    }

    [Fact]
    public void SketchSize_OfPencilAndEraser_AreSeparate()
    {
        var shell = new TestShell(FakeLocalizer.Create());
        new LayerEditor(shell.State, shell.LocalizerForTests).AddSketch();
        var properties = shell.Inspector.Properties;

        properties.SketchSize.Text = "9";
        properties.SketchSize.Commit();
        shell.State.ActiveTool = Tool.SketchEraser;

        Assert.Equal(30, properties.SketchSize.Value);
        Assert.False(properties.ShowSketchColor);
        Assert.Equal(9, shell.State.Sketch.PencilSize);
    }

    [Fact]
    public void SketchColor_ChosenForSketching_LeavesTheShapeColors()
    {
        var shell = new TestShell(FakeLocalizer.Create());
        new LayerEditor(shell.State, shell.LocalizerForTests).AddSketch();
        var before = shell.State.DefaultAppearance;
        var document = shell.State.Document;

        shell.Inspector.Properties.SketchColor.SetColor(Color.FromRgb(200, 0, 0));

        Assert.Equal(Color.FromRgb(200, 0, 0), shell.State.Sketch.Color);
        Assert.Equal(before, shell.State.DefaultAppearance);
        Assert.Same(document, shell.State.Document);
    }
}
