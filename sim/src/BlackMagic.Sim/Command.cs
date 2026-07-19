namespace BlackMagic.Sim;

public enum CommandType : byte
{
    Spawn = 1,
    SetVelocity = 2,
    Despawn = 3,
}

/// <summary>
/// A player/scenario command. Commands are the only input the sim accepts;
/// a (tick, command) log fully reproduces a run. Plain data, no behavior.
/// </summary>
public readonly struct Command
{
    public CommandType Type { get; }

    /// <summary>Target entity for SetVelocity/Despawn; ignored for Spawn.</summary>
    public int EntityId { get; }

    /// <summary>Spawn position or new velocity, depending on <see cref="Type"/>.</summary>
    public FixVec2 Value { get; }

    private Command(CommandType type, int entityId, FixVec2 value)
    {
        Type = type;
        EntityId = entityId;
        Value = value;
    }

    public static Command Spawn(FixVec2 position) => new(CommandType.Spawn, -1, position);
    public static Command SetVelocity(int entityId, FixVec2 velocity) => new(CommandType.SetVelocity, entityId, velocity);
    public static Command Despawn(int entityId) => new(CommandType.Despawn, entityId, FixVec2.Zero);
}
