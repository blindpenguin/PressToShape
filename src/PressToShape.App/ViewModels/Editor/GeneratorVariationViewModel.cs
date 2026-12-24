using System;
using PressToShape.App.Localization;
using PressToShape.Core.Generators;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The start value, end value and randomness of one property of a generator.</summary>
internal sealed class GeneratorVariationViewModel : LocalizedViewModel
{
    private readonly string _name;
    private readonly Func<GeneratorSettings, Variation> _read;

    public GeneratorVariationViewModel(
        ILocalizer localizer,
        string name,
        string unit,
        Func<GeneratorSettings, Variation> read,
        NumberFieldViewModel start,
        NumberFieldViewModel end,
        NumberFieldViewModel random)
        : base(localizer)
    {
        _name = name;
        _read = read;
        Unit = unit;
        Start = start;
        End = end;
        Random = random;
    }

    /// <summary>The translated name of the property.</summary>
    public string Title => Localizer.T(_name);

    public string Unit { get; }

    public NumberFieldViewModel Start { get; }

    public NumberFieldViewModel End { get; }

    public NumberFieldViewModel Random { get; }

    public string StartName => Named(Localizer.T("{0}: first copy"));

    public string EndName => Named(Localizer.T("{0}: last copy"));

    public string RandomName => Named(Localizer.T("{0}: random amount"));

    public void Show(GeneratorSettings? settings)
    {
        var value = settings is null ? (Variation?)null : _read(settings);
        Start.SetValue(value?.Start);
        End.SetValue(value?.End);
        Random.SetValue(value?.Random);
    }

    protected override void OnLanguageRefreshed() => OnPropertyChanged(string.Empty);

    private string Named(string format) => string.Format(Localizer.Culture, format, Title);
}
