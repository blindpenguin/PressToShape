using System;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class AutosaveScheduleTests
{
    private static TimeSpan At(double seconds) => TimeSpan.FromSeconds(seconds);

    [Fact]
    public void IsDue_NoChange_IsFalse() => Assert.False(new AutosaveSchedule().IsDue(At(100)));

    [Fact]
    public void IsDue_TenQuietSeconds_IsTrue()
    {
        var schedule = new AutosaveSchedule();
        schedule.Changed(At(1));

        Assert.False(schedule.IsDue(At(10.9)));
        Assert.True(schedule.IsDue(At(11)));
    }

    [Fact]
    public void IsDue_ChangesKeepComing_IsTrueAfterThirtySeconds()
    {
        var schedule = new AutosaveSchedule();
        for (var second = 0; second <= 29; second += 5)
        {
            schedule.Changed(At(second));
        }

        Assert.False(schedule.IsDue(At(29)));
        Assert.True(schedule.IsDue(At(30)));
    }

    [Fact]
    public void Reset_AfterAChange_IsNotDue()
    {
        var schedule = new AutosaveSchedule();
        schedule.Changed(At(0));
        schedule.Reset();

        Assert.False(schedule.IsDue(At(100)));
    }
}
