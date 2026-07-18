# 0001: Native build, not a web game

**Date:** 2026-07-18
**Status:** Accepted

## Context

A web-native game (TypeScript plus WebGL) would let the dev journal embed playable prototypes directly in episodes, which is a uniquely strong showcase format. The counterargument: the project's vision is a true spiritual successor to StarCraft 2 with 3D production values, not a browser toy.

## Options

1. Web-native (TypeScript, PixiJS or similar WebGL)
2. Native build with a full engine

## Decision

Native build. The vision wins over the showcase convenience.

## Why

The journal's job is to document the real project, not to bend the project toward what embeds nicely. Partial consolation: a deterministic sim core can later compile to WASM, so episodes can still embed interactive sim visualizations (pathfinding sandboxes, battle calculators) without the game itself being web-based.

## Journal visual

Decision tree from "web vs native" through engine choice; the fork where the easy showcase lost to the actual vision.
