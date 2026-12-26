using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class PropertiesViewTransformTests
{
    private static readonly string[] DistributeVerticallyDistributeHorizontalItems = ["Distribute vertically", "Distribute horizontally", "Flip Vertical"];

    private static readonly string[] CommandNames =
    [
        "rotate cw", "rotate ccw", "flip h", "flip v", "align left", "align center", "align right", "align top", "align middle", "align bottom",
        "distribute h", "distribute v",
    ];

    private static (EditorState State, PropertiesView View, Window Window, System.Collections.Generic.Dictionary<string, SwitchableCommand> Commands) Show(bool touch = false)
    {
        var commands = CommandNames.ToDictionary(name => name, _ => new SwitchableCommand(true));
        var none = new SwitchableCommand(false);
        var objects = new ObjectMenuCommands(
            none, none, none, none, none, none, none, none, none, none,
            commands["rotate cw"], commands["rotate ccw"], commands["flip h"], commands["flip v"],
            commands["align left"], commands["align center"], commands["align right"], commands["align top"], commands["align middle"], commands["align bottom"],
            commands["distribute h"], commands["distribute v"], ObjectMenuCommands.Disabled.CropImage);
        var shapes = Enumerable.Range(0, 3).Select(i => new RectangleShape { X = i * 50, Width = 10, Height = 10 }).ToArray();
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, shapes));
        state.SetSelection(shapes.Select(shape => shape.Id));
        var properties = new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create(), objectCommands: objects);
        var view = new PropertiesView { DataContext = properties };
        var host = new Border { Child = view };
        if (touch)
        {
            host.Classes.Add("touch");
            TouchSizes.ApplyTo(host);
        }

        var window = new Window { Width = 360, Height = 1400, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (state, view, window, commands);
    }

    private static Button? ButtonNamed(PropertiesView view, string name) =>
        view.GetVisualDescendants().OfType<Button>().FirstOrDefault(button => AutomationProperties.GetName(button) == name);

    [Theory]
    [InlineData("Rotate 90° Counterclockwise", "rotate ccw")]
    [InlineData("Rotate 90° Clockwise", "rotate cw")]
    [InlineData("Flip Horizontal", "flip h")]
    [InlineData("Flip Vertical", "flip v")]
    [InlineData("Align Left", "align left")]
    [InlineData("Align Center", "align center")]
    [InlineData("Align Right", "align right")]
    [InlineData("Align Top", "align top")]
    [InlineData("Align Middle", "align middle")]
    [InlineData("Align Bottom", "align bottom")]
    [InlineData("Distribute horizontally", "distribute h")]
    [InlineData("Distribute vertically", "distribute v")]
    public void Buttons_AreShownAndBoundToTheirCommand(string name, string command) => HeadlessUi.Run(() =>
    {
        var (_, view, window, commands) = Show();

        var button = ButtonNamed(view, name);

        Assert.NotNull(button);
        Assert.True(button!.IsEffectivelyVisible);
        Assert.Same(commands[command], button.Command);
        Assert.True(button.IsEffectivelyEnabled);
        window.Close();
    });

    [Fact]
    public void Buttons_OnTheTabletLayout_StayInsideThePanel() => HeadlessUi.Run(() =>
    {
        var (_, view, window, _) = Show(touch: true);

        foreach (var name in DistributeVerticallyDistributeHorizontalItems)
        {
            var button = ButtonNamed(view, name)!;
            var right = button.TranslatePoint(new Point(button.Bounds.Width, 0), view)!.Value.X;
            Assert.True(right <= view.Bounds.Width, $"{name} ends at {right} in a panel of {view.Bounds.Width}");
        }

        window.Close();
    });

    [Fact]
    public void AlignToDropdown_ShowsTheSixEntriesAndWritesThePreference() => HeadlessUi.Run(() =>
    {
        var (state, view, window, _) = Show();
        var box = view.GetVisualDescendants().OfType<ComboBox>().Single(combo => AutomationProperties.GetName(combo) == "Align to");
        Assert.Equal(6, box.ItemCount);
        Assert.Equal(AlignTarget.Selection, ((AlignTargetItem)box.SelectedItem!).Target);

        box.SelectedIndex = 3;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(AlignTarget.LastSelected, state.Align.Target);

        state.Align.Target = AlignTarget.Artboard;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(1, box.SelectedIndex);

        window.Close();
    });
}
