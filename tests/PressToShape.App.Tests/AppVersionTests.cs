using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public class AppVersionTests
{
    [Fact]
    public void Text_WithANightlyTag_IsTheTag() =>
        Assert.Equal("nightly-20261225", AppVersion.Text("nightly-20261225", "abcdef1", FakeLocalizer.Create()));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Text_WithoutATag_IsDevelopmentBuild(string? tag) =>
        Assert.Equal("development build", AppVersion.Text(tag, null, FakeLocalizer.Create()));

    [Fact]
    public void Text_LocalBuild_NamesTheCommit() =>
        Assert.Equal("development build (abcdef1)", AppVersion.Text(null, "abcdef1", FakeLocalizer.Create()));

    [Theory]
    [InlineData("1.0.0+abcdef1234567890", "abcdef1")]
    [InlineData("1.0.0", null)]
    [InlineData("1.0.0+x", null)]
    [InlineData(null, null)]
    public void CommitOf_InformationalVersion_IsTheShortCommit(string? version, string? expected) =>
        Assert.Equal(expected, AppVersion.CommitOf(version));

    [Theory]
    [InlineData("nightly-1", "abcdef1", "nightly-1")]
    [InlineData(null, "abcdef1", "development build (abcdef1)")]
    [InlineData(null, null, "development build")]
    public void ReportText_NamesTheBuild(string? tag, string? commit, string expected) =>
        Assert.Equal(expected, AppVersion.ReportText(tag, commit));
}
