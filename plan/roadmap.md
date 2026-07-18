# Roadmap

## How this project is run

- **Vertical-slice milestones.** Every milestone cuts sim to screen and ends in a showable artifact. No horizontal "80% done" layers.
- **Appetites, not estimates.** Each milestone gets a time appetite. Blowing the appetite triggers scope cuts, not extensions. Cuts are journaled.
- **Risk-first sequencing.** The unknowns that could kill the project die first, cheaply.
- **WIP limit on the product owner.** The bottleneck is PO attention (decisions, reviews, playtests), not implementation. The `awaiting-matt` label is capped; when full, agents work the specified backlog instead of generating more review load.
- **Acceptance tests before implementation** on all sim work. The PO approves the contract; agents verify against it headlessly.

Tracking lives in GitHub: one GitHub Milestone per milestone below, Issues as agent-sized briefs with acceptance criteria. Each closed milestone becomes a journal episode at mattbreckenridge.com.

## Phase 1: Prove the architecture

| Milestone | Question it answers | Appetite |
|---|---|---|
| M0 Foundations | Can we build a provably deterministic sim loop? | 1 week of evenings |
| M1 First Marine | Can sim state drive Unity rendering cleanly? | 2 weeks of evenings |
| M2 Space Chess Minimum | Can two units fight, and can a replay reproduce it exactly? | 2 weeks of evenings |

Details: [milestones/](milestones/)

## Phase 2: Prove the game feel (sketch, will change)

- Selection and control feel: boxes, control groups, responsive movement
- Pathfinding at scale: flow fields, dozens of units through chokes
- Economy loop: one resource, workers, production

## Phase 3 and beyond: Prove the fun

Faction identity, combat depth, counterplay matrix, playtests with humans. Not planned in detail on purpose; Phase 1 and 2 learnings will rewrite it.
