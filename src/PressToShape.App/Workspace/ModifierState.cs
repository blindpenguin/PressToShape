using System;

namespace PressToShape.App.Workspace;

/// <summary>
/// What the on-screen Shift and Alt buttons say. A button is on while a finger rests on it. A short tap locks it until the next canvas action
/// ends, or until it is tapped again.
/// </summary>
/// <remarks>
/// Some tablets report a resting finger as lifted the moment the pen touches down. So a hold that ended just before an action began
/// counts for that action.
/// </remarks>
internal sealed class ModifierState
{
    // A longer press is a hold, also when nothing was done with it.
    private static readonly TimeSpan TapTime = TimeSpan.FromMilliseconds(400);

    // Between the finger that a tablet takes away and the pen that lands, some 20 ms were measured.
    private static readonly TimeSpan CutOffTime = TimeSpan.FromMilliseconds(100);

    private readonly TimeProvider _time;
    private Button _shift;
    private Button _alt;

    public ModifierState(TimeProvider? time = null)
    {
        _time = time ?? TimeProvider.System;
    }

    /// <summary>Raised after <see cref="IsShift"/> or <see cref="IsAlt"/> changed.</summary>
    public event EventHandler? Changed;

    public bool IsShift => _shift.IsOn;

    public bool IsAlt => _alt.IsOn;

    /// <summary>A finger went down on the button. A second finger on the same button counts for nothing.</summary>
    public void Press(ModifierType type) => Update(() =>
    {
        ref var button = ref Of(type);
        if (!button.IsHeld)
        {
            button = button with { IsHeld = true, IsUsed = false, PressedAt = _time.GetTimestamp() };
        }
    });

    /// <summary>The finger went up.</summary>
    public void Release(ModifierType type) => Update(() =>
    {
        ref var button = ref Of(type);
        if (!button.IsHeld)
        {
            return;
        }

        var tapped = !button.IsUsed && _time.GetElapsedTime(button.PressedAt) <= TapTime;
        button = button with { IsHeld = false, IsLocked = tapped && !button.IsLocked, EndedAt = _time.GetTimestamp() };
    });

    /// <summary>The system took the finger away: the hold ends and nothing gets locked.</summary>
    public void Cancel(ModifierType type) => Update(() =>
    {
        ref var button = ref Of(type);
        if (button.IsHeld)
        {
            button = button with { IsHeld = false, EndedAt = _time.GetTimestamp() };
        }
    });

    /// <summary>An action on the canvas begins: a hold that ended just now is kept for it.</summary>
    public void ActionStarted() => Update(() =>
    {
        _shift = Carried(_shift);
        _alt = Carried(_alt);
    });

    /// <summary>The action was dropped without an effect: a kept hold ends, and locks stay for the next one.</summary>
    public void ActionCancelled() => Update(() =>
    {
        _shift = _shift with { IsCarried = false };
        _alt = _alt with { IsCarried = false };
    });

    /// <summary>An action on the canvas ended: locks are used up, and a button that is still held was used.</summary>
    public void ActionEnded() => Update(() =>
    {
        _shift = _shift with { IsLocked = false, IsUsed = true, IsCarried = false, EndedAt = null };
        _alt = _alt with { IsLocked = false, IsUsed = true, IsCarried = false, EndedAt = null };
    });

    /// <summary>Turns everything off.</summary>
    public void Clear() => Update(() => (_shift, _alt) = (default, default));

    private Button Carried(Button button) =>
        button with { IsCarried = button.EndedAt is { } ended && _time.GetElapsedTime(ended) <= CutOffTime };

    private ref Button Of(ModifierType type) => ref type == ModifierType.Shift ? ref _shift : ref _alt;

    private void Update(Action change)
    {
        var before = (IsShift, IsAlt);
        change();
        if (before != (IsShift, IsAlt))
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    private readonly record struct Button(bool IsHeld, bool IsLocked, bool IsUsed, long PressedAt, bool IsCarried, long? EndedAt)
    {
        public bool IsOn => IsHeld || IsLocked || IsCarried;
    }
}
