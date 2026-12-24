using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LiveShapeTurnsTests
{
    private static readonly LinearGradientPaint Across = new()
    {
        Stops = [new(0, Color.FromRgb(255, 0, 0)), new(1, Color.FromRgb(0, 0, 0))],
        Start = new(0, 0.5),
        End = new(1, 0.5),
    };

    private static (EditorState State, SelectionEditor Editor) Setup()
    {
        var live = new GroupShape
        {
            IsLive = true,
            Appearance = Appearance.Default with { Fill = Across },
            Children = [new RectangleShape { Width = 20, Height = 10 }, new RectangleShape { X = 20, Width = 20, Height = 10 }],
        };
        var document = Document.Create("L");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [live]));
        state.SetSelection([live.Id]);
        return (state, new SelectionEditor(state));
    }

    private static LinearGradientPaint Fill(EditorState state) =>
        Assert.IsType<LinearGradientPaint>(state.Document.Layers[0].Shapes.Single().Appearance.Fill);

    private static void AssertPoint(double x, double y, BoxPoint point)
    {
        Assert.Equal(x, point.X, 6);
        Assert.Equal(y, point.Y, 6);
    }

    [Fact]
    public void RotateQuarter_LiveShape_TurnsTheGradient()
    {
        var (state, editor) = Setup();

        editor.RotateQuarter(clockwise: true);

        AssertPoint(0.5, 0, Fill(state).Start);
        AssertPoint(0.5, 1, Fill(state).End);
    }

    [Fact]
    public void Flip_LiveShape_MirrorsTheGradient()
    {
        var (state, editor) = Setup();

        editor.Flip(FlipAxis.Horizontal);

        AssertPoint(1, 0.5, Fill(state).Start);
        AssertPoint(0, 0.5, Fill(state).End);
    }

    [Fact]
    public void SetRotation_HalfTurn_TurnsTheGradient()
    {
        var (state, editor) = Setup();

        editor.ApplyTransformWithFrame(Core.History.HistoryStepType.ChangeRotation, (shapes, frame) => SelectionTransforms.SetRotation(shapes, frame, 180));

        AssertPoint(1, 0.5, Fill(state).Start);
        AssertPoint(0, 0.5, Fill(state).End);
    }
}
