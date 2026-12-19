using System;

namespace PressToShape.App.Workspace;

/// <summary>
/// When a recovery copy is due: after a quiet time without changes, or after a longest wait since the oldest change that is not written yet.
/// Pure: it is fed with timestamps and owns no timer.
/// </summary>
internal sealed class AutosaveSchedule
{
    /// <summary>How long no change must come before the copy is written.</summary>
    public static readonly TimeSpan Quiet = TimeSpan.FromSeconds(10);

    /// <summary>The longest a change waits while further changes keep coming.</summary>
    public static readonly TimeSpan Longest = TimeSpan.FromSeconds(30);

    private TimeSpan? _oldest;
    private TimeSpan _latest;

    /// <summary>A change was seen at this time.</summary>
    public void Changed(TimeSpan now)
    {
        _oldest ??= now;
        _latest = now;
    }

    /// <summary>Everything seen so far is written, or does not need to be.</summary>
    public void Reset() => _oldest = null;

    /// <summary>Whether a copy should be written now.</summary>
    public bool IsDue(TimeSpan now) => _oldest is { } oldest && (now - _latest >= Quiet || now - oldest >= Longest);
}
