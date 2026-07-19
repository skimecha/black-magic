namespace BlackMagic.Sim;

/// <summary>2D vector of <see cref="Fix64"/>, the position/velocity type of the sim.</summary>
public readonly struct FixVec2 : IEquatable<FixVec2>
{
    public Fix64 X { get; }
    public Fix64 Y { get; }

    public FixVec2(Fix64 x, Fix64 y)
    {
        X = x;
        Y = y;
    }

    public static readonly FixVec2 Zero = new(Fix64.Zero, Fix64.Zero);

    public static FixVec2 operator +(FixVec2 a, FixVec2 b) => new(a.X + b.X, a.Y + b.Y);
    public static FixVec2 operator -(FixVec2 a, FixVec2 b) => new(a.X - b.X, a.Y - b.Y);
    public static FixVec2 operator -(FixVec2 a) => new(-a.X, -a.Y);
    public static FixVec2 operator *(FixVec2 v, Fix64 s) => new(v.X * s, v.Y * s);
    public static FixVec2 operator *(Fix64 s, FixVec2 v) => v * s;

    public static Fix64 Dot(FixVec2 a, FixVec2 b) => a.X * b.X + a.Y * b.Y;

    public Fix64 LengthSquared() => Dot(this, this);
    public Fix64 Length() => Fix64.Sqrt(LengthSquared());

    public static bool operator ==(FixVec2 a, FixVec2 b) => a.X == b.X && a.Y == b.Y;
    public static bool operator !=(FixVec2 a, FixVec2 b) => !(a == b);

    public bool Equals(FixVec2 other) => this == other;
    public override bool Equals(object? obj) => obj is FixVec2 other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X.Raw, Y.Raw);
    public override string ToString() => $"({X}, {Y})";
}
