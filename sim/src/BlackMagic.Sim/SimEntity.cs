namespace BlackMagic.Sim;

/// <summary>An entity: id, position, velocity, and (since M1) unit movement state. Plain data.</summary>
public struct SimEntity
{
    public int Id;
    public FixVec2 Position;
    public FixVec2 Velocity;

    /// <summary>Distance traveled per tick while executing a move order.</summary>
    public Fix64 MoveSpeed;

    /// <summary>Meaningful only while <see cref="HasMoveTarget"/>; zeroed when the order clears.</summary>
    public FixVec2 MoveTarget;
    public bool HasMoveTarget;
}
