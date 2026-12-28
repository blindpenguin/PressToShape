using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class ModifierButtonsViewModelTests
{
    private static TabletShellViewModel Open()
    {
        var localizer = FakeLocalizer.Create();
        var host = new MessageDialogHost();
        var services = new FileServices(new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), new OverlayMessageDialogs(host, localizer));
        var shell = new TabletShellViewModel(new FakeShutdown(), localizer, services, host, new FakeDrawingLibrary());
        _ = shell.TryStartAsync();
        shell.StartNewDrawing(null);
        return shell;
    }

    [Fact]
    public void IsVisible_FollowsPenOnlyAndTheGallery()
    {
        var shell = Open();
        Assert.False(shell.ModifierButtons.IsVisible);

        shell.State.Pen.PenOnly = true;
        Assert.True(shell.ModifierButtons.IsVisible);

        shell.Gallery.IsOpen = true;
        Assert.False(shell.ModifierButtons.IsVisible);
    }

    [Fact]
    public void Press_WhileHidden_DoesNothing()
    {
        var shell = Open();

        shell.ModifierButtons.Press(ModifierType.Shift);

        Assert.False(shell.ModifierButtons.IsShiftOn);
    }

    [Fact]
    public void Hiding_WithALockedButton_TurnsItOff()
    {
        var shell = Open();
        shell.State.Pen.PenOnly = true;
        shell.ModifierButtons.Press(ModifierType.Alt);
        shell.ModifierButtons.Release(ModifierType.Alt);
        Assert.True(shell.ModifierButtons.IsAltOn);

        shell.State.Pen.PenOnly = false;

        Assert.False(shell.ModifierButtons.IsAltOn);
    }
}
