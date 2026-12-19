using System;
using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorColorsViewModelTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Blue = Color.FromRgb(0, 0, 255);

    private sealed record Fixture(EditorState State, GeneratorColorsViewModel Colors, Guid Id)
    {
        public Color[] List => [.. ((GroupShape)State.Document.FindShape(Id)!.Shape).Generator!.Colors];
    }

    private static Fixture Create(params Color[] colors)
    {
        var generator = new GroupShape
        {
            Children = [new RectangleShape { Width = 10, Height = 10 }],
            Generator = new GeneratorSettings { Colors = [.. colors] },
        };
        var document = Document.Create("x").AddSwatch(Blue);
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        var editor = new GeneratorEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        var viewModel = new GeneratorColorsViewModel(state, editor, FakeLocalizer.Create());
        state.SetSelection([generator.Id]);
        return new Fixture(state, viewModel, generator.Id);
    }

    [Fact]
    public void AddMoveAndRemove_ChangeTheList()
    {
        var f = Create(Red);

        f.Colors.CopyPaletteCommand.Execute(null);
        Assert.Equal([Red, Blue], f.List);

        f.Colors.Items[1].MoveUp.Execute(null);
        Assert.Equal([Blue, Red], f.List);

        f.Colors.Items[0].Remove.Execute(null);
        Assert.Equal([Red], f.List);
        Assert.Single(f.Colors.Items);
    }

    [Fact]
    public void Picker_PreviewsAndRecordsOneStep()
    {
        var f = Create(Red);
        var field = f.Colors.Items[0].Color;

        field.BeginEdit();
        field.Update(Color.FromRgb(1, 2, 3));
        field.Update(Blue);
        field.EndEdit();

        Assert.Equal([Blue], f.List);
        Assert.Same(field, f.Colors.Items[0].Color);
        f.State.Undo();
        Assert.Equal([Red], f.List);
    }

    [Fact]
    public void TargetAndMode_Chosen_ChangeTheSettings()
    {
        var f = Create();

        f.Colors.Target = f.Colors.Targets.Single(item => item.Value.Equals(ColorTargetType.Both));
        f.Colors.Mode = f.Colors.Modes.Single(item => item.Value.Equals(ColorModeType.Gradient));

        var settings = ((GroupShape)f.State.Document.FindShape(f.Id)!.Shape).Generator!;
        Assert.Equal(ColorTargetType.Both, settings.ColorTarget);
        Assert.Equal(ColorModeType.Gradient, settings.ColorMode);
    }

    [Fact]
    public void Add_FullList_Disabled()
    {
        var f = Create([.. Enumerable.Repeat(Red, GeneratorSettings.MaxColors)]);

        Assert.False(f.Colors.AddCommand.CanExecute(null));
        Assert.False(f.Colors.CopyPaletteCommand.CanExecute(null));
    }
}
