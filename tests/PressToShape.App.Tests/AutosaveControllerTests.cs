using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The controllers hold no timer of their own; the tests end with the fixture.")]
public class AutosaveControllerTests
{
    private readonly EditorState _state = new(Document.Create("Layer"));
    private readonly DocumentSession _session;
    private readonly FakeSlot _slot = new();
    private readonly ManualTimeProvider _time = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly AutosavePreferences _preferences = new(new MemorySettingsStore());
    private readonly AutosaveController _controller;

    public AutosaveControllerTests()
    {
        _session = new DocumentSession(_state);
        _controller = new AutosaveController(_state, _session, _slot, _preferences, new FakeTextMeasurer(), _time, _messages, FakeLocalizer.Create());
    }

    private void Change(double width = 500) => _state.Edit(HistoryStepType.DrawRectangle, d => d.WithArtboardSize(width, 100));

    private async Task WaitAsync(int seconds)
    {
        for (var i = 0; i < seconds; i++)
        {
            _time.Advance(1000);
            await _controller.TickAsync();
        }
    }

    private Document Copy() => RecoveryFile.Read(_slot.Copy!).Document!;

    [Fact]
    public async Task Tick_UnsavedChange_WritesAfterTheQuietTime()
    {
        Change();

        await WaitAsync(10);
        Assert.Null(_slot.Copy);
        await WaitAsync(1);

        Assert.Equal(500, Copy().ArtboardWidth);
        await WaitAsync(60);
        Assert.Equal(1, _slot.WriteCount);
    }

    [Fact]
    public async Task Tick_NothingUnsaved_WritesNothing()
    {
        await WaitAsync(60);

        Assert.Equal(0, _slot.WriteCount);
    }

    [Fact]
    public async Task Tick_WritingChangesNothingInTheEditor()
    {
        Change();
        var document = _state.Document;

        await _controller.WriteNowAsync();

        Assert.Same(document, _state.Document);
        Assert.True(_session.IsDirty);
        Assert.Null(_session.Path);
    }

    [Fact]
    public async Task Tick_NewTextInAnUntouchedDrawing_IsProtected()
    {
        _state.TextEdit = new TextEditSession(new TextShape { Text = string.Empty, FontSize = 10 }, isNew: true);
        _state.TextEdit.SetContent("Hi");

        await WaitAsync(11);

        Assert.Single(Copy().Layers[0].Shapes);
    }

    [Fact]
    public async Task Session_Saved_RemovesTheCopyAtOnce()
    {
        Change();
        await _controller.WriteNowAsync();

        _session.MarkSaved("/a.p2s", _state.Document);

        Assert.Null(_slot.Copy);
    }

    [Fact]
    public async Task Preference_TurnedOffAndOn_RemovesAndWritesAgain()
    {
        Change();
        await _controller.WriteNowAsync();

        _preferences.Enabled = false;
        Assert.Null(_slot.Copy);
        await WaitAsync(60);
        Assert.Null(_slot.Copy);
        _preferences.Enabled = true;
        await WaitAsync(11);

        Assert.NotNull(_slot.Copy);
    }

    [Fact]
    public async Task Tick_WriteFails_ReportsOnceAndRetries()
    {
        _slot.Failure = new IOException("full");
        Change();

        await WaitAsync(40);
        Assert.Single(_messages.Errors);
        _slot.Failure = null;
        await WaitAsync(11);

        Assert.NotNull(_slot.Copy);
        Assert.Single(_messages.Errors);
    }

    [Fact]
    public async Task Tick_WriteFailsDuringADrag_ReportsAfterIt()
    {
        _slot.Failure = new IOException("full");
        Change();
        _state.IsDragInProgress = true;

        await WaitAsync(12);
        Assert.Empty(_messages.Errors);
        _state.IsDragInProgress = false;
        await WaitAsync(1);

        Assert.Single(_messages.Errors);
    }

    [Fact]
    public void FlushNow_UnsavedChange_WritesBeforeReturning()
    {
        Change();

        _controller.FlushNow();
        _controller.FlushNow();

        Assert.Equal(1, _slot.WriteCount);
    }

    [Fact]
    public async Task Stop_RemovesTheCopyAndWritesNoMore()
    {
        Change();
        await _controller.WriteNowAsync();

        _controller.Stop();
        Change(600);
        await WaitAsync(60);
        _controller.FlushNow();

        Assert.Null(_slot.Copy);
    }

    [Fact]
    public async Task Dispose_UnsavedWork_KeepsTheCopy()
    {
        Change();
        await _controller.WriteNowAsync();

        _controller.Dispose();

        Assert.NotNull(_slot.Copy);
        Assert.True(_slot.Disposed);
    }
}
