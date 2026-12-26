using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace PressToShape.Core.Shapes;

/// <summary>
/// One run of connected nodes in document units, in the frame of the path before its rotation. Used to build and edit a
/// <see cref="PathShape"/>, which stores its sub-paths as fractions of its box (<see cref="SubPath"/>). Immutable by convention: the list is not changed.
/// </summary>
public sealed record DocumentSubPath
{
    private readonly ImmutableArray<WidthPoint> _widths = [];

    /// <summary>Creates a sub-path.</summary>
    /// <param name="nodes">The nodes in drawing order, at least two.</param>
    /// <param name="isClosed">Whether the last node connects back to the first one.</param>
    /// <exception cref="ArgumentException">There are fewer than two nodes.</exception>
    public DocumentSubPath(IReadOnlyList<DocumentNode> nodes, bool isClosed = false)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        if (nodes.Count < 2)
        {
            throw new ArgumentException("A path needs at least two nodes.", nameof(nodes));
        }

        Nodes = nodes;
        IsClosed = isClosed;
    }

    /// <summary>The same nodes, closed or open. Opening drops the width points on the closing segment.</summary>
    public DocumentSubPath WithClosed(bool isClosed) =>
        new(Nodes, isClosed) { Widths = WidthRemap.Fit(Widths, isClosed ? Nodes.Count : Nodes.Count - 1, isClosed) };

    /// <summary>The nodes in drawing order, at least two.</summary>
    public IReadOnlyList<DocumentNode> Nodes { get; }

    /// <summary>Whether the last node connects back to the first one.</summary>
    public bool IsClosed { get; }

    /// <summary>The places where the stroke has its own width, in order. Empty for an even stroke.</summary>
    /// <exception cref="ArgumentException">A point is off the line, out of order, or there are too many.</exception>
    public ImmutableArray<WidthPoint> Widths
    {
        get => _widths;
        init => _widths = WidthPoint.Checked(value, IsClosed ? Nodes.Count : Nodes.Count - 1, IsClosed);
    }
}
