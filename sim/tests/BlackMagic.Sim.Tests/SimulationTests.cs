namespace BlackMagic.Sim.Tests;

// Acceptance contract for the tick loop and command queue (issue #3):
// - Sim.Step() advances exactly one tick
// - same queued commands => same state, regardless of when commands were
//   enqueued in real time
// - state snapshots are serializable and stable (they feed the hasher)
public class SimulationTests
{
    private static FixVec2 V(int x, int y) => new(Fix64.FromInt(x), Fix64.FromInt(y));

    [Fact]
    public void Step_AdvancesExactlyOneTick()
    {
        var sim = new Simulation();
        Assert.Equal(0L, sim.Tick);
        sim.Step();
        Assert.Equal(1L, sim.Tick);
        sim.Step();
        Assert.Equal(2L, sim.Tick);
    }

    [Fact]
    public void Command_AppliesAtItsTargetTick_NotBefore()
    {
        var sim = new Simulation();
        sim.Schedule(5, Command.Spawn(V(0, 0)));

        for (var i = 0; i < 5; i++)
        {
            sim.Step(); // executes ticks 0..4
            Assert.Equal(0, sim.EntityCount);
        }

        sim.Step(); // executes tick 5: the spawn lands
        Assert.Equal(1, sim.EntityCount);
    }

    [Fact]
    public void Scheduling_IntoThePast_Throws()
    {
        var sim = new Simulation();
        sim.Step();
        sim.Step();
        Assert.Throws<ArgumentOutOfRangeException>(() => sim.Schedule(1, Command.Spawn(V(0, 0))));
    }

    [Fact]
    public void Movement_IntegratesVelocityPerTick()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(10, 20)));
        sim.Schedule(0, Command.SetVelocity(0, V(1, -2)));
        for (var i = 0; i < 4; i++) sim.Step();

        var e = sim.GetEntity(0);
        Assert.Equal(V(14, 12), e.Position);
    }

    [Fact]
    public void Despawn_RemovesEntity()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(0, 0)));
        sim.Schedule(0, Command.Spawn(V(1, 1)));
        sim.Schedule(3, Command.Despawn(0));
        for (var i = 0; i < 4; i++) sim.Step();

        Assert.Equal(1, sim.EntityCount);
        Assert.Equal(1, sim.GetEntity(1).Id);
    }

    [Fact]
    public void EnqueueRealTime_DoesNotAffectOutcome()
    {
        // Sim A gets the whole script up front; sim B receives each command
        // "just in time", interleaved with stepping. The command log is
        // identical, so every tick's state hash must be identical.
        var script = new List<(long Tick, Command Command)>
        {
            (0, Command.Spawn(V(0, 0))),
            (0, Command.SetVelocity(0, V(1, 1))),
            (3, Command.Spawn(V(5, 5))),
            (3, Command.SetVelocity(1, V(-1, 0))),
            (6, Command.Despawn(0)),
        };

        var simA = new Simulation();
        foreach (var (tick, cmd) in script) simA.Schedule(tick, cmd);
        var hashesA = new List<string>();
        for (var i = 0; i < 10; i++) { simA.Step(); hashesA.Add(StateHasher.HashHex(simA)); }

        var simB = new Simulation();
        var hashesB = new List<string>();
        for (var i = 0; i < 10; i++)
        {
            foreach (var (tick, cmd) in script)
                if (tick == simB.Tick)
                    simB.Schedule(tick, cmd);
            simB.Step();
            hashesB.Add(StateHasher.HashHex(simB));
        }

        Assert.Equal(hashesA, hashesB);
    }

    [Fact]
    public void Snapshot_IsStableAcrossIdenticalRuns()
    {
        static byte[] Run()
        {
            var sim = new Simulation();
            sim.Schedule(0, Command.Spawn(V(3, 4)));
            sim.Schedule(0, Command.SetVelocity(0, V(1, 0)));
            for (var i = 0; i < 5; i++) sim.Step();
            return StateHasher.Snapshot(sim);
        }

        Assert.Equal(Run(), Run());
    }

    [Fact]
    public void Snapshot_ChangesWhenStateChanges()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(0, 0)));
        sim.Step();
        var before = StateHasher.Snapshot(sim);
        sim.Step();
        var after = StateHasher.Snapshot(sim);
        Assert.NotEqual(before, after);
    }
}
