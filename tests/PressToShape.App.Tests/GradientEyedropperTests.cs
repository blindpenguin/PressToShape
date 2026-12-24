using System;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GradientEyedropperTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Black = Color.FromRgb(0, 0, 0);

    private static readonly LinearGradientPaint Across = new() { Stops = [new(0, Black), new(1, Red)], Start = new(0, 0), End = new(1, 0) };

    private sealed class Fixture
    {
        public Fixture()
        {
            State = new EditorState(Document.Create("L"));
            var source = new RectangleShape { Width = 100, Height = 100, Appearance = Appearance.Default with { Fill = Across } };
            Target = new RectangleShape { X = 200, Width = 50, Height = 50 };
            State.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(State.ActiveLayerId, source).AddShape(State.ActiveLayerId, Target));
            State.SelectOnly(Target.Id);
            Properties = new PropertiesViewModel(State, new SelectionEditor(State), FakeLocalizer.Create());
            Interaction = new CanvasInteraction(State);
            State.ActiveTool = Tool.Eyedropper;
        }

        public EditorState State { get; }

        public RectangleShape Target { get; }

        public PropertiesViewModel Properties { get; }

        public CanvasInteraction Interaction { get; }

        public Appearance TargetAppearance => State.Document.FindShape(Target.Id)!.Shape.Appearance;
    }

    [Fact]
    public void Click_OnAGradient_TakesTheColorAtThePoint()
    {
        var f = new Fixture();

        f.Interaction.PointerPressed(50, 50);

        var color = Assert.IsType<SolidPaint>(f.TargetAppearance.Fill).Color;
        Assert.InRange(color.R, 126, 129);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CtrlClick_TakesTheWholeGradient(bool shift)
    {
        var f = new Fixture();

        f.Interaction.PointerPressed(50, 50, shift, suspendSnap: true);

        Assert.Equal(Across, shift ? f.TargetAppearance.Stroke : f.TargetAppearance.Fill);
        Assert.Equal(ColorPickTarget.None, f.State.ColorPick);
    }

    [Fact]
    public void Touch_PicksOnRelease_AndALongPressTakesTheWholeGradient()
    {
        var f = new Fixture();
        var before = f.TargetAppearance.Fill;

        f.Interaction.PointerPressed(50, 50, inputType: InputPointerType.Touch);
        Assert.Equal(before, f.TargetAppearance.Fill);
        f.Interaction.PickPendingPaint();
        f.Interaction.PointerReleased(50, 50);

        Assert.Equal(Across, f.TargetAppearance.Fill);
        f.Interaction.PointerPressed(0.5, 50, inputType: InputPointerType.Touch);
        f.Interaction.PointerReleased(0.5, 50);
        Assert.IsType<SolidPaint>(f.TargetAppearance.Fill);
    }

    [Fact]
    public void StopPick_SetsTheSelectedStop_AlsoWithCtrl()
    {
        var f = new Fixture();
        f.State.ActiveTool = Tool.Select;
        f.Properties.Gradient.SetType(PaintSlot.Fill, PaintType.Linear);
        f.State.SelectedStop = 1;

        f.Properties.Gradient.StartStopPick();
        f.Interaction.PointerPressed(99.9, 50, suspendSnap: true);

        var color = Assert.IsType<LinearGradientPaint>(f.TargetAppearance.Fill).Stops[1].Color;
        Assert.InRange(color.R, 253, 255);
    }
}
