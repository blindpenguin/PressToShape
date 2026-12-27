using System;
using System.IO;
using System.Security;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// Keeps the open drawing of the gallery saved. A tick about once a second looks for changes, and <see cref="AutosaveSchedule"/> says when
/// they are written. A new drawing gets its place in the library with its first change. All members are called on the UI context; writing
/// runs on a pool thread, and an older write never replaces a newer one.
/// </summary>
internal sealed class DrawingSaver
{
    private readonly EditorState _state;
    private readonly IDrawingLibrary _library;
    private readonly ITextMeasurer? _measurer;
    private readonly TimeProvider _time;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly AutosaveSchedule _schedule = new();
    private readonly long _start;

    private Target? _target;
    private Task<bool> _writing = Task.FromResult(true);

    public DrawingSaver(EditorState state, IDrawingLibrary library, ITextMeasurer? measurer, TimeProvider time, IMessageDialogs messages, ILocalizer localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _library = library ?? throw new ArgumentNullException(nameof(library));
        _measurer = measurer;
        _time = time ?? throw new ArgumentNullException(nameof(time));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _start = _time.GetTimestamp();
    }

    /// <summary>Whether a drawing is open.</summary>
    public bool IsActive => _target is not null;

    /// <summary>The open drawing, or <c>null</c> when none is open or it was not stored yet.</summary>
    public Guid? Id => _target?.Id;

    /// <summary>The name of the open drawing, or <c>null</c> when none is open.</summary>
    public string? Name => _target?.Name;

    /// <summary>Whether the open drawing has changes that are not written.</summary>
    public bool HasUnsaved => _target is { } target && Current() != target.Written;

    private TimeSpan Now => _time.GetElapsedTime(_start);

    /// <summary>The editor now shows this drawing, as it is stored. <paramref name="id"/> is <c>null</c> for a new one.</summary>
    public void Start(Guid? id, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _schedule.Reset();
        var current = Current();
        _target = new Target(id, name) { Written = current, Seen = current };
    }

    /// <summary>No drawing is open any more. What was not saved is dropped.</summary>
    public void Stop()
    {
        _schedule.Reset();
        _target = null;
    }

    /// <summary>Looks for changes and writes them when they are due.</summary>
    public async Task TickAsync()
    {
        if (_target is not { } target)
        {
            return;
        }

        var current = Current();
        if (current == target.Written)
        {
            _schedule.Reset();
        }
        else
        {
            if (current != target.Seen)
            {
                target.Seen = current;
                _schedule.Changed(Now);
            }

            if (_schedule.IsDue(Now) && _writing.IsCompleted)
            {
                await WriteAsync(target);
            }
        }

        await ReportFailureAsync(target);
    }

    /// <summary>Writes what is not saved yet, without waiting for the schedule. The result is whether everything is saved now.</summary>
    public async Task<bool> SaveNowAsync()
    {
        if (_target is not { } target)
        {
            return true;
        }

        await _writing;
        var saved = Current() == target.Written || await WriteAsync(target);
        await ReportFailureAsync(target);
        return saved;
    }

    /// <summary>Writes what is not saved yet before returning. For the moment the system may end the app.</summary>
    public void FlushNow()
    {
        if (_target is { } target && Current() != target.Written)
        {
            var write = Prepare(target);
            if (!write())
            {
                Failed(target);
            }
        }
    }

    // A text that is still being typed counts only once it would change the drawing.
    private (Document Document, TextShape? Text) Current() =>
        (_state.History.Current, _state.TextEdit is { Outcome: not TextEditOutcome.None } edit ? edit.Text : null);

    private async Task<bool> WriteAsync(Target target)
    {
        var write = Prepare(target);
        _writing = Task.Run(write);
        var written = await _writing;
        if (!written)
        {
            Failed(target);
        }

        return written;
    }

    // Everything that reads the editor happens here, on the calling context. What is returned only writes.
    private Func<bool> Prepare(Target target)
    {
        var document = TextEditResult.Snapshot(_state, _measurer);
        var sequence = ++target.Issued;
        target.Written = Current();
        target.Seen = target.Written;
        _schedule.Reset();
        return () =>
        {
            lock (target)
            {
                if (sequence < target.Applied)
                {
                    return true;
                }

                try
                {
                    var bytes = ProjectFile.TryWrite(document);
                    target.TooLarge = bytes is null;
                    if (bytes is null)
                    {
                        return false;
                    }

                    if (target.Id is { } id)
                    {
                        _library.Write(id, bytes);
                    }
                    else
                    {
                        target.Id = _library.Create(target.Name, bytes);
                    }

                    target.Applied = sequence;
                    return true;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException or SecurityException)
                {
                    return false;
                }
            }
        };
    }

    // The stored version is still there. The change is due again after the usual times.
    private void Failed(Target target)
    {
        target.Written = default;
        target.FailurePending = true;
        _schedule.Changed(Now);
    }

    // One dialog for each opened drawing, and not in the middle of a drag.
    private async Task ReportFailureAsync(Target target)
    {
        if (!target.FailurePending || target.FailureReported || _state.IsDragInProgress)
        {
            return;
        }

        target.FailureReported = true;
        await _messages.ShowErrorAsync(target.TooLarge
            ? _localizer.T("The drawing is too large to be saved. The last saved version is kept.")
            : _localizer.T("The drawing could not be saved. The last saved version is kept."));
    }

    private sealed class Target(Guid? id, string name)
    {
        public Guid? Id { get; set; } = id;

        // Whether the last failed write was one of a drawing that is over the limits of a file.
        public bool TooLarge { get; set; }

        public string Name { get; } = name;

        public (Document? Document, TextShape? Text) Written { get; set; }

        public (Document? Document, TextShape? Text) Seen { get; set; }

        public long Issued { get; set; }

        public long Applied { get; set; }

        public bool FailurePending { get; set; }

        public bool FailureReported { get; set; }
    }
}
