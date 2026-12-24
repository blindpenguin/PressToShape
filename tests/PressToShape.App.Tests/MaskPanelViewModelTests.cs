using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskPanelViewModelTests
{
    private static async Task<(EditorState State, MaskPanelViewModel Panel, MaskEditor Editor)> Create()
    {
        var boxes = new[] { new RectangleShape { Width = 40, Height = 40 }, new RectangleShape { Width = 20, Height = 20 } };
        var document = Document.Create("Layer");
        var state = new EditorState(document with { Layers = [document.Layers[0] with { Shapes = [.. boxes] }] });
        var editor = new MaskEditor(state, new FakeMessageDialogs(), FakeLocalizer.Create());
        var panel = new MaskPanelViewModel(state, editor, FakeLocalizer.Create());
        state.SetSelection([boxes[0].Id, boxes[1].Id]);
        await editor.MakeAsync(MaskType.Clipping);
        return (state, panel, editor);
    }

    [Fact]
    public async Task Selection_MaskGroup_ShowsItsSettings()
    {
        var (_, panel, _) = await Create();

        Assert.True(panel.IsShown);
        Assert.True(panel.IsClipping);
        Assert.False(panel.IsOpacity);
        Assert.False(panel.Invert);
        Assert.True(panel.IsLinked);
    }

    [Fact]
    public async Task Setters_ChangeTheSettings()
    {
        var (_, panel, editor) = await Create();

        panel.IsOpacity = true;
        panel.IsClipping = false;
        panel.Invert = true;
        panel.IsLinked = false;

        Assert.Equal(new MaskSettings { Type = MaskType.Opacity, Invert = true, IsLinked = false }, editor.Selected!.Mask);
    }

    [Fact]
    public async Task Selection_Cleared_HidesThePanel()
    {
        var (state, panel, _) = await Create();

        state.ClearSelection();

        Assert.False(panel.IsShown);
    }
}
