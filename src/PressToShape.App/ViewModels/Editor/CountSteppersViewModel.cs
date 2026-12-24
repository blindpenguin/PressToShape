using System;
using System.Globalization;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The count steppers of the one selected generator (Select tool). A click is one history step. A held arrow previews every repeat and records
/// one step on release.
/// </summary>
internal sealed class CountSteppersViewModel
{
    private readonly EditorState _state;
    private readonly CanvasAreaViewModel _canvas;
    private readonly ILocalizer? _localizer;

    // While an arrow is held: the document and the generator at the press, how often it has counted, and whether it was cancelled.
    private Document? _start;
    private Guid _heldId;
    private int _repeats;
    private bool _cancelled;

    internal CountSteppersViewModel(EditorState state, CanvasAreaViewModel canvas, ILocalizer? localizer)
    {
        _state = state;
        _canvas = canvas;
        _localizer = localizer;
        Below = new CountStepperViewModel(this, isVertical: false);
        Side = new CountStepperViewModel(this, isVertical: true);

        // Lives as long as the canvas, which lives as long as the application.
        if (localizer is not null)
        {
            localizer.LanguageChanged += (_, _) => Refresh();
        }
    }

    /// <summary>Columns, or the count of a circle or scatter.</summary>
    public CountStepperViewModel Below { get; }

    /// <summary>The rows of a grid.</summary>
    public CountStepperViewModel Side { get; }

    private GroupShape? Generator =>
        _state.ActiveTool == Tool.Select && _state.TextEdit is null && _state.EditedCopy == CopyEndType.None
        && SelectionQueries.SelectedSelectable(_state.Document, _state.SelectedShapeIds) is [GroupShape { Generator: not null } generator]
            ? generator
            : null;

    /// <summary>Whether an arrow is held.</summary>
    public bool IsHolding => _start is not null;

    /// <summary>An arrow went down. Until <see cref="EndHold"/> the steps are only previewed.</summary>
    public void BeginHold()
    {
        if (_start is not null || _state.IsDragInProgress || Generator is not { } generator)
        {
            return;
        }

        _start = _state.Document;
        _heldId = generator.Id;
        _repeats = 0;
        _cancelled = false;
        _state.IsDragInProgress = true;
    }

    /// <summary>The arrow went up: records what was counted as one step. Does nothing without a hold.</summary>
    public void EndHold()
    {
        if (_start is null)
        {
            return;
        }

        _start = null;
        _state.IsDragInProgress = false;
        if (!_cancelled)
        {
            _state.Commit(HistoryStepType.ChangeGenerator);
        }
    }

    /// <summary>Puts the number back while an arrow is held. Further repeats do nothing until the release.</summary>
    /// <returns>Whether there was something to cancel.</returns>
    public bool CancelHold()
    {
        if (_start is null || _cancelled)
        {
            return false;
        }

        _cancelled = true;
        _state.Preview(_start);
        return true;
    }

    internal void Step(CountType type, int direction, bool shift)
    {
        var held = _start is not null;
        if (held ? _cancelled : _state.IsDragInProgress)
        {
            return;
        }

        if (Generator is not { Generator: { } settings } generator || (held && generator.Id != _heldId))
        {
            return;
        }

        var value = CountSteppers.ValueOf(settings, type) + direction * CountSteppers.StepSize(shift, held ? _repeats++ : 0);
        var changed = CountSteppers.With(settings, type, value);
        if (GeneratorOperations.SetSettings(_state.Document, generator.Id, changed) is not { Succeeded: true, Document: { } document })
        {
            return;
        }

        _state.Preview(document);
        if (!held)
        {
            _state.Commit(HistoryStepType.ChangeGenerator);
        }
    }

    /// <summary>Puts the steppers where the generator is now, or hides them.</summary>
    public void Refresh()
    {
        var steppers = Generator is { } generator
            ? CountSteppers.Of(generator, _state.ZoomPercent, _canvas.OriginX, _canvas.OriginY)
            : [];
        Show(Below, steppers.Count > 0 ? steppers[0] : null);
        Show(Side, steppers.Count > 1 ? steppers[1] : null);
    }

    private void Show(CountStepperViewModel target, CountStepper? stepper)
    {
        if (stepper is not { } shown)
        {
            target.Hide();
            return;
        }

        var (fewer, more) = shown.Type switch
        {
            CountType.Columns => (Localizer.N("Fewer columns"), Localizer.N("More columns")),
            CountType.Rows => (Localizer.N("Fewer rows"), Localizer.N("More rows")),
            _ => (Localizer.N("Fewer copies"), Localizer.N("More copies")),
        };
        target.Show(shown, shown.Value.ToString(_localizer?.Culture ?? CultureInfo.InvariantCulture), Translate(fewer), Translate(more));
    }

    private string Translate(string text) => _localizer?.T(text) ?? text;
}
