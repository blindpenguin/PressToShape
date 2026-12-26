using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class PalettesSettingsPageViewModelTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Blue = Color.FromRgb(0, 0, 255);

    private readonly FakePaletteStore _store = new() { Data = new PaletteData([new StoredPalette("Mine", [Red])]) };
    private readonly FakeFileStore _files = new();
    private readonly FakeFileDialogs _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();

    private PalettesSettingsPageViewModel Page() => new(new PaletteSettingsServices(_store, _files, _dialogs, _messages), FakeLocalizer.Create());

    private static void Select(PalettesSettingsPageViewModel page, string name) => page.Selected = page.Items.Single(item => item.Name == name);

    [Fact]
    public void BuiltIn_OnlyAllowsDuplicate()
    {
        var page = Page();

        Assert.True(page.Selected!.IsBuiltIn);
        Assert.False(page.RenameCommand.CanExecute(null));
        Assert.False(page.DeleteCommand.CanExecute(null));
        Assert.False(page.CanAddColor);
        Assert.False(page.SetDefaultCommand.CanExecute(null));
        Assert.True(page.DuplicateCommand.CanExecute(null));
    }

    [Fact]
    public async Task Changes_ReachTheStoreOnlyOnSave()
    {
        var page = Page();
        Select(page, "Mine");

        page.SetDefaultCommand.Execute(null);

        Assert.True(page.HasChanges);
        Assert.Equal(0, _store.Saves);
        await page.SaveAsync();
        Assert.Equal("Mine", _store.Data.DefaultName);
    }

    [Fact]
    public async Task Colors_CanBeAddedChangedAndRemoved()
    {
        var page = Page();
        Select(page, "Mine");

        page.AddColor(Blue);
        Assert.Equal([Red, Blue], page.Selected!.Colors);
        Assert.Equal(1, page.SelectedColorIndex);

        // A color the palette has is selected, and nothing disappears.
        page.ChangeColor(Red);
        Assert.Equal([Red, Blue], page.Selected!.Colors);
        Assert.Equal(0, page.SelectedColorIndex);

        page.RemoveColorCommand.Execute(null);
        await page.SaveAsync();

        Assert.Equal([Blue], _store.Data.Palettes[0].Colors.ToArray());
    }

    [Fact]
    public async Task Rename_TakenName_SaysSo()
    {
        var page = Page();
        Select(page, "Mine");
        _messages.NameAnswers.Enqueue("Default");

        await page.RenameCommand.ExecuteAsync(null);

        Assert.Equal("A palette named “Default” already exists.", Assert.Single(_messages.Errors));
        Assert.False(page.HasChanges);
    }

    [Fact]
    public void DuplicateAndDelete_ChangeTheList()
    {
        var page = Page();
        Select(page, "Mine");

        page.DuplicateCommand.Execute(null);
        Assert.Equal("Mine 2", page.Selected!.Name);

        page.DeleteCommand.Execute(null);
        Assert.Equal(["Default", "Mine"], page.Items.Select(item => item.Name));
    }

    [Theory]
    [InlineData("GIMP Palette\nName: Autumn\n0 0 255\n", "Autumn")]
    [InlineData("0000ff\n", "file")]
    public async Task Import_StoresUnderTheGplNameElseTheFileName(string content, string name)
    {
        _files.Files["/in/file.gpl"] = Encoding.UTF8.GetBytes(content);
        _dialogs.PaletteOpenAnswers.Enqueue("/in/file.gpl");
        var page = Page();

        await page.ImportCommand.ExecuteAsync(null);

        Assert.Equal(name, page.Selected!.Name);
        Assert.Equal([Blue], page.Selected.Colors);
    }

    [Fact]
    public async Task Import_BadFile_SaysWhyAndStoresNothing()
    {
        _files.Files["/in/bad.hex"] = Encoding.UTF8.GetBytes("zz\n");
        _dialogs.PaletteOpenAnswers.Enqueue("/in/bad.hex");
        var page = Page();

        await page.ImportCommand.ExecuteAsync(null);

        Assert.Equal("Could not import “bad.hex”. Line 1 is not a color.", Assert.Single(_messages.Errors));
        Assert.False(page.HasChanges);
    }

    [Fact]
    public void RestoreDefaults_OnlyResetsTheDefault()
    {
        _store.Data = _store.Data with { DefaultName = "Mine" };
        var page = Page();

        page.RestoreDefaults();

        Assert.True(page.Items[0].IsDefault);
        Assert.Equal(2, page.Items.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Settings_OkSavesAndCancelDrops(bool accept)
    {
        var dialogs = new FakeSettingsDialogs(viewModel =>
        {
            var page = viewModel.Palettes!;
            Select(page, "Mine");
            page.SetDefaultCommand.Execute(null);
            (accept ? viewModel.OkCommand : (System.Windows.Input.ICommand)viewModel.CancelCommand).Execute(null);
        });
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(settingsDialogs: dialogs, palettes: _store));

        await shell.OpenSettingsCommand.ExecuteAsync(null);

        Assert.Equal(accept ? "Mine" : null, _store.Data.DefaultName);
    }

    private sealed class FakeSettingsDialogs(System.Action<SettingsViewModel> act) : ISettingsDialogs
    {
        public Task ShowAsync(SettingsViewModel viewModel)
        {
            act(viewModel);
            return Task.CompletedTask;
        }
    }
}
