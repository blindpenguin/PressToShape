using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// The commands of the Generator menu.
internal partial class EditorShellViewModel
{
    public GeneratorMenuCommands GeneratorCommands { get; }

    internal GeneratorEditor Generators { get; }

    [RelayCommand(CanExecute = nameof(CanMakeGenerator))]
    private Task MakeGenerator() => WithSelectTool(Generators.MakeAsync);

    [RelayCommand(CanExecute = nameof(CanAddToGenerator))]
    private Task AddToGenerator() => WithSelectTool(Generators.AddAsync);

    [RelayCommand(CanExecute = nameof(CanRemoveFromGenerator))]
    private Task RemoveFromGenerator() => WithSelectTool(Generators.RemoveAsync);

    [RelayCommand(CanExecute = nameof(CanChangeGenerator))]
    private Task ShuffleGenerator() => WithSelectTool(Generators.ShuffleAsync);

    [RelayCommand(CanExecute = nameof(CanChangeGenerator))]
    private Task ExpandGenerator() => WithSelectTool(Generators.ExpandAsync);

    [RelayCommand(CanExecute = nameof(CanChangeGenerator))]
    private Task ReleaseGenerator() => WithSelectTool(Generators.ReleaseAsync);

    // A generator is worked on with Select: with a drawing tool still chosen, its handles are missing and a press on the canvas draws.
    private Task WithSelectTool(Func<Task> command)
    {
        State.ActiveTool = Tool.Select;
        return command();
    }

    private bool CanMakeGenerator() => Generators.CanMake;

    private bool CanAddToGenerator() => Generators.CanAdd;

    private bool CanRemoveFromGenerator() => Generators.CanRemove;

    private bool CanChangeGenerator() => Generators.CanChange;

    private void NotifyGeneratorCommands()
    {
        MakeGeneratorCommand.NotifyCanExecuteChanged();
        AddToGeneratorCommand.NotifyCanExecuteChanged();
        RemoveFromGeneratorCommand.NotifyCanExecuteChanged();
        ShuffleGeneratorCommand.NotifyCanExecuteChanged();
        ExpandGeneratorCommand.NotifyCanExecuteChanged();
        ReleaseGeneratorCommand.NotifyCanExecuteChanged();
    }
}
