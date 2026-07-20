namespace BlackMagic.Sim.Tests;

// Acceptance contract for the render snapshot API (issue #7): the single
// read surface the presentation layer consumes. Simulation.TakeSnapshot()
// returns a deep, immutable copy — the tick number plus (Id, Position) per
// entity in stable creation order — shaped so a renderer holding two
// consecutive snapshots can interpolate by matching Ids. No mutable sim
// internals escape.
public class SnapshotTests
{
    private static FixVec2 V(int x, int y) => new(Fix64.FromInt(x), Fix64.FromInt(y));

    [Fact]
    public void TakeSnapshot_CarriesTickAndEntityStates()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(1, 2), Fix64.One));
        sim.Schedule(0, Command.Spawn(V(3, 4)));
        for (var i = 0; i < 3; i++) sim.Step();

        var snap = sim.TakeSnapshot();
        Assert.Equal(3L, snap.Tick);
        Assert.Equal(2, snap.Entities.Count);
        Assert.Equal(0, snap.Entities[0].Id);
        Assert.Equal(V(1, 2), snap.Entities[0].Position);
        Assert.Equal(1, snap.Entities[1].Id);
        Assert.Equal(V(3, 4), snap.Entities[1].Position);
    }

    [Fact]
    public void Snapshot_IsDetachedFromLaterSimMutation()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(0, 0), Fix64.One));
        sim.Schedule(0, Command.MoveTo(0, V(10, 0)));
        sim.Step();

        var snap = sim.TakeSnapshot();
        var positionAtSnapshot = snap.Entities[0].Position;

        for (var i = 0; i < 5; i++) sim.Step(); // the sim keeps moving

        Assert.Equal(positionAtSnapshot, snap.Entities[0].Position); // the snapshot does not
        Assert.NotEqual(snap.Entities[0].Position, sim.TakeSnapshot().Entities[0].Position);
    }

    [Fact]
    public void ConsecutiveSnapshots_InterpolateByMatchingIds()
    {
        // The renderer's exact consumption pattern: snapshot, step, snapshot,
        // pair entities by Id, lerp between the paired positions. Despawned
        // ids simply stop appearing; the pairing must survive that.
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(0, 0), Fix64.One)); // id 0, the mover
        sim.Schedule(0, Command.Spawn(V(50, 50)));          // id 1, a bystander
        sim.Schedule(0, Command.MoveTo(0, V(10, 0)));
        sim.Schedule(2, Command.Despawn(1));
        sim.Step();

        var prev = sim.TakeSnapshot();
        sim.Step();
        var curr = sim.TakeSnapshot();

        // The mover advanced exactly one tick of travel between snapshots.
        var prevPos = prev.Entities.Single(e => e.Id == 0).Position;
        var currPos = curr.Entities.Single(e => e.Id == 0).Position;
        Assert.Equal(V(1, 0), prevPos);
        Assert.Equal(V(2, 0), currPos);

        sim.Step(); // the despawn lands
        var next = sim.TakeSnapshot();
        Assert.Contains(curr.Entities, e => e.Id == 1);
        Assert.DoesNotContain(next.Entities, e => e.Id == 1);
    }

    [Fact]
    public void SnapshotsAtTheSameTick_AreValueIdentical_ButIndependent()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(7, 7), Fix64.One));
        sim.Step();

        var a = sim.TakeSnapshot();
        var b = sim.TakeSnapshot();

        Assert.Equal(a.Tick, b.Tick);
        Assert.Equal(a.Entities.Count, b.Entities.Count);
        for (var i = 0; i < a.Entities.Count; i++)
        {
            Assert.Equal(a.Entities[i].Id, b.Entities[i].Id);
            Assert.Equal(a.Entities[i].Position, b.Entities[i].Position);
        }
        Assert.NotSame(a, b); // fresh copies every call, never a shared buffer
    }
}
