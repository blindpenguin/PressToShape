using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CountStepperTests
{
    // Without a viewport the artboard origin is at 0, so screen and document positions are the same.
    private static (CanvasAreaViewModel Canvas, EditorState State) Create(GeneratorSettings? settings = null)
    {
        var generator = new GroupShape { Children = [new RectangleShape { X = -5, Y = -5, Width = 10, Height = 10 }], Generator = settings ?? new GeneratorSettings() };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        var canvas = new CanvasAreaViewModel(state);
        canvas.Steppers.Refresh();
        return (canvas, state);
    }

    private static GeneratorSettings Settings(EditorState state) => ((GroupShape)state.Document.Layers[0].Shapes[0]).Generator!;

    private static GeneratorSettings Circle(int count = 12) => new() { Layout = GeneratorLayoutType.Circle, CircleCount = count };

    [Fact]
    public void Refresh_Grid_HasColumnsBelowAndRowsAtTheRight()
    {
        var (canvas, state) = Create();
        var box = (GroupShape)state.Document.Layers[0].Shapes[0];
        var steppers = canvas.Steppers;

        Assert.Equal((CountType.Columns, CountType.Rows), (steppers.Below.Type, steppers.Side.Type));
        var (x, y) = (CanvasMapping.ToScreen(box.CenterX, canvas.OriginX, 100), CanvasMapping.ToScreen(box.CenterY, canvas.OriginY, 100));
        Assert.Equal(x, steppers.Below.X, 6);
        Assert.True(steppers.Below.Y > y + box.Height / 2);
        Assert.Equal(y, steppers.Side.Y, 6);
        Assert.True(steppers.Side.X > x + box.Width / 2);
        Assert.Equal("3", steppers.Below.Text);
    }

    [Theory]
    [InlineData(GeneratorLayoutType.Circle, "12")]
    [InlineData(GeneratorLayoutType.Scatter, "50")]
    public void Refresh_CircleAndScatter_HaveOneStepper(object layout, string count)
    {
        var (canvas, _) = Create(new GeneratorSettings { Layout = (GeneratorLayoutType)layout });

        Assert.Equal(count, canvas.Steppers.Below.Text);
        Assert.False(canvas.Steppers.Side.IsVisible);
    }

    [Fact]
    public void Refresh_OtherTool_HidesTheSteppers()
    {
        var (canvas, state) = Create();

        state.ActiveTool = Tool.Rectangle;

        Assert.False(canvas.Steppers.Below.IsVisible);
        Assert.False(canvas.Steppers.Side.IsVisible);
    }

    [Fact]
    public void Refresh_ChangedRadius_MovesTheStepperOnlyWithTheBox()
    {
        var (canvas, state) = Create(Circle());
        var before = canvas.Steppers.Below.X;

        state.Preview(GeneratorOperations.SetSettings(state.Document, state.SelectedShapeIds[0], Circle() with { StartRadius = 400, EndRadius = 400 }).Document!);

        Assert.Equal(before, canvas.Steppers.Below.X, 6);
    }

    [Theory]
    [InlineData(false, 13)]
    [InlineData(true, 22)]
    public void Step_Click_ChangesTheCountAsOneStep(bool shift, int expected)
    {
        var (canvas, state) = Create(Circle());

        canvas.Steppers.Below.Step(increase: true, shift);

        Assert.Equal(expected, Settings(state).CircleCount);
        state.Undo();
        Assert.Equal(12, Settings(state).CircleCount);
    }

    [Fact]
    public void Step_Rows_UpAddsAndKeepsTheFirstCopy()
    {
        var (canvas, state) = Create();
        var before = GeneratorCopies.Of((GroupShape)state.Document.Layers[0].Shapes[0]).First!.Value;

        canvas.Steppers.Side.Step(increase: true, shift: false);

        var after = GeneratorCopies.Of((GroupShape)state.Document.Layers[0].Shapes[0]).First!.Value;
        Assert.Equal(4, Settings(state).Rows);
        Assert.Equal((before.CenterX, before.CenterY), (after.CenterX, after.CenterY));
    }

    [Fact]
    public void Step_AtOne_CannotDecrease()
    {
        var (canvas, state) = Create(Circle(1));

        canvas.Steppers.Below.Step(increase: false, shift: true);

        Assert.False(canvas.Steppers.Below.CanDecrease);
        Assert.Equal(1, Settings(state).CircleCount);
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void Refresh_GridAtTheCopyLimit_CannotIncrease()
    {
        var (canvas, _) = Create(new GeneratorSettings { Columns = 100, Rows = 20 });

        Assert.False(canvas.Steppers.Below.CanIncrease);
        Assert.False(canvas.Steppers.Side.CanIncrease);
        Assert.True(canvas.Steppers.Below.CanDecrease);
    }

    [Fact]
    public void Hold_ManyRepeats_GetsFasterAndIsOneStep()
    {
        var (canvas, state) = Create(Circle());

        canvas.Steppers.BeginHold();
        for (var i = 0; i < 17; i++)
        {
            canvas.Steppers.Below.Step(increase: true, shift: false);
        }

        Assert.False(state.CanUndo);
        canvas.Steppers.EndHold();

        Assert.Equal(12 + 15 + 2 * 5, Settings(state).CircleCount);
        state.Undo();
        Assert.Equal(12, Settings(state).CircleCount);
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void Hold_Escape_PutsTheCountBackAndRecordsNothing()
    {
        var (canvas, state) = Create(Circle());

        canvas.Steppers.BeginHold();
        canvas.Steppers.Below.Step(increase: true, shift: false);
        Assert.True(canvas.KeyPressed(CanvasKey.Escape, shift: false));
        canvas.Steppers.Below.Step(increase: true, shift: false);
        canvas.Steppers.EndHold();

        Assert.Equal(12, Settings(state).CircleCount);
        Assert.False(state.CanUndo);
        Assert.False(state.IsDragInProgress);
        Assert.Single(state.SelectedShapeIds);
    }
}
