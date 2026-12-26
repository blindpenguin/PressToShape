using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class TabletShellViewModelTests
{
    private sealed class Fixture
    {
        public Fixture(bool overlayDialogs = false)
        {
            Localizer = FakeLocalizer.Create();
            IMessageDialogs messages = overlayDialogs ? new OverlayMessageDialogs(Host, Localizer) : Messages;
            var services = new FileServices(new MemorySettingsStore(), Files, Dialogs, messages, NewDocumentDialogs: NewDocuments, DocumentExporter: new FakeThumbnails());
            Shell = new TabletShellViewModel(Shutdown, Localizer, services, Host, Library, oldCopies: OldCopies);
        }

        public ILocalizer Localizer { get; }

        public FakeFileStore Files { get; } = new();

        public FakeFileDialogs Dialogs { get; } = new();

        public FakeMessageDialogs Messages { get; } = new();

        public MessageDialogHost Host { get; } = new();

        public FakeShutdown Shutdown { get; } = new();

        public TabletShellViewModel Shell { get; }

        public FakeDrawingLibrary Library { get; } = new();

        public FakeRecoveryStore OldCopies { get; } = new();

        public SizeDialog NewDocuments { get; } = new();

        /// <summary>The app was started and a new drawing is open.</summary>
        public async Task<Fixture> WithDrawingAsync()
        {
            await Shell.TryStartAsync();
            Shell.StartNewDrawing(null);
            return this;
        }

        public void Edit() => Shell.State.Edit(
            PressToShape.Core.History.HistoryStepType.DrawRectangle,
            d => d.AddShape(Shell.State.ActiveLayerId, new PressToShape.Core.Shapes.RectangleShape { Width = 10, Height = 10 }));
    }

    /// <summary>Creates a 300 by 200 drawing, or closes without a choice.</summary>
    private sealed class SizeDialog : INewDocumentDialogs
    {
        public bool Cancel { get; set; }

        public Task ShowAsync(NewDocumentViewModel viewModel)
        {
            if (!Cancel)
            {
                viewModel.WidthText = "300";
                viewModel.HeightText = "200";
                viewModel.CreateCommand.Execute(null);
            }

            return Task.CompletedTask;
        }
    }

    private static byte[] Project(double width) =>
        PressToShape.Core.IO.ProjectFile.Write(PressToShape.Core.Documents.Document.Create("Layer").WithArtboardSize(width, 100));

    [Fact]
    public void Canvas_HandlesFollowTheLayout()
    {
        var tablet = new Fixture().Shell;
        var desktop = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

        Assert.Empty(RadiusHandlesOfASmallRectangle(tablet));
        Assert.Equal(4, RadiusHandlesOfASmallRectangle(desktop).Count);

        static IReadOnlyList<ScreenRadiusHandle> RadiusHandlesOfASmallRectangle(EditorShellViewModel shell)
        {
            var rectangle = new RectangleShape { Id = Guid.NewGuid(), Width = 90, Height = 90 };
            shell.State.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(shell.State.ActiveLayerId, rectangle));
            shell.State.Select(rectangle.Id);
            return shell.Canvas.Overlay.RadiusHandles;
        }
    }

    // ---- the regions share one state ----

    [Fact]
    public void Shell_CreatesAllRegions()
    {
        var f = new Fixture();

        Assert.NotNull(f.Shell.Toolbar);
        Assert.NotNull(f.Shell.Actions);
        Assert.NotNull(f.Shell.Panel);
        Assert.NotNull(f.Shell.Column);
        Assert.NotNull(f.Shell.Column.ColorSwatch);
        Assert.NotNull(f.Shell.Dialogs);
        Assert.NotNull(f.Shell.Toolbox);
        Assert.NotNull(f.Shell.Canvas);
        Assert.Same(f.Host, f.Shell.Dialogs);
        Assert.Same(f.Shell.Actions, f.Shell.Toolbar.Actions);
        Assert.Same(f.Shell.Inspector, f.Shell.Panel.Inspector);
        Assert.Equal(3, f.Shell.Toolbar.PanelButtons.Count);
    }

    [Fact]
    public void TheColorSwatch_OpensThePanelOfTheShell_OnTheSharedProperties()
    {
        var f = new Fixture();

        f.Shell.Column.ColorSwatch.OpenCommand.Execute(null);

        Assert.True(f.Shell.Panel.IsOpen);
        Assert.Equal(InspectorTab.Properties, f.Shell.Panel.OpenTab);
    }

    [Fact]
    public void ATool_ChosenInTheToolColumn_IsTheActiveToolOfTheEditor()
    {
        var f = new Fixture();

        f.Shell.Toolbox.Tools.Single(t => t.Definition.Tool == Tool.Ellipse).SelectCommand.Execute(null);

        Assert.Equal(Tool.Ellipse, f.Shell.State.ActiveTool);
        Assert.Equal(Tool.Ellipse, f.Shell.Toolbox.ActiveTool);
    }

    [Fact]
    public void AnEdit_ShowsInTheToolbar_TheTitle_AndTheCanvas()
    {
        var f = new Fixture();
        Assert.False(f.Shell.Toolbar.UndoButton.IsEnabled);

        f.Edit();

        Assert.True(f.Shell.Toolbar.UndoButton.IsEnabled);
        Assert.Equal("Untitled", f.Shell.Toolbar.DocumentTitle);
        Assert.Equal("Untitled — PressToShape", f.Shell.WindowTitle);
        Assert.Same(f.Shell.State.Document, f.Shell.Canvas.Document);
    }

    [Fact]
    public void ASelection_ShowsInThePropertiesTab()
    {
        var f = new Fixture();
        f.Edit();
        var shape = f.Shell.State.Document.Layers.SelectMany(l => l.Shapes).Single();

        f.Shell.State.SelectOnly(shape.Id);

        Assert.True(f.Shell.Inspector.Properties.HasSelection);
        Assert.Equal("1 selected", f.Shell.Inspector.Properties.Header);
        Assert.Equal("10", f.Shell.Inspector.Properties.Width.Text);
        Assert.True(f.Shell.Toolbar.DeleteButton.IsEnabled);
    }

    [Fact]
    public void TheZoomOfTheStatusBar_IsTheZoomOfTheEditor()
    {
        var f = new Fixture();
        Assert.Equal("100%", f.Shell.StatusBar.ZoomText);

        f.Shell.StatusBar.ZoomInCommand.Execute(null);

        Assert.Equal(150, f.Shell.State.ZoomPercent);
        Assert.Equal(150, f.Shell.Canvas.ZoomPercent);
        Assert.Equal("150%", f.Shell.StatusBar.ZoomText);
        Assert.Equal(PressToShape.App.Workspace.ZoomLevels.Presets, f.Shell.StatusBar.ZoomPresets.Select(p => p.Percent));
    }

    [Fact]
    public void TheToolbar_HasNoZoom_AndTheStatusBarIsMadeWithThePathEditor()
    {
        var f = new Fixture();

        Assert.Null(typeof(PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel).GetProperty("Zoom"));
        Assert.False(f.Shell.StatusBar.IsBusy);
    }

    // ---- the gallery ----

    [Fact]
    public async Task Start_ShowsTheGallery_WithoutADialog()
    {
        var f = new Fixture();
        f.Library.Add("Logo", Project(100));

        await f.Shell.TryStartAsync();

        Assert.True(f.Shell.Gallery.IsOpen);
        Assert.Equal("Logo", Assert.Single(f.Shell.Gallery.Items).Name);
        Assert.False(f.Shell.NewDocumentHost.IsOpen);
    }

    [Fact]
    public async Task Start_OldCopies_BecomeDrawings()
    {
        var f = new Fixture();
        var copy = new FakeOrphan(RecoveryFile.Write(
            PressToShape.Core.Documents.Document.Create("Layer"), new RecoveryHeader(DateTimeOffset.UnixEpoch, Name: "plan.p2s")));
        f.OldCopies.Orphans.Add(copy);

        await f.Shell.TryStartAsync();

        Assert.Equal("plan", Assert.Single(f.Shell.Gallery.Items).Name);
        Assert.True(copy.Deleted);
    }

    [Fact]
    public async Task OpenATile_ShowsTheDrawingWithAFreshHistory()
    {
        var f = new Fixture();
        f.Library.Add("Logo", Project(321));
        await f.Shell.TryStartAsync();

        await f.Shell.Gallery.Items[0].OpenCommand.ExecuteAsync(null);

        Assert.False(f.Shell.Gallery.IsOpen);
        Assert.Equal(321, f.Shell.State.Document.ArtboardWidth);
        Assert.Equal("Logo", f.Shell.Toolbar.DocumentTitle);
        Assert.False(f.Shell.State.CanUndo);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LeavingADrawing_SavesItAndShowsTheGallery(bool back)
    {
        var f = await new Fixture().WithDrawingAsync();
        f.Edit();

        if (back)
        {
            Assert.False(await f.Shell.RequestBackAsync());
        }
        else
        {
            await ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)f.Shell.Toolbar.GalleryButton.Command!).ExecuteAsync(null);
        }

        Assert.True(f.Shell.Gallery.IsOpen);
        Assert.Equal("Untitled", Assert.Single(f.Library.Drawings).Value.Name);
        Assert.Empty(f.Messages.Questions);
        Assert.Equal(0, f.Shutdown.Calls);
    }

    [Fact]
    public async Task RequestBack_WithTheRingMenuOpen_ClosesOnlyTheRing()
    {
        var f = await new Fixture().WithDrawingAsync();
        var ring = f.Shell.Canvas.Ring!;
        ring.Open(RingMenuMode.EmptyCanvas, 100, 100);
        var opened = ring.IsOpen;

        var left = await f.Shell.RequestBackAsync();

        Assert.True(opened);
        Assert.False(left);
        Assert.False(ring.IsOpen);
        Assert.False(f.Shell.Gallery.IsOpen);
    }

    [Fact]
    public async Task LeavingAnUnchangedNewDrawing_StoresNothing()
    {
        var f = await new Fixture().WithDrawingAsync();

        await f.Shell.RequestBackAsync();

        Assert.True(f.Shell.Gallery.IsOpen);
        Assert.Empty(f.Library.Drawings);
    }

    [Theory]
    [InlineData("Stay", false)]
    [InlineData("Lose changes", true)]
    public async Task Leaving_SaveFails_Asks(string answer, bool left)
    {
        var f = await new Fixture().WithDrawingAsync();
        f.Edit();
        f.Library.Failure = new System.IO.IOException("full");

        var leaving = f.Shell.RequestBackAsync();
        while (!f.Host.IsOpen)
        {
            await Task.Delay(1);
        }

        f.Library.Failure = null;
        f.Host.Current!.Buttons.Single(b => b.Text == answer).Command.Execute(null);
        await leaving;

        Assert.Equal(left, f.Shell.Gallery.IsOpen);
        Assert.Single(f.Messages.Errors);
        Assert.Single(f.Shell.State.Document.Layers[0].Shapes);
    }

    [Fact]
    public async Task New_SavesTheOpenDrawingAndStartsTheNext()
    {
        var f = await new Fixture().WithDrawingAsync();
        f.Edit();

        await f.Shell.NewCommand.ExecuteAsync(null);

        Assert.Single(f.Library.Drawings);
        Assert.Equal(300, f.Shell.State.Document.ArtboardWidth);
        Assert.Equal("Untitled 2", f.Shell.DocumentName);
        Assert.False(f.Shell.Gallery.IsOpen);
        Assert.Empty(f.Messages.Questions);
    }

    [Fact]
    public async Task New_Cancelled_StaysInTheGallery()
    {
        var f = new Fixture();
        f.NewDocuments.Cancel = true;
        await f.Shell.TryStartAsync();

        await f.Shell.Gallery.NewCommand.ExecuteAsync(null);

        Assert.True(f.Shell.Gallery.IsOpen);
    }

    [Fact]
    public async Task SaveACopy_WritesAFileWithoutConnectingIt()
    {
        var f = await new Fixture().WithDrawingAsync();
        f.Edit();
        f.Dialogs.SaveAnswers.Enqueue("/out/plan");
        var copy = f.Shell.Actions.Tabs[0].Sections[0].Actions[1];

        copy.Command.Execute(null); // the fakes answer at once

        Assert.True(f.Files.Files.ContainsKey("/out/plan.p2s"));
        Assert.Equal("Untitled.p2s", Assert.Single(f.Dialogs.SuggestedSaveNames));
        Assert.Equal("Untitled", f.Shell.DocumentName);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Preferences_HaveTheAutosaveSwitchOnTheDesktopOnly(bool desktop)
    {
        var settings = new FakeSettingsDialogs();
        var services = TestFileServices.Create(settingsDialogs: settings);
        EditorShellViewModel shell = desktop
            ? new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), services)
            : new TabletShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), services, new MessageDialogHost(), new FakeDrawingLibrary());

        var opening = shell.OpenSettingsCommand.ExecuteAsync(null);

        Assert.Equal(desktop, settings.Shown!.OffersAutosave);
        settings.Close(ok: false);
        await opening;
    }

    [Fact]
    public async Task Flush_WritesTheOpenDrawing()
    {
        var f = await new Fixture().WithDrawingAsync();
        f.Edit();

        f.Shell.FlushAutosave();

        Assert.Single(f.Library.Drawings);
    }

    [Fact]
    public async Task Leave_InTheGallery_EndsTheApp()
    {
        var f = new Fixture();
        await f.Shell.TryStartAsync();

        Assert.True(await f.Shell.RequestLeaveAsync());
        Assert.Equal(1, f.Shutdown.Calls);
    }

    [Fact]
    public async Task Leave_WhileADialogIsOpen_ClosesItAsCancel_AndTheAppStays()
    {
        var f = new Fixture();
        var dialog = MessageDialogViewModel.ForError(f.Localizer, "Something went wrong");
        var shown = f.Host.ShowAsync(dialog);

        var left = await f.Shell.RequestLeaveAsync();

        Assert.False(left);
        Assert.Null(await shown);
        Assert.Equal(0, f.Shutdown.Calls);
        Assert.False(f.Host.IsOpen);
    }

    // ---- the Back button ----

    [Fact]
    public async Task Back_WhileADialogIsOpen_ClosesOnlyTheDialog()
    {
        var f = new Fixture();
        f.Shell.Panel.Toggle(InspectorTab.Layers);
        f.Shell.Column.Groups[0].OpenFlyoutCommand.Execute(null);
        var shown = f.Host.ShowAsync(MessageDialogViewModel.ForError(f.Localizer, "Oops"));

        var left = await f.Shell.RequestBackAsync();

        Assert.False(left);
        Assert.Null(await shown);
        Assert.True(f.Shell.Column.HasOpenFlyout);
        Assert.True(f.Shell.Panel.IsOpen);
    }

    [Fact]
    public async Task TryBack_WhileThePanelIsOpen_ClosesThePanelWithoutAMessage()
    {
        var f = new Fixture();
        f.Shell.Panel.Toggle(InspectorTab.History);

        var left = await f.Shell.TryRequestBackAsync();

        Assert.False(left);
        Assert.False(f.Shell.Panel.IsOpen);
        Assert.Empty(f.Messages.Errors);
    }

    [Fact]
    public async Task TryBack_InTheGallery_LeavesTheApp()
    {
        var f = new Fixture();
        await f.Shell.TryStartAsync();

        var left = await f.Shell.TryRequestBackAsync();

        Assert.True(left);
        Assert.Equal(1, f.Shutdown.Calls);
        Assert.Empty(f.Messages.Errors);
    }

    [Fact]
    public async Task Back_WhileTheRenameDialogIsOpen_ClosesOnlyIt()
    {
        var f = new Fixture();
        f.Library.Add("Logo", Project(100));
        await f.Shell.TryStartAsync();
        var renaming = f.Shell.Gallery.Items[0].RenameCommand.ExecuteAsync(null);

        var left = await f.Shell.RequestBackAsync();
        await renaming;

        Assert.False(left);
        Assert.False(f.Shell.Gallery.RenameHost.IsOpen);
        Assert.Equal(0, f.Shutdown.Calls);
    }

    [Fact]
    public async Task Back_WhileAToolFlyoutIsOpen_ClosesOnlyTheFlyout()
    {
        var f = new Fixture();
        f.Edit();
        f.Shell.Panel.Toggle(InspectorTab.Layers);
        f.Shell.Column.Groups[3].OpenFlyoutCommand.Execute(null);

        var left = await f.Shell.RequestBackAsync();

        Assert.False(left);
        Assert.False(f.Shell.Column.HasOpenFlyout);
        Assert.True(f.Shell.Panel.IsOpen);
        Assert.Empty(f.Messages.Questions);
        Assert.Equal(0, f.Shutdown.Calls);
    }

    [Fact]
    public async Task Back_WhileSimplifyIsOpen_ClosesOnlyTheBar()
    {
        var f = new Fixture();
        var path = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(5, 0), new DocumentNode(10, 0)]);
        f.Shell.State.Edit(HistoryStepType.DrawPath, d => d.AddShape(f.Shell.State.ActiveLayerId, path));
        f.Shell.State.SetSelection([path.Id]);
        await f.Shell.Simplification.StartAsync();

        var left = await f.Shell.RequestBackAsync();

        Assert.False(left);
        Assert.False(f.Shell.Simplification.IsOpen);
        Assert.Empty(f.Messages.Questions);
        Assert.Equal(0, f.Shutdown.Calls);
    }

    [Fact]
    public async Task Back_WhileThePanelIsOpen_ClosesOnlyThePanel_EvenWithUnsavedChanges()
    {
        var f = new Fixture();
        f.Edit();
        f.Shell.Panel.Toggle(InspectorTab.History);

        var left = await f.Shell.RequestBackAsync();

        Assert.False(left);
        Assert.False(f.Shell.Panel.IsOpen);
        Assert.Empty(f.Messages.Questions);
        Assert.Equal(0, f.Shutdown.Calls);
    }

    [Fact]
    public async Task Back_WhileTheActionsPanelIsOpen_ClosesOnlyThePanel()
    {
        var f = new Fixture();
        f.Shell.Panel.Toggle(InspectorTab.Layers);
        f.Shell.Actions.ToggleCommand.Execute(null);

        var left = await f.Shell.RequestBackAsync();

        Assert.False(left);
        Assert.False(f.Shell.Actions.IsOpen);
        Assert.True(f.Shell.Panel.IsOpen);
    }

    [Fact]
    public void OpeningTheActionsPanel_ClosesAToolFlyout()
    {
        var f = new Fixture();
        f.Shell.Column.Groups[0].OpenFlyoutCommand.Execute(null);

        f.Shell.Actions.ToggleCommand.Execute(null);

        Assert.False(f.Shell.Column.HasOpenFlyout);
    }

    [Fact]
    public async Task Back_PressedRepeatedly_ClosesFlyoutThenPanelThenTheDrawing()
    {
        var f = await new Fixture().WithDrawingAsync();
        f.Shell.Panel.Toggle(InspectorTab.Properties);
        f.Shell.Column.Groups[1].OpenFlyoutCommand.Execute(null);

        await f.Shell.RequestBackAsync();
        Assert.False(f.Shell.Column.HasOpenFlyout);
        Assert.True(f.Shell.Panel.IsOpen);

        await f.Shell.RequestBackAsync();
        Assert.False(f.Shell.Panel.IsOpen);
        Assert.False(f.Shell.Gallery.IsOpen);

        await f.Shell.RequestBackAsync();
        Assert.True(f.Shell.Gallery.IsOpen);
    }

    // ---- a new document while things are open ----

    [Fact]
    public async Task NewDocument_WhileTheLayersPanelIsOpen_KeepsThePanelAndShowsTheNewDocument()
    {
        var f = new Fixture();
        f.Edit();
        f.Shell.Panel.Toggle(InspectorTab.Layers);

        await f.Shell.NewCommand.ExecuteAsync(null);

        Assert.True(f.Shell.Panel.IsOpen);
        Assert.Equal(InspectorTab.Layers, f.Shell.Panel.OpenTab);
        Assert.Empty(f.Shell.State.Document.Layers.SelectMany(l => l.Shapes));
    }

    // ---- recent files ----

    private static async Task<MemorySettingsStore> SaveOneFile(bool remembersRecentFiles)
    {
        var localizer = FakeLocalizer.Create();
        var settings = new MemorySettingsStore();
        var dialogs = new FakeFileDialogs();
        dialogs.SaveAnswers.Enqueue("/work/plan.p2s");
        var services = new FileServices(settings, new FakeFileStore(), dialogs, new FakeMessageDialogs(), remembersRecentFiles);
        var shell = new TabletShellViewModel(new FakeShutdown(), localizer, services, new MessageDialogHost(), new FakeDrawingLibrary());

        await shell.SaveAsCommand.ExecuteAsync(null);

        return settings;
    }

    [Fact]
    public async Task RecentFiles_AreKept_ByDefault()
    {
        var settings = await SaveOneFile(remembersRecentFiles: true);

        Assert.NotNull(settings.Current.RecentFiles);
    }

    [Fact]
    public async Task RecentFiles_AreNotKept_WhenTheServicesSayNo()
    {
        var settings = await SaveOneFile(remembersRecentFiles: false);

        Assert.Null(settings.Current.RecentFiles);
    }

    [Fact]
    public void TheActionsPanel_HasNoRecentFilesList()
    {
        var f = new Fixture();

        var all = f.Shell.Actions.Tabs.SelectMany(tab => tab.Actions).Select(action => action.Label);

        Assert.DoesNotContain(all, h => h.Contains("Recent"));
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        var f = new Fixture();
        var services = new FileServices(new MemorySettingsStore(), f.Files, f.Dialogs, f.Messages);

        Assert.Throws<ArgumentNullException>(() => new TabletShellViewModel(null!, f.Localizer, services, f.Host, new FakeDrawingLibrary()));
        Assert.Throws<ArgumentNullException>(() => new TabletShellViewModel(f.Shutdown, null!, services, f.Host, new FakeDrawingLibrary()));
        Assert.Throws<ArgumentNullException>(() => new TabletShellViewModel(f.Shutdown, f.Localizer, null!, f.Host, new FakeDrawingLibrary()));
        Assert.Throws<ArgumentNullException>(() => new TabletShellViewModel(f.Shutdown, f.Localizer, services, null!, new FakeDrawingLibrary()));
        Assert.Throws<ArgumentNullException>(() => new TabletShellViewModel(f.Shutdown, f.Localizer, services, f.Host, null!));
    }
}
