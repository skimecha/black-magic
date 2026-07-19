namespace BlackMagic.Sim;

/// <summary>Minimal M0 entity: an id, a position, a velocity. Plain data.</summary>
public struct SimEntity
{
    public int Id;
    public FixVec2 Position;
    public FixVec2 Velocity;
}
