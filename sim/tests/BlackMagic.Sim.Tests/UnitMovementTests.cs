namespace BlackMagic.Sim.Tests;

// Acceptance contract for the M1 unit (issue #7), written before the
// implementation. Pins:
// - a unit is an entity with a MoveSpeed (distance per tick), created via
//   Command.Spawn(position, moveSpeed); the M0 Spawn(position) overload
//   still exists and means speed zero
// - Command.MoveTo(id, target): each tick the unit moves MoveSpeed toward
//   the target; when the remaining distance is <= MoveSpeed it lands
//   EXACTLY on the target that tick and the order clears — no overshoot,
//   no jitter, no creep afterward
// - exactness: axis-aligned and Pythagorean-integer setups must be
//   bit-exact every tick (this forces single-rounding step math:
//   delta * speed / dist, multiply before divide)
// - order interplay: last order wins — MoveTo cancels velocity,
//   SetVelocity cancels the move target
// - determinism: same MoveTo script => identical hash stream, always
public class UnitMovementTests
{
    private static FixVec2 V(int x, int y) => new(Fix64.FromInt(x), Fix64.FromInt(y));

    private static Simulation SpawnUnitAt(FixVec2 position, int moveSpeed)
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(position, Fix64.FromInt(moveSpeed)));
        return sim;
    }

    [Fact]
    public void Spawn_WithMoveSpeed_StoresSpeed()
    {
        var sim = SpawnUnitAt(V(0, 0), 5);
        sim.Step();
        Assert.Equal(Fix64.FromInt(5), sim.GetEntity(0).MoveSpeed);
    }

    [Fact]
    public void Spawn_WithoutSpeed_DefaultsToZeroSpeed()
    {
        // The M0 overload is unchanged: a speedless entity.
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(1, 2)));
        sim.Step();
        Assert.Equal(Fix64.Zero, sim.GetEntity(0).MoveSpeed);
    }

    [Fact]
    public void MoveTo_StraightLine_ArrivesOnExactlyTheGoldenTick()
    {
        // Distance 10 at speed 1: not at the target after 9 ticks, exactly
        // on it after 10. Integer axis-aligned cases must not drift.
        var sim = SpawnUnitAt(V(0, 0), 1);
        sim.Schedule(0, Command.MoveTo(0, V(10, 0)));

        for (var i = 0; i < 9; i++) sim.Step();
        Assert.NotEqual(V(10, 0), sim.GetEntity(0).Position);

        sim.Step();
        Assert.Equal(V(10, 0), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveTo_PythagoreanDiagonal_IsBitExactEveryTick()
    {
        // Speed 5 toward (30,40): every remaining leg is a 3-4-5 triangle,
        // so every intermediate position is exactly (3k, 4k). Arrival on
        // tick 10 exactly.
        var sim = SpawnUnitAt(V(0, 0), 5);
        sim.Schedule(0, Command.MoveTo(0, V(30, 40)));

        for (var k = 1; k <= 10; k++)
        {
            sim.Step();
            Assert.Equal(V(3 * k, 4 * k), sim.GetEntity(0).Position);
        }
    }

    [Fact]
    public void MoveTo_ArrivalSnapsExactly_AndFurtherTicksDoNotMove()
    {
        // Distance 10 at speed 3: 3, 6, 9, then the remaining 1 < 3 means
        // the fourth tick lands exactly on the target — never past it —
        // and the unit parks there for good.
        var sim = SpawnUnitAt(V(0, 0), 3);
        sim.Schedule(0, Command.MoveTo(0, V(10, 0)));

        for (var i = 0; i < 4; i++)
        {
            sim.Step();
            Assert.True(sim.GetEntity(0).Position.X <= Fix64.FromInt(10), "overshot the target");
        }
        Assert.Equal(V(10, 0), sim.GetEntity(0).Position);

        for (var i = 0; i < 5; i++) sim.Step();
        Assert.Equal(V(10, 0), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveTo_NonExactDirection_StillLandsExactlyOnTarget()
    {
        // Target (10,7): distance sqrt(149), nothing about the per-tick step
        // is exactly representable, so Fix64 rounding drift is in play. The
        // contract still demands an exact landing (the snap rule absorbs the
        // drift) within two ticks of the ideal ceil(12.21) = 13.
        var sim = SpawnUnitAt(V(0, 0), 1);
        sim.Schedule(0, Command.MoveTo(0, V(10, 7)));

        var arrivedAt = -1L;
        for (var i = 0; i < 16 && arrivedAt < 0; i++)
        {
            sim.Step();
            if (sim.GetEntity(0).Position == V(10, 7)) arrivedAt = sim.Tick;
        }
        Assert.InRange(arrivedAt, 13, 15);

        sim.Step();
        Assert.Equal(V(10, 7), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveTo_WhileMoving_LastOrderWins()
    {
        var sim = SpawnUnitAt(V(0, 0), 1);
        sim.Schedule(0, Command.MoveTo(0, V(10, 0)));
        sim.Schedule(3, Command.MoveTo(0, V(3, 5)));

        for (var i = 0; i < 3; i++) sim.Step();
        Assert.Equal(V(3, 0), sim.GetEntity(0).Position); // 3 ticks east; redirect not yet applied

        for (var i = 0; i < 5; i++) sim.Step();           // due north from (3,0), distance 5
        Assert.Equal(V(3, 5), sim.GetEntity(0).Position);
    }

    [Fact]
    public void SetVelocity_CancelsMoveTarget()
    {
        var sim = SpawnUnitAt(V(0, 0), 1);
        sim.Schedule(0, Command.MoveTo(0, V(10, 0)));
        sim.Schedule(2, Command.SetVelocity(0, V(0, 1)));

        for (var i = 0; i < 5; i++) sim.Step();
        // 2 ticks east under the move order, then 3 ticks north under
        // velocity; the abandoned target no longer pulls.
        Assert.Equal(V(2, 3), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveTo_CancelsVelocity()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(0, 0), Fix64.One));
        sim.Schedule(0, Command.SetVelocity(0, V(0, 1)));
        sim.Schedule(2, Command.MoveTo(0, V(5, 2)));

        for (var i = 0; i < 7; i++) sim.Step();
        // 2 ticks drifting north, then 5 ticks east to the target; the old
        // velocity stopped contributing the moment the move order landed.
        Assert.Equal(V(5, 2), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveTo_TargetAtCurrentPosition_ArrivesImmediately()
    {
        // Zero distance must not divide by zero; the unit just stays parked.
        var sim = SpawnUnitAt(V(4, 4), 2);
        sim.Schedule(0, Command.MoveTo(0, V(4, 4)));

        for (var i = 0; i < 3; i++) sim.Step();
        Assert.Equal(V(4, 4), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveTo_ZeroSpeedUnit_StaysPut()
    {
        var sim = new Simulation();
        sim.Schedule(0, Command.Spawn(V(1, 1))); // speed zero
        sim.Schedule(0, Command.MoveTo(0, V(9, 9)));

        for (var i = 0; i < 5; i++) sim.Step();
        Assert.Equal(V(1, 1), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveTo_UnknownEntity_IsIgnored()
    {
        // Consistent with SetVelocity/Despawn: commands against ids that
        // don't exist (stale orders after a death) are dropped silently.
        var sim = SpawnUnitAt(V(0, 0), 1);
        sim.Schedule(1, Command.MoveTo(99, V(5, 5)));

        for (var i = 0; i < 3; i++) sim.Step();
        Assert.Equal(V(0, 0), sim.GetEntity(0).Position);
    }

    [Fact]
    public void MoveToScript_ProducesIdenticalHashStreams()
    {
        // The M0 determinism guarantee extends to the new command: two runs
        // of the same MoveTo script hash identically on every tick.
        static List<string> Run()
        {
            var sim = new Simulation();
            sim.Schedule(0, Command.Spawn(V(0, 0), Fix64.FromInt(2)));
            sim.Schedule(0, Command.Spawn(V(20, 0), Fix64.FromInt(3)));
            sim.Schedule(0, Command.MoveTo(0, V(10, 7)));
            sim.Schedule(4, Command.MoveTo(1, V(-5, 12)));
            sim.Schedule(9, Command.MoveTo(0, V(0, 0)));

            var hashes = new List<string>();
            for (var i = 0; i < 40; i++)
            {
                sim.Step();
                hashes.Add(StateHasher.HashHex(sim));
            }
            return hashes;
        }

        Assert.Equal(Run(), Run());
    }
}
