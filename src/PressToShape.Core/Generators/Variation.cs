namespace PressToShape.Core.Generators;

/// <summary>
/// How one property differs between the copies: it runs from <see cref="Start"/> on the first copy to <see cref="End"/> on the last one,
/// and each copy strays from that by chance by at most <see cref="Random"/>. The unit and the allowed range depend on the property and
/// are checked by <see cref="GeneratorSettings"/>.
/// </summary>
/// <param name="Start">The value of the first copy.</param>
/// <param name="End">The value of the last copy.</param>
/// <param name="Random">The largest random difference. 0 means no chance.</param>
public readonly record struct Variation(double Start, double End, double Random = 0)
{
    /// <summary>The same value for every copy.</summary>
    public static Variation Constant(double value) => new(value, value);
}
