using System.IO;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public class DocumentFileServiceRestoreTests
{
    private const string Path = "/drawings/logo.p2s";

    private readonly EditorState _state = new(Document.Create("Layer"));
    private readonly FakeFileStore _files = new();
    private readonly FakeFileDialogs _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly DocumentSession _session;
    private readonly DocumentFileService _service;

    public DocumentFileServiceRestoreTests()
    {
        _session = new DocumentSession(_state);
        _service = new DocumentFileService(
            _state, _session, new RecentFiles(new MemorySettingsStore()), _files, _dialogs, _messages, FakeLocalizer.Create(), new FakeTextMeasurer(), () => { });
    }

    private static Document Drawing(double width) => Document.Create("Layer").WithArtboardSize(width, 100);

    // Opens the file and keeps its hash, then restores a drawing based on it.
    private async Task RestoreOverOpenedFileAsync()
    {
        _files.Files[Path] = ProjectFile.Write(Drawing(200));
        await _service.OpenRecentAsync(Path);
        _service.Restore(Drawing(300), Path, _session.FileHash);
    }

    private double SavedWidth(string path) => ProjectFile.Read(_files.Files[path]).Document!.ArtboardWidth;

    [Fact]
    public async Task Restore_IsUnsavedAndBelongsToTheFile()
    {
        await RestoreOverOpenedFileAsync();

        Assert.True(_session.IsDirty);
        Assert.Equal(Path, _session.Path);
        Assert.False(_state.CanUndo);
        Assert.Equal(200, SavedWidth(Path));
    }

    [Fact]
    public async Task Save_FileUnchanged_WritesWithoutAsking()
    {
        await RestoreOverOpenedFileAsync();

        Assert.True(await _service.SaveAsync());

        Assert.Empty(_messages.OverwriteQuestions);
        Assert.Equal(300, SavedWidth(Path));
        Assert.False(_session.IsDirty);
    }

    [Theory]
    [InlineData(true, true, 300)]
    [InlineData(false, false, 250)]
    public async Task Save_FileChanged_FollowsTheAnswer(bool overwrite, bool saved, int width)
    {
        await RestoreOverOpenedFileAsync();
        _files.Files[Path] = ProjectFile.Write(Drawing(250));
        _messages.OverwriteAnswer = overwrite ? OverwriteChoice.Overwrite : OverwriteChoice.Cancel;

        Assert.Equal(saved, await _service.SaveAsync());

        Assert.Single(_messages.OverwriteQuestions);
        Assert.Equal(width, SavedWidth(Path));
        Assert.Equal(!saved, _session.IsDirty);
    }

    [Fact]
    public async Task Save_FileChangedAndSaveAs_KeepsBoth()
    {
        await RestoreOverOpenedFileAsync();
        _files.Files[Path] = ProjectFile.Write(Drawing(250));
        _messages.OverwriteAnswer = OverwriteChoice.SaveAs;
        _dialogs.SaveAnswers.Enqueue("/drawings/copy.p2s");

        Assert.True(await _service.SaveAsync());

        Assert.Equal(250, SavedWidth(Path));
        Assert.Equal(300, SavedWidth("/drawings/copy.p2s"));
    }

    [Fact]
    public async Task Save_FileGone_WritesWithoutAsking()
    {
        await RestoreOverOpenedFileAsync();
        _files.Files.Remove(Path);

        Assert.True(await _service.SaveAsync());

        Assert.Empty(_messages.OverwriteQuestions);
        Assert.Equal(300, SavedWidth(Path));
    }
}
