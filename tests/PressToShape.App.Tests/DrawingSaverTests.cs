using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

public class DrawingSaverTests
{
    private readonly EditorState _state = new(Document.Create("Layer"));
    private readonly FakeDrawingLibrary _library = new();
    private readonly ManualTimeProvider _time = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly DrawingSaver _saver;

    public DrawingSaverTests()
    {
        _saver = new DrawingSaver(_state, _library, new FakeTextMeasurer(), _time, _messages, FakeLocalizer.Create());
        _saver.Start(null, "Untitled");
    }

    private void Change(double width = 500) => _state.Edit(HistoryStepType.DrawRectangle, d => d.WithArtboardSize(width, 100));

    private async Task WaitAsync(int seconds)
    {
        for (var i = 0; i < seconds; i++)
        {
            _time.Advance(1000);
            await _saver.TickAsync();
        }
    }

    private Document Stored() => ProjectFile.Read(Assert.Single(_library.Drawings).Value.Bytes).Document!;

    [Fact]
    public async Task Tick_NoChange_StoresNothing()
    {
        await WaitAsync(60);

        Assert.Empty(_library.Drawings);
        Assert.Null(_saver.Id);
    }

    [Fact]
    public async Task Tick_FirstChange_CreatesTheDrawingAfterTheQuietTime()
    {
        Change();

        await WaitAsync(10);
        Assert.Empty(_library.Drawings);
        await WaitAsync(1);

        Assert.Equal(500, Stored().ArtboardWidth);
        Assert.Equal(_library.Drawings.Keys.Single(), _saver.Id);
        Assert.Equal("Untitled", _library.Drawings.Values.Single().Name);
        await WaitAsync(60);
        Assert.Equal(1, _library.WriteCount);
    }

    [Fact]
    public async Task Tick_ChangesKeepComing_SavesAfterTheLongestWait()
    {
        for (var i = 0; i < 31; i++)
        {
            Change(200 + i);
            await WaitAsync(1);
        }

        Assert.Equal(1, _library.WriteCount);
    }

    [Fact]
    public async Task SaveNow_TextBeingTyped_IsIncludedAndTheEditGoesOn()
    {
        _state.TextEdit = new TextEditSession(new TextShape { Text = "Hi", FontSize = 10 }, isNew: true);

        Assert.True(await _saver.SaveNowAsync());

        Assert.Single(Stored().Layers[0].Shapes);
        Assert.NotNull(_state.TextEdit);
        Assert.False(_state.CanUndo);
    }

    [Fact]
    public async Task SaveNow_ExistingDrawing_ReplacesIt()
    {
        var id = _library.Add("Logo", ProjectFile.Write(_state.Document));
        _saver.Start(id, "Logo");
        Change();

        await _saver.SaveNowAsync();

        Assert.Equal(500, Stored().ArtboardWidth);
    }

    [Fact]
    public async Task Tick_WriteFails_ReportsOnceAndTriesAgain()
    {
        _library.Failure = new IOException("full");
        Change();

        await WaitAsync(80);
        Assert.Single(_messages.Errors);

        _library.Failure = null;
        await WaitAsync(31);
        Assert.Equal(500, Stored().ArtboardWidth);
    }

    [Fact]
    public async Task SaveNow_WriteFails_SaysSo()
    {
        _library.Failure = new IOException("full");
        Change();

        Assert.False(await _saver.SaveNowAsync());
    }

    [Fact]
    public void FlushNow_UnsavedChange_IsStoredAtOnce()
    {
        Change();

        _saver.FlushNow();

        Assert.Equal(500, Stored().ArtboardWidth);
    }

    [Theory]
    [InlineData("Logo", "Logo")]
    [InlineData("Sign", "Sign 3")]
    [InlineData("sign", "sign 3")]
    public void Unique_TakenName_GetsTheNextFreeNumber(string wanted, string expected) =>
        Assert.Equal(expected, DrawingNames.Unique(wanted, ["Sign", "Sign 2"]));
}
