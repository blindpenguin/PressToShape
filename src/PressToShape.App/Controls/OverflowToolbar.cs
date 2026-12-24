using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Metadata;
using Avalonia.Threading;
using Material.Icons;
using Material.Icons.Avalonia;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

/// <summary>
/// A row of control groups. Groups that do not fit move, as whole controls, from the end of the row into the flyout of a "…" button, and back
/// when there is room again. Because the same controls move, their commands and states stay. A moved group gets the style class
/// <see cref="OverflowedClass"/>.
/// </summary>
internal sealed class OverflowToolbar : Panel
{
    public const string OverflowedClass = "overflowed";

    public static readonly StyledProperty<double> SpacingProperty = AvaloniaProperty.Register<OverflowToolbar, double>(nameof(Spacing));

    public static readonly StyledProperty<double> ButtonSizeProperty = AvaloniaProperty.Register<OverflowToolbar, double>(nameof(ButtonSize), 32);

    public static readonly StyledProperty<string?> MoreLabelProperty = AvaloniaProperty.Register<OverflowToolbar, string?>(nameof(MoreLabel));

    private readonly StackPanel _overflow = new() { Orientation = Orientation.Vertical };
    private readonly Dictionary<Control, double> _widths = [];
    private readonly Flyout _flyout;
    private int _shown;
    private int _wanted;

    static OverflowToolbar() => AffectsMeasure<OverflowToolbar>(SpacingProperty, ButtonSizeProperty);

    public OverflowToolbar()
    {
        ClipToBounds = true;
        _flyout = new Flyout { Content = _overflow, Placement = PlacementMode.BottomEdgeAlignedRight };
        OverflowButton = new Button
        {
            Flyout = _flyout,
            IsVisible = false,
            VerticalAlignment = VerticalAlignment.Center,
            Content = new MaterialIcon { Kind = MaterialIconKind.DotsHorizontal },
        };
        OverflowButton.Classes.Add("icon");
        _overflow[!DataContextProperty] = this[!DataContextProperty];
        Children.Add(OverflowButton);
        Groups.CollectionChanged += (_, _) => Rebuild();
    }

    /// <summary>The groups, in toolbar order.</summary>
    [Content]
    public Avalonia.Controls.Controls Groups { get; } = [];

    /// <summary>The "…" button. It is shown while at least one group is in its flyout.</summary>
    public Button OverflowButton { get; }

    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    public double ButtonSize
    {
        get => GetValue(ButtonSizeProperty);
        set => SetValue(ButtonSizeProperty, value);
    }

    /// <summary>The tooltip and accessible name of the "…" button.</summary>
    public string? MoreLabel
    {
        get => GetValue(MoreLabelProperty);
        set => SetValue(MoreLabelProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MoreLabelProperty)
        {
            ToolTip.SetTip(OverflowButton, MoreLabel);
            AutomationProperties.SetName(OverflowButton, MoreLabel);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var height = 0.0;
        OverflowButton.Width = ButtonSize;
        foreach (var child in Children)
        {
            child.Measure(Size.Infinity.WithHeight(availableSize.Height));
            height = Math.Max(height, child.DesiredSize.Height);
            if (child != OverflowButton)
            {
                // A group keeps the width it had in the row while it is in the flyout.
                _widths[child] = child.DesiredSize.Width;
            }
        }

        var widths = Groups.Select(group => _widths.GetValueOrDefault(group)).ToList();
        var wanted = ToolbarOverflow.CountFitting(widths, Spacing, availableSize.Width, ButtonSize);
        if (wanted != _wanted)
        {
            _wanted = wanted;
            // Controls must not move to another parent during a layout pass.
            Dispatcher.UIThread.Post(() => Show(_wanted));
        }

        var total = widths.Sum() + Spacing * Math.Max(0, widths.Count - 1);
        return new Size(Math.Min(total, availableSize.Width), height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var x = 0.0;
        foreach (var child in Children.Where(child => child.IsVisible))
        {
            var width = child.DesiredSize.Width;
            child.Arrange(new Rect(x, 0, width, finalSize.Height));
            x += width + Spacing;
        }

        return finalSize;
    }

    private void Rebuild()
    {
        _flyout.Hide();
        _overflow.Children.Clear();
        Children.Clear();
        _widths.Clear();
        Children.AddRange(Groups);
        Children.Add(OverflowButton);
        _shown = _wanted = Groups.Count;
        OverflowButton.IsVisible = false;
        InvalidateMeasure();
    }

    // Moves groups until the first `count` of them are in the row and the others, in order, in the flyout.
    private void Show(int count)
    {
        if (count == _shown)
        {
            return;
        }

        _flyout.Hide();
        while (_shown > count)
        {
            var group = Groups[--_shown];
            Children.Remove(group);
            group.Classes.Add(OverflowedClass);
            _overflow.Children.Insert(0, group);
        }

        while (_shown < count)
        {
            var group = Groups[_shown];
            _overflow.Children.Remove(group);
            group.Classes.Remove(OverflowedClass);
            Children.Insert(_shown++, group);
        }

        OverflowButton.IsVisible = _shown < Groups.Count;
        InvalidateMeasure();
    }
}
