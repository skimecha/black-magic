namespace BlackMagic.Sim;

public enum CommandType : byte
{
    Spawn = 1,
    SetVelocity = 2,
    Despawn = 3,
    MoveTo = 4,
}

/// <summary>
/// A player/scenario command. Commands are the only input the sim accepts;
/// a (tick, command) log fully reproduces a run. Plain data, no behavior.
/// </summary>
public readonly struct Command
{
    public CommandType Type { get; }

    /// <summary>Target entity for SetVelocity/Despawn/MoveTo; ignored for Spawn.</summary>
    public int EntityId { get; }

    /// <summary>Spawn position, new velocity, or move target, depending on <see cref="Type"/>.</summary>
    public FixVec2 Value { get; }

    /// <summary>Move speed for Spawn; unused by the other types.</summary>
    public Fix64 Scalar { get; }

    private Command(CommandType type, int entityId, FixVec2 value, Fix64 scalar)
    {
        Type = type;
        EntityId = entityId;
        Value = value;
        Scalar = scalar;
    }

    public static Command Spawn(FixVec2 position) => new(CommandType.Spawn, -1, position, Fix64.Zero);
    public static Command Spawn(FixVec2 position, Fix64 moveSpeed) => new(CommandType.Spawn, -1, position, moveSpeed);
    public static Command SetVelocity(int entityId, FixVec2 velocity) => new(CommandType.SetVelocity, entityId, velocity, Fix64.Zero);
    public static Command Despawn(int entityId) => new(CommandType.Despawn, entityId, FixVec2.Zero, Fix64.Zero);
    public static Command MoveTo(int entityId, FixVec2 target) => new(CommandType.MoveTo, entityId, target, Fix64.Zero);
}
