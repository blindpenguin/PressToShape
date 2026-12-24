using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>One button of the floating bar of a generator.</summary>
internal abstract partial class GeneratorBarItemViewModel : ObservableObject
{
    protected GeneratorBarItemViewModel(string name, MaterialIconKind icon, bool startsGroup, Action run)
    {
        NameId = name;
        Icon = icon;
        StartsGroup = startsGroup;
        Command = new RelayCommand(run);
    }

    /// <summary>The English name, translated into <see cref="Name"/>.</summary>
    public string NameId { get; }

    [ObservableProperty] public partial string Name { get; set; } = string.Empty;

    [ObservableProperty] public partial bool IsEnabled { get; set; } = true;

    public MaterialIconKind Icon { get; }

    /// <summary>Whether a separator goes before the button.</summary>
    public bool StartsGroup { get; }

    public IRelayCommand Command { get; }
}

/// <summary>A button that does something.</summary>
internal sealed class GeneratorBarActionViewModel(string name, MaterialIconKind icon, bool startsGroup, Action run)
    : GeneratorBarItemViewModel(name, icon, startsGroup, run);

/// <summary>A button that shows whether what it stands for is on.</summary>
internal sealed partial class GeneratorBarChoiceViewModel(string name, MaterialIconKind icon, bool startsGroup, Action run)
    : GeneratorBarItemViewModel(name, icon, startsGroup, run)
{
    [ObservableProperty] public partial bool IsActive { get; set; }

    /// <summary>Sets the state and tells the view again, because a click flips the button by itself.</summary>
    public void Show(bool active)
    {
        IsActive = !active;
        IsActive = active;
    }
}
