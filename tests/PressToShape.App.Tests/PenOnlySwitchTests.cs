using System.Globalization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class PenOnlySwitchTests
{
    private static SettingsViewModel Settings(PenPreferences pen) =>
        new(SnapPreferences.InMemory(), FakeLocalizer.Create(), CultureInfo.InvariantCulture, defaultShowRulers: true, new AutosavePreferences(new MemorySettingsStore()), pen: pen);

    [Fact]
    public void Apply_WithoutTouchingTheSwitch_DecidesNothing()
    {
        var pen = PenPreferences.InMemory();

        Settings(pen).Apply();

        Assert.False(pen.IsDecided);
    }

    [Fact]
    public void Apply_WithTheSwitchOn_StoresIt()
    {
        var pen = PenPreferences.InMemory();
        var settings = Settings(pen);

        settings.PenOnly = true;
        var changed = settings.HasChanges;
        settings.Apply();

        Assert.True(changed);
        Assert.True(pen.PenOnly);
    }

    [Fact]
    public void StatusBar_AndPreferences_ShowTheSameState()
    {
        var state = new EditorState(Document.Create("L"));
        var bar = new StatusBarViewModel(state, FakeLocalizer.Create(), () => { });
        var raised = false;
        bar.PropertyChanged += (_, e) => raised |= e.PropertyName == nameof(StatusBarViewModel.PenOnly);

        state.Pen.PenOnly = true;

        Assert.True(raised);
        Assert.True(bar.PenOnly);
    }
}
