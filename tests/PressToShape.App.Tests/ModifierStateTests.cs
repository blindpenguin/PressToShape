using System;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class ModifierStateTests
{
    private readonly FakeTime _time = new();

    [Fact]
    public void Press_WhileHeld_IsOnAndReleasedAfterALongHoldIsOff()
    {
        var state = new ModifierState(_time);

        state.Press(ModifierType.Shift);
        Assert.True(state.IsShift);
        Assert.False(state.IsAlt);
        _time.Pass(401);
        state.Release(ModifierType.Shift);

        Assert.False(state.IsShift);
    }

    [Fact]
    public void Release_AfterATap_LocksUntilTheNextAction()
    {
        var state = new ModifierState(_time);

        Tap(state, ModifierType.Alt);
        Assert.True(state.IsAlt);
        state.ActionEnded();

        Assert.False(state.IsAlt);
    }

    [Fact]
    public void Release_AfterASecondTap_Unlocks()
    {
        var state = new ModifierState(_time);

        Tap(state, ModifierType.Shift);
        Tap(state, ModifierType.Shift);

        Assert.False(state.IsShift);
    }

    [Fact]
    public void Release_AfterAnActionDuringTheHold_DoesNotLock()
    {
        var state = new ModifierState(_time);

        state.Press(ModifierType.Shift);
        state.ActionEnded();
        Assert.True(state.IsShift);
        state.Release(ModifierType.Shift);

        Assert.False(state.IsShift);
    }

    [Fact]
    public void Cancel_OfAHeldButton_TurnsItOffWithoutLocking()
    {
        var state = new ModifierState(_time);

        state.Press(ModifierType.Shift);
        state.Cancel(ModifierType.Shift);

        Assert.False(state.IsShift);
    }

    [Fact]
    public void Clear_WithBothOn_TurnsBothOffAndReportsOnce()
    {
        var state = new ModifierState(_time);
        Tap(state, ModifierType.Shift);
        state.Press(ModifierType.Alt);
        var changes = 0;
        state.Changed += (_, _) => changes++;

        state.Clear();

        Assert.False(state.IsShift || state.IsAlt);
        Assert.Equal(1, changes);
    }

    [Theory]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void ActionStarted_AfterAHoldThatJustEnded_KeepsItForTheAction(int milliseconds, bool kept)
    {
        var state = new ModifierState(_time);
        state.Press(ModifierType.Shift);
        _time.Pass(600);
        state.Release(ModifierType.Shift);
        _time.Pass(milliseconds);

        state.ActionStarted();

        Assert.Equal(kept, state.IsShift);
        state.ActionEnded();
        Assert.False(state.IsShift);
    }

    [Fact]
    public void ActionCancelled_WithAKeptHold_EndsItAndKeepsALock()
    {
        var state = new ModifierState(_time);
        Tap(state, ModifierType.Alt);
        state.Press(ModifierType.Shift);
        state.Cancel(ModifierType.Shift);
        state.ActionStarted();
        Assert.True(state.IsShift);

        state.ActionCancelled();

        Assert.False(state.IsShift);
        Assert.True(state.IsAlt);
    }

    private static void Tap(ModifierState state, ModifierType type)
    {
        state.Press(type);
        state.Release(type);
    }

    private sealed class FakeTime : TimeProvider
    {
        private long _now;

        public override long TimestampFrequency => 1000;

        public override long GetTimestamp() => _now;

        public void Pass(int milliseconds) => _now += milliseconds;
    }
}
