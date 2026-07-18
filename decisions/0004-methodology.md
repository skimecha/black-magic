# 0004: Methodology for a one-PO, AI-staffed project

**Date:** 2026-07-18
**Status:** Accepted

## Context

Off-the-shelf methodologies assume the scarce resource is developer hours coordinated across a human team. Here, implementation is nearly free and there is no coordination problem. The scarce resource is PO attention: decisions, reviews, playtests.

## Decision

A hybrid assembled from four borrowed parts:

1. **Vertical-slice milestones** (game dev): every milestone cuts sim to screen and ends in a required showable artifact.
2. **Appetites, not estimates** (Shape Up): each milestone gets a time appetite; blowing it triggers scope cuts, not extensions, and the cuts are journaled.
3. **Risk-first sequencing** (tracer bullets): project-killing unknowns die first, cheaply.
4. **Kanban WIP limit on the PO, not the code:** the `awaiting-matt` label is capped at 3 open issues. When full, agents work the specified backlog instead of generating more review load.

Engineering practice held sacred: **acceptance tests before implementation** on sim work. The PO approves the contract, agents verify against it headlessly, and review shifts from reading all code to approving contracts and spot-checking behavior.

Tracking: GitHub Milestones (one per roadmap milestone, one per journal episode), Issues as agent-sized briefs with acceptance criteria stated up front.

## Why

Every part rations the actual bottleneck (PO attention) or defends against the actual failure mode (an RTS becoming a decade project). Estimates were rejected as doubly fictional: the PO is new to the language and AI implementation speed makes hour-counting meaningless.

## Journal visual

The attention pipeline: agent throughput vs the PO WIP limit, and where the queue forms.
