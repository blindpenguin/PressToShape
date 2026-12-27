using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using PressToShape.Core.Tests;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class CanvasAreaViewTextFocusTests
{
    // A pen or a finger gives the canvas the focus when it is lifted, after the press has opened the text. The editor takes it back.
    [Fact]
    public void Release_AfterAPressThatOpenedAText_KeepsItOpenAndFocused() => HeadlessUi.Run(() =>
    {
        var document = Document.Create("L");
        var text = new TextShape { X = 100, Y = 100, Width = 100, Height = 40, Text = "Hello", FontSize = 30 };
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [text])) { ActiveTool = Tool.Text };
        var canvas = new CanvasAreaViewModel(state, textMeasurer: new FakeTextMeasurer());
        var view = new CanvasAreaView { DataContext = canvas };
        var window = new Window { Content = view, Width = 1400, Height = 1000 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var viewport = view.FindControl<Control>("Viewport")!;
        var at = viewport.TranslatePoint(new Point(canvas.OriginX + 120, canvas.OriginY + 115), window)!.Value;
        window.AddHandler(InputElement.PointerReleasedEvent, (_, _) => viewport.Focus(), RoutingStrategies.Tunnel);
        window.MouseDown(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.True(canvas.IsEditingText);
        Assert.True(view.FindControl<TextEditorControl>("TextEditor")!.Box.IsFocused);
        window.Close();
    });
}
