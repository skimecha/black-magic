namespace BlackMagic.Sim.Tests;

// Acceptance contract for the fixed-point 2D vector (issue #2).
public class FixVec2Tests
{
    private static FixVec2 V(int x, int y) => new(Fix64.FromInt(x), Fix64.FromInt(y));

    [Fact]
    public void Add_Subtract_Scale_AreComponentwise()
    {
        Assert.Equal(V(4, 6), V(1, 2) + V(3, 4));
        Assert.Equal(V(-2, -2), V(1, 2) - V(3, 4));
        Assert.Equal(V(3, 6), V(1, 2) * Fix64.FromInt(3));
    }

    [Fact]
    public void Dot_And_LengthSquared_AreExactForIntegers()
    {
        Assert.Equal(Fix64.FromInt(11), FixVec2.Dot(V(1, 2), V(3, 4)));
        Assert.Equal(Fix64.FromInt(25), V(3, 4).LengthSquared());
    }

    [Fact]
    public void Length_OfPythagoreanTriple_IsExact()
    {
        Assert.Equal(Fix64.FromInt(5), V(3, 4).Length());
        Assert.Equal(Fix64.FromInt(13), V(5, -12).Length());
    }

    [Fact]
    public void Zero_IsAdditiveIdentity()
    {
        Assert.Equal(V(7, -9), V(7, -9) + FixVec2.Zero);
    }
}
