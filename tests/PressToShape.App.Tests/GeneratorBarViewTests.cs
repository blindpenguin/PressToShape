using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class GeneratorBarViewTests
{
    [Fact]
    public void Bar_SitsBelowTheGeneratorAndAClickKeepsTheSelection() => HeadlessUi.Run(() =>
    {
        var generator = new GroupShape
        {
            Children = [new RectangleShape { X = -20, Y = -20, Width = 40, Height = 40 }],
            Generator = new GeneratorSettings { OriginX = 600, OriginY = 300 },
        };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        var editor = new GeneratorEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        var canvas = new CanvasAreaViewModel(state, generators: editor, bar: new GeneratorBarPreferences(new MemorySettingsStore()));
        var view = new CanvasAreaView { DataContext = canvas };
        var window = new Window { Content = view, Width = 1200, Height = 900 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var bar = view.GetVisualDescendants().OfType<GeneratorBarView>().Single();

        Assert.True(bar.IsVisible);
        Assert.Equal(CanvasMapping.ToScreen(600, canvas.OriginX, state.ZoomPercent), canvas.Bar!.X + bar.Bounds.Width / 2, 1.0);

        var circle = bar.GetVisualDescendants().OfType<ToggleButton>().ElementAt(1);
        var at = circle.TranslatePoint(new Point(circle.Bounds.Width / 2, circle.Bounds.Height / 2), window)!.Value;
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(GeneratorLayoutType.Circle, ((GroupShape)state.Document.Layers[0].Shapes[0]).Generator!.Layout);
        Assert.Single(state.SelectedShapeIds);
        Assert.True(circle.IsChecked);
        window.Close();
    });
}
