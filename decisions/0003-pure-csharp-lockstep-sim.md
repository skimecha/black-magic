# 0003: Pure C# deterministic lockstep sim, decoupled from Unity

**Date:** 2026-07-18
**Status:** Accepted

## Context

The SC2 lineage's defining architecture: a deterministic lockstep simulation where only player commands are transmitted, every client computes the identical sim, and replays are command logs. This cannot be retrofitted; it is a day-one property or never.

## Decision

The simulation is a pure C# library in `sim/` with zero Unity dependencies. Deterministic lockstep, fixed-point math, ECS-style data layout. Unity (`game/`) is a consumer that renders sim state and converts input into commands. The dependency arrow points one way, enforced by project structure.

## Why

- **Multiplayer and replays** flow from determinism; 200-unit battles transmit as command streams.
- **The agentic dev loop** lives here: the sim runs headless via `dotnet test`, so the AI staff can simulate thousands of battles, assert on balance outcomes, and bisect desyncs without opening the editor. This recovers the Bevy-style code-first workflow inside a Unity project.
- **Journal artifacts** fall out for free: replays, sim traces, and balance sweeps are data, ready to visualize. The core may later compile to WASM for interactive episode embeds.

## Consequences

- Fixed-point (or strictly controlled) math everywhere in sim code; no `float` leaks
- Rendering interpolates between ticks; the sim never knows a frame rate exists
- Determinism is proven in M0 before anything is built on top of it

## Journal visual

Architecture diagram: command queue in, deterministic tick loop, state out; Unity on the far side of a one-way wall.
