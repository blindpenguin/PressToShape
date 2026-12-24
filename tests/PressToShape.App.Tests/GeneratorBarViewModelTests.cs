using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorBarViewModelTests
{
    private static (EditorShellViewModelFixture Fixture, GeneratorBarViewModel Bar) Create()
    {
        var fixture = new EditorShellViewModelFixture();
        return (fixture, fixture.Canvas.Bar!);
    }

    private sealed class EditorShellViewModelFixture
    {
        public EditorShellViewModelFixture()
        {
            var generator = new GroupShape
            {
                Children = [new RectangleShape { X = -20, Y = -20, Width = 40, Height = 40 }],
                Generator = new GeneratorSettings { OriginX = 600, OriginY = 400 },
            };
            var document = Document.Create("x");
            State = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
            State.SetSelection([generator.Id]);
            Store = new MemorySettingsStore();
            Preferences = new GeneratorBarPreferences(Store);
            var editor = new GeneratorEditor(State, new FakeMessageDialogs(), FakeLocalizer.Create());
            Canvas = new CanvasAreaViewModel(State, generators: editor, bar: Preferences) { ViewportWidth = 1000, ViewportHeight = 800 };
            Canvas.Bar!.Refresh();
        }

        public EditorState State { get; }

        public MemorySettingsStore Store { get; }

        public GeneratorBarPreferences Preferences { get; }

        public CanvasAreaViewModel Canvas { get; }

        public GeneratorSettings Settings => ((GroupShape)State.Document.Layers[0].Shapes[0]).Generator!;
    }

    private static void Click(GeneratorBarViewModel bar, string name) => bar.Items.Single(i => i.NameId == name).Command.Execute(null);

    private static bool IsActive(GeneratorBarViewModel bar, string name) => ((GeneratorBarChoiceViewModel)bar.Items.Single(i => i.NameId == name)).IsActive;

    [Fact]
    public void Layout_Click_IsOneStepAndTheActiveOneRecordsNothing()
    {
        var (fixture, bar) = Create();
        Assert.True(bar.IsVisible);
        Assert.True(IsActive(bar, "Grid"));

        Click(bar, "Grid");
        Assert.False(fixture.State.CanUndo);
        Click(bar, "Circle");

        Assert.Equal(GeneratorLayoutType.Circle, fixture.Settings.Layout);
        Assert.True(IsActive(bar, "Circle"));
        fixture.State.Undo();
        Assert.False(fixture.State.CanUndo);
    }

    [Fact]
    public void Looks_StackToggleOffAndReset()
    {
        var (fixture, bar) = Create();

        Click(bar, "Fade out");
        Click(bar, "Shrink");
        Assert.True(IsActive(bar, "Fade out") && IsActive(bar, "Shrink"));
        Click(bar, "Fade out");
        Assert.False(IsActive(bar, "Fade out"));
        Assert.Equal(30, fixture.Settings.Size.End);
        Click(bar, "Reset looks");
        Assert.Equal(100, fixture.Settings.Size.End);
    }

    [Fact]
    public void Colors_UsePaletteAndClearAreOnlyEnabledWhenTheyDoSomething()
    {
        var (fixture, bar) = Create();
        Assert.False(bar.Items.Single(i => i.NameId == "Use palette").IsEnabled);
        Assert.False(bar.Items.Single(i => i.NameId == "Clear colors").IsEnabled);

        fixture.State.Preview(fixture.State.Document with { Palette = [Color.FromRgb(1, 2, 3)] });
        Click(bar, "Use palette");
        Assert.Equal(Color.FromRgb(1, 2, 3), Assert.Single(fixture.Settings.Colors));
        Click(bar, "Clear colors");
        Assert.Empty(fixture.Settings.Colors);
    }

    [Fact]
    public void IsVisible_HiddenWhileDraggingEditingACopyOtherToolOrSwitchedOff()
    {
        var (fixture, bar) = Create();

        fixture.State.IsDragInProgress = true;
        Assert.False(bar.IsVisible);
        fixture.State.IsDragInProgress = false;
        Assert.True(bar.IsVisible);
        fixture.State.EditedCopy = CopyEndType.First;
        Assert.False(bar.IsVisible);
        fixture.State.EditedCopy = CopyEndType.None;
        fixture.State.ActiveTool = Tool.Rectangle;
        Assert.False(bar.IsVisible);
        fixture.State.ActiveTool = Tool.Select;
        fixture.Preferences.ShowBar = false;
        Assert.False(bar.IsVisible);
        Assert.False(new GeneratorBarPreferences(fixture.Store).ShowBar);
    }
}
