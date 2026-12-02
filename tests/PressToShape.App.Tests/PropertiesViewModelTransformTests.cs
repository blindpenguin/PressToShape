using System.Collections.Generic;
using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class PropertiesViewModelTransformTests
{
    private static PropertiesViewModel Create(EditorState state, ObjectMenuCommands? commands = null) =>
        new(state, new SelectionEditor(state), FakeLocalizer.Create(), objectCommands: commands);

    [Fact]
    public void AlignTargets_HaveTheSixEntriesInOrder()
    {
        var properties = Create(new EditorState());

        Assert.Equal(
            [AlignTarget.Selection, AlignTarget.Artboard, AlignTarget.FirstSelected, AlignTarget.LastSelected, AlignTarget.Largest, AlignTarget.Smallest],
            properties.AlignTargets.Select(item => item.Target));
    }

    [Fact]
    public void AlignTargetChoice_FollowsThePreference()
    {
        var state = new EditorState();
        var properties = Create(state);
        Assert.Equal(AlignTarget.Selection, properties.AlignTargetChoice.Target);

        state.Align.Target = AlignTarget.LastSelected;

        Assert.Equal(AlignTarget.LastSelected, properties.AlignTargetChoice.Target);
    }

    [Fact]
    public void AlignTargetChoice_Set_WritesThePreference()
    {
        var state = new EditorState();
        var properties = Create(state);

        properties.AlignTargetChoice = properties.AlignTargets.Single(item => item.Target == AlignTarget.Largest);

        Assert.Equal(AlignTarget.Largest, state.Align.Target);
    }

    [Fact]
    public void AlignTargetChoice_PreferenceChanged_RaisesPropertyChanged()
    {
        var state = new EditorState();
        var properties = Create(state);
        var raised = new List<string?>();
        properties.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        state.Align.Target = AlignTarget.Artboard;

        Assert.Contains(nameof(PropertiesViewModel.AlignTargetChoice), raised);
    }

    [Fact]
    public void TransformCommands_Given_AreTheOnesOfTheShell()
    {
        var none = new SwitchableCommand(false);
        var rotate = new SwitchableCommand(true);
        var commands = new ObjectMenuCommands(
            none, none, none, none, none, none, none, none, none, none,
            rotate, none, none, none, none, none, none, none, none, none, none, none);

        var properties = Create(new EditorState(), commands);

        Assert.Same(rotate, properties.TransformCommands.RotateClockwise);
    }

    [Fact]
    public void TransformCommands_NotGiven_CannotRun()
    {
        var properties = Create(new EditorState());
        var commands = properties.TransformCommands;

        Assert.False(commands.RotateClockwise.CanExecute(null));
        Assert.False(commands.FlipVertical.CanExecute(null));
        Assert.False(commands.AlignMiddle.CanExecute(null));
        Assert.False(commands.DistributeVertically.CanExecute(null));
    }
}
