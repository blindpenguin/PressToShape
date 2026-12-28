using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class ModifierCanvasTests
{
    private readonly EditorState _state = new();
    private readonly CanvasAreaViewModel _canvas;

    public ModifierCanvasTests()
    {
        _canvas = new CanvasAreaViewModel(_state) { ViewportWidth = 1000, ViewportHeight = 800 };
        _state.Snapping.SnapToGrid = false;
        _state.Snapping.SnapToObjects = false;
        _state.ActiveTool = Tool.Rectangle;
    }

    private void Tap(ModifierType type)
    {
        _state.Modifiers.Press(type);
        _state.Modifiers.Release(type);
    }

    private void Draw(InputPointerType inputType = InputPointerType.Pen)
    {
        _canvas.PointerPressed(200, 200, inputType: inputType);
        _canvas.PointerMoved(300, 240);
        _canvas.PointerReleased(300, 240);
    }

    private Shape Last() => _state.Document.Layers[^1].Shapes[^1];

    private static bool IsSquare(Shape shape) => System.Math.Abs(shape.Bounds.Width - shape.Bounds.Height) < 0.001;

    [Fact]
    public void Draw_WithLockedShift_MakesOneSquareAndUnlocks()
    {
        Tap(ModifierType.Shift);

        Draw();

        Assert.True(IsSquare(Last()));
        Assert.False(_state.Modifiers.IsShift);
        Draw();
        Assert.False(IsSquare(Last()));
    }

    [Fact]
    public void Draw_ShiftPressedAndReleasedDuringTheDrag_FollowsWithoutAMove()
    {
        _canvas.PointerPressed(200, 200, inputType: InputPointerType.Pen);
        _canvas.PointerMoved(300, 240);

        _state.Modifiers.Press(ModifierType.Shift);
        Assert.True(IsSquare(_state.Draft!));
        _state.Modifiers.Cancel(ModifierType.Shift);
        Assert.False(IsSquare(_state.Draft!));
    }

    [Fact]
    public void Draw_WithAFinger_GetsNoModifierAndKeepsTheLock()
    {
        Tap(ModifierType.Shift);

        Draw(InputPointerType.Touch);

        Assert.False(IsSquare(Last()));
        Assert.True(_state.Modifiers.IsShift);
    }

    [Fact]
    public void Draw_WithAHoldCutOffAsThePenLands_MakesASquare()
    {
        _state.Modifiers.Press(ModifierType.Shift);
        _state.Modifiers.Release(ModifierType.Shift);
        _state.Modifiers.Press(ModifierType.Shift);
        _state.Modifiers.Release(ModifierType.Shift);
        _state.Modifiers.Press(ModifierType.Shift);
        _state.Modifiers.Cancel(ModifierType.Shift);
        Assert.False(_state.Modifiers.IsShift);

        Draw();

        Assert.True(IsSquare(Last()));
        Assert.False(_state.Modifiers.IsShift);
    }

    [Fact]
    public void Pan_WithALockedButton_KeepsTheLock()
    {
        Tap(ModifierType.Shift);
        _state.ActiveTool = Tool.Hand;

        Draw();

        Assert.True(_state.Modifiers.IsShift);
        Assert.Empty(_state.Document.Layers.SelectMany(layer => layer.Shapes));
    }
}
