using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public class AppVersionTests
{
    [Fact]
    public void Text_WithANightlyTag_IsTheTag() =>
        Assert.Equal("nightly-20261225", AppVersion.Text("nightly-20261225", FakeLocalizer.Create()));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Text_WithoutATag_IsDevelopmentBuild(string? tag) =>
        Assert.Equal("development build", AppVersion.Text(tag, FakeLocalizer.Create()));
}
