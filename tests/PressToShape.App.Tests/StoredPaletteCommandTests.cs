using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class StoredPaletteCommandTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Blue = Color.FromRgb(0, 0, 255);

    private readonly FakePaletteStore _store = FakePaletteStore.WithEmptyDefault();
    private readonly FakeMessageDialogs _messages = new();
    private readonly DesktopShellViewModel _shell;

    public StoredPaletteCommandTests()
    {
        _store.Data = _store.Data with { Palettes = [.. _store.Data.Palettes, new StoredPalette("Blues", [Blue])] };
        _shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(messages: _messages, palettes: _store));
    }

    private PaletteViewModel Palette => _shell.Inspector.Properties.Palette;

    private Color[] Swatches => [.. _shell.State.Document.Palette];

    private Task Load(string name) => ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)Palette.Commands.Load).ExecuteAsync(name);

    private Task Save() => ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)Palette.Commands.Save).ExecuteAsync(null);

    [Fact]
    public async Task Load_EmptyDrawing_CopiesTheColorsWithoutAQuestion()
    {
        await Load("Blues");

        Assert.Equal([Blue], Swatches);
        Assert.Equal(0, _messages.PaletteQuestionCount);
        _shell.UndoCommand.Execute(null);
        Assert.Empty(Swatches);
    }

    [Theory]
    [InlineData(nameof(PaletteImportChoice.Add), 2)]
    [InlineData(nameof(PaletteImportChoice.Replace), 1)]
    [InlineData(nameof(PaletteImportChoice.Cancel), 1)]
    public async Task Load_DrawingWithSwatches_AsksFirst(string answer, int count)
    {
        Palette.AddSwatch(Red);
        var choice = System.Enum.Parse<PaletteImportChoice>(answer);
        _messages.PaletteAnswer = choice;

        await Load("Blues");

        Assert.Equal(1, _messages.PaletteQuestionCount);
        Assert.Equal("Load palette", _messages.PaletteQuestionTitle);
        Assert.Equal(count, Swatches.Length);
        Assert.Equal(choice == PaletteImportChoice.Replace ? Blue : Red, Swatches[0]);
    }

    [Fact]
    public async Task Save_NewName_StoresTheSwatches()
    {
        Assert.False(Palette.Commands.Save.CanExecute(null));
        Palette.AddSwatch(Red);
        Assert.True(Palette.Commands.Save.CanExecute(null));
        _messages.NameAnswers.Enqueue("Mine");

        await Save();

        Assert.Equal([Red], _store.Data.Palettes.Single(palette => palette.Name == "Mine").Colors.ToArray());
        Assert.Contains("Mine", Palette.Commands.StoredNames());
    }

    [Theory]
    [InlineData(nameof(PaletteClashChoice.Replace), "Empty|Blues", 1)]
    [InlineData(nameof(PaletteClashChoice.KeepBoth), "Empty|Blues|Blues 2", 2)]
    [InlineData(nameof(PaletteClashChoice.Cancel), "Empty|Blues", 0)]
    public async Task Save_TakenName_AsksWhatToDo(string answer, string names, int changedOrAdded)
    {
        Palette.AddSwatch(Red);
        _messages.NameAnswers.Enqueue("blues");
        _messages.ClashAnswer = System.Enum.Parse<PaletteClashChoice>(answer);

        await Save();

        Assert.Equal(("Blues", true), Assert.Single(_messages.ClashQuestions));
        Assert.Equal(names.Split('|'), _store.Data.Palettes.Select(palette => palette.Name), System.StringComparer.OrdinalIgnoreCase);
        Assert.Equal(changedOrAdded == 0 ? 0 : 1, _store.Saves);
    }

    [Fact]
    public async Task Save_BuiltInName_DoesNotOfferReplace()
    {
        Palette.AddSwatch(Red);
        _messages.NameAnswers.Enqueue("Default");

        await Save();

        Assert.Equal(("Default", false), Assert.Single(_messages.ClashQuestions));
    }

    [Fact]
    public async Task Save_StoreFails_SaysSo()
    {
        Palette.AddSwatch(Red);
        _messages.NameAnswers.Enqueue("Mine");
        _store.FailsToSave = true;

        await Save();

        Assert.Equal("The palettes could not be saved.", Assert.Single(_messages.Errors));
    }
}
