namespace PressToShape.Core.Generators;

/// <summary>
/// The random numbers of generators. Not <c>System.Random</c>: a document must look the same on every platform and runtime version.
/// Each number depends only on the seed, the copy and the channel (one per property), so a change of one setting leaves the random values
/// of the other properties as they were.
/// </summary>
internal static class GeneratorRandom
{
    private const double Unit = 1.0 / (1UL << 53);

    /// <summary>A number from 0 (included) to 1 (excluded).</summary>
    public static double Value(int seed, int copy, int channel)
    {
        var state = Mix((ulong)(uint)seed);
        state = Mix(state + (ulong)(uint)copy);
        state = Mix(state + (ulong)(uint)channel);
        return (state >> 11) * Unit;
    }

    /// <summary>A number from -1 (included) to 1 (excluded).</summary>
    public static double Signed(int seed, int copy, int channel) => Value(seed, copy, channel) * 2 - 1;

    // SplitMix64.
    private static ulong Mix(ulong value)
    {
        unchecked
        {
            value += 0x9E3779B97F4A7C15UL;
            value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
            value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
            return value ^ (value >> 31);
        }
    }
}
