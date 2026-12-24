using System;
using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorPanelViewModelTests
{
    private sealed record Fixture(EditorState State, GeneratorPanelViewModel Panel, Guid Id)
    {
        public GeneratorSettings Settings => ((GroupShape)State.Document.FindShape(Id)!.Shape).Generator!;
    }

    private static Fixture Create()
    {
        var generator = new GroupShape { Children = [new RectangleShape { Width = 10, Height = 10 }], Generator = new GeneratorSettings() };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        var editor = new GeneratorEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        var panel = new GeneratorPanelViewModel(state, editor, FakeLocalizer.Create());
        state.SetSelection([generator.Id]);
        return new Fixture(state, panel, generator.Id);
    }

    private static void Type(NumberFieldViewModel field, string text)
    {
        field.Text = text;
        field.Commit();
    }

    [Fact]
    public void Panel_ShowsTheSettingsOfTheSelectedGenerator()
    {
        var f = Create();

        Assert.True(f.Panel.IsShown);
        Assert.True(f.Panel.IsGrid);
        Assert.Equal("3", f.Panel.Columns.Text);

        f.State.SetSelection([]);
        Assert.False(f.Panel.IsShown);
    }

    [Fact]
    public void Number_Typed_IsOneStep()
    {
        var f = Create();

        Type(f.Panel.Columns, "5");

        Assert.Equal(5, f.Settings.Columns);
        f.State.Undo();
        Assert.Equal(3, f.Settings.Columns);
        Assert.False(f.State.CanUndo);
    }

    [Fact]
    public void Count_TooLarge_IsLimitedAndTold()
    {
        var f = Create();

        Type(f.Panel.Columns, "5000");

        Assert.Equal(GeneratorSettings.MaxCopies, f.Settings.Columns);
        Assert.True(f.Panel.IsLimited);
    }

    [Fact]
    public void Layout_Chosen_ChangesAndKeepsTheOtherSettings()
    {
        var f = Create();
        Type(f.Panel.Columns, "5");

        f.Panel.Layout = f.Panel.Layouts.Single(item => item.Value.Equals(GeneratorLayoutType.Scatter));

        Assert.True(f.Panel.IsScatter);
        Assert.False(f.Panel.ShowJitter);
        Assert.Equal(5, f.Settings.Columns);
    }

    [Fact]
    public void Variation_Typed_ChangesOnlyThatValue()
    {
        var f = Create();
        var size = f.Panel.Variations[0];

        Type(size.End, "50");

        Assert.Equal(new Variation(100, 50), f.Settings.Size);
        Assert.Equal("Size: last copy", size.EndName);
    }

    [Fact]
    public void Shuffle_NewSeed()
    {
        var f = Create();
        var seed = f.Settings.Seed;

        f.Panel.ShuffleCommand.Execute(null);

        Assert.NotEqual(seed, f.Settings.Seed);
    }
}
