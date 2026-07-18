# M1: First Marine

**Question:** Can sim state drive Unity rendering cleanly?
**Appetite:** 2 weeks of evenings

## Definition of done

- One unit exists in the sim: position, movement speed, a move-to command
- Unity 6 project in `game/` references the sim library and renders the unit as a placeholder model on a ground plane
- Click-to-move: Unity captures input, converts it to a sim command, the sim moves the unit, Unity interpolates the rendering between ticks
- The sim never references Unity types; the boundary is enforced by the project structure
- Camera: fixed RTS-style angle, basic pan

## Demo artifact (required)

First clip: a unit on a plane, moving where the mouse clicks. Ugly is fine. Moving is mandatory.

## Risks this kills

- "The sim/presentation split is elegant on paper but painful in practice" (state snapshots, interpolation, input round-trip)
- First contact with the Unity editor workflow and the human/AI division of labor it forces
