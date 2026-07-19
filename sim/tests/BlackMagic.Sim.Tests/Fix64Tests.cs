namespace BlackMagic.Sim.Tests;

// Acceptance contract for the fixed-point type (issue #2).
// Q32.32 layout: 1 sign + 31 integer bits, 32 fractional bits, stored in a long.
// Every guarantee the sim relies on is pinned here, including precision and
// overflow behavior. No float/double appears in any sim-side computation;
// doubles below exist only to describe expected values in test assertions.
public class Fix64Tests
{
    // --- Representation and conversion ---

    [Fact]
    public void One_HasExpectedRawLayout()
    {
        Assert.Equal(1L << 32, Fix64.One.Raw);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-1)]
    [InlineData(12345)]
    [InlineData(-12345)]
    [InlineData(int.MaxValue)]
    [InlineData(int.MinValue)]
    public void FromInt_RoundTripsThroughTruncation(int value)
    {
        Assert.Equal(value, Fix64.FromInt(value).ToIntTruncated());
    }

    [Fact]
    public void Ratio_ProducesExactRawForRepresentableFractions()
    {
        Assert.Equal(Fix64.One.Raw / 2, Fix64.Ratio(1, 2).Raw);
        Assert.Equal(Fix64.One.Raw / 4, Fix64.Ratio(1, 4).Raw);
        Assert.Equal(-(Fix64.One.Raw / 2), Fix64.Ratio(-1, 2).Raw);
    }

    [Fact]
    public void Epsilon_IsSmallestRepresentableStep()
    {
        Assert.Equal(1L, Fix64.Epsilon.Raw);
        Assert.True(Fix64.Epsilon > Fix64.Zero);
    }

    // --- Addition and subtraction ---

    [Fact]
    public void Add_And_Subtract_AreExact()
    {
        var a = Fix64.FromInt(7);
        var b = Fix64.Ratio(3, 4);
        Assert.Equal(Fix64.Ratio(31, 4), a + b);
        Assert.Equal(Fix64.Ratio(25, 4), a - b);
        Assert.Equal(Fix64.Zero, b - b);
    }

    [Fact]
    public void Add_Overflow_WrapsTwosComplement()
    {
        // Overflow wraps; it does not saturate and does not throw. The sim is
        // responsible for keeping magnitudes in range. Wrapping is the
        // documented, deterministic behavior.
        Assert.Equal(Fix64.MinValue, Fix64.MaxValue + Fix64.Epsilon);
        Assert.Equal(Fix64.MaxValue, Fix64.MinValue - Fix64.Epsilon);
    }

    // --- Multiplication ---

    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(-3, 4, -12)]
    [InlineData(-3, -4, 12)]
    [InlineData(0, 999, 0)]
    public void Mul_IntegerCases_AreExact(int a, int b, int expected)
    {
        Assert.Equal(Fix64.FromInt(expected), Fix64.FromInt(a) * Fix64.FromInt(b));
    }

    [Fact]
    public void Mul_FractionalCases_AreExactWhenRepresentable()
    {
        Assert.Equal(Fix64.FromInt(3), Fix64.Ratio(3, 2) * Fix64.FromInt(2));
        Assert.Equal(Fix64.Ratio(1, 4), Fix64.Ratio(1, 2) * Fix64.Ratio(1, 2));
    }

    [Fact]
    public void Mul_TruncatesTowardNegativeInfinity()
    {
        // The full 128-bit product is arithmetically shifted right 32 bits, so
        // results round toward negative infinity by at most one Epsilon.
        var third = Fix64.Ratio(1, 3);
        var product = third * Fix64.FromInt(3);
        Assert.True(product <= Fix64.One);
        Assert.True(Fix64.One - product <= Fix64.FromRaw(2));
    }

    // --- Division ---

    [Theory]
    [InlineData(12, 4, 3)]
    [InlineData(-12, 4, -3)]
    [InlineData(-12, -4, 3)]
    public void Div_IntegerCases_AreExact(int a, int b, int expected)
    {
        Assert.Equal(Fix64.FromInt(expected), Fix64.FromInt(a) / Fix64.FromInt(b));
    }

    [Fact]
    public void Div_OneThird_HasKnownRawValue()
    {
        // (1 << 64) / 3, truncated: the bit pattern is pinned so any change in
        // rounding behavior fails loudly.
        Assert.Equal(0x55555555L, (Fix64.One / Fix64.FromInt(3)).Raw);
    }

    [Fact]
    public void Div_ByZero_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => Fix64.One / Fix64.Zero);
    }

    // --- Square root ---

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(4, 2)]
    [InlineData(9, 3)]
    [InlineData(1_000_000, 1000)]
    public void Sqrt_PerfectSquares_AreExact(int value, int root)
    {
        Assert.Equal(Fix64.FromInt(root), Fix64.Sqrt(Fix64.FromInt(value)));
    }

    [Fact]
    public void Sqrt_IsFloorOfTrueRoot_WithinEpsilon()
    {
        var root2 = Fix64.Sqrt(Fix64.FromInt(2));
        // floor semantics: root^2 <= 2 < (root + eps)^2
        Assert.True(root2 * root2 <= Fix64.FromInt(2));
        var next = root2 + Fix64.Epsilon;
        Assert.True(next * next >= Fix64.FromInt(2) - Fix64.FromRaw(4));
        // and it is numerically sqrt(2) to fractional precision
        Assert.Equal(0x16A09E667L, root2.Raw); // sqrt(2) * 2^32, truncated
    }

    [Fact]
    public void Sqrt_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Fix64.Sqrt(Fix64.FromInt(-1)));
    }

    // --- Comparison, equality, helpers ---

    [Fact]
    public void Comparisons_OrderByNumericValue()
    {
        var small = Fix64.Ratio(-5, 2);
        var big = Fix64.Ratio(5, 2);
        Assert.True(small < big);
        Assert.True(big > small);
        Assert.True(small <= Fix64.Ratio(-5, 2));
        Assert.True(small >= Fix64.Ratio(-5, 2));
        Assert.True(small != big);
        Assert.True(small == Fix64.Ratio(-5, 2));
    }

    [Fact]
    public void Abs_Min_Max_Clamp_Sign_Work()
    {
        Assert.Equal(Fix64.FromInt(3), Fix64.Abs(Fix64.FromInt(-3)));
        Assert.Equal(Fix64.FromInt(1), Fix64.Min(Fix64.FromInt(1), Fix64.FromInt(2)));
        Assert.Equal(Fix64.FromInt(2), Fix64.Max(Fix64.FromInt(1), Fix64.FromInt(2)));
        Assert.Equal(Fix64.FromInt(5), Fix64.Clamp(Fix64.FromInt(9), Fix64.Zero, Fix64.FromInt(5)));
        Assert.Equal(-1, Fix64.Sign(Fix64.FromInt(-7)));
        Assert.Equal(0, Fix64.Sign(Fix64.Zero));
        Assert.Equal(1, Fix64.Sign(Fix64.Epsilon));
    }

    [Fact]
    public void Negation_IsExact()
    {
        Assert.Equal(Fix64.FromInt(-3), -Fix64.FromInt(3));
        Assert.Equal(Fix64.Zero, -Fix64.Zero);
    }
}
