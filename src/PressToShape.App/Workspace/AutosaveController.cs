using System;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// Keeps the recovery copy of one editor up to date. A tick about once a second looks for changes; a copy is written when
/// <see cref="AutosaveSchedule"/> says so and removed when nothing is unsaved. All members are called on the UI context. Serializing and
/// writing run on a pool thread, and an older write never undoes a newer write or delete.
/// </summary>
internal sealed class AutosaveController : IDisposable
{
    private readonly EditorState _state;
    private readonly DocumentSession _session;
    private readonly IRecoverySlot _slot;
    private readonly AutosavePreferences _preferences;
    private readonly ITextMeasurer? _measurer;
    private readonly TimeProvider _time;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly AutosaveSchedule _schedule = new();
    private readonly long _start;
    private readonly object _gate = new();

    private long _issued;
    private long _applied;
    // What the last tick saw, or null when there is nothing to compare with, so that the next unsaved state counts as a change.
    private (Document Document, TextShape? Text)? _seen;
    private (Document Document, TextShape? Text)? _written;
    private bool _mayHaveCopy;
    private bool _stopped;
    private bool _failurePending;
    private bool _failureReported;

    public AutosaveController(
        EditorState state,
        DocumentSession session,
        IRecoverySlot slot,
        AutosavePreferences preferences,
        ITextMeasurer? measurer,
        TimeProvider time,
        IMessageDialogs messages,
        ILocalizer localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _slot = slot ?? throw new ArgumentNullException(nameof(slot));
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        _measurer = measurer;
        _time = time ?? throw new ArgumentNullException(nameof(time));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _start = _time.GetTimestamp();
        _session.PropertyChanged += OnSessionChanged;
        _preferences.Changed += OnPreferenceChanged;
    }

    private bool HasUnsavedWork =>
        !_session.IsSaved(_state.History.Current) || _state.TextEdit is { Outcome: not TextEditOutcome.None };

    private TimeSpan Now => _time.GetElapsedTime(_start);

    /// <summary>Looks for changes, and writes or removes the copy as needed. The task ends when a write it started is done.</summary>
    public async Task TickAsync()
    {
        if (_stopped)
        {
            return;
        }

        if (!_preferences.Enabled || !HasUnsavedWork)
        {
            Remove();
        }
        else
        {
            var current = Current();
            if (current != _seen)
            {
                _seen = current;
                _schedule.Changed(Now);
            }

            if (current != _written && _schedule.IsDue(Now))
            {
                await WriteAsync();
            }
        }

        await ReportFailureAsync();
    }

    /// <summary>Writes the copy now if there is unsaved work, without waiting for the schedule. The result is whether a copy is on disk now.</summary>
    public Task<bool> WriteNowAsync() => !_stopped && _preferences.Enabled && HasUnsavedWork ? WriteAsync() : Task.FromResult(false);

    /// <summary>Writes what is not yet in the copy before returning. For the moment the system may end the app.</summary>
    public void FlushNow()
    {
        if (_stopped || !_preferences.Enabled || !HasUnsavedWork || Current() == _written)
        {
            return;
        }

        var (write, sequence) = Prepare();
        if (!TryRun(sequence, write))
        {
            Failed();
        }
    }

    /// <summary>The drawing is saved or given up and the app ends: the copy is removed and no more are written.</summary>
    public void Stop()
    {
        Remove();
        _stopped = true;
        _slot.Dispose();
    }

    public void Dispose()
    {
        _stopped = true;
        _session.PropertyChanged -= OnSessionChanged;
        _preferences.Changed -= OnPreferenceChanged;
        _slot.Dispose();
    }

    private (Document Document, TextShape? Text) Current() => (_state.History.Current, _state.TextEdit?.Text);

    private async Task<bool> WriteAsync()
    {
        var (write, sequence) = Prepare();
        var written = await Task.Run(() => TryRun(sequence, write));
        if (!written)
        {
            Failed();
        }

        return written;
    }

    // Everything that reads the editor happens here, on the calling context. What is returned only writes.
    private (Action Write, long Sequence) Prepare()
    {
        var document = TextEditResult.Snapshot(_state, _measurer);
        var path = _session.Path;
        var header = new RecoveryHeader(_time.GetUtcNow(), path, path is null ? null : _session.DisplayName, _session.FileHash);

        _written = Current();
        _seen = _written;
        _mayHaveCopy = true;
        _schedule.Reset();
        return (() => _slot.Write(RecoveryFile.Write(document, header)), ++_issued);
    }

    private bool TryRun(long sequence, Action action)
    {
        lock (_gate)
        {
            if (sequence < _applied)
            {
                return true;
            }

            _applied = sequence;
            try
            {
                action();
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or NotSupportedException or ArgumentException or SecurityException)
            {
                return false;
            }
        }
    }

    // The previous copy is still there. The change is due again after the usual times.
    private void Failed()
    {
        _written = null;
        _failurePending = true;
        _schedule.Changed(Now);
    }

    private void Remove()
    {
        _schedule.Reset();
        _written = null;
        _seen = null;
        if (!_mayHaveCopy)
        {
            return;
        }

        _mayHaveCopy = false;
        TryRun(++_issued, _slot.Delete);
    }

    // One dialog per run, and not in the middle of a drag.
    private async Task ReportFailureAsync()
    {
        if (!_failurePending || _failureReported || _state.IsDragInProgress)
        {
            return;
        }

        _failureReported = true;
        await _messages.ShowErrorAsync(_localizer.T("The recovery copy could not be written. Unsaved work is not protected right now."));
    }

    private void OnSessionChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Saving, New and Open end with a saved document: its copy goes at once.
        if (e.PropertyName == nameof(DocumentSession.IsDirty) && !HasUnsavedWork)
        {
            Remove();
        }
    }

    private void OnPreferenceChanged(object? sender, EventArgs e)
    {
        if (!_preferences.Enabled)
        {
            Remove();
        }
    }
}
