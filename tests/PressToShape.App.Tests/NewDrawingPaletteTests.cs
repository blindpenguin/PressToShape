using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class NewDrawingPaletteTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private readonly FakePaletteStore _store = new() { Data = new PaletteData([new StoredPalette("Mine", [Red])], "Mine") };

    private DesktopShellViewModel Shell(FakeFileStore? files = null, FakeFileDialogs? dialogs = null) =>
        new(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(files, dialogs, palettes: _store));

    [Fact]
    public void Start_DefaultPalette_IsInTheDrawingAndNothingIsUnsaved()
    {
        var shell = Shell();

        Assert.Equal([Red], shell.State.Document.Palette.ToArray());
        Assert.False(shell.IsDirty);
    }

    [Fact]
    public void Start_NoStore_UsesTheBuiltInPalette()
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

        Assert.Equal(DefaultPalette.Colors.ToArray(), shell.State.Document.Palette.ToArray());
    }

    [Fact]
    public void New_ChangedDefault_UsesThePaletteOfNow()
    {
        var shell = Shell();
        _store.Data = _store.Data with { DefaultName = null };

        shell.NewCommand.Execute(null);

        Assert.Equal(DefaultPalette.Colors.ToArray(), shell.State.Document.Palette.ToArray());
    }

    [Fact]
    public async Task Open_FileWithoutSwatches_KeepsThePaletteEmpty()
    {
        var files = new FakeFileStore();
        files.Files["a.p2s"] = ProjectFile.Write(Document.Create("L"));
        var dialogs = new FakeFileDialogs();
        dialogs.OpenAnswers.Enqueue("a.p2s");
        var shell = Shell(files, dialogs);

        await shell.OpenCommand.ExecuteAsync(null);

        Assert.Empty(shell.State.Document.Palette);
    }
}
