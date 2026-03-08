# Wildcard Forest

## What This Is

A fantasy deckbuilder where a hero automatically marches through a procedurally generated forest grid, chopping trees for gold while the player builds a card deck of special abilities — attacks, buffs, debuffs, and AoE spells — and plays them in real-time to maximize score. Pure arcade: each run is self-contained, no meta-progression, highscore is king. Built in Unity 6 with low-poly 3D art and a top-down camera, targeting public release.

## Core Value

The moment-to-moment tension of managing a real-time hand of cards — deciding what to play, what to discard, and when to buy — while the hero marches relentlessly forward through the forest.

## Requirements

### Validated

<!-- Shipped and confirmed valuable. -->

(None yet — ship to validate)

### Active

<!-- Current scope. Building toward these. -->

- [ ] Procedurally generated forest grid with trees and loot
- [ ] Avatar auto-marches through the forest row by row (on rails)
- [ ] Avatar auto-attacks trees, earning gold per tree felled
- [ ] Card shop available at any time during the run (spend gold to buy cards into deck)
- [ ] Timer-based card draw: new card added to hand every X seconds
- [ ] Hand limit of 3-5 cards with overflow penalty (cards burn if hand is full)
- [ ] Card types: special attacks (single target, combo, AoE), buffs, debuffs
- [ ] Status effects: burning (DoT + spread), poisoning (DoT + debuff), freezing (defense disabled + hit chance up)
- [ ] Points scored for felling trees, bonus for killing sprees and AoE clears
- [ ] Highscore tracking across runs
- [ ] Attribute system: Strength, Speed, Dexterity — avatar levels up during a run
- [ ] Low-poly 3D visuals with top-down camera
- [ ] VFX and sound polish for card abilities and tree felling
- [ ] UI for hand management, shop, score, and deck view
- [ ] Deck size balancing (unlimited vs capped — TBD through playtesting)

### Out of Scope

<!-- Explicit boundaries. Includes reasoning to prevent re-adding. -->

- Meta-progression / permanent unlocks — pure arcade, each run starts fresh
- Multiplayer — single-player focus for v1
- Mobile — desktop/PC first
- Story mode / narrative — score-chasing is the goal
- Player-controlled movement — avatar is on rails by design

## Context

- **Engine:** Unity 6 (URP), C#
- **Art style:** Low-poly 3D, top-down camera
- **Existing skills:** unity-developer skill (compilation gates, assembly boundaries, testing matrix) and unity-mcp-orchestrator skill carry over from prior project — references need updating from "Axe & Aether" to this game's namespace
- **External skills to integrate:** yimengfan/claude-code-for-unity3d (TDD Guide, Build Error Resolver, Refactor Cleaner, continuous learning hooks) and Game Developer skill by jeffallan (object pooling, state machines, 60fps targeting)
- **Inspiration:** Deckbuilder roguelikes (Slay the Spire card mechanics) meets idle/auto-battler pacing

## Constraints

- **Tech stack**: Unity 6 + URP, C#, New Input System, UI Toolkit — no legacy APIs, no uGUI
- **Testing**: EditMode AND PlayMode tests required for every phase — not just smoke tests
- **Documentation**: Living docs built up during development so the game is understandable by reading docs alone
- **Performance**: Target 60fps on mid-range hardware
- **Skills/Rules**: Update existing unity-developer SKILL.md and rules to reference this game (not "Axe & Aether"); integrate external skill patterns

## Key Decisions

<!-- Decisions that constrain future work. Add throughout project lifecycle. -->

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| On-rails avatar (no player movement) | Player agency comes entirely from card play — simpler to build, unique feel | — Pending |
| Procedural forest (roguelike runs) | Replayability via randomness, no level design needed | — Pending |
| Pure arcade (no persistence between runs) | Lower complexity, focus on per-run deckbuilding depth | — Pending |
| Overflow penalty for full hand | Creates real tension — pressure to play cards, not hoard | — Pending |
| Buy cards anytime (no shop screen) | Seamless flow — player never leaves the action | — Pending |
| Low-poly 3D + top-down camera | Achievable art style for small team, clear grid visibility | — Pending |
| Deck size TBD | Will determine through playtesting — unlimited dilutes, capped forces choices | — Pending |
| UI Toolkit for all UI | User decision — overrides research recommendation of uGUI. UI Test Framework added for testing | — Pending |

---
*Last updated: 2026-03-08 after project setup (Unity project created, UI Toolkit decision)*
