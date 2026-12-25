using System;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class DocumentFileServiceNewTests
{
    /// <summary>Shows nothing: runs the given action on the view model like a user would, then returns.</summary>
    private sealed class FakeNewDocumentDialogs : INewDocumentDialogs
    {
        public Func<NewDocumentViewModel, Task> Action { get; set; } = _ => Task.CompletedTask;

        public int ShownCount { get; private set; }

        public async Task ShowAsync(NewDocumentViewModel viewModel)
        {
            ShownCount++;
            await Action(viewModel);
        }
    }

    private sealed class Setup
    {
        public Setup(bool withDialog = true)
        {
            State = new EditorState(Document.Create("Layer 1"));
            Session = new DocumentSession(State);
            Recent = new RecentFiles(new MemorySettingsStore());
            Service = new DocumentFileService(
                State,
                Session,
                Recent,
                Files,
                Dialogs,
                Messages,
                FakeLocalizer.Create(),
                new FakeTextMeasurer(),
                () => FitCount++,
                withDialog ? NewDialogs : null);
        }

        public EditorState State { get; }

        public DocumentSession Session { get; }

        public RecentFiles Recent { get; }

        public FakeFileStore Files { get; } = new();

        public FakeFileDialogs Dialogs { get; } = new();

        public FakeMessageDialogs Messages { get; } = new();

        public FakeNewDocumentDialogs NewDialogs { get; } = new();

        public DocumentFileService Service { get; }

        public int FitCount { get; private set; }

        public void Edit() =>
            State.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(State.ActiveLayerId, new RectangleShape { Width = 10, Height = 10 }));
    }

    private static Func<NewDocumentViewModel, Task> Create(string width, string height) => viewModel =>
    {
        viewModel.WidthText = width;
        viewModel.HeightText = height;
        viewModel.CreateCommand.Execute(null);
        return Task.CompletedTask;
    };

    [Fact]
    public async Task AskNewSize_Created_GivesTheSizeAndChangesNothing()
    {
        var s = new Setup();
        s.Edit();
        var document = s.State.Document;
        var offersFiles = true;
        s.NewDialogs.Action = viewModel =>
        {
            offersFiles = viewModel.OffersFiles;
            return Create("640", "480")(viewModel);
        };

        var size = await s.Service.AskNewSizeAsync();

        Assert.Equal((640.0, 480.0), size);
        Assert.False(offersFiles);
        Assert.Same(document, s.State.Document);
        Assert.Empty(s.Messages.Questions);
    }

    [Fact]
    public async Task New_Desktop_DialogOffersFiles()
    {
        var s = new Setup();
        var offersFiles = false;
        s.NewDialogs.Action = viewModel =>
        {
            offersFiles = viewModel.OffersFiles;
            return Task.CompletedTask;
        };

        await s.Service.NewAsync();

        Assert.True(offersFiles);
    }

    [Fact]
    public async Task New_Created_ReplacesTheDocumentWithTheChosenSize()
    {
        var s = new Setup();
        s.Edit();
        s.Messages.Answer = UnsavedChoice.DontSave;
        s.NewDialogs.Action = Create("640", "480");

        await s.Service.NewAsync();

        Assert.Equal(640, s.State.Document.ArtboardWidth);
        Assert.Equal(480, s.State.Document.ArtboardHeight);
        Assert.Empty(s.State.Document.Layers[0].Shapes);
        Assert.False(s.Session.IsDirty);
        Assert.Null(s.Session.Path);
        Assert.Equal(1, s.FitCount);
    }

    [Fact]
    public async Task New_UnsavedChanges_AsksBeforeTheDialogAndCancelSkipsIt()
    {
        var s = new Setup();
        s.Edit();
        s.Messages.Answer = UnsavedChoice.Cancel;

        await s.Service.NewAsync();

        Assert.Single(s.Messages.Questions);
        Assert.Equal(0, s.NewDialogs.ShownCount);
        Assert.Single(s.State.Document.Layers[0].Shapes);
    }

    [Fact]
    public async Task New_NoUnsavedChanges_ShowsTheDialogWithoutAQuestion()
    {
        var s = new Setup();

        await s.Service.NewAsync();

        Assert.Empty(s.Messages.Questions);
        Assert.Equal(1, s.NewDialogs.ShownCount);
    }

    [Fact]
    public async Task New_DialogCancelled_KeepsTheDocument()
    {
        var s = new Setup();
        s.Edit();
        s.Messages.Answer = UnsavedChoice.DontSave;
        s.NewDialogs.Action = viewModel =>
        {
            viewModel.CancelCommand.Execute(null);
            return Task.CompletedTask;
        };

        await s.Service.NewAsync();

        Assert.Single(s.State.Document.Layers[0].Shapes);
        Assert.True(s.Session.IsDirty);
        Assert.Equal(0, s.FitCount);
    }

    [Fact]
    public async Task New_WithoutADialogService_CreatesTheDefaultDocument()
    {
        var s = new Setup(withDialog: false);
        s.Edit();
        s.Messages.Answer = UnsavedChoice.DontSave;

        await s.Service.NewAsync();

        Assert.Equal(1200, s.State.Document.ArtboardWidth);
        Assert.Equal(800, s.State.Document.ArtboardHeight);
        Assert.Empty(s.State.Document.Layers[0].Shapes);
        Assert.Equal(1, s.FitCount);
    }

    [Fact]
    public async Task New_WhileTheDialogIsOpen_IsIgnored()
    {
        var s = new Setup();
        var release = new TaskCompletionSource();
        s.NewDialogs.Action = _ => release.Task;

        var first = s.Service.NewAsync();
        await s.Service.NewAsync();
        await s.Service.ShowNewDocumentDialogAsync();
        release.SetResult();
        await first;

        Assert.Equal(1, s.NewDialogs.ShownCount);
    }

    [Fact]
    public async Task ShowNewDocumentDialog_WithoutAService_ChangesNothing()
    {
        var s = new Setup(withDialog: false);

        await s.Service.ShowNewDocumentDialogAsync();

        Assert.Equal(0, s.FitCount);
    }

    [Fact]
    public async Task ShowNewDocumentDialog_UnsavedChanges_DoesNotAsk()
    {
        var s = new Setup();
        s.Edit();
        s.NewDialogs.Action = Create("100", "100");

        await s.Service.ShowNewDocumentDialogAsync();

        Assert.Empty(s.Messages.Questions);
        Assert.Equal(100, s.State.Document.ArtboardWidth);
    }

    [Fact]
    public async Task Dialog_OpenFile_LoadsTheDocumentWithoutAskingAgain()
    {
        var s = new Setup();
        s.Edit();
        s.Messages.Answer = UnsavedChoice.DontSave;
        s.Files.Files["/work/o.p2s"] = ProjectFile.Write(Document.Create("Opened"));
        s.Dialogs.OpenAnswers.Enqueue("/work/o.p2s");
        NewDocumentOutcome? outcome = null;
        s.NewDialogs.Action = async viewModel =>
        {
            await viewModel.OpenFileCommand.ExecuteAsync(null);
            outcome = viewModel.Outcome;
        };

        await s.Service.NewAsync();

        Assert.Equal(NewDocumentOutcome.Opened, outcome);
        Assert.Single(s.Messages.Questions);
        Assert.Equal("Opened", s.State.Document.Layers[0].Name);
        Assert.Equal("/work/o.p2s", s.Session.Path);
        Assert.Equal(["/work/o.p2s"], s.Recent.Paths);
    }

    [Fact]
    public async Task Dialog_OpenFileCancelled_StaysOpenAndKeepsTheDocument()
    {
        var s = new Setup();
        s.Dialogs.OpenAnswers.Enqueue(null);
        NewDocumentOutcome? outcome = null;
        s.NewDialogs.Action = async viewModel =>
        {
            await viewModel.OpenFileCommand.ExecuteAsync(null);
            outcome = viewModel.Outcome;
        };

        await s.Service.NewAsync();

        Assert.Equal(NewDocumentOutcome.Cancelled, outcome);
        Assert.Equal("Layer 1", s.State.Document.Layers[0].Name);
        Assert.Empty(s.Messages.Errors);
    }

    [Fact]
    public async Task Dialog_OpenRecentMissing_ShowsTheErrorRemovesTheEntryAndStays()
    {
        var s = new Setup();
        s.Recent.Add("/gone.p2s");
        NewDocumentOutcome? outcome = null;
        s.NewDialogs.Action = async viewModel =>
        {
            await viewModel.OpenRecentCommand.ExecuteAsync("/gone.p2s");
            outcome = viewModel.Outcome;
        };

        await s.Service.NewAsync();

        Assert.Equal(NewDocumentOutcome.Cancelled, outcome);
        Assert.Single(s.Messages.Errors);
        Assert.Empty(s.Recent.Paths);
    }

    [Fact]
    public async Task Dialog_OpenRecent_LoadsTheFile()
    {
        var s = new Setup();
        s.Files.Files["/r.p2s"] = ProjectFile.Write(Document.Create("Recent"));
        s.Recent.Add("/r.p2s");
        s.NewDialogs.Action = viewModel => viewModel.OpenRecentCommand.ExecuteAsync("/r.p2s");

        await s.Service.NewAsync();

        Assert.Equal("Recent", s.State.Document.Layers[0].Name);
        Assert.Equal("/r.p2s", s.Session.Path);
    }
}
