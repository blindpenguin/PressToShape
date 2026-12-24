using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorCopyHandlesTests
{
    // A grid of 3 by 3 copies of a 40 by 40 square: the first at (-100, -100), the last at (100, 100).
    private static GroupShape Make(GeneratorSettings? settings = null, Shape? source = null) => new()
    {
        Children = [source ?? new RectangleShape { X = -20, Y = -20, Width = 40, Height = 40 }],
        Generator = settings ?? new GeneratorSettings(),
    };

    private static GeneratorSettings DragBy(GroupShape generator, CopyEndType end, CopyHandleType type, double dx, double dy)
    {
        var handle = GeneratorCopyHandles.Handles(generator, end, 100).Last(h => h.Type == type);
        return GeneratorCopyHandles.Drag(generator, end, type, handle.X, handle.Y, handle.X + dx, handle.Y + dy, 100);
    }

    private static GeneratorCopies.EndCopy Drawn(GroupShape generator, GeneratorSettings settings, CopyEndType end) =>
        GeneratorCopyHandles.CopyOf(generator with { Generator = settings }, end)!.Value;

    [Fact]
    public void Handles_Square_HasEveryHandle()
    {
        var handles = GeneratorCopyHandles.Handles(Make(), CopyEndType.First, 100);

        Assert.Equal(10, handles.Count);
        Assert.Contains(new CopyHandle(CopyHandleType.Size, -80, -80), handles);
        Assert.Contains(new CopyHandle(CopyHandleType.Rotation, -100, -144), handles);
        Assert.Contains(new CopyHandle(CopyHandleType.Opacity, -70, -58), handles);
    }

    [Fact]
    public void Handles_Text_HasNoWidthAndHeight()
    {
        var text = new TextShape { X = -20, Y = -10, Width = 40, Height = 20, Text = "a" };

        var types = GeneratorCopyHandles.Handles(Make(source: text), CopyEndType.First, 100).Select(h => h.Type).Distinct();

        Assert.Equal([CopyHandleType.Size, CopyHandleType.Rotation, CopyHandleType.Opacity], types);
    }

    [Fact]
    public void Drag_Size_ChangesOnlyThatEndAndTheCopyFollowsThePointer()
    {
        var first = DragBy(Make(), CopyEndType.First, CopyHandleType.Size, -10, 10);
        var last = DragBy(Make(), CopyEndType.Last, CopyHandleType.Size, -10, 10);

        Assert.Equal((150, 100), (Math.Round(first.Size.Start), first.Size.End));
        Assert.Equal((100, 150), (last.Size.Start, Math.Round(last.Size.End)));
    }

    [Fact]
    public void Drag_WidthAndHeight_ChangeOneSide()
    {
        var wider = DragBy(Make(), CopyEndType.Last, CopyHandleType.Width, 10, 0);
        var taller = DragBy(Make(), CopyEndType.Last, CopyHandleType.Height, 0, 20);

        Assert.Equal((150, 100), (wider.Width.End, wider.Height.End));
        Assert.Equal((100, 200), (taller.Width.End, taller.Height.End));
    }

    [Fact]
    public void Drag_Opacity_FollowsTheSliderAndStopsAtItsEnds()
    {
        Assert.Equal(50, DragBy(Make(), CopyEndType.Last, CopyHandleType.Opacity, -30, 0).Opacity.End, 6);
        Assert.Equal(0, DragBy(Make(), CopyEndType.Last, CopyHandleType.Opacity, -200, 0).Opacity.End);
    }

    [Theory]
    [InlineData(false, 90)]
    [InlineData(true, -90)]
    public void Drag_Rotation_TurnsTheCopyWithThePointer(bool mirrored, double expected)
    {
        var generator = Make(new GeneratorSettings { Mirrored = mirrored });
        var copy = GeneratorCopyHandles.CopyOf(generator, CopyEndType.First)!.Value;

        var dragged = GeneratorCopyHandles.Drag(
            generator, CopyEndType.First, CopyHandleType.Rotation, copy.CenterX, copy.CenterY - 44, copy.CenterX + 44, copy.CenterY, 100);

        Assert.Equal(expected, dragged.Rotation.Start, 6);
        Assert.Equal(90, Drawn(generator, dragged, CopyEndType.First).Rotation, 6);
    }

    [Fact]
    public void Drag_Rotation_OfACircleThatTurnsWithIt_AddsToTheTurn()
    {
        var generator = Make(new GeneratorSettings { Layout = GeneratorLayoutType.Circle, TurnToCenter = true });
        var before = GeneratorCopyHandles.CopyOf(generator, CopyEndType.Last)!.Value.Rotation;

        var dragged = GeneratorCopyHandles.Drag(generator, CopyEndType.Last, CopyHandleType.Rotation, 0, 0, 0, 1, 100, turned: 30);

        Assert.Equal(30, dragged.Rotation.End, 6);
        Assert.Equal(before + 30, Drawn(generator, dragged, CopyEndType.Last).Rotation, 6);
    }

    [Fact]
    public void Drag_WithRandomness_MovesTheDrawnValueByAsMuch()
    {
        var generator = Make(new GeneratorSettings { Size = new Variation(100, 100, 30), Seed = 5 });
        var before = GeneratorCopyHandles.CopyOf(generator, CopyEndType.First)!.Value.Scale;

        var dragged = DragBy(generator, CopyEndType.First, CopyHandleType.Size, -10, 10);

        Assert.Equal(30, dragged.Size.Random);
        var after = Drawn(generator, dragged, CopyEndType.First);
        Assert.Equal(before * 20 + 10, after.Scale * 20, 6);
    }

    // With Progress by distance the innermost copy of a 4 by 4 grid is not at 0: the first value is solved for it.
    [Fact]
    public void Drag_ByDistance_GivesThatCopyTheDraggedValue()
    {
        var generator = Make(new GeneratorSettings { Columns = 4, Rows = 4, ProgressBy = ProgressType.Distance });
        var before = GeneratorCopyHandles.CopyOf(generator, CopyEndType.First)!.Value;
        Assert.True(before.Progress > 0);

        var dragged = DragBy(generator, CopyEndType.First, CopyHandleType.Width, 10, 0);

        Assert.Equal(1.5, Drawn(generator, dragged, CopyEndType.First).StretchX, 6);
        Assert.Equal(100, dragged.Width.End);
    }
}
