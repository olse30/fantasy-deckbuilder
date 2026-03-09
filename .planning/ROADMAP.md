# Roadmap: Wildcard Forest

## Overview

**Milestone 1** delivers a playable core loop for the fantasy hero deckbuilder across 3 phases. The build order follows the game's dependency chain: data architecture and tooling first, then the world (grid + avatar), then the core card system. Phase 2 yields a watchable prototype and Phase 3 a playable core loop with timer-based card draw, hand management, and card play on the grid. Shop, full card roster, and audiovisual polish are deferred to Milestone 2.

## Phases

**Phase Numbering:**
- Integer phases (1, 2, 3): Planned milestone work
- Decimal phases (2.1, 2.2): Urgent insertions (marked with INSERTED)

Decimal phases appear between their surrounding integers in numeric order.

- [ ] **Phase 1: Foundation and Data Architecture** - Project scaffolding, card data model, event channels, object pooling, testing and documentation infrastructure
- [ ] **Phase 2: Grid, Avatar, and the World** - Procedural forest, auto-marching hero, tree felling for gold, loot pickups
- [ ] **Phase 3: Deck System and Card Play** - Timer-based card draw, hand management, overflow burn, playing and discarding cards on the grid

## Phase Details

### Phase 1: Foundation and Data Architecture
**Goal**: A working Unity project with the data architecture, tooling conventions, and testing infrastructure that every subsequent phase builds on
**Depends on**: Nothing (first phase)
**Requirements**: CARD-01, TOOL-01, TOOL-02, TOOL-03, TOOL-04
**Success Criteria** (what must be TRUE):
  1. Unity 6 project opens, compiles, and runs an empty scene with URP rendering and a top-down Cinemachine camera
  2. CardData ScriptableObjects can be created in the editor with type, cost, effect fields -- and runtime CardInstance wrappers prevent mutation of the source assets
  3. At least one ScriptableObject event channel exists and can fire/receive events in a test scene
  4. EditMode tests exist and pass, demonstrating the testing infrastructure works end-to-end
  5. SKILL.md and rules reference this game's namespace and conventions (not prior project)
**Plans:** 3 plans

Plans:
- [ ] 01-01-PLAN.md — Project structure, card data model, and event channel infrastructure
- [ ] 01-02-PLAN.md — Skill documentation migration (Axe & Aether to WildcardForest)
- [ ] 01-03-PLAN.md — EditMode tests, sample assets, and test scene with Cinemachine camera

### Phase 2: Grid, Avatar, and the World
**Goal**: A hero auto-marches through a procedurally generated forest, felling trees for gold and picking up loot -- the visible foundation of every run
**Depends on**: Phase 1
**Requirements**: LOOP-01, LOOP-02, LOOP-03, LOOP-04, ECON-01
**Success Criteria** (what must be TRUE):
  1. A procedural forest grid generates row-by-row with at least 3 visually distinct tree types that vary in HP and gold value
  2. The avatar marches forward through the grid automatically without any player movement input
  3. The avatar auto-attacks trees in range, felling them with visible feedback, and gold is awarded per tree based on type
  4. Loot items (treasure chests, power-ups) spawn in the grid and can be collected by the avatar as it passes
  5. Grid rows behind the avatar are recycled via object pooling with zero visible pop-in
**Plans:** 3 plans

Plans:
- [ ] 02-01-PLAN.md — Grid data layer: TreeData/LootData SOs, GridModel, WeightedRandom, event channels, and EditMode tests
- [ ] 02-02-PLAN.md — Hero controller state machine, combat, gold economy, and EditMode tests
- [ ] 02-03-PLAN.md — Grid view with ObjectPool, tree/loot visuals, gold counter UI, scene assembly, and human verification

### Phase 3: Deck System and Card Play
**Goal**: The player draws cards on a timer, manages a limited hand under overflow pressure, and plays or discards cards targeting the grid -- the core moment-to-moment gameplay
**Depends on**: Phase 2
**Requirements**: CARD-02, CARD-03, CARD-04, CARD-05, CARD-06, CARD-08
**Success Criteria** (what must be TRUE):
  1. A new card is automatically drawn into the player's hand every X seconds (configurable interval)
  2. The hand enforces a limit of 3-5 cards; when a card is drawn and the hand is full, the drawn card burns (overflow penalty is visible)
  3. The player can select a card from hand and play it on a valid target (tree or area) on the grid, triggering that card's effect
  4. The player can manually discard any card from hand at will
  5. Card text, icons, and type indicators are readable at a glance during real-time play without pausing
**Plans**: TBD

Plans:
- [ ] 03-01: TBD
- [ ] 03-02: TBD

## Progress

**Execution Order:**
Phases execute in numeric order: 1 -> 2 -> 3

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Foundation and Data Architecture | 0/3 | Planning complete | - |
| 2. Grid, Avatar, and the World | 0/3 | Planning complete | - |
| 3. Deck System and Card Play | 0/? | Not started | - |
