using Avalonia.Controls;
using Avalonia.Threading;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class UnitFieldTests
{
    [Fact]
    public void PxClass_TwoFields_EachShowsItsOwnLabel() => HeadlessUi.Run(() =>
    {
        var first = new TextBox { Classes = { "field", "px" } };
        var second = new TextBox { Classes = { "field", "px" } };
        var window = new Window { Content = new StackPanel { Children = { first, second } } };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var firstLabel = Assert.IsType<TextBlock>(first.InnerRightContent);
        var secondLabel = Assert.IsType<TextBlock>(second.InnerRightContent);
        Assert.Equal("px", firstLabel.Text);
        Assert.Contains("unit", firstLabel.Classes);
        Assert.NotSame(firstLabel, secondLabel);
        window.Close();
    });
}
