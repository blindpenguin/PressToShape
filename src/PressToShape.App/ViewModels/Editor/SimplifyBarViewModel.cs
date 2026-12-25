using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The bar over the canvas while Simplify is open: the strength, the node count, Apply and Cancel.</summary>
internal sealed partial class SimplifyBarViewModel : LocalizedViewModel
{
    private readonly SimplifySession _session;

    public SimplifyBarViewModel(SimplifySession session, ILocalizer localizer)
        : base(localizer)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));

        // Lives as long as the session.
        _session.Changed += (_, _) => OnPropertyChanged(string.Empty);
    }

    public bool IsVisible => _session.IsOpen;

    /// <summary>The strength in percent, as the slider holds it.</summary>
    public double Strength
    {
        get => _session.Strength * 100;
        set
        {
            if (Math.Abs(value - Strength) > 1e-6)
            {
                _ = _session.SetStrengthAsync(value / 100);
            }
        }
    }

    public string NodesText => string.Format(Localizer.Culture, Localizer.T("Nodes: {0} → {1}"), _session.NodesBefore, _session.NodesAfter);

    [RelayCommand]
    private Task Apply() => _session.ApplyAsync();

    [RelayCommand]
    private void Cancel() => _session.Close();

    /// <summary>Closes the bar without a change. False if it was not open.</summary>
    public bool TryCancel()
    {
        if (!IsVisible)
        {
            return false;
        }

        _session.Close();
        return true;
    }
}
