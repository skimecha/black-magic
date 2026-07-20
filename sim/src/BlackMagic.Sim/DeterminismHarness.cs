namespace BlackMagic.Sim;

/// <summary>
/// The M0 determinism proof: a canonical scripted scenario and a runner that
/// hashes the full sim state every tick. Run the same script twice — in the
/// same process, across processes, across machines — and the hash streams
/// must be identical, tick for tick.
/// </summary>
public static class DeterminismHarness
{
    /// <summary>
    /// Generate the canonical command script for a seed: a burst of spawns
    /// (units with move speeds since M1), periodic velocity changes and move
    /// orders, occasional despawns. All values flow from
    /// <see cref="DeterministicRandom"/>, so the script itself is
    /// reproducible from the seed alone.
    /// </summary>
    public static List<(long Tick, Command Command)> GenerateScript(ulong seed, long ticks)
    {
        var rng = new DeterministicRandom(seed);
        var script = new List<(long, Command)>();
        var alive = new List<int>();
        var nextId = 0;

        // Initial population: units with fractional move speeds in [1, 5)
        var initial = 16 + rng.NextInt(0, 8);
        for (var i = 0; i < initial; i++)
        {
            script.Add((0, Command.Spawn(
                new FixVec2(rng.NextFix64(-100, 100), rng.NextFix64(-100, 100)),
                rng.NextFix64(1, 5))));
            alive.Add(nextId++);
        }

        for (long tick = 1; tick < ticks; tick++)
        {
            // Every 15 ticks, some entities change course
            if (tick % 15 == 0 && alive.Count > 0)
            {
                var changes = 1 + rng.NextInt(0, 5);
                for (var c = 0; c < changes; c++)
                {
                    var id = alive[rng.NextInt(0, alive.Count)];
                    script.Add((tick, Command.SetVelocity(id, new FixVec2(rng.NextFix64(-3, 3), rng.NextFix64(-3, 3)))));
                }
            }

            // Every 20 ticks, some entities get move orders (M1): exercises
            // the MoveTo path — normalization, arrival snap, order overrides —
            // in the cross-machine proof.
            if (tick % 20 == 0 && alive.Count > 0)
            {
                var orders = 1 + rng.NextInt(0, 4);
                for (var o = 0; o < orders; o++)
                {
                    var id = alive[rng.NextInt(0, alive.Count)];
                    script.Add((tick, Command.MoveTo(id, new FixVec2(rng.NextFix64(-100, 100), rng.NextFix64(-100, 100)))));
                }
            }

            // Every 50 ticks, one spawn and (usually) one despawn
            if (tick % 50 == 0)
            {
                script.Add((tick, Command.Spawn(
                    new FixVec2(rng.NextFix64(-100, 100), rng.NextFix64(-100, 100)),
                    rng.NextFix64(1, 5))));
                alive.Add(nextId++);
                if (alive.Count > 4)
                {
                    var victim = alive[rng.NextInt(0, alive.Count)];
                    alive.Remove(victim);
                    script.Add((tick, Command.Despawn(victim)));
                }
            }
        }

        return script;
    }

    /// <summary>
    /// Run the canonical scenario and return the per-tick hash stream:
    /// entry 0 is the initial state (tick 0, before any Step), entry N is the
    /// state after N steps. Length is ticks + 1.
    /// </summary>
    public static IReadOnlyList<string> Run(ulong seed, long ticks)
    {
        var sim = new Simulation();
        foreach (var (tick, command) in GenerateScript(seed, ticks))
            sim.Schedule(tick, command);

        var hashes = new List<string>((int)ticks + 1) { StateHasher.HashHex(sim) };
        for (long t = 0; t < ticks; t++)
        {
            sim.Step();
            hashes.Add(StateHasher.HashHex(sim));
        }
        return hashes;
    }
}
