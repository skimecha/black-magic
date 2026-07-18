# 0002: Unity over Bevy (and over custom C++)

**Date:** 2026-07-18
**Status:** Accepted

## Context

Engine choice for a native RTS with 3D production values, built by a PO with no prior experience in C#, Rust, or C++, with an AI staff doing most implementation.

## Options

1. **Rust + Bevy:** most AI-native workflow (all code, no editor, headless-first), strongest "modern architecture" story. But young ecosystem, thin UI tooling, and Rust punishes beginners; the PO must be able to read the code he is approving.
2. **Unity 6 + C#:** proven RTS pedigree, mature 3D pipeline (import, animation, terrain, VFX), asset store leverage for a solo team, and C# is the most readable serious language on the list. Cost: editor-centric workflows are the weakest part of the agentic loop.
3. **Custom C++ engine:** maximal control, years of plumbing before any game design happens. Rejected as scope suicide.

## Decision

Unity 6, C# everywhere.

## Why

The two deciding inputs: no prior language experience (C# readability beats Rust rigor for a reviewing PO) and 3D production values (Unity's asset pipeline beats hand-rolling one in Bevy). The Bevy advantage, a frictionless headless dev loop, is recovered architecturally instead: see [0003](0003-pure-csharp-lockstep-sim.md).

## Journal visual

Tradeoff matrix: AI-workflow fit vs 3D pipeline maturity vs language learnability, per option.
