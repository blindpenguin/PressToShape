using System;
using System.Linq;
using System.Windows.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class EditorShellTransformCommandsTests
{
    private sealed class BareShell(ILocalizer localizer, FileServices services) : EditorShellViewModel(localizer, services);

    private static (BareShell Shell, RectangleShape[] Shapes) Create(int count, AlignTarget target = AlignTarget.Selection)
    {
        var shell = new BareShell(FakeLocalizer.Create(), TestFileServices.Create(settings: new MemorySettingsStore()));
        var shapes = Enumerable.Range(0, count).Select(i => new RectangleShape { X = i * 50 + (i == 1 ? 7 : 0), Y = i * 3, Width = 10, Height = 10 }).ToArray();
        shell.State.Edit(HistoryStepType.DrawRectangle, document => document.AddShapes(shell.State.ActiveLayerId, shapes));
        shell.State.Align.Target = target;
        return (shell, shapes);
    }

    private static void Select(BareShell shell, RectangleShape[] shapes, int count) =>
        shell.State.SetSelection(shapes.Take(count).Select(shape => shape.Id));

    private static ICommand[] Quarter(BareShell shell) =>
    [
        shell.ObjectCommands.RotateClockwise, shell.ObjectCommands.RotateCounterclockwise, shell.ObjectCommands.FlipHorizontal, shell.ObjectCommands.FlipVertical,
    ];

    private static ICommand[] AlignCommands(BareShell shell) =>
    [
        shell.ObjectCommands.AlignLeft, shell.ObjectCommands.AlignCenter, shell.ObjectCommands.AlignRight,
        shell.ObjectCommands.AlignTop, shell.ObjectCommands.AlignMiddle, shell.ObjectCommands.AlignBottom,
    ];

    private static ICommand[] DistributeCommands(BareShell shell) =>
        [shell.ObjectCommands.DistributeHorizontally, shell.ObjectCommands.DistributeVertically];

    [Fact]
    public void Commands_NothingSelected_AreAllDisabled()
    {
        var (shell, _) = Create(3);

        Assert.All(Quarter(shell).Concat(AlignCommands(shell)).Concat(DistributeCommands(shell)), command => Assert.False(command.CanExecute(null)));
    }

    [Theory]
    [InlineData(1, true, false, false)]
    [InlineData(2, true, true, false)]
    [InlineData(3, true, true, true)]
    public void Commands_SelectionTarget_FollowTheNumberOfSelectedObjects(int count, bool quarter, bool align, bool distribute)
    {
        var (shell, shapes) = Create(3);

        Select(shell, shapes, count);

        Assert.All(Quarter(shell), command => Assert.Equal(quarter, command.CanExecute(null)));
        Assert.All(AlignCommands(shell), command => Assert.Equal(align, command.CanExecute(null)));
        Assert.All(DistributeCommands(shell), command => Assert.Equal(distribute, command.CanExecute(null)));
    }

    [Fact]
    public void Commands_ArtboardTarget_AlignNeedsOneObjectAndDistributeStillThree()
    {
        var (shell, shapes) = Create(3, AlignTarget.Artboard);

        Select(shell, shapes, 1);
        Assert.All(AlignCommands(shell), command => Assert.True(command.CanExecute(null)));

        Select(shell, shapes, 2);
        Assert.All(DistributeCommands(shell), command => Assert.False(command.CanExecute(null)));
    }

    [Fact]
    public void AlignCommands_TargetChanged_RaiseCanExecuteChangedAtOnce()
    {
        var (shell, shapes) = Create(3);
        Select(shell, shapes, 1);
        var command = shell.ObjectCommands.AlignLeft;
        var raised = 0;
        command.CanExecuteChanged += (_, _) => raised++;
        Assert.False(command.CanExecute(null));

        shell.State.Align.Target = AlignTarget.Artboard;

        Assert.True(raised > 0);
        Assert.True(command.CanExecute(null));
    }

    [Fact]
    public void SelectionChange_RaisesCanExecuteChanged()
    {
        var (shell, shapes) = Create(3);
        var raised = 0;
        shell.ObjectCommands.DistributeHorizontally.CanExecuteChanged += (_, _) => raised++;

        Select(shell, shapes, 3);

        Assert.True(raised > 0);
    }

    [Fact]
    public void RotateClockwise_Executed_ChangesTheDocumentAndNamesTheStep()
    {
        var (shell, shapes) = Create(2);
        Select(shell, shapes, 2);

        shell.ObjectCommands.RotateClockwise.Execute(null);

        Assert.Equal(HistoryStepType.RotateQuarter, shell.State.History.Steps[^1]);
        Assert.Equal(90, shell.State.Document.FindShape(shapes[0].Id)!.Shape.Rotation);
    }

    [Fact]
    public void FlipHorizontal_Executed_MirrorsTheShapes()
    {
        var (shell, shapes) = Create(2);
        Select(shell, shapes, 2);

        shell.ObjectCommands.FlipHorizontal.Execute(null);

        Assert.Equal(HistoryStepType.Flip, shell.State.History.Steps[^1]);
        Assert.Equal(shapes[1].X + shapes[1].Width, shell.State.Document.FindShape(shapes[0].Id)!.Shape.X + 10, 9);
    }

    [Fact]
    public void AlignLeft_Executed_AlignsAndUndoRestores()
    {
        var (shell, shapes) = Create(2);
        Select(shell, shapes, 2);
        var before = shell.State.Document;

        shell.ObjectCommands.AlignLeft.Execute(null);

        Assert.Equal(HistoryStepType.AlignShapes, shell.State.History.Steps[^1]);
        Assert.Equal(0, shell.State.Document.FindShape(shapes[1].Id)!.Shape.X);
        shell.State.Undo();
        Assert.Same(before, shell.State.Document);
    }

    [Fact]
    public void DistributeHorizontally_Executed_SpacesTheShapes()
    {
        var (shell, shapes) = Create(3);
        Select(shell, shapes, 3);

        shell.ObjectCommands.DistributeHorizontally.Execute(null);

        Assert.Equal(HistoryStepType.DistributeShapes, shell.State.History.Steps[^1]);
        Assert.Equal(50, shell.State.Document.FindShape(shapes[1].Id)!.Shape.X, 9);
    }

    [Fact]
    public void Commands_DuringADrag_AreDisabledAndComeBackAfterwards()
    {
        var (shell, shapes) = Create(3);
        Select(shell, shapes, 3);
        var all = Quarter(shell).Concat(AlignCommands(shell)).Concat(DistributeCommands(shell)).ToArray();

        shell.State.IsDragInProgress = true;
        Assert.All(all, command => Assert.False(command.CanExecute(null)));

        shell.State.IsDragInProgress = false;
        Assert.All(all, command => Assert.True(command.CanExecute(null)));
    }

    [Fact]
    public void Commands_WhileATextIsEdited_AreDisabled()
    {
        var (shell, shapes) = Create(3);
        Select(shell, shapes, 3);
        var text = new TextShape { Text = "Hi", Width = 20, Height = 10 };

        shell.State.TextEdit = new TextEditSession(text, isNew: false);
        Assert.All(Quarter(shell).Concat(AlignCommands(shell)).Concat(DistributeCommands(shell)), command => Assert.False(command.CanExecute(null)));

        shell.State.TextEdit = null;
        Assert.All(Quarter(shell), command => Assert.True(command.CanExecute(null)));
    }
}
