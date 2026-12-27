using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using PressToShape.Core.Documents;
using PressToShape.Core.Sketching;

namespace PressToShape.Core.History;

/// <summary>
/// The undo and redo history of a document, kept as snapshots. Documents are immutable and share unchanged layers,
/// so a snapshot costs little. At most <see cref="MaxSteps"/> + 1 documents are kept. The pixels of sketches are the exception, so
/// old steps are also dropped when the tiles of all kept documents take more than a budget.
/// </summary>
public sealed class DocumentHistory
{
    /// <summary>The number of steps that can be undone when nothing else is given.</summary>
    public const int DefaultMaxSteps = 100;

    /// <summary>The most bytes the sketch tiles of all kept documents take when nothing else is given.</summary>
    public const long DefaultSketchBudget = 256L * 1024 * 1024;

    private readonly long _sketchBudget;

    // _snapshots[0] is the start state, _snapshots[i] is the state after _steps[i - 1].
    private readonly List<Document> _snapshots;
    private readonly List<HistoryStepType> _steps = [];

    /// <summary>Creates a history that starts at the given document.</summary>
    /// <param name="start">The first state. It cannot be undone to anything before.</param>
    /// <param name="maxSteps">The most steps that are kept. At least 1.</param>
    /// <param name="sketchBudget">The most bytes of sketch tiles that are kept, each tile counted once. The last step is kept anyway.</param>
    public DocumentHistory(Document start, int maxSteps = DefaultMaxSteps, long sketchBudget = DefaultSketchBudget)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxSteps, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(sketchBudget);

        _sketchBudget = sketchBudget;

        MaxSteps = maxSteps;
        _snapshots = [start];
        Steps = _steps.AsReadOnly();
    }

    /// <summary>The most steps that are kept.</summary>
    public int MaxSteps { get; }

    /// <summary>The document at the current position.</summary>
    public Document Current => _snapshots[CurrentIndex];

    /// <summary>The current position: 0 is the start state, k is the state after the k-th kept step.</summary>
    public int CurrentIndex { get; private set; }

    /// <summary>The kept steps, oldest first. Step i led from state i to state i + 1. A live view, not a copy.</summary>
    public IReadOnlyList<HistoryStepType> Steps { get; }

    /// <summary>Whether there is a step before the current position.</summary>
    public bool CanUndo => CurrentIndex > 0;

    /// <summary>Whether there is a step after the current position.</summary>
    public bool CanRedo => CurrentIndex < _steps.Count;

    /// <summary>
    /// Adds a step that leads to <paramref name="after"/> and makes it current. Steps that could have been redone are dropped.
    /// The oldest steps are dropped if there are more than <see cref="MaxSteps"/>.
    /// </summary>
    /// <returns><c>false</c> and no change if <paramref name="after"/> is the current document instance, because nothing changed.</returns>
    public bool Record(HistoryStepType type, Document after)
    {
        ArgumentNullException.ThrowIfNull(after);

        if (ReferenceEquals(after, Current))
        {
            return false;
        }

        _snapshots.RemoveRange(CurrentIndex + 1, _snapshots.Count - CurrentIndex - 1);
        _steps.RemoveRange(CurrentIndex, _steps.Count - CurrentIndex);
        _snapshots.Add(after);
        _steps.Add(type);
        CurrentIndex++;

        DropOldest(Math.Max(_steps.Count - MaxSteps, 0));
        DropOldest(OverBudget());
        return true;
    }

    /// <summary>
    /// Like <see cref="Record"/>, but if the last step has the same type and nothing can be redone, that step is extended:
    /// its result becomes <paramref name="after"/> and no new step is added. For changes that repeat, such as a held arrow key.
    /// </summary>
    /// <returns><c>false</c> and no change if <paramref name="after"/> is the current document instance.</returns>
    public bool RecordOrExtend(HistoryStepType type, Document after)
    {
        ArgumentNullException.ThrowIfNull(after);

        if (ReferenceEquals(after, Current))
        {
            return false;
        }

        if (CurrentIndex > 0 && !CanRedo && _steps[CurrentIndex - 1] == type)
        {
            _snapshots[CurrentIndex] = after;
            DropOldest(OverBudget());
            return true;
        }

        return Record(type, after);
    }

    /// <summary>Goes one step back.</summary>
    /// <returns>The new current document, or <c>null</c> if there is nothing to undo.</returns>
    public Document? Undo() => CanUndo ? MoveTo(CurrentIndex - 1) : null;

    /// <summary>Goes one step forward.</summary>
    /// <returns>The new current document, or <c>null</c> if there is nothing to redo.</returns>
    public Document? Redo() => CanRedo ? MoveTo(CurrentIndex + 1) : null;

    /// <summary>Goes to the state at the given position (see <see cref="CurrentIndex"/>).</summary>
    /// <returns>The new current document, or <c>null</c> if the index is out of range or already current.</returns>
    public Document? JumpTo(int index) =>
        index < 0 || index >= _snapshots.Count || index == CurrentIndex ? null : MoveTo(index);

    /// <summary>Forgets all steps and starts again at the given document.</summary>
    public void Reset(Document start)
    {
        ArgumentNullException.ThrowIfNull(start);

        _snapshots.Clear();
        _snapshots.Add(start);
        _steps.Clear();
        CurrentIndex = 0;
    }

    private void DropOldest(int count)
    {
        _snapshots.RemoveRange(0, count);
        _steps.RemoveRange(0, count);
        CurrentIndex -= count;
    }

    // How many of the oldest steps do not fit the budget. Counted from the newest document back, so shared tiles count where they are
    // used last. Nothing can be redone when this is asked.
    private int OverBudget()
    {
        var tiles = new HashSet<SketchTile>(ReferenceEqualityComparer.Instance);
        var rasters = new HashSet<ImmutableDictionary<TilePosition, SketchTile>>(ReferenceEqualityComparer.Instance);
        var bytes = 0L;
        for (var i = _snapshots.Count - 1; i >= 0; i--)
        {
            foreach (var layer in _snapshots[i].Layers)
            {
                // Layers that did not change share their tiles as a whole, which saves looking at each.
                if (layer.Sketch is { } sketch && rasters.Add(sketch.Raster.Tiles))
                {
                    foreach (var tile in sketch.Raster.Tiles.Values)
                    {
                        if (tiles.Add(tile))
                        {
                            bytes += SketchTile.ByteCount;
                        }
                    }
                }
            }

            if (bytes > _sketchBudget)
            {
                return Math.Min(i + 1, _steps.Count - 1);
            }
        }

        return 0;
    }

    private Document MoveTo(int index)
    {
        CurrentIndex = index;
        return _snapshots[index];
    }
}
