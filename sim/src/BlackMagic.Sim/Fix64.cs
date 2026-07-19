namespace BlackMagic.Sim;

/// <summary>
/// Signed Q32.32 fixed-point number backed by a 64-bit integer.
/// All arithmetic is pure integer math, so results are bit-identical on every
/// machine, OS, and runtime. Range is roughly ±2.1 billion with a resolution
/// of 2^-32 (~2.3e-10).
///
/// Semantics the sim relies on (pinned by Fix64Tests):
/// - Add/Sub overflow wraps two's-complement; keeping magnitudes in range is
///   the caller's job.
/// - Mul computes the exact 128-bit product, then arithmetic-shifts right 32:
///   results round toward negative infinity.
/// - Div computes (a &lt;&lt; 32) / b in 128 bits: results round toward zero.
///   Division by zero throws.
/// - Sqrt is the floor of the true root; negative input throws.
///
/// ToDouble/ToString exist for display and debugging only and must never feed
/// back into sim state.
/// </summary>
public readonly struct Fix64 : IEquatable<Fix64>, IComparable<Fix64>
{
    public const int FractionalBits = 32;

    public long Raw { get; }

    private Fix64(long raw) => Raw = raw;

    public static readonly Fix64 Zero = new(0L);
    public static readonly Fix64 One = new(1L << FractionalBits);
    public static readonly Fix64 Half = new(1L << (FractionalBits - 1));
    public static readonly Fix64 Epsilon = new(1L);
    public static readonly Fix64 MaxValue = new(long.MaxValue);
    public static readonly Fix64 MinValue = new(long.MinValue);

    public static Fix64 FromRaw(long raw) => new(raw);

    public static Fix64 FromInt(int value) => new((long)value << FractionalBits);

    /// <summary>Exact fixed-point value of <paramref name="numerator"/> / <paramref name="denominator"/>, truncated toward zero.</summary>
    public static Fix64 Ratio(long numerator, long denominator) =>
        new((long)(((Int128)numerator << FractionalBits) / denominator));

    /// <summary>Integer part, truncated toward zero. Display/logic helper; exact.</summary>
    public int ToIntTruncated() => (int)(Raw / (1L << FractionalBits));

    /// <summary>Debug/display only. Never feed the result back into sim state.</summary>
    public double ToDouble() => Raw / (double)(1L << FractionalBits);

    public static Fix64 operator +(Fix64 a, Fix64 b) => new(unchecked(a.Raw + b.Raw));
    public static Fix64 operator -(Fix64 a, Fix64 b) => new(unchecked(a.Raw - b.Raw));
    public static Fix64 operator -(Fix64 a) => new(unchecked(-a.Raw));

    public static Fix64 operator *(Fix64 a, Fix64 b)
    {
        var product = (Int128)a.Raw * b.Raw;
        return new Fix64(unchecked((long)(product >> FractionalBits)));
    }

    public static Fix64 operator /(Fix64 a, Fix64 b)
    {
        if (b.Raw == 0) throw new DivideByZeroException("Fix64 division by zero.");
        return new Fix64(unchecked((long)(((Int128)a.Raw << FractionalBits) / b.Raw)));
    }

    /// <summary>Floor of the true square root. Throws on negative input.</summary>
    public static Fix64 Sqrt(Fix64 value)
    {
        if (value.Raw < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Fix64.Sqrt of a negative value.");

        // sqrt(raw * 2^32) yields the raw of sqrt(value), because
        // sqrt(v) * 2^32 = sqrt(v * 2^64) = sqrt(raw * 2^32).
        var n = (UInt128)(ulong)value.Raw << FractionalBits;
        UInt128 remainder = n, result = 0, bit = (UInt128)1 << 126;
        while (bit > n) bit >>= 2;
        while (bit != 0)
        {
            if (remainder >= result + bit)
            {
                remainder -= result + bit;
                result = (result >> 1) + bit;
            }
            else
            {
                result >>= 1;
            }
            bit >>= 2;
        }
        return new Fix64((long)result);
    }

    public static Fix64 Abs(Fix64 value) => value.Raw < 0 ? new Fix64(unchecked(-value.Raw)) : value;
    public static Fix64 Min(Fix64 a, Fix64 b) => a.Raw <= b.Raw ? a : b;
    public static Fix64 Max(Fix64 a, Fix64 b) => a.Raw >= b.Raw ? a : b;
    public static Fix64 Clamp(Fix64 value, Fix64 min, Fix64 max) => Min(Max(value, min), max);
    public static int Sign(Fix64 value) => System.Math.Sign(value.Raw);

    public static bool operator ==(Fix64 a, Fix64 b) => a.Raw == b.Raw;
    public static bool operator !=(Fix64 a, Fix64 b) => a.Raw != b.Raw;
    public static bool operator <(Fix64 a, Fix64 b) => a.Raw < b.Raw;
    public static bool operator >(Fix64 a, Fix64 b) => a.Raw > b.Raw;
    public static bool operator <=(Fix64 a, Fix64 b) => a.Raw <= b.Raw;
    public static bool operator >=(Fix64 a, Fix64 b) => a.Raw >= b.Raw;

    public bool Equals(Fix64 other) => Raw == other.Raw;
    public override bool Equals(object? obj) => obj is Fix64 other && Equals(other);
    public override int GetHashCode() => Raw.GetHashCode();
    public int CompareTo(Fix64 other) => Raw.CompareTo(other.Raw);

    public override string ToString() => ToDouble().ToString("0.##########", System.Globalization.CultureInfo.InvariantCulture);
}
