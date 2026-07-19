namespace BlackMagic.Sim;

/// <summary>
/// The deterministic tick loop. The sim advances only via <see cref="Step"/>;
/// it has no clocks, no frame rate, no randomness of its own. All input
/// arrives as commands scheduled against a target tick.
///
/// Ordering contract: commands scheduled for the same tick execute in the
/// order they were scheduled. That order is part of the canonical command
/// log — wall-clock time of enqueueing is irrelevant, logical order is not.
/// </summary>
public sealed class Simulation
{
    private readonly List<SimEntity> _entities = new();
    private readonly Dictionary<long, List<Command>> _pendingByTick = new();
    private int _nextEntityId;

    /// <summary>The next tick to execute. Starts at 0; after N calls to Step() it is N.</summary>
    public long Tick { get; private set; }

    public int EntityCount => _entities.Count;

    /// <summary>Entities in stable creation order. Exposed read-only; only commands mutate the sim.</summary>
    public IReadOnlyList<SimEntity> Entities => _entities;

    public SimEntity GetEntity(int id)
    {
        for (var i = 0; i < _entities.Count; i++)
            if (_entities[i].Id == id)
                return _entities[i];
        throw new KeyNotFoundException($"No entity with id {id}.");
    }

    /// <summary>Schedule a command to execute at the start of <paramref name="tick"/>. The tick must not already have executed.</summary>
    public void Schedule(long tick, Command command)
    {
        if (tick < Tick)
            throw new ArgumentOutOfRangeException(nameof(tick),
                $"Cannot schedule for tick {tick}; tick {Tick} is the next to execute.");

        if (!_pendingByTick.TryGetValue(tick, out var list))
        {
            list = new List<Command>();
            _pendingByTick[tick] = list;
        }
        list.Add(command);
    }

    /// <summary>Execute exactly one tick: apply this tick's commands in order, then integrate movement.</summary>
    public void Step()
    {
        if (_pendingByTick.TryGetValue(Tick, out var commands))
        {
            foreach (var command in commands)
                Apply(command);
            _pendingByTick.Remove(Tick);
        }

        for (var i = 0; i < _entities.Count; i++)
        {
            var e = _entities[i];
            e.Position += e.Velocity;
            _entities[i] = e;
        }

        Tick++;
    }

    private void Apply(Command command)
    {
        switch (command.Type)
        {
            case CommandType.Spawn:
                _entities.Add(new SimEntity
                {
                    Id = _nextEntityId++,
                    Position = command.Value,
                    Velocity = FixVec2.Zero,
                });
                break;

            case CommandType.SetVelocity:
                for (var i = 0; i < _entities.Count; i++)
                {
                    if (_entities[i].Id == command.EntityId)
                    {
                        var e = _entities[i];
                        e.Velocity = command.Value;
                        _entities[i] = e;
                        break;
                    }
                }
                break;

            case CommandType.Despawn:
                for (var i = 0; i < _entities.Count; i++)
                {
                    if (_entities[i].Id == command.EntityId)
                    {
                        _entities.RemoveAt(i);
                        break;
                    }
                }
                break;
        }
    }

    /// <summary>
    /// Serialize the full sim state to a stable byte stream (explicit field
    /// order, little-endian). This is the input to the state hasher.
    /// </summary>
    public void WriteState(BinaryWriter writer)
    {
        writer.Write(Tick);
        writer.Write(_nextEntityId);
        writer.Write(_entities.Count);
        foreach (var e in _entities)
        {
            writer.Write(e.Id);
            writer.Write(e.Position.X.Raw);
            writer.Write(e.Position.Y.Raw);
            writer.Write(e.Velocity.X.Raw);
            writer.Write(e.Velocity.Y.Raw);
        }
    }
}
