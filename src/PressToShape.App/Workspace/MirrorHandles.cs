using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>What a handle of a mirror axis does.</summary>
internal enum MirrorHandleType
{
    /// <summary>Moves the axis.</summary>
    Move,

    /// <summary>Turns the axis.</summary>
    Turn,
}

/// <summary>A handle of an axis, in document units.</summary>
internal readonly record struct MirrorHandle(int Axis, MirrorHandleType Type, double X, double Y);

/// <summary>The axes of a mirror on the canvas: where they are drawn, their handles and what a drag does. Pure.</summary>
internal static class MirrorHandles
{
    /// <summary>How far an axis runs beyond the mirror on the screen, in pixels. Its handles sit at its ends, clear of the resize handles.</summary>
    public const double Overhang = 44;

    /// <summary>
    /// <see cref="Overhang"/> in the touch layout: the rotate handle is <see cref="SelectionGeometry.RotateHandleDistance"/> above the frame, so
    /// every axis handle stays a finger's grab area further out than it, at any angle of the axis.
    /// </summary>
    public const double TouchOverhang = SelectionGeometry.RotateHandleDistance + RadiusHandles.TouchGrabSize;

    private const double SnapWithinDegrees = 4;

    /// <summary>The mirror whose axes are shown: the one selected mirror, or the mirror that is entered. <c>null</c> without one.</summary>
    public static GroupShape? Current(Document document, IEnumerable<Guid> selectedIds, Guid? enteredGroupId)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(selectedIds);

        if (SelectionQueries.SelectedSelectable(document, selectedIds) is [GroupShape { Mirror: not null } selected])
        {
            return selected;
        }

        var id = enteredGroupId;
        while (id is { } current && document.FindShape(current) is { } found)
        {
            if (found.Shape is GroupShape { Mirror: not null } mirror)
            {
                return SelectionQueries.IsSelectable(document, mirror.Id) ? mirror : null;
            }

            id = found.Parent?.Id;
        }

        return null;
    }

    /// <summary>The ends of an axis as it is drawn, in document units: it covers the box of the mirror and a margin.</summary>
    public static ((double X, double Y) From, (double X, double Y) To) Line(
        GroupShape mirror, int axis, double zoomPercent, HandleLayout layout = HandleLayout.Desktop)
    {
        ArgumentNullException.ThrowIfNull(mirror);
        var settings = mirror.Mirror ?? throw new ArgumentException("The group is not a mirror.", nameof(mirror));

        var (dirX, dirY) = Direction(settings, axis);
        var box = mirror.Bounds;
        var along = new[] { (box.X, box.Y), (box.X + box.Width, box.Y), (box.X, box.Y + box.Height), (box.X + box.Width, box.Y + box.Height), (settings.X, settings.Y) }
            .Select(corner => (corner.Item1 - settings.X) * dirX + (corner.Item2 - settings.Y) * dirY)
            .ToList();
        var margin = (layout == HandleLayout.Touch ? TouchOverhang : Overhang) * 100 / zoomPercent;
        var from = along.Min() - margin;
        var to = along.Max() + margin;
        return ((settings.X + from * dirX, settings.Y + from * dirY), (settings.X + to * dirX, settings.Y + to * dirY));
    }

    /// <summary>The handles of all axes.</summary>
    public static IEnumerable<MirrorHandle> Positions(GroupShape mirror, double zoomPercent, HandleLayout layout = HandleLayout.Desktop)
    {
        ArgumentNullException.ThrowIfNull(mirror);
        for (var axis = 0; axis < (mirror.Mirror!.SecondAxis ? 2 : 1); axis++)
        {
            var (from, to) = Line(mirror, axis, zoomPercent, layout);
            yield return new MirrorHandle(axis, MirrorHandleType.Move, from.X, from.Y);
            yield return new MirrorHandle(axis, MirrorHandleType.Turn, to.X, to.Y);
        }
    }

    /// <summary>The handle within the grab area of the point, or <c>null</c>.</summary>
    public static MirrorHandle? Hit(
        GroupShape mirror, double x, double y, double zoomPercent, double grabPixels, HandleLayout layout = HandleLayout.Desktop)
    {
        var reach = grabPixels / 2 * 100 / zoomPercent;
        foreach (var handle in Positions(mirror, zoomPercent, layout))
        {
            if (Math.Abs(handle.X - x) <= reach && Math.Abs(handle.Y - y) <= reach)
            {
                return handle;
            }
        }

        return null;
    }

    /// <summary>The settings with the axis moved by the part of the distance that lies across it.</summary>
    public static MirrorSettings Move(MirrorSettings settings, int axis, double dx, double dy)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var (dirX, dirY) = Direction(settings, axis);
        var along = dx * dirX + dy * dirY;
        return settings with { X = settings.X + dx - along * dirX, Y = settings.Y + dy - along * dirY };
    }

    /// <summary>
    /// The settings with the axis turned so that its turn handle points to the pointer. It snaps to multiples of 45 degrees when close,
    /// and with <paramref name="steps"/> (Shift) it only takes multiples of 15.
    /// </summary>
    public static MirrorSettings Turn(MirrorSettings settings, int axis, double x, double y, bool steps)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (x == settings.X && y == settings.Y)
        {
            return settings;
        }

        var angle = Math.Atan2(settings.X - x, y - settings.Y) * 180 / Math.PI;
        if (steps)
        {
            angle = Math.Round(angle / SelectionTransforms.SnapDegrees) * SelectionTransforms.SnapDegrees;
        }
        else if (Math.Abs(angle - Math.Round(angle / 45) * 45) <= SnapWithinDegrees)
        {
            angle = Math.Round(angle / 45) * 45;
        }

        return settings with { Angle = angle - 90 * axis };
    }

    // The direction from the move handle to the turn handle: downwards for a vertical axis.
    private static (double X, double Y) Direction(MirrorSettings settings, int axis)
    {
        var (sin, cos) = PointMath.SinCos(settings.Angle + 90 * axis);
        return (-sin, cos);
    }
}
