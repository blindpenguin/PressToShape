using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchReferenceTests
{
    private readonly EditorState _state = new(Document.Create("Layer 1").ResizeArtboard(200, 100, 0, 0));
    private readonly FakeMessageDialogs _messages = new();
    private readonly LayerEditor _layers;
    private readonly SketchReferenceEditor _reference;

    public SketchReferenceTests()
    {
        _layers = new LayerEditor(_state, FakeLocalizer.Create(), messages: _messages);
        _reference = new SketchReferenceEditor(_state);
        _layers.AddSketch();
    }

    private static PictureData Picture() => PictureData.TryCreate(ImageImportTests.Png(40, 20))!;

    private void Load()
    {
        _reference.Load(Picture());
        _state.PlaceAndContinue();
    }

    [Fact]
    public void Load_Confirmed_IsOneStepUnderTheLayer()
    {
        Load();

        Assert.Equal((80, 40, 40, 20), (_reference.Reference!.X, _reference.Reference.Y, _reference.Reference.Width, _reference.Reference.Height));
        Assert.Equal([HistoryStepType.AddLayer, HistoryStepType.SetReference], _state.History.Steps);
    }

    [Fact]
    public void Load_Cancelled_AddsNothing()
    {
        _reference.Load(Picture());

        _state.CancelPlacement();

        Assert.Null(_reference.Reference);
    }

    [Fact]
    public void Adjust_Moved_KeepsTheNewPlace()
    {
        Load();
        var interaction = new CanvasInteraction(_state);
        _reference.Adjust();

        interaction.PointerPressed(100, 50);
        interaction.PointerMoved(130, 50);
        interaction.PointerReleased(130, 50);
        _state.ConfirmPlacement();

        Assert.Equal(110, _reference.Reference!.X);
    }

    [Fact]
    public void Adjust_Unchanged_RecordsNothing()
    {
        Load();
        var before = _state.Document;
        _reference.Adjust();

        _state.ConfirmPlacement();

        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void FadeAndRemove_AreOneStepEach()
    {
        Load();

        _reference.SetFade(0.25);
        Assert.Equal(0.25, _reference.Reference!.Appearance.Opacity);
        _reference.Remove();

        Assert.Null(_reference.Reference);
        Assert.Equal([HistoryStepType.FadeReference, HistoryStepType.RemoveReference], _state.History.Steps.TakeLast(2));
    }

    [Fact]
    public void Load_AgainOverAFadedOne_KeepsTheFade()
    {
        Load();
        _reference.SetFade(0.5);

        Load();

        Assert.Equal(0.5, _reference.Reference!.Appearance.Opacity);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Merge_WithTwoReferences_Asks(bool visible)
    {
        Load();
        _layers.AddSketch();
        _state.ActiveLayerId = _state.Document.Layers[0].Id;
        Load();
        _state.ActiveLayerId = _state.Document.Layers[1].Id;
        var kept = _state.Document.Layers[1].Sketch!.Reference;
        _messages.ReferenceAnswer = 1;

        await (visible ? _layers.MergeVisibleAsync() : _layers.MergeDownAsync());

        Assert.Single(_messages.ReferenceQuestions);
        Assert.Same(kept, _state.Document.Layers[0].Sketch!.Reference);
    }

    [Fact]
    public async Task Merge_WithTwoReferences_Cancelled_MergesNothing()
    {
        Load();
        _layers.AddSketch();
        Load();
        _state.ActiveLayerId = _state.Document.Layers[1].Id;
        var before = _state.Document;

        await _layers.MergeDownAsync();

        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void Snapshot_WhilePlacing_KeepsTheReference()
    {
        _reference.Load(Picture());

        var saved = TextEditResult.Snapshot(_state, measurer: null);

        Assert.NotNull(saved.Layers.First().Sketch!.Reference);
    }
}
