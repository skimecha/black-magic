# M2: Space Chess Minimum

**Question:** Can two units fight, and can a replay reproduce the fight exactly?
**Appetite:** 2 weeks of evenings

## Definition of done

- Two units with health, an attack (range, damage, cooldown), and death
- Attack-move command: unit moves toward a point and engages what it meets
- Replay: every game records its command log; feeding the log back reproduces the identical fight, verified by state hash
- A scripted battle runs headlessly via `dotnet test` and asserts on the outcome (this is the balance-testing seed)
- The fight renders in Unity with placeholder effects

## Demo artifact (required)

A battle clip driven by a replay file, plus a visualization of the sim trace (positions, health, damage events over ticks). The moment the project becomes an actual game.

## Risks this kills

- "Replays drift from live play" (the classic lockstep failure, caught while the sim is tiny)
- "Headless balance testing is theoretical" (it runs in CI from this point on)
