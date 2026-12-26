using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class PaletteFileServiceTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Green = Color.FromRgb(0, 255, 0);
    private static readonly Color Blue = Color.FromRgb(0, 0, 255);

    private sealed class Setup
    {
        public Setup()
        {
            Session = new DocumentSession(State);
            Service = new PaletteFileService(State, Files, Dialogs, Messages, FakeLocalizer.Create(), () => "plan", () => FinishCount++);
        }

        public EditorState State { get; } = new(Document.Create("Layer 1"));

        public DocumentSession Session { get; }

        public FakeFileStore Files { get; } = new();

        public FakeFileDialogs Dialogs { get; } = new();

        public FakeMessageDialogs Messages { get; } = new();

        public PaletteFileService Service { get; }

        public int FinishCount { get; private set; }

        public Color[] Palette => [.. State.Document.Palette];

        public void Has(params Color[] colors) => State.Edit(HistoryStepType.AddSwatch, d => d.AddSwatches(colors));

        public Task Import(string content)
        {
            Files.Files["in.hex"] = Encoding.UTF8.GetBytes(content);
            Dialogs.PaletteOpenAnswers.Enqueue("in.hex");
            return Service.ImportAsync();
        }

        public Task Export(string path, PaletteFormat? chosen = null)
        {
            Dialogs.PaletteSaveAnswers.Enqueue(new PickedPaletteTarget(path, chosen));
            return Service.ExportAsync();
        }

        public string Written(string path) => Encoding.UTF8.GetString(Files.Files[path]);
    }

    [Fact]
    public async Task ImportAsync_EmptyPalette_SetsColorsWithoutAsking()
    {
        var setup = new Setup();

        await setup.Import("ff0000\n00ff00\n");

        Assert.Equal([Red, Green], setup.Palette);
        Assert.Equal(0, setup.Messages.PaletteQuestionCount);
        Assert.Equal(["in.hex"], setup.Files.Released);
        Assert.Equal(1, setup.FinishCount);
    }

    [Theory]
    [InlineData((int)PaletteImportChoice.Add, "blue,red")]
    [InlineData((int)PaletteImportChoice.Replace, "red")]
    [InlineData((int)PaletteImportChoice.Cancel, "blue")]
    public async Task ImportAsync_PaletteNotEmpty_FollowsTheAnswer(int choice, string expected)
    {
        var setup = new Setup();
        setup.Has(Blue);
        setup.Messages.PaletteAnswer = (PaletteImportChoice)choice;

        await setup.Import("ff0000\n");

        Assert.Equal(expected.Split(',').Select(n => n == "red" ? Red : Blue), setup.Palette);
        Assert.Equal(1, setup.Messages.PaletteQuestionCount);
    }

    [Fact]
    public async Task ImportAsync_Replace_IsOneUndoStep()
    {
        var setup = new Setup();
        setup.Has(Blue);
        setup.Messages.PaletteAnswer = PaletteImportChoice.Replace;
        await setup.Import("ff0000\n00ff00\n");

        setup.State.Undo();

        Assert.Equal([Blue], setup.Palette);
    }

    [Fact]
    public async Task ImportAsync_NothingNew_RecordsNoStep()
    {
        var setup = new Setup();
        setup.Has(Red);
        setup.Messages.PaletteAnswer = PaletteImportChoice.Add;
        var steps = setup.State.History.Steps.Count;

        await setup.Import("ff0000\n");

        Assert.Equal(steps, setup.State.History.Steps.Count);
    }

    [Theory]
    [InlineData("nope", "Could not import “in.hex”. Line 1 is not a color.")]
    [InlineData("", "Could not import “in.hex”. The file has no colors.")]
    public async Task ImportAsync_BadFile_ShowsWhyAndChangesNothing(string content, string message)
    {
        var setup = new Setup();

        await setup.Import(content);

        Assert.Equal([message], setup.Messages.Errors);
        Assert.Empty(setup.Palette);
    }

    [Fact]
    public async Task ImportAsync_TooManyColors_ShowsTheLimit()
    {
        var setup = new Setup();

        await setup.Import(string.Concat(Enumerable.Range(0, 257).Select(i => $"{i:x6}\n")));

        Assert.Equal(["Could not import “in.hex”. The file has more than 256 colors."], setup.Messages.Errors);
    }

    [Fact]
    public async Task ImportAsync_TooLargeFile_ShowsWhy()
    {
        var setup = new Setup();

        await setup.Import(new string(' ', PaletteFile.MaxBytes + 1));

        Assert.Equal(["Could not import “in.hex”. The file is too large."], setup.Messages.Errors);
        Assert.Equal(["in.hex"], setup.Files.Released);
    }

    [Fact]
    public async Task ImportAsync_ReadFails_ShowsWhyAndReleases()
    {
        var setup = new Setup();
        setup.Files.ReadFailure = new IOException("broken");

        await setup.Import("ff0000");

        Assert.Equal(["Could not import “in.hex”. The file could not be read."], setup.Messages.Errors);
        Assert.Equal(["in.hex"], setup.Files.Released);
    }

    [Fact]
    public async Task ImportAsync_Cancelled_DoesNothing()
    {
        var setup = new Setup();

        await setup.Service.ImportAsync();

        Assert.Empty(setup.Messages.Errors);
        Assert.Equal(0, setup.FinishCount);
    }

    [Fact]
    public async Task ImportAsync_PickerThrows_ShowsAMessage()
    {
        var setup = new Setup();
        setup.Dialogs.Failure = new InvalidOperationException();

        await setup.Service.ImportAsync();

        Assert.Equal(["The file dialog could not be used."], setup.Messages.Errors);
    }

    [Theory]
    [InlineData("a.gpl", null, "a.gpl", true)]
    [InlineData("a.hex", null, "a.hex", false)]
    [InlineData("a.HEX", PaletteFormat.Gpl, "a.HEX", false)]
    [InlineData("a.gpl", PaletteFormat.Hex, "a.gpl", true)]
    [InlineData("a", PaletteFormat.Hex, "a.hex", false)]
    [InlineData("a", null, "a.gpl", true)]
    [InlineData("storage:1/a", PaletteFormat.Hex, "storage:1/a", false)]
    [InlineData("storage:1/a.txt", null, "storage:1/a.txt", true)]
    public async Task ExportAsync_Target_WritesTheMatchingFormat(string picked, PaletteFormat? chosen, string written, bool gpl)
    {
        var setup = new Setup();
        setup.Has(Red);

        await setup.Export(picked, chosen);

        Assert.Equal(gpl, setup.Written(written).StartsWith("GIMP Palette", StringComparison.Ordinal));
        Assert.Equal([written], setup.Files.Released);
        Assert.Equal(["plan"], setup.Dialogs.SuggestedPaletteNames);
    }

    [Fact]
    public async Task ExportAsync_Gpl_IsNamedAfterTheFile()
    {
        var setup = new Setup();
        setup.Has(Red);

        await setup.Export("folder/autumn.gpl");

        Assert.Contains("Name: autumn\n", setup.Written("folder/autumn.gpl"));
    }

    [Fact]
    public async Task ExportAsync_DoesNotChangeTheDrawing()
    {
        var setup = new Setup();
        setup.Has(Red);
        var document = setup.State.Document;
        var dirty = setup.Session.IsDirty;

        await setup.Export("a.gpl");

        Assert.Same(document, setup.State.Document);
        Assert.Equal(dirty, setup.Session.IsDirty);
    }

    [Fact]
    public async Task ExportAsync_WriteFails_ShowsAMessage()
    {
        var setup = new Setup();
        setup.Has(Red);
        setup.Files.WriteFailure = new IOException("full");

        await setup.Export("a.gpl");

        Assert.Single(setup.Messages.Errors);
        Assert.StartsWith("Could not export “a.gpl”.", setup.Messages.Errors[0]);
    }

    [Fact]
    public async Task ExportAsync_EmptyPalette_AsksForNoFile()
    {
        var setup = new Setup();

        await setup.Service.ExportAsync();

        Assert.Empty(setup.Dialogs.SuggestedPaletteNames);
    }
}
