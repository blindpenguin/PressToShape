using System;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// What the Align commands align to, kept in the settings file. It is a user setting, not part of the document. The stored value is
/// untrusted: a missing, damaged or unknown value gives <see cref="AlignTarget.Selection"/> and leaves the file alone. A real change is saved
/// at once and raises <see cref="Changed"/>.
/// </summary>
internal sealed class AlignPreferences
{
    // The stored texts. "selection" and "artboard" are the values of the earlier toggle and keep their meaning.
    private static readonly (AlignTarget Target, string Text)[] Texts =
    [
        (AlignTarget.Selection, "selection"),
        (AlignTarget.Artboard, "artboard"),
        (AlignTarget.FirstSelected, "first"),
        (AlignTarget.LastSelected, "last"),
        (AlignTarget.Largest, "largest"),
        (AlignTarget.Smallest, "smallest"),
    ];

    private readonly ISettingsStore _store;
    private readonly bool _persist;
    private AlignTarget _target;

    /// <param name="store">The settings file.</param>
    /// <param name="persist">Whether changes are saved. When false the value only lives as long as this object.</param>
    public AlignPreferences(ISettingsStore store, bool persist = true)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _persist = persist;
        _target = Read(_store.Load().AlignTarget);
    }

    /// <summary>Raised after the target changed.</summary>
    public event EventHandler? Changed;

    /// <summary>What the Align commands line the objects up to. A value that is not defined is ignored.</summary>
    public AlignTarget Target
    {
        get => _target;
        set
        {
            if (!Enum.IsDefined(value) || value == _target)
            {
                return;
            }

            _target = value;
            if (_persist)
            {
                // Load first, so the language, the recent files and the settings this version does not know about are kept.
                var settings = _store.Load();
                settings.AlignTarget = JsonSerializer.SerializeToElement(Array.Find(Texts, entry => entry.Target == value).Text);
                _store.Save(settings);
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Preferences that are kept only in memory, with the default. For a state that has no settings file, such as most tests.</summary>
    public static AlignPreferences InMemory() => new(new NoStore(), persist: false);

    private static AlignTarget Read(JsonElement? stored) =>
        stored is { ValueKind: JsonValueKind.String } text && Array.Find(Texts, entry => entry.Text == text.GetString()) is { Text: not null } found
            ? found.Target
            : AlignTarget.Selection;

    private sealed class NoStore : ISettingsStore
    {
        public AppSettings Load() => new();

        public void Save(AppSettings settings)
        {
        }
    }
}
