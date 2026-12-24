using System;
using System.Collections.Immutable;
using PressToShape.Core.Generators;
using PressToShape.Core.Geometry;
using PressToShape.Core.Mirroring;

namespace PressToShape.Core.Shapes;

/// <summary>
/// A group of shapes that is selected, moved and styled as one. Children keep their own document coordinates, so a group has no
/// transform. Its box is the union of the rotated bounds of its children, always upright (<see cref="Shape.Rotation"/> is 0), and
/// follows <see cref="Children"/> by itself. Do not set the box or the rotation of a group: change its children. Do not set the
/// appearance of a normal group either (a live group has its own, see <see cref="IsLive"/>).
/// Immutable: change it with <c>with</c>.
/// </summary>
public sealed record GroupShape : Shape
{
    /// <summary>The most children a live group may have.</summary>
    public const int MaxLiveChildren = 1_000;

    /// <summary>
    /// The most nodes the children of a live group may have in all (a rectangle counts as 8 and an ellipse as 4, the most they have as
    /// paths), so a hostile file cannot make the result computation exhaust memory.
    /// </summary>
    public const int MaxLiveNodes = 100_000;

    private ImmutableArray<Shape> _children = ImmutableArray<Shape>.Empty;
    private readonly bool _isLive;
    private readonly GeneratorSettings? _generator;
    private readonly MirrorSettings? _mirror;

    /// <summary>
    /// Whether this is a live shape: the visible children are combined from the bottom up, each with its
    /// <see cref="Shape.LiveOperation"/>, and the result is what is drawn, hit and exported, with the <see cref="Shape.Appearance"/> of the
    /// group itself. The children keep their own appearance, which is ignored. The children of a live group are rectangles, ellipses and
    /// closed paths. A live group is one leaf for <see cref="Shape.Leaves"/>.
    /// </summary>
    public bool IsLive
    {
        get => _isLive;
        init
        {
            RequireOneRole(value, _generator, _mirror);
            _isLive = value;
        }
    }

    /// <summary>
    /// The settings of a generator, or <c>null</c> for any other group. The children of a generator are its sources: what is drawn, hit
    /// and exported are the copies the settings make of them, and the box encloses those copies. Only the opacity of the
    /// <see cref="Shape.Appearance"/> of a generator is used. A generator is one leaf for <see cref="Shape.Leaves"/>. A group is not both
    /// live and a generator.
    /// </summary>
    public GeneratorSettings? Generator
    {
        get => _generator;
        init
        {
            RequireOneRole(_isLive, value, _mirror);
            _generator = value;
            var box = BoxOfGroup();
            X = box.X;
            Y = box.Y;
            Width = box.Width;
            Height = box.Height;
            Rotation = 0;
        }
    }

    /// <summary>
    /// The settings of a mirror, or <c>null</c> for any other group. The children of a mirror are its sources: what is drawn, hit and
    /// exported is what <see cref="MirrorGeometry"/> makes of them, and the box encloses that. Only the opacity of the
    /// <see cref="Shape.Appearance"/> of a mirror is used. A mirror is one leaf for <see cref="Shape.Leaves"/>. A group has at most one of
    /// the roles live shape, generator and mirror.
    /// </summary>
    public MirrorSettings? Mirror
    {
        get => _mirror;
        init
        {
            RequireOneRole(_isLive, _generator, value);
            _mirror = value;
            var box = BoxOfGroup();
            X = box.X;
            Y = box.Y;
            Width = box.Width;
            Height = box.Height;
            Rotation = 0;
        }
    }

    /// <summary>Whether this is a normal group: not a live shape, a generator or a mirror.</summary>
    public bool IsPlain => !_isLive && _generator is null && _mirror is null;

    /// <summary>The children in stacking order, bottom first. At least one, none null, nested groups allowed.</summary>
    public required ImmutableArray<Shape> Children
    {
        get => _children;
        init
        {
            if (value.IsDefaultOrEmpty)
            {
                throw new ArgumentException("A group needs at least one child.", nameof(Children));
            }

            foreach (var child in value)
            {
                if (child is null)
                {
                    throw new ArgumentException("A child must not be null.", nameof(Children));
                }
            }

            _children = value;
            var box = BoxOfGroup();
            X = box.X;
            Y = box.Y;
            Width = box.Width;
            Height = box.Height;
            Rotation = 0;
        }
    }

    /// <summary>Whether the point lies on a visible child. A hidden child is not hit.</summary>
    protected override bool ContainsLocal(double x, double y)
    {
        for (var i = _children.Length - 1; i >= 0; i--)
        {
            if (_children[i].IsVisible && _children[i].Contains(x, y))
            {
                return true;
            }
        }

        return false;
    }

    private static void RequireOneRole(bool isLive, GeneratorSettings? generator, MirrorSettings? mirror)
    {
        if ((isLive ? 1 : 0) + (generator is null ? 0 : 1) + (mirror is null ? 0 : 1) > 1)
        {
            throw new ArgumentException("A group can only be one of a live shape, a generator and a mirror.");
        }
    }

    // Used by both setters the box depends on, so their order does not matter. Without children there is no box yet.
    private Bounds BoxOfGroup()
    {
        if (_children.IsDefaultOrEmpty)
        {
            return new Bounds(0, 0, 0, 0);
        }

        if (_mirror is not null)
        {
            return MirrorGeometry.BoundsOf(_children, _mirror) ?? UnionOfBounds(_children);
        }

        return _generator is not null && GeneratorCopies.BoundsOf(_children, _generator) is { } copies ? copies : UnionOfBounds(_children);
    }

    private static Bounds UnionOfBounds(ImmutableArray<Shape> children)
    {
        var left = double.PositiveInfinity;
        var top = double.PositiveInfinity;
        var right = double.NegativeInfinity;
        var bottom = double.NegativeInfinity;
        foreach (var child in children)
        {
            var bounds = child.RotatedBounds;
            left = Math.Min(left, bounds.X);
            top = Math.Min(top, bounds.Y);
            right = Math.Max(right, bounds.X + bounds.Width);
            bottom = Math.Max(bottom, bounds.Y + bounds.Height);
        }

        return new Bounds(left, top, right - left, bottom - top);
    }
}
