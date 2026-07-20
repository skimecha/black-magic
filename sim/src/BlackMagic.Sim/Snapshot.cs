namespace BlackMagic.Sim;

/// <summary>One entity's render-relevant state at a tick. Immutable value.</summary>
public readonly struct EntitySnapshot
{
    public int Id { get; }
    public FixVec2 Position { get; }

    public EntitySnapshot(int id, FixVec2 position)
    {
        Id = id;
        Position = position;
    }
}

/// <summary>
/// A deep, immutable copy of the render-relevant sim state at one tick: the
/// single read surface the presentation layer consumes. A renderer holds two
/// consecutive snapshots and interpolates entity transforms by matching Ids;
/// an id present in one snapshot and absent from the next was despawned (and
/// vice versa for spawns). Taking or holding snapshots can never mutate the
/// sim, and stepping the sim never changes a snapshot already taken.
/// </summary>
public sealed class SimSnapshot
{
    /// <summary>The number of ticks executed when this snapshot was taken.</summary>
    public long Tick { get; }

    /// <summary>Entities in stable creation order.</summary>
    public IReadOnlyList<EntitySnapshot> Entities { get; }

    internal SimSnapshot(long tick, EntitySnapshot[] entities)
    {
        Tick = tick;
        Entities = entities;
    }
}
