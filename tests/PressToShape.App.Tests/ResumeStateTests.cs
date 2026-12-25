using System;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.App.Tests;

public class ResumeStateTests
{
    private readonly FakeDrawingLibrary _library = new();
    private readonly FakeMessageDialogs _messages = new();

    private Guid Add() => _library.Add("Logo", ProjectFile.Write(Document.Create("Layer").WithArtboardSize(400, 300)));

    private TabletShellViewModel Shell(string? resume = null)
    {
        var services = new FileServices(
            new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), _messages, DocumentExporter: new FakeThumbnails());
        return new TabletShellViewModel(
            new FakeShutdown(), FakeLocalizer.Create(), services, new MessageDialogHost(), _library, takeResume: () => resume);
    }

    [Fact]
    public void WriteAndRead_RoundTrip()
    {
        var state = new ResumeState(Guid.NewGuid(), 133.3, -12.5, 0.1);

        Assert.Equal(state, ResumeState.Read(state.Write()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nonsense")]
    [InlineData("00000000000000000000000000000000;0;0;0")]
    [InlineData("00000000000000000000000000000000;100;NaN;0")]
    [InlineData("x;100;0;0")]
    public void Read_BadText_IsNothing(string? text) => Assert.Null(ResumeState.Read(text));

    [Fact]
    public async Task Capture_DrawingOpen_GivesItsViewAndSavesIt()
    {
        var shell = Shell();
        await shell.TryStartAsync();
        shell.StartNewDrawing(null);
        shell.State.Edit(Core.History.HistoryStepType.DrawRectangle, d => d.WithArtboardSize(50, 50));

        var state = ResumeState.Read(shell.CaptureResumeState());

        Assert.Equal(Assert.Single(_library.Drawings).Key, state!.Id);
    }

    [Fact]
    public async Task Capture_InTheGallery_IsNothing()
    {
        var shell = Shell();
        await shell.TryStartAsync();

        Assert.Null(shell.CaptureResumeState());
    }

    [Fact]
    public async Task Start_Resumes_TheDrawingWithItsView_AndClearsTheMarkerAfterATick()
    {
        var id = Add();
        var shell = Shell(new ResumeState(id, 250, 30, -20).Write());
        shell.Canvas.ViewportWidth = 800;
        shell.Canvas.ViewportHeight = 600;

        await shell.TryStartAsync();

        Assert.False(shell.Gallery.IsOpen);
        Assert.Equal(400, shell.State.Document.ArtboardWidth);
        Assert.Equal((250.0, 30.0, -20.0), (shell.State.ZoomPercent, shell.State.PanX, shell.State.PanY));
        Assert.True(_library.HasReopenMarker);
        await shell.AutosaveTickAsync();
        Assert.False(_library.HasReopenMarker);
    }

    [Fact]
    public async Task Start_CanvasNotSizedYet_AppliesTheViewWhenItIs()
    {
        var shell = Shell(new ResumeState(Add(), 250, 30, -20).Write());

        await shell.TryStartAsync();
        shell.Canvas.ViewportWidth = 800;
        shell.Canvas.ViewportHeight = 600;

        Assert.Equal((250.0, 30.0, -20.0), (shell.State.ZoomPercent, shell.State.PanX, shell.State.PanY));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Start_LastReopenFailedOrDrawingGone_ShowsTheGallery(bool marker)
    {
        var id = marker ? Add() : Guid.NewGuid();
        _library.HasReopenMarker = marker;
        var shell = Shell(new ResumeState(id, 100, 0, 0).Write());

        await shell.TryStartAsync();

        Assert.True(shell.Gallery.IsOpen);
        Assert.False(_library.HasReopenMarker);
        Assert.Empty(_messages.Errors);
    }
}
