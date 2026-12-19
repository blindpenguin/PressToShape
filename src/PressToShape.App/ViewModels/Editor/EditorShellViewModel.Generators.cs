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
    private Task MakeGenerator() => Generators.MakeAsync();

    [RelayCommand(CanExecute = nameof(CanAddToGenerator))]
    private Task AddToGenerator() => Generators.AddAsync();

    [RelayCommand(CanExecute = nameof(CanRemoveFromGenerator))]
    private Task RemoveFromGenerator() => Generators.RemoveAsync();

    [RelayCommand(CanExecute = nameof(CanChangeGenerator))]
    private Task ShuffleGenerator() => Generators.ShuffleAsync();

    [RelayCommand(CanExecute = nameof(CanChangeGenerator))]
    private Task ExpandGenerator() => Generators.ExpandAsync();

    [RelayCommand(CanExecute = nameof(CanChangeGenerator))]
    private Task ReleaseGenerator() => Generators.ReleaseAsync();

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
