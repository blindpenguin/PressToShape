using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// What the canvas draws for live shapes (see <see cref="GroupShape.IsLive"/>). A small live shape is computed on the spot. A large one
/// (see <see cref="LiveShapeGeometry.IsLarge"/>) is computed off the UI thread: until the new result is ready the last good one is still
/// shown, and a newer change cancels the run of an older one. A result that cannot be computed keeps the last good one too, and is
/// reported once. All members must be called on the UI thread. The events are raised on it as well.
/// </summary>
internal sealed class LiveShapeResults
{
    private readonly Func<Func<LiveResult>, Task<LiveResult>> _background;
    private readonly Dictionary<Guid, PathShape> _lastGood = [];
    private readonly Dictionary<Guid, Run> _running = [];
    private readonly HashSet<Guid> _failed = [];

    /// <param name="background">Runs the work off the UI thread. Defaults to <see cref="Task.Run(Func{LiveResult})"/>, tests pass their own to control when the work ends.</param>
    public LiveShapeResults(Func<Func<LiveResult>, Task<LiveResult>>? background = null)
    {
        _background = background ?? (work => Task.Run(work));
    }

    /// <summary>Raised when a background run has finished, so a live shape has a new result and the canvas must be drawn again.</summary>
    public event EventHandler? Changed;

    /// <summary>Raised when <see cref="IsBusy"/> changes.</summary>
    public event EventHandler? BusyChanged;

    /// <summary>
    /// Raised once with the id of a live shape whose result cannot be computed (a number is not finite or the computation failed), until the
    /// shape works again. The last good result stays on the canvas.
    /// </summary>
    public event EventHandler<Guid>? Failed;

    /// <summary>Whether at least one live shape is being computed off the UI thread.</summary>
    public bool IsBusy => _running.Count > 0;

    /// <summary>
    /// The path to draw for the live shape, or <c>null</c> if there is none: the result is empty, or a large shape has no result yet and
    /// no earlier one. A large shape without a result starts a background run and gives the last good path of the same shape meanwhile.
    /// </summary>
    /// <param name="live">A live group.</param>
    public PathShape? PathFor(GroupShape live)
    {
        ArgumentNullException.ThrowIfNull(live);

        if (LiveShapeGeometry.Compute(live) is not { } result)
        {
            Start(live);
            return _lastGood.GetValueOrDefault(live.Id);
        }

        CancelOlderThan(live);
        if (result.Path is { } path)
        {
            _lastGood[live.Id] = path;
            _failed.Remove(live.Id);
            return path;
        }

        if (result.Failure == PathOperationFailure.Invalid)
        {
            if (_failed.Add(live.Id))
            {
                Failed?.Invoke(this, live.Id);
            }

            return _lastGood.GetValueOrDefault(live.Id);
        }

        // Empty: nothing to draw, and an earlier path would be wrong.
        _lastGood.Remove(live.Id);
        _failed.Remove(live.Id);
        return null;
    }

    /// <summary>Forgets everything about the live shapes that are not in the set (they are gone from the document) and cancels their runs.</summary>
    /// <param name="liveIds">The ids of the live shapes the document has now.</param>
    public void Retain(IReadOnlySet<Guid> liveIds)
    {
        ArgumentNullException.ThrowIfNull(liveIds);

        foreach (var id in new List<Guid>(_lastGood.Keys))
        {
            if (!liveIds.Contains(id))
            {
                _lastGood.Remove(id);
            }
        }

        _failed.RemoveWhere(id => !liveIds.Contains(id));
        foreach (var id in new List<Guid>(_running.Keys))
        {
            if (!liveIds.Contains(id))
            {
                Cancel(id);
            }
        }
    }

    private void Start(GroupShape live)
    {
        if (_running.TryGetValue(live.Id, out var current))
        {
            if (ReferenceEquals(current.Live, live))
            {
                return;
            }

            Cancel(live.Id);
        }

        var run = new Run(live, new CancellationTokenSource());
        _running[live.Id] = run;
        BusyChanged?.Invoke(this, EventArgs.Empty);
        _ = RunAsync(run);
    }

    private async Task RunAsync(Run run)
    {
        try
        {
            var token = run.Source.Token;
            var result = await _background(() => LiveShapeGeometry.ComputeNow(run.Live, token)).ConfigureAwait(true);
            if (!token.IsCancellationRequested)
            {
                LiveShapeGeometry.Prime(run.Live, result);
                Changed?.Invoke(this, EventArgs.Empty);
            }
        }
        catch (OperationCanceledException)
        {
            // A newer change took over, or the shape is gone.
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            // The work itself failed, which the geometry does not do. It is reported like a result that cannot be computed.
            if (_failed.Add(run.Live.Id))
            {
                Failed?.Invoke(this, run.Live.Id);
            }
        }
        finally
        {
            if (_running.TryGetValue(run.Live.Id, out var current) && ReferenceEquals(current, run))
            {
                _running.Remove(run.Live.Id);
                BusyChanged?.Invoke(this, EventArgs.Empty);
            }

            run.Source.Dispose();
        }
    }

    // A result for this instance exists, so a run for an older instance of the same shape is no longer needed.
    private void CancelOlderThan(GroupShape live)
    {
        if (_running.TryGetValue(live.Id, out var current) && !ReferenceEquals(current.Live, live))
        {
            Cancel(live.Id);
        }
    }

    private void Cancel(Guid id)
    {
        if (_running.Remove(id, out var run))
        {
            run.Source.Cancel();
            BusyChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private sealed record Run(GroupShape Live, CancellationTokenSource Source);
}
