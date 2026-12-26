using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// Simplify while its bar is open: the paths of the selection are tried out at a strength and shown on the canvas. The document only
/// changes with <see cref="ApplyAsync"/>. A change of the document, the selection or the tool closes the session.
/// </summary>
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The token source has no timer or wait handle; it is cancelled when the session ends.")]
internal sealed class SimplifySession
{
    /// <summary>The strength every session starts with: gentle, so the first preview barely changes the shape.</summary>
    public const double StartStrength = 0.15;

    // Paths with more nodes than this in total are simplified off the UI thread.
    private const int BackgroundNodeLimit = 2_000;

    private readonly EditorState _state;
    private readonly Func<Func<Dictionary<Guid, Shape>>, Task<Dictionary<Guid, Shape>>> _background;
    private List<PathShape> _paths = [];
    private Dictionary<Guid, Shape> _changed = [];
    private Document? _start;
    private CancellationTokenSource? _running;
    private Task _latest = Task.CompletedTask;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="background">Runs the work off the UI thread. Tests pass their own to control when it ends.</param>
    public SimplifySession(EditorState state, Func<Func<Dictionary<Guid, Shape>>, Task<Dictionary<Guid, Shape>>>? background = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _background = background ?? (work => Task.Run(work));

        // Lives as long as the state.
        _state.PropertyChanged += OnStateChanged;
    }

    /// <summary>Raised when the session opens or closes and when its numbers change.</summary>
    public event EventHandler? Changed;

    public bool IsOpen => _start is not null;

    /// <summary>From 0, the gentlest, to 1.</summary>
    public double Strength { get; private set; } = StartStrength;

    public int NodesBefore { get; private set; }

    /// <summary>The nodes of the shown result.</summary>
    public int NodesAfter { get; private set; }

    /// <summary>Whether a path is selected, also inside a selected group, that is shown and not locked, and no drag is going on.</summary>
    public bool CanStart => !_state.IsDragInProgress && PathShapeOperations.ReversibleShapeIds(_state.Document, _state.SelectedShapeIds).Count > 0;

    /// <summary>Opens the session for the selected paths and shows the first result.</summary>
    public Task StartAsync()
    {
        if (!CanStart)
        {
            return Task.CompletedTask;
        }

        _start = _state.Document;
        _paths = [.. PathShapeOperations.ReversibleShapeIds(_start, _state.SelectedShapeIds).Select(id => (PathShape)_start.FindShape(id)!.Shape)];
        NodesBefore = NodesAfter = _paths.Sum(path => path.NodeCount);
        return SetStrengthAsync(StartStrength);
    }

    /// <summary>Tries the strength. Of several calls that overlap only the last one is shown.</summary>
    public Task SetStrengthAsync(double strength)
    {
        if (!IsOpen)
        {
            return Task.CompletedTask;
        }

        Strength = Math.Clamp(strength, 0, 1);
        _running?.Cancel();
        _running = new CancellationTokenSource();
        return _latest = ComputeAsync(Strength, _running.Token);
    }

    /// <summary>Makes the shown result the drawing, as one step, and closes. Nothing is recorded if no node is removed.</summary>
    public async Task ApplyAsync()
    {
        var start = _start;
        await _latest.ConfigureAwait(true);
        if (start is null || !ReferenceEquals(start, _start))
        {
            return;
        }

        var changed = _changed;
        Close();
        if (changed.Count > 0)
        {
            _state.Edit(HistoryStepType.SimplifyPath, document => document.UpdateShapes(changed));
        }
    }

    /// <summary>Closes the session without a change.</summary>
    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        _running?.Cancel();
        _running = null;
        _latest = Task.CompletedTask;
        _start = null;
        _paths = [];
        _changed = [];
        _state.PreviewDocument = null;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private async Task ComputeAsync(double strength, CancellationToken cancellationToken)
    {
        var paths = _paths;
        Dictionary<Guid, Shape> Work() => paths
            .Select(path => (Before: path, After: PathSimplifier.Simplify(path, strength, cancellationToken)))
            .Where(pair => !ReferenceEquals(pair.Before, pair.After))
            .ToDictionary(pair => pair.Before.Id, pair => (Shape)pair.After);

        Dictionary<Guid, Shape> changed;
        try
        {
            changed = NodesBefore > BackgroundNodeLimit ? await _background(Work).ConfigureAwait(true) : Work();
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        _changed = changed;
        NodesAfter = paths.Sum(path => changed.TryGetValue(path.Id, out var simple) ? ((PathShape)simple).NodeCount : path.NodeCount);
        _state.PreviewDocument = changed.Count == 0 ? null : _start!.UpdateShapes(changed);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorState.Document) or nameof(EditorState.SelectedShapeIds) or nameof(EditorState.ActiveTool))
        {
            Close();
        }
    }
}
