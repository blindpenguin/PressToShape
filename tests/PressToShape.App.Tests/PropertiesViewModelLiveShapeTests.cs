using System;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class PropertiesViewModelLiveShapeTests
{
    private sealed class Fixture
    {
        public Fixture(GroupShape live)
        {
            Live = live;
            var document = Document.Create("x");
            State = new EditorState(document.AddShapes(document.Layers[0].Id, [live])) { ActiveTool = Tool.Select };
            var localizer = FakeLocalizer.Create();
            var editor = new LiveShapeEditor(State, new FakeMessageDialogs(), localizer);
            Properties = new PropertiesViewModel(State, new SelectionEditor(State), localizer, liveShapes: editor);
        }

        public EditorState State { get; }

        public PropertiesViewModel Properties { get; }

        public GroupShape Live { get; }

        public void SelectChild(int index)
        {
            State.EnterGroup(Live.Id);
            State.SetSelection([Live.Children[index].Id]);
        }
    }

    private static RectangleShape Square(double x, double size, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Y = x, Width = size, Height = size, LiveOperation = operation };

    private static GroupShape Ring() => new() { IsLive = true, Children = [Square(0, 100), Square(30, 40, PathOperationType.Difference)] };

    [Fact]
    public void SelectedLiveShape_ShowsItsAppearanceAndNoMode()
    {
        var fixture = new Fixture(Ring());

        fixture.State.SetSelection([fixture.Live.Id]);

        Assert.True(fixture.Properties.ShowAppearance);
        Assert.False(fixture.Properties.ShowLiveMode);
        Assert.False(fixture.Properties.ShowLiveShape);
    }

    [Fact]
    public void SelectedChild_ShowsTheModeAndHidesTheAppearance()
    {
        var fixture = new Fixture(Ring());

        fixture.SelectChild(1);

        Assert.True(fixture.Properties.ShowLiveMode);
        Assert.True(fixture.Properties.ShowLiveShape);
        Assert.False(fixture.Properties.ShowAppearance);
        Assert.True(fixture.Properties.LiveModeEnabled);
        Assert.True(fixture.Properties.IsLiveModeSubtract);
        Assert.False(fixture.Properties.IsLiveModeAdd);
        Assert.False(fixture.Properties.IsLiveModeIntersect);
        Assert.False(fixture.Properties.IsLiveModeExclude);
    }

    [Fact]
    public void SelectedBottomChild_ShowsTheModeDisabled()
    {
        var fixture = new Fixture(Ring());

        fixture.SelectChild(0);

        Assert.True(fixture.Properties.ShowLiveMode);
        Assert.False(fixture.Properties.LiveModeEnabled);
        Assert.False(fixture.Properties.SetLiveModeSubtractCommand.CanExecute(null));
    }

    [Fact]
    public void FirstChildHidden_TheNextVisibleChildIsTheBottomOne()
    {
        var live = new GroupShape { IsLive = true, Children = [Square(0, 100) with { IsVisible = false }, Square(10, 50), Square(30, 10, PathOperationType.Difference)] };
        var fixture = new Fixture(live);

        fixture.SelectChild(1);

        Assert.False(fixture.Properties.LiveModeEnabled);
    }

    [Fact]
    public async Task SetLiveModeCommand_ChangesTheChildAsOneStepAndKeepsTheSelection()
    {
        var fixture = new Fixture(Ring());
        fixture.SelectChild(1);

        await fixture.Properties.SetLiveModeIntersectCommand.ExecuteAsync(null);

        var live = (GroupShape)fixture.State.Document.Layers[0].Shapes[0];
        Assert.Equal(PathOperationType.Intersection, live.Children[1].LiveOperation);
        Assert.True(fixture.Properties.IsLiveModeIntersect);
        Assert.False(fixture.Properties.IsLiveModeSubtract);
        Assert.Equal([HistoryStepType.ChangeLiveOperation], fixture.State.History.Steps);
        Assert.Equal([fixture.Live.Children[1].Id], fixture.State.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void SelectedLiveShapeWithEmptyResult_ShowsTheHint()
    {
        var live = new GroupShape { IsLive = true, Children = [Square(30, 40), Square(0, 100, PathOperationType.Difference)] };
        var fixture = new Fixture(live);

        fixture.State.SetSelection([live.Id]);

        Assert.True(fixture.Properties.ShowLiveEmptyHint);
        Assert.True(fixture.Properties.ShowLiveShape);
        Assert.True(fixture.Properties.ShowAppearance);
    }

    [Fact]
    public void SelectedLiveShapeWithAResult_ShowsNoHint()
    {
        var fixture = new Fixture(Ring());

        fixture.State.SetSelection([fixture.Live.Id]);

        Assert.False(fixture.Properties.ShowLiveEmptyHint);
    }

    [Fact]
    public void HintFollowsAnEditThatMakesTheResultEmpty()
    {
        var fixture = new Fixture(Ring());
        fixture.State.SetSelection([fixture.Live.Id]);
        var emptied = fixture.Live with { Children = [Square(30, 40), Square(0, 100, PathOperationType.Difference)] };

        fixture.State.Document = fixture.State.Document.UpdateShapes(new System.Collections.Generic.Dictionary<Guid, Shape> { [fixture.Live.Id] = emptied });

        Assert.True(fixture.Properties.ShowLiveEmptyHint);
    }

    [Fact]
    public void NothingSelected_ShowsNoLiveShapeSection()
    {
        var fixture = new Fixture(Ring());

        Assert.False(fixture.Properties.ShowLiveShape);
        Assert.True(fixture.Properties.ShowAppearance);
    }

    [Fact]
    public void PlainShape_ShowsNoLiveShapeSection()
    {
        var plain = Square(0, 10);
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [plain])) { ActiveTool = Tool.Select };
        var properties = new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create());

        state.SetSelection([plain.Id]);

        Assert.False(properties.ShowLiveShape);
        Assert.True(properties.ShowAppearance);
    }

    [Fact]
    public void ModeIsEnabledAgainWhenADragEnds()
    {
        var fixture = new Fixture(Ring());
        fixture.State.EnterGroup(fixture.Live.Id);

        // The child is selected by the press that starts the drag, so the mode is asked for while the drag is in progress.
        fixture.State.IsDragInProgress = true;
        fixture.State.SetSelection([fixture.Live.Children[1].Id]);
        Assert.False(fixture.Properties.LiveModeEnabled);
        var changed = new System.Collections.Generic.List<string?>();
        fixture.Properties.PropertyChanged += (_, e) => changed.Add(e.PropertyName);
        var commandChanged = 0;
        fixture.Properties.SetLiveModeAddCommand.CanExecuteChanged += (_, _) => commandChanged++;

        fixture.State.IsDragInProgress = false;

        // The view only learns of the change through these notifications.
        Assert.Contains(nameof(PropertiesViewModel.LiveModeEnabled), changed);
        Assert.True(commandChanged > 0);
        Assert.True(fixture.Properties.SetLiveModeAddCommand.CanExecute(null));
    }
}
