using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorEditorTests
{
    private sealed class Fixture
    {
        private int _next;
        private int _seed;

        public Fixture(params Shape[] shapes)
        {
            var document = Document.Create("x");
            State = new EditorState(document.AddShapes(document.Layers[0].Id, shapes));
            Messages = new FakeMessageDialogs();
            Editor = new GeneratorEditor(State, Messages, FakeLocalizer.Create(), () => new Guid(++_next, 0, 0, new byte[8]), () => ++_seed);
        }

        public EditorState State { get; }

        public FakeMessageDialogs Messages { get; }

        public GeneratorEditor Editor { get; }

        public IReadOnlyList<Shape> Shapes => State.Document.Layers[0].Shapes;

        public GroupShape Generator => Shapes.OfType<GroupShape>().Single(group => group.Generator is not null);
    }

    private static readonly RectangleShape Square = new() { Width = 10, Height = 10 };

    private static async Task<Fixture> Made()
    {
        var fixture = new Fixture(Square);
        fixture.State.SetSelection([Square.Id]);
        await fixture.Editor.MakeAsync();
        return fixture;
    }

    [Fact]
    public void CanMake_WithoutSelection_False() => Assert.False(new Fixture(Square).Editor.CanMake);

    [Fact]
    public async Task MakeAsync_Selection_IsOneStepAndSelectsTheGenerator()
    {
        var fixture = await Made();

        Assert.Equal(fixture.Generator.Id, fixture.State.SelectedShapeId);
        Assert.True(fixture.Editor.CanChange);
        Assert.False(fixture.Editor.CanMake);

        fixture.State.Undo();
        Assert.Equal(Square with { Number = 1 }, Assert.Single(fixture.Shapes));
        Assert.False(fixture.State.CanUndo);
    }

    [Fact]
    public async Task MakeAsync_Selection_DoesNotOpenTheNewGenerator()
    {
        var fixture = await Made();

        Assert.Null(fixture.State.EnteredGroupId);
    }

    [Fact]
    public async Task Change_Setting_IsOneStep()
    {
        var fixture = await Made();

        Assert.True(fixture.Editor.Change(s => s with { Columns = 5 }));

        Assert.Equal(5, fixture.Generator.Generator!.Columns);
        fixture.State.Undo();
        Assert.Equal(3, fixture.Generator.Generator!.Columns);
    }

    [Fact]
    public async Task Preview_ThenCommit_IsOneStep()
    {
        var fixture = await Made();

        fixture.Editor.Preview(s => s with { Columns = 4 });
        fixture.Editor.Preview(s => s with { Columns = 6 });
        fixture.Editor.Commit();
        fixture.State.Undo();

        Assert.Equal(3, fixture.Generator.Generator!.Columns);
    }

    [Fact]
    public async Task Change_ValueNotAccepted_ChangesNothing()
    {
        var fixture = await Made();
        var before = fixture.State.Document;

        Assert.False(fixture.Editor.Change(s => s with { Columns = 0 }));

        Assert.Same(before, fixture.State.Document);
    }

    [Fact]
    public async Task ShuffleExpandAndRelease_Work()
    {
        var fixture = await Made();

        await fixture.Editor.ShuffleAsync();
        Assert.Equal(2, fixture.Generator.Generator!.Seed);

        await fixture.Editor.ExpandAsync();
        Assert.True(Assert.IsType<GroupShape>(Assert.Single(fixture.Shapes)).IsPlain);

        fixture.State.Undo();
        fixture.State.SetSelection([fixture.Generator.Id]);
        await fixture.Editor.ReleaseAsync();
        Assert.Equal(Square with { Number = 1 }, Assert.Single(fixture.Shapes));
        Assert.Empty(fixture.Messages.Errors);
    }

    [Fact]
    public async Task RemoveAsync_InsideTheGenerator_LeavesItAndRemovesIt()
    {
        var fixture = await Made();
        fixture.State.EnterGroup(fixture.Generator.Id);
        fixture.State.SetSelection([Square.Id]);

        await fixture.Editor.RemoveAsync();

        Assert.Null(fixture.State.EnteredGroupId);
        Assert.Equal(Square with { Number = 1 }, Assert.Single(fixture.Shapes));
    }

    [Fact]
    public async Task RemoveAsync_SourceOfAGeneratorInsideAGroup_EntersThatGroup()
    {
        var source = new RectangleShape { Width = 20, Height = 10 };
        var container = new GroupShape { Children = [source], Generator = new GeneratorSettings() };
        var outer = new GroupShape { Children = [container, new EllipseShape { X = 40, Width = 10, Height = 10 }] };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [outer]));
        var editor = new GeneratorEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        Assert.True(state.EnterGroup(outer.Id));
        Assert.True(state.EnterGroup(container.Id));
        state.SetSelection([source.Id]);

        await editor.RemoveAsync();

        Assert.Equal(outer.Id, state.EnteredGroupId);
        Assert.Equal(source.Id, state.SelectedShapeId);
    }
}
