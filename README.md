# Black Magic

A real-time strategy game built as a spiritual successor to StarCraft 2. The world needs a new Space Chess.

Built by one product owner and an AI staff. The entire development journey is documented in public: every decision, milestone, and misstep.

- **Dev journal:** [mattbreckenridge.com](https://mattbreckenridge.com), visual episodes, one per milestone
- **Decisions:** [decisions/](decisions/), why the architecture is what it is
- **Roadmap:** [plan/roadmap.md](plan/roadmap.md), where this is going and how it is tracked

## Architecture

| Layer | Location | What it is |
|---|---|---|
| Simulation | `sim/` | Pure C# library. Deterministic lockstep, fixed-point math, ECS-style data layout. Zero Unity dependencies. Runs headless. |
| Presentation | `game/` | Unity 6 project. Consumes sim state and renders it. Never mutates the sim. |

Multiplayer model: only player commands are transmitted. Every client computes an identical simulation. Replays are command logs. This is the SC2 lineage and it is non-negotiable, which is why determinism is milestone zero.

## Status

M0 (Foundations) in flight: the deterministic sim core exists — fixed-point math, tick loop, command queue — and the determinism harness hashes the full sim state every tick. Cross-machine proof runs in CI on every push.
