using System;
using System.Collections.Immutable;
using PressToShape.Core.Generators;
using PressToShape.Core.Geometry;
using PressToShape.Core.Masking;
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
    private readonly MaskSettings? _mask;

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
            RequireOneRole(value, _generator, _mirror, _mask);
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
            RequireOneRole(_isLive, value, _mirror, _mask);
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
            RequireOneRole(_isLive, _generator, value, _mask);
            _mirror = value;
            var box = BoxOfGroup();
            X = box.X;
            Y = box.Y;
            Width = box.Width;
            Height = box.Height;
            Rotation = 0;
        }
    }

    /// <summary>
    /// The settings of a mask group, or <c>null</c> for any other group. The last child of a mask group is the mask, the others are its
    /// content, and there is at least one of each. The box is the visible area. Only the opacity of the <see cref="Shape.Appearance"/> of a
    /// mask group is used. A mask group is one leaf for <see cref="Shape.Leaves"/>. A group has at most one of the roles live shape,
    /// generator, mirror and mask group.
    /// </summary>
    public MaskSettings? Mask
    {
        get => _mask;
        init
        {
            RequireOneRole(_isLive, _generator, _mirror, value);
            _mask = value;
            var box = BoxOfGroup();
            X = box.X;
            Y = box.Y;
            Width = box.Width;
            Height = box.Height;
            Rotation = 0;
        }
    }

    /// <summary>
    /// The child of a mask group that limits the others: the bottom one of a clip group (<see cref="MaskType.Base"/>), otherwise the top
    /// one. Only for groups with a <see cref="Mask"/>.
    /// </summary>
    public Shape MaskChild => _mask?.Type == MaskType.Base ? _children[0] : _children[^1];

    /// <summary>The other children of a mask group, in stacking order. Only for groups with a <see cref="Mask"/>.</summary>
    public ImmutableArray<Shape> ContentChildren => _mask?.Type == MaskType.Base ? _children.RemoveAt(0) : _children.RemoveAt(_children.Length - 1);

    /// <summary>Whether this is a normal group: not a live shape, a generator, a mirror or a mask group.</summary>
    public bool IsPlain => !_isLive && _generator is null && _mirror is null && _mask is null;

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

    /// <summary>Whether the point lies on a visible child. A hidden child is not hit, and neither is what a mask cuts off.</summary>
    protected override bool ContainsLocal(double x, double y)
    {
        if (_mask is not null)
        {
            return MaskGeometry.Covers(this, x, y);
        }

        for (var i = _children.Length - 1; i >= 0; i--)
        {
            if (_children[i].IsVisible && _children[i].Contains(x, y))
            {
                return true;
            }
        }

        return false;
    }

    private static void RequireOneRole(bool isLive, GeneratorSettings? generator, MirrorSettings? mirror, MaskSettings? mask)
    {
        if ((isLive ? 1 : 0) + (generator is null ? 0 : 1) + (mirror is null ? 0 : 1) + (mask is null ? 0 : 1) > 1)
        {
            throw new ArgumentException("A group can only be one of a live shape, a generator, a mirror and a mask group.");
        }
    }

    // Used by both setters the box depends on, so their order does not matter. Without children there is no box yet.
    private Bounds BoxOfGroup()
    {
        if (_children.IsDefaultOrEmpty)
        {
            return new Bounds(0, 0, 0, 0);
        }

        if (_mask is not null)
        {
            return BoxOfMask(_mask);
        }

        if (_mirror is not null)
        {
            return MirrorGeometry.BoundsOf(_children, _mirror) ?? UnionOfBounds(_children);
        }

        return _generator is not null && GeneratorCopies.BoundsOf(_children, _generator) is { } copies ? copies : UnionOfBounds(_children);
    }

    // The visible area: where content and mask overlap, or all of the content if the mask does not limit it (inverted or hidden). Without
    // such an area the box of the mask keeps the group selectable. With fewer than two children there is no mask yet.
    private Bounds BoxOfMask(MaskSettings settings)
    {
        if (_children.Length < 2)
        {
            return UnionOfBounds(_children);
        }

        // A clip group shows nothing outside its base, and the base is what is drawn.
        if (settings.Type == MaskType.Base)
        {
            return MaskChild.RotatedBounds;
        }

        var mask = MaskChild;
        var visible = ContentChildren.RemoveAll(child => !child.IsVisible);
        if (visible.IsEmpty)
        {
            return mask.RotatedBounds;
        }

        var content = UnionOfBounds(visible);
        if (settings.Invert || !mask.IsVisible)
        {
            return content;
        }

        var area = mask.RotatedBounds;
        var left = Math.Max(content.X, area.X);
        var top = Math.Max(content.Y, area.Y);
        var right = Math.Min(content.X + content.Width, area.X + area.Width);
        var bottom = Math.Min(content.Y + content.Height, area.Y + area.Height);
        return right < left || bottom < top ? area : new Bounds(left, top, right - left, bottom - top);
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
