using System;
using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CrashReporterTests
{
    private readonly FakeCrashReportStore _store = new();

    [Fact]
    public void Crashed_Error_IsStoredAsEndingTheApp()
    {
        var error = new InvalidOperationException();

        new CrashReporter(_store).Crashed(error);

        Assert.Equal([(error, true)], _store.Written);
    }

    [Fact]
    public void Background_Error_IsStoredAsNotEndingTheApp()
    {
        var error = new AggregateException();

        new CrashReporter(_store).Background(error);

        Assert.Equal([((Exception)error, false)], _store.Written);
    }

    [Fact]
    public void Crashed_SameErrorTwice_IsStoredOnce()
    {
        var reporter = new CrashReporter(_store);
        var error = new InvalidOperationException();

        reporter.Crashed(error);
        reporter.Crashed(error);
        reporter.Crashed(null);

        Assert.Single(_store.Written);
    }
}
