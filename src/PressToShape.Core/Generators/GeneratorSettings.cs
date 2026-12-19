using System;
using System.Collections.Immutable;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Generators;

/// <summary>
/// The settings of a generator (see <see cref="GroupShape"/>): where the copies go and how they differ. Lengths are document units, angles
/// degrees, sizes and opacities percent. Every layout keeps its own settings, so switching the layout loses nothing.
/// Immutable and validated: change it with <c>with</c>.
/// </summary>
public sealed record GeneratorSettings
{
    /// <summary>The most copies a generator has.</summary>
    public const int MaxCopies = 2_000;

    /// <summary>The most shapes a generator draws: copies times the shapes of a source.</summary>
    public const int MaxShapes = 10_000;

    /// <summary>The most colors of a color list.</summary>
    public const int MaxColors = 64;

    /// <summary>The largest length setting.</summary>
    public const double MaxLength = 100_000;

    /// <summary>The largest size, width, height or stroke width in percent.</summary>
    public const double MaxPercent = 1_000;

    /// <summary>The largest angle setting in either direction.</summary>
    public const double MaxAngle = 3_600;

    private readonly GeneratorLayoutType _layout;

    /// <summary>Where the copies go.</summary>
    public GeneratorLayoutType Layout
    {
        get => _layout;
        init => _layout = Defined(value, nameof(Layout));
    }

    private readonly double _originX;

    /// <summary>The center of the layout.</summary>
    public double OriginX
    {
        get => _originX;
        init => _originX = Guard.Finite(value, nameof(OriginX));
    }

    private readonly double _originY;

    /// <summary>The center of the layout.</summary>
    public double OriginY
    {
        get => _originY;
        init => _originY = Guard.Finite(value, nameof(OriginY));
    }

    private readonly double _angle;

    /// <summary>The angle of the layout around its center.</summary>
    public double Angle
    {
        get => _angle;
        init => _angle = Guard.FiniteInRange(value, -MaxAngle, MaxAngle, nameof(Angle));
    }

    /// <summary>Whether the layout is mirrored left to right.</summary>
    public bool Mirrored { get; init; }

    private readonly int _columns = 3;

    /// <summary>Columns of the grid.</summary>
    public int Columns
    {
        get => _columns;
        init => _columns = Count(value, nameof(Columns));
    }

    private readonly int _rows = 3;

    /// <summary>Rows of the grid.</summary>
    public int Rows
    {
        get => _rows;
        init => _rows = Count(value, nameof(Rows));
    }

    private readonly double _spacingX = 100;

    /// <summary>The distance between the centers of two columns.</summary>
    public double SpacingX
    {
        get => _spacingX;
        init => _spacingX = Guard.FiniteInRange(value, 0, MaxLength, nameof(SpacingX));
    }

    private readonly double _spacingY = 100;

    /// <summary>The distance between the centers of two rows.</summary>
    public double SpacingY
    {
        get => _spacingY;
        init => _spacingY = Guard.FiniteInRange(value, 0, MaxLength, nameof(SpacingY));
    }

    private readonly int _circleCount = 12;

    /// <summary>Copies on the circle.</summary>
    public int CircleCount
    {
        get => _circleCount;
        init => _circleCount = Count(value, nameof(CircleCount));
    }

    private readonly double _startRadius = 200;

    /// <summary>The radius at the first copy.</summary>
    public double StartRadius
    {
        get => _startRadius;
        init => _startRadius = Guard.FiniteInRange(value, 0, MaxLength, nameof(StartRadius));
    }

    private readonly double _endRadius = 200;

    /// <summary>The radius at the last copy. Another value than the start radius gives a spiral.</summary>
    public double EndRadius
    {
        get => _endRadius;
        init => _endRadius = Guard.FiniteInRange(value, 0, MaxLength, nameof(EndRadius));
    }

    private readonly double _startAngle;

    /// <summary>The angle of the first copy, clockwise from the right.</summary>
    public double StartAngle
    {
        get => _startAngle;
        init => _startAngle = Guard.FiniteInRange(value, -MaxAngle, MaxAngle, nameof(StartAngle));
    }

    private readonly double _sweepAngle = 360;

    /// <summary>The angle the copies spread over. 360 is a full circle.</summary>
    public double SweepAngle
    {
        get => _sweepAngle;
        init => _sweepAngle = Guard.FiniteInRange(value, -360, 360, nameof(SweepAngle));
    }

    /// <summary>Whether each copy turns with its place on the circle.</summary>
    public bool TurnToCenter { get; init; }

    private readonly int _scatterCount = 50;

    /// <summary>Copies of the scatter layout.</summary>
    public int ScatterCount
    {
        get => _scatterCount;
        init => _scatterCount = Count(value, nameof(ScatterCount));
    }

    private readonly ScatterAreaType _area;

    /// <summary>The form of the scatter area.</summary>
    public ScatterAreaType Area
    {
        get => _area;
        init => _area = Defined(value, nameof(Area));
    }

    private readonly double _areaWidth = 400;

    /// <summary>The width of the scatter area.</summary>
    public double AreaWidth
    {
        get => _areaWidth;
        init => _areaWidth = Guard.FiniteInRange(value, 0, MaxLength, nameof(AreaWidth));
    }

    private readonly double _areaHeight = 400;

    /// <summary>The height of the scatter area.</summary>
    public double AreaHeight
    {
        get => _areaHeight;
        init => _areaHeight = Guard.FiniteInRange(value, 0, MaxLength, nameof(AreaHeight));
    }

    private readonly SourcePickType _sourcePick;

    /// <summary>How a copy chooses its source.</summary>
    public SourcePickType SourcePick
    {
        get => _sourcePick;
        init => _sourcePick = Defined(value, nameof(SourcePick));
    }

    private readonly ProgressType _progressBy;

    /// <summary>What orders the copies from first to last.</summary>
    public ProgressType ProgressBy
    {
        get => _progressBy;
        init => _progressBy = Defined(value, nameof(ProgressBy));
    }

    private readonly Variation _size = Variation.Constant(100);

    /// <summary>Size in percent of the source.</summary>
    public Variation Size
    {
        get => _size;
        init => _size = Checked(value, 0, MaxPercent, MaxPercent, nameof(Size));
    }

    private readonly Variation _width = Variation.Constant(100);

    /// <summary>Width in percent, on top of the size.</summary>
    public Variation Width
    {
        get => _width;
        init => _width = Checked(value, 0, MaxPercent, MaxPercent, nameof(Width));
    }

    private readonly Variation _height = Variation.Constant(100);

    /// <summary>Height in percent, on top of the size.</summary>
    public Variation Height
    {
        get => _height;
        init => _height = Checked(value, 0, MaxPercent, MaxPercent, nameof(Height));
    }

    private readonly Variation _rotation;

    /// <summary>Degrees added to the rotation of the source.</summary>
    public Variation Rotation
    {
        get => _rotation;
        init => _rotation = Checked(value, -MaxAngle, MaxAngle, 360, nameof(Rotation));
    }

    private readonly Variation _opacity = Variation.Constant(100);

    /// <summary>Opacity in percent of the source.</summary>
    public Variation Opacity
    {
        get => _opacity;
        init => _opacity = Checked(value, 0, 100, 100, nameof(Opacity));
    }

    private readonly Variation _strokeWidth = Variation.Constant(100);

    /// <summary>Stroke width in percent of the source.</summary>
    public Variation StrokeWidth
    {
        get => _strokeWidth;
        init => _strokeWidth = Checked(value, 0, MaxPercent, MaxPercent, nameof(StrokeWidth));
    }

    private readonly double _positionJitter;

    /// <summary>How far a copy of the grid or the circle may stray from its place in each direction.</summary>
    public double PositionJitter
    {
        get => _positionJitter;
        init => _positionJitter = Guard.FiniteInRange(value, 0, MaxLength, nameof(PositionJitter));
    }

    private readonly double _flipShare;

    /// <summary>The share of copies that are mirrored, in percent.</summary>
    public double FlipShare
    {
        get => _flipShare;
        init => _flipShare = Guard.FiniteInRange(value, 0, 100, nameof(FlipShare));
    }

    /// <summary>The seed of the random values.</summary>
    public int Seed { get; init; }

    private readonly ImmutableArray<Color> _colors = ImmutableArray<Color>.Empty;

    /// <summary>The color list. Empty means the copies keep the colors of their sources.</summary>
    public ImmutableArray<Color> Colors
    {
        get => _colors;
        init => _colors = !value.IsDefault && value.Length <= MaxColors
            ? value
            : throw new ArgumentException($"A color list can have at most {MaxColors} colors.", nameof(Colors));
    }

    private readonly ColorTargetType _colorTarget;

    /// <summary>What the color list replaces.</summary>
    public ColorTargetType ColorTarget
    {
        get => _colorTarget;
        init => _colorTarget = Defined(value, nameof(ColorTarget));
    }

    private readonly ColorModeType _colorMode;

    /// <summary>How a copy gets its color.</summary>
    public ColorModeType ColorMode
    {
        get => _colorMode;
        init => _colorMode = Defined(value, nameof(ColorMode));
    }

    private static T Defined<T>(T value, string name)
        where T : struct, Enum =>
        Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(name, value, $"{name} is not defined.");

    private static int Count(int value, string name) =>
        value is >= 1 and <= MaxCopies ? value : throw new ArgumentOutOfRangeException(name, value, $"{name} must be from 1 to {MaxCopies}.");

    private static Variation Checked(Variation value, double min, double max, double maxRandom, string name)
    {
        Guard.FiniteInRange(value.Start, min, max, name);
        Guard.FiniteInRange(value.End, min, max, name);
        Guard.FiniteInRange(value.Random, 0, maxRandom, name);
        return value;
    }
}
