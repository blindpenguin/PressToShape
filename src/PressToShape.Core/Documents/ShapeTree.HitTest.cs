using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.Masking;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

internal static partial class ShapeTree
{
    /// <summary>
    /// Adds the shapes at the point to <paramref name="hits"/>, topmost first. Groups are entered, never returned. Hidden shapes and
    /// hidden groups are skipped. A live group (see <see cref="GroupShape.IsLive"/>) is entered only where its result is, so a hole in it
    /// lets the click through, unless it is the entered group: then every visible child under the point is returned, also a cut-out one.
    /// </summary>
    public static void HitTest(ImmutableArray<Shape> shapes, double x, double y, List<Shape> hits, Guid? enteredGroupId = null) =>
        HitTestIn(shapes, x, y, hits, 0, enteredGroupId);

    private static void HitTestIn(ImmutableArray<Shape> shapes, double x, double y, List<Shape> hits, int depth, Guid? enteredGroupId)
    {
        for (var i = shapes.Length - 1; i >= 0; i--)
        {
            var shape = shapes[i];
            if (!shape.IsVisible)
            {
                continue;
            }

            if (shape is GroupShape group)
            {
                CheckDepth(depth + 1);
                if (group.IsLive && group.Id != enteredGroupId)
                {
                    HitTestLive(group, x, y, hits);
                    continue;
                }

                if (group.Generator is not null && group.Id != enteredGroupId)
                {
                    HitTestGenerator(group, x, y, hits);
                    continue;
                }

                if (group.Mirror is not null && group.Id != enteredGroupId)
                {
                    HitTestMirror(group, x, y, hits);
                    continue;
                }

                if (group.Mask is not null)
                {
                    HitTestMasked(group, x, y, hits, depth + 1, enteredGroupId);
                    continue;
                }

                HitTestIn(group.Children, x, y, hits, depth + 1, enteredGroupId);
            }
            else if (shape.Contains(x, y))
            {
                hits.Add(shape);
            }
        }
    }

    // A mask group that is not entered is hit only where its content shows, and the content under the point stands for it. Entered, also
    // the clipped content is hit, and the mask comes after the content, so that a click on the content is not taken by the mask above it.
    private static void HitTestMasked(GroupShape masked, double x, double y, List<Shape> hits, int depth, Guid? enteredGroupId)
    {
        var isEntered = masked.Id == enteredGroupId;
        if (!isEntered && !MaskGeometry.Covers(masked, x, y))
        {
            return;
        }

        HitTestIn(masked.ContentChildren, x, y, hits, depth, enteredGroupId);

        // The base of a clip group is drawn, so it is hit also when the group is not entered.
        if (isEntered || masked.Mask!.Type == MaskType.Base)
        {
            HitTestIn([masked.MaskChild], x, y, hits, depth, enteredGroupId);
        }
    }

    // A live group that is not entered: nothing outside its result. Inside it the visible children under the point are returned, topmost
    // first, so the click maps to the group. If a point on the edge of the result lies in no child (the result is fitted within a tolerance), the
    // lowest visible child stands for it.
    private static void HitTestLive(GroupShape live, double x, double y, List<Shape> hits)
    {
        if (!LiveShapeGeometry.Contains(live, x, y))
        {
            return;
        }

        var first = hits.Count;
        for (var i = live.Children.Length - 1; i >= 0; i--)
        {
            if (live.Children[i].IsVisible && live.Children[i].Contains(x, y))
            {
                hits.Add(live.Children[i]);
            }
        }

        if (hits.Count == first && live.Children.FirstOrDefault(child => child.IsVisible) is { } lowest)
        {
            hits.Add(lowest);
        }
    }

    // A generator that is not entered is hit where a copy is drawn, and its lowest source stands for it. Without a visible source nothing is
    // drawn, and its box keeps it selectable.
    private static void HitTestGenerator(GroupShape generator, double x, double y, List<Shape> hits)
    {
        var lowest = generator.Children.FirstOrDefault(child => child.IsVisible);
        if (lowest is null)
        {
            var box = generator.Bounds;
            if (x >= box.X && x <= box.X + box.Width && y >= box.Y && y <= box.Y + box.Height)
            {
                hits.Add(FirstLeaf(generator.Children[0]));
            }
        }
        else if (GeneratorCopies.Contains(generator, x, y))
        {
            hits.Add(FirstLeaf(lowest));
        }
    }

    // Like a generator: hit where the result is drawn, and the lowest visible source stands for it.
    private static void HitTestMirror(GroupShape mirror, double x, double y, List<Shape> hits)
    {
        var lowest = mirror.Children.FirstOrDefault(child => child.IsVisible);
        if (lowest is null)
        {
            var box = mirror.Bounds;
            if (x >= box.X && x <= box.X + box.Width && y >= box.Y && y <= box.Y + box.Height)
            {
                hits.Add(FirstLeaf(mirror.Children[0]));
            }
        }
        else if (MirrorGeometry.ShapeAt(mirror, x, y) is not null)
        {
            hits.Add(FirstLeaf(lowest));
        }
    }

    private static Shape FirstLeaf(Shape shape) => shape is GroupShape group ? FirstLeaf(group.Children[0]) : shape;
}
