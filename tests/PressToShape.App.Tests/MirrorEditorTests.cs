using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorEditorTests
{
    [Fact]
    public async Task MakeAsync_Selection_IsOneStepAndSelectsTheClosedMirror()
    {
        var document = Document.Create("x");
        var square = MirrorFixture.Square;
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [square]));
        var editor = new MirrorEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        state.SetSelection([square.Id]);

        await editor.MakeAsync();

        var mirror = Assert.IsType<GroupShape>(Assert.Single(state.Document.Layers[0].Shapes));
        Assert.NotNull(mirror.Mirror);
        Assert.Equal(mirror.Id, state.SelectedShapeId);
        Assert.Null(state.EnteredGroupId);
        state.Undo();
        Assert.Equal(square with { Number = 1 }, Assert.Single(state.Document.Layers[0].Shapes));
        Assert.False(state.CanUndo);
    }

    [Fact]
    public async Task AddAsync_MirrorAndShape_MovesTheShapeInside()
    {
        var circle = new EllipseShape { X = 40, Width = 10, Height = 10 };
        var fixture = new MirrorFixture(others: circle);
        fixture.State.SetSelection([fixture.Id, circle.Id]);

        Assert.True(fixture.Editor.CanAdd);
        await fixture.Editor.AddAsync();

        Assert.Equal(2, fixture.Mirror.Children.Length);
    }

    [Fact]
    public async Task RemoveAsync_SourceOfAMirrorInsideAGroup_EntersThatGroup()
    {
        var mirror = new GroupShape { Children = [MirrorFixture.Square], Mirror = new MirrorSettings { X = 100, Y = 15, Keep1 = MirrorSide.Negative } };
        var outer = new GroupShape { Children = [mirror, new EllipseShape { X = 40, Width = 10, Height = 10 }] };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [outer]));
        var editor = new MirrorEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        Assert.True(state.EnterGroup(outer.Id));
        Assert.True(state.EnterGroup(mirror.Id));
        state.SetSelection([MirrorFixture.Square.Id]);

        await editor.RemoveAsync();

        Assert.Equal(outer.Id, state.EnteredGroupId);
        Assert.Equal(MirrorFixture.Square.Id, state.SelectedShapeId);
    }

    [Fact]
    public async Task RemoveAsync_SourceOfATopLevelMirror_LeavesEveryGroup()
    {
        var fixture = new MirrorFixture();
        fixture.Enter();
        fixture.State.SetSelection([MirrorFixture.Square.Id]);

        await fixture.Editor.RemoveAsync();

        Assert.Null(fixture.State.EnteredGroupId);
        Assert.Equal(MirrorFixture.Square.Id, fixture.State.SelectedShapeId);
    }

    [Fact]
    public async Task ExpandAsync_Mirror_GivesAPlainGroup()
    {
        var fixture = new MirrorFixture();
        fixture.Select();

        await fixture.Editor.ExpandAsync();

        var group = Assert.IsType<GroupShape>(Assert.Single(fixture.Shapes));
        Assert.Null(group.Mirror);
        Assert.Equal(2, group.Children.Length);
    }

    [Fact]
    public async Task ReleaseAsync_Mirror_GivesTheSourceBack()
    {
        var fixture = new MirrorFixture();
        fixture.Select();

        await fixture.Editor.ReleaseAsync();

        Assert.Equal(MirrorFixture.Square with { Number = 1 }, Assert.Single(fixture.Shapes));
    }

    [Fact]
    public void SwapSide_FirstAxis_KeepsTheOtherSideAsOneStep()
    {
        var fixture = new MirrorFixture();
        fixture.Select();

        fixture.Editor.SwapSide(0);

        Assert.Equal(MirrorSide.Positive, fixture.Settings.Keep1);
        fixture.State.Undo();
        Assert.Equal(MirrorSide.Negative, fixture.Settings.Keep1);
    }

    [Fact]
    public void Change_AxisThatNothingCrosses_TakesTheSideOfTheSources()
    {
        var fixture = new MirrorFixture();
        fixture.Select();

        fixture.Editor.Change(s => s with { X = 0 });

        Assert.Equal(MirrorSide.Positive, fixture.Settings.Keep1);
    }

    [Fact]
    public void Change_SecondAxisOn_TakesTheSideOfTheSources()
    {
        var fixture = new MirrorFixture(new MirrorSettings { X = 100, Y = 100 });
        fixture.Select();
        Assert.False(fixture.Editor.CanSwapSecond);

        Assert.True(fixture.Editor.Change(s => s with { SecondAxis = true }));

        // The source is above the horizontal axis, whose positive side is below it.
        Assert.Equal(MirrorSide.Negative, fixture.Settings.Keep2);
        Assert.True(fixture.Editor.CanSwapSecond);
    }

    [Fact]
    public void Change_HiddenMirror_DoesNothing()
    {
        var fixture = new MirrorFixture();

        Assert.False(fixture.Editor.CanChange);
        Assert.False(fixture.Editor.Change(s => s with { X = 1 }));
        Assert.False(fixture.State.CanUndo);
    }
}
