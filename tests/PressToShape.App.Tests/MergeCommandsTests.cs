using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MergeCommandsTests
{
    private static readonly PathShape Line = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(10, 0), new DocumentNode(30, 0)]);

    private static TestShell Shell()
    {
        var shell = new TestShell();
        var document = shell.State.Document;
        shell.State.ReplaceDocument(document.AddShapes(document.Layers[0].Id, [Line]));
        shell.State.ActiveTool = Tool.Node;
        shell.State.SelectOnly(Line.Id);
        return shell;
    }

    private static int Nodes(TestShell shell) => ((PathShape)shell.State.Document.FindShape(Line.Id)!.Shape).NodeCount;

    [Fact]
    public void PathMenu_Merge_IsEnabledByThePickAndMerges()
    {
        var shell = Shell();
        var command = shell.PathCommands.MergeInMiddle!;
        Assert.False(command.CanExecute(null));

        shell.State.SetNodeSelection([new NodeRef(Line.Id, 1), new NodeRef(Line.Id, 2)]);

        Assert.True(command.CanExecute(null));
        command.Execute(null);
        Assert.Equal(2, Nodes(shell));
    }

    [Fact]
    public void Properties_Merge_IsEnabledByThePickAndMerges()
    {
        var shell = Shell();
        Assert.False(shell.Inspector.Properties.MergeNodesAtLastCommand.CanExecute(null));

        shell.State.SetNodeSelection([new NodeRef(Line.Id, 1), new NodeRef(Line.Id, 2)]);
        shell.Inspector.Properties.MergeNodesAtLastCommand.Execute(null);

        Assert.Equal(2, Nodes(shell));
    }
}
