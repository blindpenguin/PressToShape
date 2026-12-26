using System.Collections.Generic;
using System.Linq;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class ToolbarViewModelTests
{
    private static readonly string[] NewOpenSaveItems = ["New", "Open", "Save"];
    private static readonly string[] UndoRedoItems = ["Undo", "Redo"];
    private static readonly string[] AlignLeftAlignCenterItems = ["Align Left", "Align Center", "Align Right"];
    private static readonly string[] Rotate90FlipHorizontalItems = ["Rotate 90°", "Flip Horizontal", "Mirror"];
    private static readonly string[] AlignTopAlignMiddleItems = ["Align Top", "Align Middle", "Align Bottom"];
    private static readonly string[] DistributeHorizontallyDistributeVerticalItems = ["Distribute horizontally", "Distribute vertically", "Export"];
    private static readonly string[] UnionDifferenceIntersectionExclusionItems = ["Union", "Difference", "Intersection", "Exclusion", "Combine"];
    private static readonly string[] GroupUngroupItems = ["Group", "Ungroup"];

    private static ObjectMenuCommands NoObjects()
    {
        var none = new SwitchableCommand(false);
        return new ObjectMenuCommands(none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, none, ObjectMenuCommands.Disabled.CropImage);
    }

    [Fact]
    public void Groups_ContainTheMockupButtons_InOrder()
    {
        var toolbar = new ToolbarViewModel(new EditorState(), FakeLocalizer.Create(), new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled);

        Assert.Equal(NewOpenSaveItems, toolbar.FileActions.Select(b => b.Name));
        Assert.Equal(UndoRedoItems, toolbar.HistoryActions.Select(b => b.Name));
        Assert.Equal(AlignLeftAlignCenterItems, toolbar.HorizontalAlignActions.Select(b => b.Name));
        Assert.Equal(Rotate90FlipHorizontalItems, toolbar.TransformActions.Select(b => b.Name));
        Assert.Equal(AlignTopAlignMiddleItems, toolbar.VerticalAlignActions.Select(b => b.Name));
        Assert.Equal(DistributeHorizontallyDistributeVerticalItems, toolbar.OtherActions.Select(b => b.Name));
        Assert.Equal(UnionDifferenceIntersectionExclusionItems, toolbar.PathActions.Select(b => b.Name));
        Assert.Equal(GroupUngroupItems, toolbar.GroupActions.Select(b => b.Name));
    }

    [Fact]
    public void AllButtons_AreDisabledForNow()
    {
        var toolbar = new ToolbarViewModel(new EditorState(), FakeLocalizer.Create(), new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled);

        var all = toolbar.FileActions
            .Concat(toolbar.HistoryActions)
            .Concat(toolbar.HorizontalAlignActions)
            .Concat(toolbar.TransformActions)
            .Concat(toolbar.VerticalAlignActions)
            .Concat(toolbar.OtherActions)
            .Concat(toolbar.PathActions)
            .Concat(toolbar.GroupActions);

        Assert.All(all, b => Assert.False(b.IsEnabled, b.Name));
    }

    [Fact]
    public void FileAndExportButtons_RunTheFileCommands()
    {
        var commands = Enumerable.Range(0, 5).Select(_ => new SwitchableCommand(true)).ToArray();
        var files = new FileMenuCommands(commands[0], commands[1], commands[2], commands[3], commands[4], commands[0], _ => commands[0], commands[0]);

        var toolbar = new ToolbarViewModel(new EditorState(), FakeLocalizer.Create(), new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled, files: files);

        Assert.Equal([commands[0], commands[1], commands[2]], toolbar.FileActions.Select(b => b.Command));
        Assert.Same(commands[4], toolbar.OtherActions[2].Command);
    }

    [Fact]
    public void ToolToggles_FollowTheActiveTool()
    {
        var state = new EditorState();
        var toolbar = new ToolbarViewModel(state, FakeLocalizer.Create(), new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled);

        Assert.True(toolbar.IsSelectToolActive);
        Assert.False(toolbar.IsNodeToolActive);

        state.ActiveTool = Tool.Node;

        Assert.False(toolbar.IsSelectToolActive);
        Assert.True(toolbar.IsNodeToolActive);
    }

    [Fact]
    public void CheckingAToggle_ChangesTheActiveTool()
    {
        var state = new EditorState();
        var toolbar = new ToolbarViewModel(state, FakeLocalizer.Create(), new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled);

        toolbar.IsNodeToolActive = true;

        Assert.Equal(Tool.Node, state.ActiveTool);
    }

    [Fact]
    public void UncheckingTheActiveToggle_KeepsItChecked()
    {
        var state = new EditorState();
        var toolbar = new ToolbarViewModel(state, FakeLocalizer.Create(), new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled);
        var raised = false;
        toolbar.PropertyChanged += (_, e) => raised |= e.PropertyName == nameof(ToolbarViewModel.IsSelectToolActive);

        toolbar.IsSelectToolActive = false;

        Assert.Equal(Tool.Select, state.ActiveTool);
        Assert.True(toolbar.IsSelectToolActive);
        Assert.True(raised); // makes the view re-check the toggle
    }

    [Fact]
    public void ToolToggleChange_RaisesNotifications()
    {
        var state = new EditorState();
        var toolbar = new ToolbarViewModel(state, FakeLocalizer.Create(), new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled);
        var raised = new System.Collections.Generic.List<string?>();
        toolbar.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        state.ActiveTool = Tool.Pen;

        Assert.Contains(nameof(ToolbarViewModel.IsSelectToolActive), raised);
        Assert.Contains(nameof(ToolbarViewModel.IsNodeToolActive), raised);
    }

    [Fact]
    public void Toolbar_HasNoPositionOrSizeFields_TheyLiveInTheProperties()
    {
        var names = typeof(ToolbarViewModel).GetProperties().Select(p => p.Name).ToList();

        Assert.DoesNotContain("X", names);
        Assert.DoesNotContain("Y", names);
        Assert.DoesNotContain("Width", names);
        Assert.DoesNotContain("Height", names);
        Assert.DoesNotContain("HasSelection", names);
    }

    [Fact]
    public void ToolbarButtonNames_AreTranslated_AndRefreshOnLanguageChange()
    {
        var localizer = FakeLocalizer.Create("en", new Dictionary<string, string>
        {
            ["Undo"] = "Rückgängig",
            ["Align Left"] = "Links ausrichten",
        });
        var toolbar = new ToolbarViewModel(new EditorState(), localizer, new SwitchableCommand(false), new SwitchableCommand(false), NoObjects(), PathMenuCommands.Disabled);
        var undo = toolbar.HistoryActions[0];
        var raised = new List<string?>();
        undo.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
        Assert.Equal("Undo", undo.Name);

        localizer.SetLanguage("de");

        Assert.Equal("Rückgängig", undo.Name);
        Assert.Equal("Links ausrichten", toolbar.HorizontalAlignActions[0].Name);
        Assert.Equal("Redo", toolbar.HistoryActions[1].Name); // not translated: English fallback
        Assert.Contains(string.Empty, raised);
    }

    [Fact]
    public void Button_FollowsTheCommandsCanExecute()
    {
        var command = new SwitchableCommand(false);
        var button = new ToolbarButtonViewModel(FakeLocalizer.Create(), "Undo", Material.Icons.MaterialIconKind.Undo, command);
        var raised = new List<string?>();
        button.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        Assert.False(button.IsEnabled);

        command.Set(true);
        Assert.True(button.IsEnabled);
        Assert.Contains(nameof(ToolbarButtonViewModel.IsEnabled), raised);

        command.Set(false);
        Assert.False(button.IsEnabled);
    }

    [Fact]
    public void Button_WithoutACommand_IsDisabled()
    {
        var button = new ToolbarButtonViewModel(FakeLocalizer.Create(), "Undo", Material.Icons.MaterialIconKind.Undo);

        Assert.False(button.IsEnabled);
    }

    [Fact]
    public void UndoAndRedoButtons_UseTheGivenCommands()
    {
        var undo = new SwitchableCommand(true);
        var redo = new SwitchableCommand(false);
        var toolbar = new ToolbarViewModel(new EditorState(), FakeLocalizer.Create(), undo, redo, NoObjects(), PathMenuCommands.Disabled);

        Assert.True(toolbar.HistoryActions[0].IsEnabled);
        Assert.False(toolbar.HistoryActions[1].IsEnabled);

        toolbar.HistoryActions[0].Command!.Execute(null);
        Assert.Equal(1, undo.Executions);
    }
}
