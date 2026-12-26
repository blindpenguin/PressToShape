using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class PaletteCommandsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExportPalette_FollowsThePalette(bool tablet)
    {
        EditorShellViewModel shell = tablet
            ? new TabletShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(palettes: FakePaletteStore.WithEmptyDefault()), new MessageDialogHost(), new FakeDrawingLibrary())
            : new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(palettes: FakePaletteStore.WithEmptyDefault()));
        var palette = shell.Inspector.Properties.Palette;
        Assert.True(palette.Commands.Import.CanExecute(null));
        Assert.False(palette.Commands.Export.CanExecute(null));
        var notified = 0;
        palette.Commands.Export.CanExecuteChanged += (_, _) => notified++;

        palette.AddSwatch(Color.FromRgb(1, 2, 3));

        Assert.True(palette.Commands.Export.CanExecute(null));
        Assert.True(notified > 0);

        shell.UndoCommand.Execute(null);

        Assert.False(palette.Commands.Export.CanExecute(null));
    }
}
