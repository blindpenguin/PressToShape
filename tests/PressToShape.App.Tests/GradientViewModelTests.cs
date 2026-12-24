using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GradientViewModelTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private static (EditorState State, GradientViewModel ViewModel) Setup(bool select = true)
    {
        var first = new RectangleShape { Width = 20, Height = 10, Appearance = Appearance.Default with { Fill = Red } };
        var second = new RectangleShape { X = 50, Width = 10, Height = 40, Appearance = Appearance.Default with { Fill = Red } };
        var document = Document.Create("L");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [first, second]));
        if (select)
        {
            state.SetSelection([first.Id, second.Id]);
        }

        return (state, new GradientViewModel(state, FakeLocalizer.Create("en")));
    }

    private static Paint? Fill(EditorState state, int index) => state.Document.Layers[0].Shapes[index].Appearance.Fill;

    [Fact]
    public void SetType_Linear_FadesFromTheColorToTransparentOnEveryShape()
    {
        var (state, viewModel) = Setup();

        viewModel.FillTypeIndex = (int)PaintType.Linear;

        var fill = Assert.IsType<LinearGradientPaint>(Fill(state, 1));
        Assert.Equal([new(0, Red), new(1, Red with { A = 0 })], fill.Stops.ToArray());
        Assert.Equal(Fill(state, 0), Fill(state, 1));
        Assert.True(viewModel.HasStops);
    }

    [Fact]
    public void SetType_RadialAndBack_KeepsStops_AndFlatTakesTheFirstColor()
    {
        var (state, viewModel) = Setup();
        viewModel.SetType(PaintSlot.Fill, PaintType.Linear);
        viewModel.AddStop(0.5);

        viewModel.SetType(PaintSlot.Fill, PaintType.Radial);

        Assert.Equal(3, Assert.IsType<RadialGradientPaint>(Fill(state, 0)).Stops.Length);
        viewModel.SetType(PaintSlot.Fill, PaintType.Flat);
        Assert.Equal((Paint)Red, Fill(state, 0));
    }

    [Fact]
    public void SetType_NothingSelected_SetsTheDefaultOnly()
    {
        var (state, viewModel) = Setup(select: false);
        var document = state.Document;

        viewModel.SetType(PaintSlot.Fill, PaintType.Radial);

        Assert.IsType<RadialGradientPaint>(state.DefaultAppearance.Fill);
        Assert.Same(document, state.Document);
        Assert.False(state.History.CanUndo);
    }

    [Fact]
    public void AddMoveDeleteStop_KeepsTheOrderAndTheSelection()
    {
        var (state, viewModel) = Setup();
        viewModel.SetType(PaintSlot.Fill, PaintType.Linear);

        viewModel.AddStop(0.25);
        viewModel.MoveStop(viewModel.SelectedStop, 1);
        Assert.Equal(1, viewModel.SelectedStop);
        viewModel.MoveStop(2, 0.5);

        Assert.Equal([0, 0.5, 1], viewModel.Stops.Select(stop => stop.Position));
        Assert.Equal(1, viewModel.SelectedStop);
        viewModel.DeleteStop();
        viewModel.DeleteStop();
        Assert.Equal(2, ((GradientPaint)Fill(state, 0)!).Stops.Length);
        Assert.False(viewModel.DeleteStopCommand.CanExecute(null));
    }

    [Fact]
    public void Preview_ThenCommit_IsOneStep()
    {
        var (state, viewModel) = Setup();
        viewModel.SetType(PaintSlot.Fill, PaintType.Linear);

        viewModel.MoveStop(0, 0.2, preview: true);
        viewModel.MoveStop(0, 0.4, preview: true);
        viewModel.Commit();

        Assert.Equal(0.4, ((GradientPaint)Fill(state, 0)!).Stops[0].Position);
        state.Undo();
        Assert.Equal(0, ((GradientPaint)Fill(state, 0)!).Stops[0].Position);
    }

    [Fact]
    public void Angle_Typed_TurnsTheLineOfEachShape()
    {
        var (state, viewModel) = Setup();
        viewModel.SetType(PaintSlot.Fill, PaintType.Linear);

        viewModel.Angle.Text = "0";
        viewModel.Angle.Commit();

        var fill = (LinearGradientPaint)Fill(state, 0)!;
        Assert.Equal(fill.Start.Y, fill.End.Y, 6);
        Assert.True(fill.End.X > fill.Start.X);
    }

    [Fact]
    public void StopSlot_Stroke_LeavesTheFill()
    {
        var (state, viewModel) = Setup();
        viewModel.IsStrokeTarget = true;

        viewModel.SetType(PaintSlot.Stroke, PaintType.Linear);

        Assert.Equal((Paint)Red, Fill(state, 0));
        Assert.True(viewModel.HasStops);
    }
}
