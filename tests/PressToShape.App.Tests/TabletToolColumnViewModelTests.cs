using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class TabletToolColumnViewModelTests
{
    private static TabletToolColumnViewModel Make(out TestShell shell)
    {
        shell = new TestShell();
        var panel = new TabletPanelViewModel(shell.Inspector, shell.LocalizerForTests);
        return new TabletToolColumnViewModel(shell.Toolbox, shell.State, shell.LocalizerForTests, new SettingsBarViewModel(shell.State, shell.Inspector.Properties, panel, new CanvasAreaViewModel(shell.State, localizer: FakeLocalizer.Create())));
    }

    [Fact]
    public void Groups_AreTheSixGroupsInOrder()
    {
        var column = Make(out _);

        var firstTools = column.VisibleGroups.Select(g => g.Members[0].Definition.Tool).ToArray();

        Assert.Equal([Tool.Select, Tool.Pen, Tool.Text, Tool.Rectangle, Tool.Eyedropper, Tool.Hand], firstTools);
    }

    [Fact]
    public void Colors_AreGiven_AndNullIsRefused()
    {
        var column = Make(out var shell);

        Assert.NotNull(column.Colors);
        Assert.Throws<System.ArgumentNullException>(() => new TabletToolColumnViewModel(shell.Toolbox, shell.State, shell.LocalizerForTests, null!));
    }

    [Fact]
    public void Variants_WithAToolOfAGroup_AreItsTools()
    {
        var column = Make(out var shell);

        shell.State.ActiveTool = Tool.Ellipse;

        Assert.True(column.HasVariants);
        Assert.Equal([Tool.Rectangle, Tool.Ellipse], column.Variants.Select(item => item.Definition.Tool));
    }

    [Fact]
    public void Variants_WithASingleTool_AreNone()
    {
        var column = Make(out var shell);

        shell.State.ActiveTool = Tool.Text;

        Assert.False(column.HasVariants);
        Assert.Empty(column.Variants);
    }
}
