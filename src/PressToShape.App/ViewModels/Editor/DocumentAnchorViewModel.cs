using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Localization;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>One of the nine places of the artboard that can stay put when its size changes.</summary>
internal sealed partial class DocumentAnchorViewModel : LocalizedViewModel
{
    private readonly string _name;

    /// <param name="localizer">Translates the name.</param>
    /// <param name="name">The message id of the name.</param>
    /// <param name="x">0 the left, 0.5 the middle, 1 the right.</param>
    /// <param name="y">0 the top, 0.5 the middle, 1 the bottom.</param>
    public DocumentAnchorViewModel(ILocalizer localizer, string name, double x, double y)
        : base(localizer)
    {
        _name = name;
        X = x;
        Y = y;
    }

    public double X { get; }

    public double Y { get; }

    public string Name => Localizer.T(_name);

    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}
