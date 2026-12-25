using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using Xunit;
using AutomationProperties = Avalonia.Automation.AutomationProperties;

namespace PressToShape.App.Tests;

// What only the real view shows: the anchor buttons it makes and which buttons answer Enter and Escape.
[Collection(HeadlessUi.CollectionName)]
public class DocumentSettingsViewTests
{
    [Fact]
    public void View_HasNineNamedAnchors_AndDefaultAndCancelButtons() => HeadlessUi.Run(() =>
    {
        var dialog = new DocumentSettingsViewModel(FakeLocalizer.Create(), new MemorySettingsStore(), 1200, 800);
        var view = new DocumentSettingsView { DataContext = dialog };
        var window = new Window { Width = 600, Height = 500, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var anchors = view.GetVisualDescendants().OfType<RadioButton>().ToList();
        Assert.Equal(9, anchors.Count);
        Assert.Equal("Top left", AutomationProperties.GetName(anchors[0]));
        Assert.True(anchors[4].IsChecked);

        anchors[8].IsChecked = true;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Bottom right", dialog.Anchor.Name);

        var buttons = view.GetVisualDescendants().OfType<Button>().ToList();
        Assert.Same(dialog.ApplyCommand, buttons.Single(b => b.IsDefault).Command);
        Assert.Same(dialog.CancelCommand, buttons.Single(b => b.IsCancel).Command);

        window.Close();
    });
}
