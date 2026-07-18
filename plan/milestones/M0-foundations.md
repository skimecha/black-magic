# M0: Foundations

**Question:** Can we build a provably deterministic sim loop?
**Appetite:** 1 week of evenings

## Definition of done

- `sim/` solution exists: pure C# library plus test project, builds and tests via `dotnet test` with no Unity anywhere
- Fixed-point math type (position, velocity) with unit tests covering the operations the sim will use
- Tick loop: the sim advances in discrete ticks driven by a command queue
- Determinism harness: run the same command script twice, hash the full sim state each tick, assert identical hashes. Run it across at least two machines or runtimes before calling it proven
- Repo hygiene: CI runs the test suite on push

## Demo artifact (required)

The determinism harness output itself: two runs, tick-by-tick state hashes, identical. Rendered as a visual for Episode 2.

## Risks this kills

- "C# floating point or library behavior makes cross-machine determinism impractical" is the single biggest architectural risk in the project. It dies here for pennies or the architecture changes while changing is cheap.
