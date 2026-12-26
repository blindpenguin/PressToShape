using System.Linq;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class ToolbarViewModelTransformTests
{
    private static readonly string[] UnionDifferenceIntersectionExclusionItems = ["Union", "Difference", "Intersection", "Exclusion", "Combine", "Group", "Ungroup"];

    private static readonly string[] Names =
    [
        "rotate cw", "rotate ccw", "flip h", "flip v", "align left", "align center", "align right", "align top", "align middle", "align bottom",
        "distribute h", "distribute v",
    ];

    private static (ToolbarViewModel Toolbar, System.Collections.Generic.Dictionary<string, SwitchableCommand> Commands) Create()
    {
        var commands = Names.ToDictionary(name => name, _ => new SwitchableCommand(false));
        var none = new SwitchableCommand(false);
        var objects = new ObjectMenuCommands(
            none, none, none, none, none, none, none, none, none, none,
            commands["rotate cw"], commands["rotate ccw"], commands["flip h"], commands["flip v"],
            commands["align left"], commands["align center"], commands["align right"], commands["align top"], commands["align middle"], commands["align bottom"],
            commands["distribute h"], commands["distribute v"], ObjectMenuCommands.Disabled.CropImage);
        return (new ToolbarViewModel(new EditorState(), FakeLocalizer.Create(), none, none, objects, PathMenuCommands.Disabled), commands);
    }

    private static ToolbarButtonViewModel Find(ToolbarViewModel toolbar, string name) =>
        toolbar.HorizontalAlignActions
            .Concat(toolbar.TransformActions)
            .Concat(toolbar.VerticalAlignActions)
            .Concat(toolbar.OtherActions)
            .Single(button => button.Name == name);

    [Theory]
    [InlineData("Align Left", "align left")]
    [InlineData("Align Center", "align center")]
    [InlineData("Align Right", "align right")]
    [InlineData("Align Top", "align top")]
    [InlineData("Align Middle", "align middle")]
    [InlineData("Align Bottom", "align bottom")]
    [InlineData("Rotate 90°", "rotate cw")]
    [InlineData("Flip Horizontal", "flip h")]
    [InlineData("Distribute horizontally", "distribute h")]
    [InlineData("Distribute vertically", "distribute v")]
    public void Buttons_RunTheirCommandAndAreEnabledLikeIt(string name, string command)
    {
        var (toolbar, commands) = Create();
        var button = Find(toolbar, name);

        Assert.False(button.IsEnabled);
        commands[command].Set(true);
        button.Command!.Execute(null);

        Assert.True(button.IsEnabled);
        Assert.Equal(1, commands[command].Executions);
    }

    [Fact]
    public void OtherActions_HaveBothDistributeButtonsBeforeExport()
    {
        var (toolbar, _) = Create();

        Assert.Equal(["Distribute horizontally", "Distribute vertically", "Export"], toolbar.OtherActions.Select(button => button.Name));
    }

    [Theory]
    [InlineData("Union")]
    [InlineData("Difference")]
    [InlineData("Intersection")]
    [InlineData("Exclusion")]
    [InlineData("Combine")]
    [InlineData("Group")]
    [InlineData("Ungroup")]
    public void PathAndGroupButtons_RunTheirCommandAndAreEnabledLikeIt(string name)
    {
        var all = UnionDifferenceIntersectionExclusionItems.ToDictionary(n => n, _ => new SwitchableCommand(false));
        var none = new SwitchableCommand(false);
        var objects = new ObjectMenuCommands(
            all["Group"], all["Ungroup"], none, none, none, none, none, none, none, none,
            none, none, none, none, none, none, none, none, none, none, none, none, ObjectMenuCommands.Disabled.CropImage);
        var paths = new PathMenuCommands(all["Union"], all["Difference"], all["Intersection"], all["Exclusion"], all["Combine"], none);
        var toolbar = new ToolbarViewModel(new EditorState(), FakeLocalizer.Create(), none, none, objects, paths);
        var button = toolbar.PathActions.Concat(toolbar.GroupActions).Single(b => b.Name == name);

        Assert.False(button.IsEnabled);
        all[name].Set(true);
        button.Command!.Execute(null);

        Assert.True(button.IsEnabled);
        Assert.Equal(1, all[name].Executions);
    }

    [Fact]
    public void Export_StillHasNoCommand()
    {
        var (toolbar, _) = Create();

        Assert.False(Find(toolbar, "Export").IsEnabled);
    }
}
