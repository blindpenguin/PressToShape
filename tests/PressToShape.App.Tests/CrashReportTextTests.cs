using System;
using System.IO;
using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CrashReportTextTests
{
    private static readonly DateTimeOffset Time = new(2026, 3, 4, 5, 6, 7, TimeSpan.Zero);

    [Theory]
    // Quoted paths, with spaces and apostrophes.
    [InlineData("/home/jane", "Could not find file '/home/jane/My Drawing.p2s'.", "Could not find file '<file>'.")]
    [InlineData("/home/jane", "Could not find file '/mnt/usb/Tom's secret plan.p2s'.", "Could not find file '<file>'.")]
    [InlineData("C:\\Users\\Jane Doe", "Access to the path \"C:\\Users\\Jane Doe\\a b.svg\" is denied.", "Access to the path \"<file>\" is denied.")]
    [InlineData("/home/jane", "No entry 'holiday.PNG' in the file.", "No entry '<file>' in the file.")]
    // Unquoted paths cut the rest of the line.
    [InlineData("/home/jane", "Cannot read /home/jane/My Drawing.p2s today", "Cannot read <file>")]
    [InlineData("/home/jane", "Cannot read D:\\work\\secret plan.p2s", "Cannot read <file>")]
    [InlineData("/home/jane", "Cannot read \\\\server\\share\\x", "Cannot read <file>")]
    [InlineData("/data/user/0/app/files", "Open failed: /storage/emulated/0/Pictures/me.jpg", "Open failed: <file>")]
    [InlineData("/data/user/0/app/files", "Open failed: content://media/external/42", "Open failed: <file>")]
    // Bare file names.
    [InlineData("/home/jane", "The file drawing.p2s is damaged.", "The file <file> is damaged.")]
    // Not paths.
    [InlineData("/home/jane", "Value 'width' must be 1 / 2 and/or more.", "Value 'width' must be 1 / 2 and/or more.")]
    [InlineData("/home/jane", "Error in System.Text.Json.JsonSerializer.", "Error in System.Text.Json.JsonSerializer.")]
    public void Scrub_Message_HidesPathsAndFileNames(string home, string message, string expected) =>
        Assert.Equal(expected, CrashReportText.ScrubMessage(message, home));

    [Theory]
    [InlineData("   at A.B.Save(String path) in /home/jane/src/PressToShape/Store.cs:line 12", "   at A.B.Save(String path) in Store.cs:line 12")]
    [InlineData("   at A.B.Save() in C:\\Users\\Jane Doe\\My Code\\Store.cs:line 3", "   at A.B.Save() in Store.cs:line 3")]
    [InlineData("   at A.B.Save()", "   at A.B.Save()")]
    [InlineData("--- End of stack trace from previous location ---", "--- End of stack trace from previous location ---")]
    public void Scrub_StackTrace_KeepsOnlyTheSourceFileName(string line, string expected) =>
        Assert.Equal(expected, CrashReportText.ScrubStackTrace(line, "/home/jane"));

    [Fact]
    public void Scrub_HomeFolder_IsNotReplacedInsideALongerName() =>
        Assert.Equal("~ and /home/janet", CrashReportText.ReplaceHome("/home/jane and /home/janet", "/home/jane"));

    [Fact]
    public void Build_HoldsVersionSystemTimeAndTheExceptionChain()
    {
        var inner = new FileNotFoundException("Could not find file '/home/jane/secret.p2s'.");
        var error = new AggregateException(new InvalidOperationException("outer", inner), new NotSupportedException("second"));

        var text = CrashReportText.Build(new CrashReportFacts("v1", "TestOS 3", ".NET 10", "/home/jane"), error, Time);

        Assert.Contains("Version: v1", text, StringComparison.Ordinal);
        Assert.Contains("System: TestOS 3", text, StringComparison.Ordinal);
        Assert.Contains("Runtime: .NET 10", text, StringComparison.Ordinal);
        Assert.Contains("Time: 2026-03-04 05:06:07 UTC", text, StringComparison.Ordinal);
        Assert.Contains("System.AggregateException", text, StringComparison.Ordinal);
        Assert.Contains("System.InvalidOperationException: outer", text, StringComparison.Ordinal);
        Assert.Contains("System.IO.FileNotFoundException: Could not find file '<file>'.", text, StringComparison.Ordinal);
        Assert.Contains("System.NotSupportedException: second", text, StringComparison.Ordinal);
        Assert.DoesNotContain("secret", text, StringComparison.Ordinal);
        Assert.DoesNotContain("jane", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_ThrownException_KeepsTheMethodName()
    {
        Exception error;
        try
        {
            throw new InvalidOperationException("thrown");
        }
        catch (InvalidOperationException ex)
        {
            error = ex;
        }

        var text = CrashReportText.Build(new CrashReportFacts("v1", "os", "rt", "/home/jane"), error, Time);

        Assert.Contains(nameof(Build_ThrownException_KeepsTheMethodName), text, StringComparison.Ordinal);
        Assert.Contains("CrashReportTextTests.cs:line ", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_VeryDeepChain_IsCutOff()
    {
        var error = new InvalidOperationException("level 0");
        for (var i = 1; i < 100; i++)
        {
            error = new InvalidOperationException($"level {i}", error);
        }

        var text = CrashReportText.Build(new CrashReportFacts("v1", "os", "rt", ""), error, Time);

        Assert.Contains("level 99", text, StringComparison.Ordinal);
        Assert.DoesNotContain("level 0\n", text, StringComparison.Ordinal);
    }
}
