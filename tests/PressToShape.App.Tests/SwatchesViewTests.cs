using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

// Only what view models cannot show: the flyout of a square and its picker.
[Collection(HeadlessUi.CollectionName)]
public class SwatchesViewTests
{
    [Fact]
    public void NoneInThePickerOfASquare_RemovesTheFillInOneStep() => HeadlessUi.Run(() =>
    {
        var state = new EditorState(Document.Create("L"));
        var properties = new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create());
        var view = new SwatchesView { DataContext = new SwatchesViewModel(properties) };
        var window = new Window { Width = 400, Height = 900, Content = view };
        window.Show();
        var shape = new RectangleShape { Width = 10, Height = 10 };
        state.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(state.ActiveLayerId, shape));
        state.SetSelection([shape.Id]);
        Dispatcher.UIThread.RunJobs();
        var steps = state.History.Steps.Count;
        var square = view.FindControl<Button>("FillSquare")!;

        square.Flyout!.ShowAt(square);
        Dispatcher.UIThread.RunJobs();
        var none = ((ColorPickerView)((Flyout)square.Flyout).Content!).FindControl<Button>("NoneButton")!;
        none.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();

        Assert.False(square.Flyout.IsOpen);
        Assert.Null(state.Document.Layers[0].Shapes[0].Appearance.Fill);
        Assert.Equal(steps + 1, state.History.Steps.Count);
        window.Close();
    });
}
