# sim

The Black Magic simulation core: a pure C# library. Deterministic lockstep, fixed-point math, ECS-style data layout. Zero Unity dependencies, runs headless via `dotnet test`.

Created in M0. See [decisions/0003](../decisions/0003-pure-csharp-lockstep-sim.md) for the architecture and [plan/milestones/M0-foundations.md](../plan/milestones/M0-foundations.md) for the first definition of done.

## Layout

- `src/BlackMagic.Sim/` — the sim library: `Fix64` (Q32.32 fixed point), `FixVec2`, the `Simulation` tick loop and command queue (including the M1 unit: `MoveSpeed` + `MoveTo`), the `SimSnapshot` read API for rendering, state hashing, the determinism harness scenario
- `tests/BlackMagic.Sim.Tests/` — acceptance contracts (written before implementation) plus the golden-hash cross-machine determinism test
- `harness/BlackMagic.Sim.Harness/` — CLI: `run` emits a per-tick hash log, `compare` diffs two logs and reports the first diverging tick

## Commands

```
dotnet test BlackMagic.Sim.slnx                                  # full suite
dotnet run --project harness/BlackMagic.Sim.Harness -- run --seed 42 --ticks 600 --out hashes.txt
dotnet run --project harness/BlackMagic.Sim.Harness -- compare a.txt b.txt
```

Needs the .NET 10 SDK (for the `.slnx` solution); projects target net8.0 and roll forward to whatever runtime is installed. If sim behavior changes legitimately, regenerate `tests/BlackMagic.Sim.Tests/golden/m0-canonical.hashes.txt` with the harness `run` command above.

## Rules

- No `float`/`double` in sim state or sim math, ever. `Fix64` only. (`ToDouble` exists for display and must not feed back in.)
- No `System.Random` — `DeterministicRandom` only.
- No Unity references. The dependency arrow points from `game/` to here, never back.
