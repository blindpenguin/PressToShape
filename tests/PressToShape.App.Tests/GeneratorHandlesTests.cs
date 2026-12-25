using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorHandlesTests
{
    private static GroupShape Make(GeneratorSettings settings) => new()
    {
        Children = [new RectangleShape { X = -5, Y = -5, Width = 10, Height = 10 }],
        Generator = settings,
    };

    private static readonly GeneratorSettings Grid = new();
    private static readonly GeneratorSettings Circle = new() { Layout = GeneratorLayoutType.Circle };
    private static readonly GeneratorSettings Scatter = new() { Layout = GeneratorLayoutType.Scatter };

    private static (double X, double Y) At(GeneratorSettings settings, GeneratorHandleType type)
    {
        var handle = GeneratorHandles.Positions(Make(settings), 100).Single(h => h.Type == type);
        return (handle.X, handle.Y);
    }

    // Presses on the handle and moves by the given distance.
    private static GeneratorSettings DragBy(GeneratorSettings settings, GeneratorHandleType type, double dx, double dy)
    {
        var (x, y) = At(settings, type);
        return GeneratorHandles.Drag(Make(settings), type, x, y, x + dx, y + dy, 100);
    }

    // Presses on the point at one angle and radius and moves to another one.
    private static GeneratorSettings DragPolar(GeneratorSettings settings, GeneratorHandleType type, double angle, double toAngle, double radius = 200, double toRadius = 200)
    {
        var (fromX, fromY) = (radius * Math.Cos(angle * Math.PI / 180), radius * Math.Sin(angle * Math.PI / 180));
        var (toX, toY) = (toRadius * Math.Cos(toAngle * Math.PI / 180), toRadius * Math.Sin(toAngle * Math.PI / 180));
        return GeneratorHandles.Drag(Make(settings), type, fromX, fromY, toX, toY, 100);
    }

    [Theory]
    [InlineData(360, 200, 200, 100)]
    [InlineData(360, 100, 100, 100)]
    [InlineData(360, 200, 200, 50)]
    [InlineData(270, 100, 100, 100)]
    [InlineData(-270, 100, 100, 100)]
    [InlineData(0, 100, 100, 100)]
    [InlineData(360, 100, 160, 100)]
    public void Positions_TouchLayout_KeepsTheCircleHandlesAFingerApart(double sweep, double start, double end, double zoom)
    {
        var settings = Circle with { SweepAngle = sweep, StartRadius = start, EndRadius = end };

        var handles = GeneratorHandles.Positions(Make(settings), zoom, HandleLayout.Touch);

        Assert.Equal(4, handles.Count);
        foreach (var one in handles)
        {
            foreach (var other in handles.Where(handle => handle.Type != one.Type))
            {
                var distance = Math.Sqrt(Math.Pow(one.X - other.X, 2) + Math.Pow(one.Y - other.Y, 2)) * zoom / 100;
                Assert.True(distance >= GeneratorHandles.TouchSpacing - 1e-3, $"{one.Type} and {other.Type}: {distance}");
            }
        }
    }

    [Fact]
    public void Positions_TouchLayoutNoRoomForAll_HasOnlyTheRadiusHandleUntilZoomedIn()
    {
        // A short arc with two copies: the only gap is closer than a finger to the ends of the arc.
        var generator = Make(Circle with { StartRadius = 100, EndRadius = 100, SweepAngle = 30, CircleCount = 2 });

        var small = GeneratorHandles.Positions(generator, 100, HandleLayout.Touch).Select(handle => handle.Type);
        var zoomed = GeneratorHandles.Positions(generator, 200, HandleLayout.Touch).Select(handle => handle.Type);

        Assert.Equal([GeneratorHandleType.Ring], small);
        Assert.Equal(4, zoomed.Count());
    }

    [Fact]
    public void Positions_TouchLayoutTinyCircle_HasNoSpiralKnob()
    {
        var generator = Make(Circle with { StartRadius = 200, EndRadius = 200 });

        Assert.Empty(GeneratorHandles.Positions(generator, 10, HandleLayout.Touch));
        Assert.Null(GeneratorHandles.Home(Make(Circle with { StartRadius = 100, EndRadius = 200 }), 10, HandleLayout.Touch));
    }

    [Fact]
    public void Drag_TouchLayoutSpreadHandle_PressWithoutMoveChangesNothing()
    {
        var settings = Circle with { StartRadius = 100, EndRadius = 100, SweepAngle = 270 };
        var generator = Make(settings);

        foreach (var handle in GeneratorHandles.Positions(generator, 100, HandleLayout.Touch))
        {
            Assert.Equal(settings, GeneratorHandles.Drag(generator, handle.Type, handle.X, handle.Y, handle.X, handle.Y, 100));
        }
    }

    [Fact]
    public void Positions_Grid_HasOnlyTheSpacingPills()
    {
        Assert.Equal((-50, -100), At(Grid, GeneratorHandleType.SpacingX));
        Assert.Equal((-100, -50), At(Grid, GeneratorHandleType.SpacingY));
        Assert.Equal(2, GeneratorHandles.Positions(Make(Grid), 100).Count);
    }

    [Fact]
    public void Positions_GridSmallOnTheScreen_HasNoPills()
    {
        var types = GeneratorHandles.Positions(Make(Grid), 10).Select(h => h.Type);

        Assert.Empty(types);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(30, false)]
    [InlineData(90, true)]
    public void Drag_SpacingPill_StaysUnderThePointerAndKeepsTheFirstCopy(double angle, bool mirrored)
    {
        var settings = Grid with { Angle = angle, Mirrored = mirrored, OriginX = 50, OriginY = 20 };
        var (x, y) = At(settings, GeneratorHandleType.SpacingX);
        var (cos, sin) = (Math.Cos(angle * Math.PI / 180), Math.Sin(angle * Math.PI / 180));
        var sign = mirrored ? -1 : 1;

        var dragged = DragBy(settings, GeneratorHandleType.SpacingX, sign * 10 * cos, sign * 10 * sin);

        Assert.Equal(120, dragged.SpacingX, 6);
        Assert.Equal(100, dragged.SpacingY);
        var (newX, newY) = At(dragged, GeneratorHandleType.SpacingX);
        Assert.Equal(x + sign * 10 * cos, newX, 6);
        Assert.Equal(y + sign * 10 * sin, newY, 6);
    }

    [Fact]
    public void Drag_SecondGap_KeepsThePressedPointUnderThePointer()
    {
        var dragged = GeneratorHandles.Drag(Make(Grid), GeneratorHandleType.SpacingX, 50, -100, 65, -100, 100);

        Assert.Equal(110, dragged.SpacingX, 6);
    }

    [Theory]
    [InlineData(-50, 0, GeneratorHandleType.SpacingX)]
    [InlineData(70, 100, GeneratorHandleType.SpacingX)]
    [InlineData(-100, 30, GeneratorHandleType.SpacingY)]
    [InlineData(0, 0, null)]
    [InlineData(160, 40, null)]
    public void Hit_Grid_FindsTheGapsButNotTheCopies(double x, double y, object? expected) =>
        Assert.Equal(expected, GeneratorHandles.Hit(Make(Grid), x, y, 100));

    [Fact]
    public void Drag_Ring_ChangesBothRadiiAndStopsAtZero()
    {
        var spiral = Circle with { StartRadius = 100, EndRadius = 200 };

        var bigger = DragPolar(spiral, GeneratorHandleType.Ring, 10, 10, 150, 180);
        var smaller = DragPolar(spiral, GeneratorHandleType.Ring, 10, 10, 150, 0);

        Assert.Equal((130, 230), (Math.Round(bigger.StartRadius), Math.Round(bigger.EndRadius)));
        Assert.Equal((0, 100), (smaller.StartRadius, smaller.EndRadius));
    }

    [Fact]
    public void Drag_SpiralKnob_ChangesOnlyTheEndRadius()
    {
        var dragged = DragPolar(Circle, GeneratorHandleType.SpiralRadius, -30, -30, 227, 277);

        Assert.Equal(200, dragged.StartRadius);
        Assert.Equal(250, dragged.EndRadius, 6);
    }

    [Theory]
    [InlineData(360, 0, -90, 270)]
    [InlineData(360, 0, 1, 360)]
    [InlineData(-360, 0, 90, -270)]
    [InlineData(180, 180, 90, 90)]
    public void Drag_ArcEnd_ChangesTheSweep(double sweep, double from, double to, double expected)
    {
        var dragged = DragPolar(Circle with { SweepAngle = sweep }, GeneratorHandleType.ArcEnd, from, to);

        Assert.Equal(expected, dragged.SweepAngle, 6);
        Assert.Equal(0, dragged.StartAngle);
    }

    [Fact]
    public void Drag_ArcStart_KeepsTheEnd()
    {
        var dragged = DragPolar(Circle with { SweepAngle = 180 }, GeneratorHandleType.ArcStart, 0, 40);

        Assert.Equal(40, dragged.StartAngle, 6);
        Assert.Equal(140, dragged.SweepAngle, 6);
    }

    [Fact]
    public void Hit_Circle_FindsTheRingBetweenTheCopies()
    {
        var (x, y) = (200 * Math.Cos(15 * Math.PI / 180), 200 * Math.Sin(15 * Math.PI / 180));

        Assert.Equal(GeneratorHandleType.Ring, GeneratorHandles.Hit(Make(Circle), x, y, 100));
        Assert.Null(GeneratorHandles.Hit(Make(Circle), 0, 200, 100));
    }

    [Fact]
    public void Drag_Area_ChangesOneSideAroundTheCenter()
    {
        var mirrored = Scatter with { Mirrored = true };

        var narrower = DragBy(mirrored, GeneratorHandleType.AreaWidth, 100, 50);
        var lower = DragBy(mirrored, GeneratorHandleType.AreaHeight, 100, -50);

        Assert.Equal((200, 400), (narrower.AreaWidth, narrower.AreaHeight));
        Assert.Equal((400, 300), (lower.AreaWidth, lower.AreaHeight));
    }

    // The copy is 10 units wide and the gap 6 pixels, so the track of the circle of radius 200 has a radius of 189.
    [Fact]
    public void Positions_ArcKnobs_LieOnTheEndsOfTheTrack()
    {
        var settings = Circle with { SweepAngle = 90 };
        var track = GeneratorHandles.Track(Make(settings), 100);

        Assert.Equal(track[0], At(settings, GeneratorHandleType.ArcStart));
        Assert.Equal(track[^1], At(settings, GeneratorHandleType.ArcEnd));
        Assert.Equal(189, track[0].X, 6);
        Assert.Equal(189, track[^1].Y, 6);
    }

    [Theory]
    [InlineData(360, 1)] // into the arc: the start below the start angle, the end above it
    [InlineData(0, -1)]
    [InlineData(-360, -1)]
    public void Positions_ArcKnobsAtTheSamePlace_MoveApart(double sweep, int side)
    {
        var settings = Circle with { SweepAngle = sweep };
        var (start, end) = (At(settings, GeneratorHandleType.ArcStart), At(settings, GeneratorHandleType.ArcEnd));

        Assert.Equal(side * 7, start.Y, 1);
        Assert.Equal(-side * 7, end.Y, 1);
        Assert.Equal(GeneratorHandleType.ArcStart, GeneratorHandles.Hit(Make(settings), start.X, start.Y, 100));
        Assert.Equal(GeneratorHandleType.ArcEnd, GeneratorHandles.Hit(Make(settings), end.X, end.Y, 100));
    }

    [Fact]
    public void Track_SmallOnTheScreenOrNotACircle_IsEmpty()
    {
        Assert.Empty(GeneratorHandles.Track(Make(Circle), 10));
        Assert.Empty(GeneratorHandles.Track(Make(Scatter), 100));
    }

    [Fact]
    public void Hit_OnlyNearAHandle()
    {
        Assert.Equal(GeneratorHandleType.AreaWidth, GeneratorHandles.Hit(Make(Scatter), 203, -3, 100));
        Assert.Null(GeneratorHandles.Hit(Make(Scatter), 220, 40, 100));
    }

    // Four copies of a full circle from 0°: gaps at 45°, 135° and 225°, and the closing gap at 315° stays free.
    [Fact]
    public void Positions_Circle_HasTheRadiusHandleInTheGapAtTheBottomLeft()
    {
        var generator = Make(new GeneratorSettings { Layout = GeneratorLayoutType.Circle, CircleCount = 4, StartRadius = 100, EndRadius = 100 });

        var radius = GeneratorHandles.Positions(generator, 100).Single(h => h.Type == GeneratorHandleType.Ring);

        Assert.Equal(-100 / Math.Sqrt(2), radius.X, 6);
        Assert.Equal(100 / Math.Sqrt(2), radius.Y, 6);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(12)]
    public void Positions_Circle_RadiusAndSpiralKnobNeverShareAPlace(int count)
    {
        var handles = GeneratorHandles.Positions(
            Make(new GeneratorSettings { Layout = GeneratorLayoutType.Circle, CircleCount = count, StartRadius = 150, EndRadius = 150 }), 100);

        var radius = handles.Single(h => h.Type == GeneratorHandleType.Ring);
        var spiral = handles.Single(h => h.Type == GeneratorHandleType.SpiralRadius);

        Assert.True(Math.Sqrt(Math.Pow(radius.X - spiral.X, 2) + Math.Pow(radius.Y - spiral.Y, 2)) > 20);
        Assert.Equal(150, Math.Sqrt(spiral.X * spiral.X + spiral.Y * spiral.Y), 6);
    }

    [Theory]
    [InlineData(105, 100)]
    [InlineData(95, 100)]
    [InlineData(120, 120)]
    public void Drag_SpiralKnob_SnapsBackToACircle(double to, double expected)
    {
        var generator = Make(new GeneratorSettings { Layout = GeneratorLayoutType.Circle, StartRadius = 100, EndRadius = 160 });

        var dragged = GeneratorHandles.Drag(generator, GeneratorHandleType.SpiralRadius, 160, 0, to, 0, 100);

        Assert.Equal(expected, dragged.EndRadius, 6);
    }

    [Fact]
    public void Home_OnlyForASpiral_IsOnTheStartRadius()
    {
        var circle = new GeneratorSettings { Layout = GeneratorLayoutType.Circle, StartRadius = 100, EndRadius = 100 };

        Assert.Null(GeneratorHandles.Home(Make(circle), 100));
        var home = GeneratorHandles.Home(Make(circle with { EndRadius = 160 }), 100)!.Value;
        Assert.Equal(100, Math.Sqrt(home.X * home.X + home.Y * home.Y), 6);
    }

}
