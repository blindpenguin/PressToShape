using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Color = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The type of a fill or stroke, in the order of the choices in the Properties tab.</summary>
internal enum PaintType
{
    None,
    Flat,
    Linear,
    Radial,
}

/// <summary>
/// The gradient controls of the Properties tab: the type of the fill and of the stroke, and the stops and the angle of the gradient of one
/// of them. Every change goes to all selected shapes, each in its own box, or to the defaults for new shapes without a selection.
/// </summary>
internal sealed partial class GradientViewModel : ViewModelBase
{
    // The box a gradient of the defaults is made for; only its proportions matter.
    private static readonly RectangleShape DefaultBox = new() { Width = 100, Height = 100 };

    private readonly EditorState _state;
    private Document? _previewBase;

    public GradientViewModel(EditorState state, ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(localizer);
        _state = state;

        StopColor = new ColorFieldViewModel(
            color => Apply(WithStopColor(color ?? default), preview: true),
            Commit,
            color => Apply(WithStopColor(color ?? default)));
        Position = new NumberFieldViewModel(localizer, 0, 100, value => MoveStop(SelectedStop, value / 100));
        Angle = new NumberFieldViewModel(localizer, -360, 360, SetAngle);

        _state.PropertyChanged += OnStateChanged;
        Refresh();
    }

    /// <summary>The index of the fill type in <see cref="PaintType"/>, -1 for different types.</summary>
    [ObservableProperty] public partial int FillTypeIndex { get; set; }

    /// <summary>The index of the stroke type in <see cref="PaintType"/>, -1 for different types.</summary>
    [ObservableProperty] public partial int StrokeTypeIndex { get; set; }

    /// <summary>Whether all the shapes have a gradient with the same stops in the slot, so the stops can be shown and edited.</summary>
    [ObservableProperty] public partial bool HasStops { get; private set; }

    /// <summary>The stops to show. Empty without <see cref="HasStops"/>.</summary>
    [ObservableProperty] public partial ImmutableArray<GradientStop> Stops { get; private set; } = ImmutableArray<GradientStop>.Empty;

    /// <summary>The index of the selected stop.</summary>
    public int SelectedStop
    {
        get => Stops.IsEmpty ? 0 : Math.Clamp(_state.SelectedStop, 0, Stops.Length - 1);
        set
        {
            if (value != _state.SelectedStop)
            {
                _state.SelectedStop = value;
            }
        }
    }

    /// <summary>Whether the gradient is a linear one, which has an angle.</summary>
    [ObservableProperty] public partial bool IsLinear { get; private set; }

    public bool IsFillTarget
    {
        get => _state.GradientSlot == PaintSlot.Fill;
        set
        {
            if (value)
            {
                _state.GradientSlot = PaintSlot.Fill;
            }
        }
    }

    public bool IsStrokeTarget
    {
        get => _state.GradientSlot == PaintSlot.Stroke;
        set
        {
            if (value)
            {
                _state.GradientSlot = PaintSlot.Stroke;
            }
        }
    }

    /// <summary>The color of the selected stop.</summary>
    public ColorFieldViewModel StopColor { get; }

    /// <summary>The position of the selected stop in percent.</summary>
    public NumberFieldViewModel Position { get; }

    /// <summary>The angle of a linear gradient in degrees, 0 to the right and clockwise, in the frame of the shape.</summary>
    public NumberFieldViewModel Angle { get; }

    /// <summary>Starts a pick from the canvas for the color of the selected stop.</summary>
    public void StartStopPick() => _state.BeginColorPick(ColorPickTarget.Stop);

    /// <summary>Gives the fill or the stroke the type, as one step.</summary>
    public void SetType(PaintSlot slot, PaintType type)
    {
        var step = slot == PaintSlot.Fill ? HistoryStepType.ChangeFill : HistoryStepType.ChangeStroke;
        Apply((shape, paint) => Converted(shape, paint, type, slot), step, slot, Targets);
    }

    /// <summary>Adds a stop with the color the gradient has there, and selects it.</summary>
    public void AddStop(double position)
    {
        if (!CanAddStop() || !double.IsFinite(position))
        {
            return;
        }

        position = Math.Clamp(position, 0, 1);
        var index = Stops.Count(stop => stop.Position <= position);
        var color = GradientGeometry.ColorOfStops(new LinearGradientPaint { Stops = Stops, Start = default, End = default }, position);
        var stops = Stops.Insert(index, new GradientStop(position, color));
        _state.SelectedStop = index;
        Apply(WithStops(stops));
    }

    /// <summary>Removes the selected stop. Two stops always stay.</summary>
    [RelayCommand(CanExecute = nameof(CanDeleteStop))]
    public void DeleteStop()
    {
        if (CanDeleteStop())
        {
            var index = SelectedStop;
            var stops = Stops.RemoveAt(index);
            _state.SelectedStop = Math.Min(index, stops.Length - 1);
            Apply(WithStops(stops));
        }
    }

    /// <summary>
    /// Moves a stop to the position and selects it. With <paramref name="preview"/> the change is shown only, until <see cref="Commit"/>.
    /// </summary>
    public void MoveStop(int index, double position, bool preview = false)
    {
        if (!HasStops || index < 0 || index >= Stops.Length || !double.IsFinite(position))
        {
            return;
        }

        var moved = Stops[index] with { Position = Math.Clamp(position, 0, 1) };
        var others = Stops.RemoveAt(index);

        // The stop stays on its side of a stop at the same position.
        var to = Math.Clamp(index, others.Count(stop => stop.Position < moved.Position), others.Count(stop => stop.Position <= moved.Position));
        _state.SelectedStop = to;
        Apply(WithStops(others.Insert(to, moved)), preview);
    }

    /// <summary>Records what was previewed as one step, if something changed.</summary>
    public void Commit()
    {
        if (_previewBase is not null)
        {
            _previewBase = null;
            _state.Commit(HistoryStepType.ChangeGradient);
        }
    }

    public bool CanAddStop() => HasStops && Stops.Length < GradientPaint.MaxStops;

    private bool CanDeleteStop() => HasStops && Stops.Length > GradientPaint.MinStops;

    partial void OnFillTypeIndexChanged(int value) => ChooseType(PaintSlot.Fill, value);

    partial void OnStrokeTypeIndexChanged(int value) => ChooseType(PaintSlot.Stroke, value);

    // Also runs when a refresh sets the index, which then matches the shapes.
    private void ChooseType(PaintSlot slot, int index)
    {
        if (index >= 0 && index != CommonType(slot))
        {
            SetType(slot, (PaintType)index);
        }
    }

    private int CommonType(PaintSlot slot)
    {
        var types = Targets(_state.Document).Select(shape => TypeOf(PaintOf(shape.Appearance, slot))).Distinct().Take(2).ToList();
        return types.Count == 1 ? (int)types[0] : -1;
    }

    private static PaintType TypeOf(Paint? paint) => paint switch
    {
        null => PaintType.None,
        LinearGradientPaint => PaintType.Linear,
        RadialGradientPaint => PaintType.Radial,
        _ => PaintType.Flat,
    };

    private static Paint? Converted(Shape shape, Paint? paint, PaintType type, PaintSlot slot)
    {
        if (TypeOf(paint) == type)
        {
            return paint;
        }

        var color = paint switch
        {
            GradientPaint gradient => gradient.Stops[0].Color,
            SolidPaint solid => solid.Color,
            _ => (slot == PaintSlot.Fill ? Appearance.Default.Fill : Appearance.Default.Stroke)!.FlatColor,
        };

        if (type is PaintType.None or PaintType.Flat)
        {
            return type == PaintType.None ? null : color;
        }

        var made = GradientGeometry.Default(type == PaintType.Radial, color, GradientHandles.BoxOf(shape));
        return paint is GradientPaint old ? made with { Stops = old.Stops } : made;
    }

    private void SetAngle(double degrees)
    {
        Apply((shape, paint) =>
        {
            if (paint is not LinearGradientPaint linear)
            {
                return paint;
            }

            // The line turns around its middle and keeps its length.
            var box = GradientHandles.BoxOf(shape);
            var line = GradientGeometry.Resolve(linear, box);
            var (x, y) = ((line.StartX + line.EndX) / 2, (line.StartY + line.EndY) / 2);
            var half = PointMath.Distance(line.StartX, line.StartY, line.EndX, line.EndY) / 2;
            var (dx, dy) = PointMath.Rotate(half, 0, degrees);
            return linear with
            {
                Start = GradientGeometry.ToFraction(x - dx, y - dy, box),
                End = GradientGeometry.ToFraction(x + dx, y + dy, box),
            };
        });
    }

    private static double AngleOf(Shape shape, LinearGradientPaint linear)
    {
        var line = GradientGeometry.Resolve(linear, GradientHandles.BoxOf(shape));
        return Math.Round(Math.Atan2(line.EndY - line.StartY, line.EndX - line.StartX) * 180 / Math.PI, 3);
    }

    private static Func<Shape, Paint?, Paint?> WithStops(ImmutableArray<GradientStop> stops) =>
        (_, paint) => paint is GradientPaint gradient ? gradient with { Stops = stops } : paint;

    private Func<Shape, Paint?, Paint?> WithStopColor(Color color)
    {
        if (!HasStops)
        {
            return (_, paint) => paint;
        }

        var index = SelectedStop;
        return WithStops(Stops.SetItem(index, Stops[index] with { Color = color }));
    }

    private static Paint? PaintOf(Appearance appearance, PaintSlot slot) => slot == PaintSlot.Fill ? appearance.Fill : appearance.Stroke;

    private static Appearance With(Appearance appearance, PaintSlot slot, Paint? paint) =>
        slot == PaintSlot.Fill ? appearance with { Fill = paint } : appearance with { Stroke = paint };

    // What the controls show and change: the selected shapes, or a stand-in for the defaults.
    private IReadOnlyList<Shape> Targets(Document document) => _state.HasSelection
        ? SelectionQueries.SelectedLeaves(document, _state.SelectedShapeIds)
        : [DefaultBox with { Appearance = _state.DefaultAppearance }];

    // The shapes whose stops are shown: all selected ones if they agree, otherwise the one whose stop was used on the canvas.
    private IReadOnlyList<Shape> StopTargets(Document document)
    {
        var targets = Targets(document);
        var stops = targets.Select(shape => (PaintOf(shape.Appearance, _state.GradientSlot) as GradientPaint)?.Stops).ToList();
        if (stops.All(other => other is { } value && stops[0] is { } first && value.SequenceEqual(first)))
        {
            return targets;
        }

        return targets.Where(shape => shape.Id == _state.StopShapeId && PaintOf(shape.Appearance, _state.GradientSlot) is GradientPaint).ToList() is [var one]
            ? [one]
            : targets;
    }

    // A change of the stops or the angle. Stops go to the shapes that show them.
    private void Apply(Func<Shape, Paint?, Paint?> change, bool preview = false) =>
        Apply(change, HistoryStepType.ChangeGradient, _state.GradientSlot, StopTargets, preview);

    private void Apply(Func<Shape, Paint?, Paint?> change, HistoryStepType step, PaintSlot slot, Func<Document, IReadOnlyList<Shape>> targets, bool preview = false)
    {
        if (!_state.HasSelection)
        {
            var defaults = _state.DefaultAppearance;
            _state.DefaultAppearance = With(defaults, slot, change(DefaultBox, PaintOf(defaults, slot)));
            return;
        }

        // A preview always starts from the shapes before it, so many small changes add up to one.
        var start = _previewBase ?? _state.Document;
        var changed = new Dictionary<Guid, Shape>();
        foreach (var shape in targets(start))
        {
            var appearance = With(shape.Appearance, slot, change(shape, PaintOf(shape.Appearance, slot)));
            if (!Equals(appearance, shape.Appearance))
            {
                changed[shape.Id] = shape with { Appearance = appearance };
            }
        }

        if (preview)
        {
            _previewBase = start;
            _state.Preview(start.UpdateShapes(changed) with { Palette = _state.Document.Palette });
        }
        else if (changed.Count > 0)
        {
            _state.Edit(step, document => document.UpdateShapes(changed));
        }
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EditorState.SelectedShapeIds):
                _previewBase = null;
                Refresh();
                break;
            case nameof(EditorState.GradientSlot):
                OnPropertyChanged(nameof(IsFillTarget));
                OnPropertyChanged(nameof(IsStrokeTarget));
                Refresh();
                break;
            case nameof(EditorState.Document):
            case nameof(EditorState.DefaultAppearance):
            case nameof(EditorState.SelectedStop):
            case nameof(EditorState.StopShapeId):
                Refresh();
                break;
        }
    }

    private void Refresh()
    {
        FillTypeIndex = CommonType(PaintSlot.Fill);
        StrokeTypeIndex = CommonType(PaintSlot.Stroke);

        var targets = StopTargets(_state.Document);
        var paints = targets.Select(shape => PaintOf(shape.Appearance, _state.GradientSlot)).ToList();
        var first = paints.Count > 0 ? paints[0] as GradientPaint : null;
        var same = first is not null && paints.All(paint => paint is GradientPaint other && other.Stops.SequenceEqual(first.Stops));

        HasStops = same;
        Stops = same ? first!.Stops : ImmutableArray<GradientStop>.Empty;
        IsLinear = same && paints.All(paint => paint is LinearGradientPaint);
        OnPropertyChanged(nameof(SelectedStop));

        var stop = same ? first!.Stops[SelectedStop] : (GradientStop?)null;
        StopColor.SetEnabled(same);
        StopColor.SetValue(stop?.Color, false);
        Position.SetValue(stop?.Position * 100);

        if (IsLinear)
        {
            var angles = targets.Zip(paints, (shape, paint) => AngleOf(shape, (LinearGradientPaint)paint!)).Distinct().Take(2).ToList();
            Angle.SetValue(angles[0], angles.Count > 1);
        }
        else
        {
            Angle.SetValue(null);
        }

        DeleteStopCommand.NotifyCanExecuteChanged();
    }
}
