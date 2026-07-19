namespace BlackMagic.Sim;

/// <summary>
/// xorshift64* PRNG. Pure integer ops, identical sequence on every machine
/// and runtime. System.Random is explicitly banned in sim/scenario code: its
/// algorithm is an implementation detail of the runtime and has changed
/// between .NET versions.
/// </summary>
public sealed class DeterministicRandom
{
    private ulong _state;

    public DeterministicRandom(ulong seed)
    {
        // xorshift state must be non-zero
        _state = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
    }

    public ulong NextUInt64()
    {
        var x = _state;
        x ^= x >> 12;
        x ^= x << 25;
        x ^= x >> 27;
        _state = x;
        return unchecked(x * 0x2545F4914F6CDD1DUL);
    }

    /// <summary>Uniform-ish integer in [minInclusive, maxExclusive). Modulo bias is irrelevant for scenario scripting.</summary>
    public int NextInt(int minInclusive, int maxExclusive)
    {
        var range = (ulong)(maxExclusive - minInclusive);
        return minInclusive + (int)(NextUInt64() % range);
    }

    public Fix64 NextFix64(int minInclusive, int maxExclusive) =>
        Fix64.FromRaw(((long)NextInt(minInclusive, maxExclusive) << Fix64.FractionalBits)
                      | (long)(NextUInt64() & 0xFFFFFFFFUL));
}
