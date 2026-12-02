using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

// The whole way from the menu command to the canvas: make a live shape in the real desktop shell and look at what the control is given.
// The headless tests draw without pixels, so what is drawn is checked in CanvasSceneLiveShapeTests and LiveChildOutlinesTests.
[Collection(HeadlessUi.CollectionName)]
public class LiveShapeCanvasTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    private static (DesktopShellViewModel Shell, Window Window, DocumentCanvasControl Canvas) Show()
    {
        var shell = new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var window = new Window { Width = 1280, Height = 800, Content = new DesktopShellView { DataContext = shell } };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (shell, window, window.GetVisualDescendants().OfType<DocumentCanvasControl>().Single());
    }

    private static void Render(DocumentCanvasControl canvas)
    {
        using var bitmap = new RenderTargetBitmap(new Avalonia.PixelSize(400, 300));
        bitmap.Render(canvas);
    }

    [Fact]
    public void MakeLiveShape_WithTheMenuCommand_TheCanvasGetsItsResultAndTheOutlinesWhenSelected() => HeadlessUi.Run(() =>
    {
        var (shell, window, canvas) = Show();
        var bottom = new RectangleShape { X = 100, Y = 100, Width = 200, Height = 200 };
        var cutter = new RectangleShape { X = 160, Y = 160, Width = 80, Height = 80 };
        shell.State.Edit(HistoryStepType.DrawRectangle, d => d.AddShapes(shell.State.ActiveLayerId, [bottom, cutter]));
        shell.State.SetSelection([bottom.Id, cutter.Id]);

        shell.MakeLiveDifferenceCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        var live = Assert.IsType<GroupShape>(Assert.Single(shell.State.Document.Layers[0].Shapes));
        Assert.True(live.IsLive);
        Assert.Equal([live.Id], shell.State.SelectedShapeIds.ToArray());

        // The scene is one path with a hole, the children are only outlines.
        var scene = CanvasScene.Build(canvas.Document!, canvas.ZoomPercent, canvas.OriginX, canvas.OriginY, liveResults: canvas.LiveResults);
        Assert.Equal(2, Assert.Single(scene).Path!.SubPaths.Length);
        Assert.Equal([LiveChildRole.Bottom, LiveChildRole.Cut], canvas.LiveOutlines!.Select(outline => outline.Role));

        // The brushes come from the theme, and drawing it does not throw.
        Assert.IsAssignableFrom<IBrush>(canvas.LiveAddBrush);
        Assert.IsAssignableFrom<IBrush>(canvas.LiveCutBrush);
        Render(canvas);

        shell.State.ClearSelection();
        Dispatcher.UIThread.RunJobs();
        Assert.Empty(canvas.LiveOutlines!);
        Render(canvas);

        window.Close();
    });

    [Fact]
    public void ChangingTheModeOfAChild_UndoAndRedo_TheCanvasFollows() => HeadlessUi.Run(() =>
    {
        var (shell, window, canvas) = Show();
        var bottom = new RectangleShape { X = 100, Y = 100, Width = 200, Height = 200 };
        var cutter = new RectangleShape { X = 160, Y = 160, Width = 80, Height = 80 };
        shell.State.Edit(HistoryStepType.DrawRectangle, d => d.AddShapes(shell.State.ActiveLayerId, [bottom, cutter]));
        shell.State.SetSelection([bottom.Id, cutter.Id]);
        shell.MakeLiveDifferenceCommand.Execute(null);
        var liveId = shell.State.SelectedShapeIds[0];

        shell.State.EnterGroup(liveId);
        shell.State.SetSelection([cutter.Id]);
        shell.Inspector.Properties.SetLiveModeAddCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.Single(CanvasScene.Build(canvas.Document!, 100, 0, 0, liveResults: canvas.LiveResults).Single().Path!.SubPaths);
        Assert.Equal([LiveChildRole.Bottom, LiveChildRole.Add], canvas.LiveOutlines!.Select(outline => outline.Role));

        shell.State.Undo();
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(2, CanvasScene.Build(canvas.Document!, 100, 0, 0, liveResults: canvas.LiveResults).Single().Path!.SubPaths.Length);
        Assert.Equal(PathOperationType.Difference, ((GroupShape)shell.State.Document.Layers[0].Shapes[0]).Children[1].LiveOperation);

        shell.State.Redo();
        Dispatcher.UIThread.RunJobs();

        Assert.Single(CanvasScene.Build(canvas.Document!, 100, 0, 0, liveResults: canvas.LiveResults).Single().Path!.SubPaths);
        Render(canvas);

        window.Close();
    });
}
