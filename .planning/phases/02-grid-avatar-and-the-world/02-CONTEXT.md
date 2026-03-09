# Phase 2: Grid, Avatar, and the World - Context

**Gathered:** 2026-03-09
**Status:** Ready for planning

<domain>
## Phase Boundary

A hero auto-marches through a procedurally generated forest grid, felling trees for gold and picking up loot. This is the visible foundation of every run. Card play, hand management, shop, and scoring are separate phases.

</domain>

<decisions>
## Implementation Decisions

### Grid structure
- Discrete tile grid, 5 columns wide
- Every cell is filled — no empty cells. Each cell contains either a tree or a loot pickup
- Rows generate ahead (above) and recycle behind (below) via ObjectPool<T>
- Full screen of rows visible ahead of the hero at all times
- Subtle ground variation (grass/dirt tiles, slight color variation) — no visible grid lines
- Bottom-to-top progression: hero starts at the bottom row and advances upward

### Tree types and distribution
- 3 tree types for M1: Sapling (low HP, low gold), Oak (medium HP, medium gold), Ancient (high HP, high gold)
- HP + gold scaling only for M1 — special traits and biomes deferred to later
- Weighted random distribution: Saplings most common, Oaks less frequent, Ancient trees rare
- TreeData ScriptableObjects: one SO per tree type with HP, goldValue, spawnWeight, prefab reference — matches CardData pattern
- Tree felling feedback: HP bar above tree while attacked, tree shakes on hit, falls over with particles when felled, gold number pops up

### Hero movement
- Row-by-row step movement: hero clears all cells in a row before advancing to the next
- Zig-zag traversal pattern: left-to-right on row 1, right-to-left on row 2, alternating
- Hero walks to each cell in order, attacks the tree (or collects loot), then steps to the next
- Smooth walk animation between cells (~0.2-0.3s transition)
- Full animator state machine: Idle, Walk, Attack — using Synty Adventure Pack animations
- Attack animation plays when hitting a tree (swing), damage applied on hit frame

### Hero combat
- Nearest-first auto-attack (single target per swing)
- Constant attack speed regardless of tree type — tougher trees just take more hits
- Configurable base damage stat (starts at 1, can be buffed by cards in Phase 3)
- AoE card effects radiate from the hero's current cell position — no player targeting needed
- Player uses AoE cards to cleave multiple trees; hero auto-attack is single-target only

### Camera
- Angled top-down perspective (~45-60°) — shows depth of low-poly models
- Camera centered on the 5-column grid width, scrolls vertically only as hero advances rows
- No horizontal camera tracking during zig-zag — hero moves within the fixed frame
- Cinemachine (already set up from Phase 1)

### Loot system
- Gold chests only for M1 — health potions and buffs deferred
- ~1 chest per 2-3 rows, replaces a tree slot in any column (no positional bias)
- Auto-collect on arrival: hero walks to chest cell, chest disappears, gold added to counter
- Minimal feedback: chest disappears, gold counter updates — no particles or popup for M1
- Random gold amount within configurable range (e.g. 5-15) per chest
- LootData ScriptableObjects: gold range, spawn weight, prefab reference — matches TreeData/CardData pattern

### Economy UI
- Simple persistent gold counter in screen corner (UI Toolkit)
- Updates when trees are felled or chests collected
- Number + coin icon, minimal design

### Run structure
- Infinite run for M1 — no death, no timer, no end condition
- Hero marches and chops forever (end conditions deferred to Phase 3 or M2)

### Art assets
- POLYGON Nature Pack by Synty for trees and ground (first biome)
- POLYGON Adventure Pack by Synty for hero character model
- Chest model from Synty Adventure Pack (props)

### Claude's Discretion
- Exact cell world-space size
- Ground tile variation implementation (materials, UV offsets, etc.)
- ObjectPool sizing and recycling buffer distances
- Tree fall animation implementation details
- Animator controller setup and transition parameters
- Grid generation algorithm internals
- Event channel design for Phase 2 events (OnTreeFelled, OnLootCollected, OnGoldChanged, etc.)

</decisions>

<specifics>
## Specific Ideas

- Zig-zag traversal inspired by how you'd mow a lawn — systematic, covering every cell
- Synty low-poly packs for consistent visual style across hero, trees, and props
- TreeData/LootData SOs continue the data-driven pattern from CardData — one SO per type, editor-tunable
- "For now HP + gold scaling, but later I want to extend with special traits and different biomes"

</specifics>

<code_context>
## Existing Code Insights

### Reusable Assets
- CardData SO pattern (WildcardForest.Cards): TreeData and LootData should mirror this structure
- GameEvent / GameEvent<T> channels (WildcardForest.Events): use for OnTreeFelled, OnLootCollected, OnGoldChanged
- IntEvent channel type already exists — usable for gold change events
- VoidEvent channel type already exists — usable for simple signals

### Established Patterns
- ScriptableObject data + read-only properties pattern (SerializeField + public getter)
- Feature-based assembly definitions (WildcardForest.Grid, WildcardForest.Core)
- ObjectPool<T> convention from Phase 1 — Phase 2 implements actual pools
- No ECS/DOTS — MonoBehaviour + SO architecture

### Integration Points
- Assets/_Project/Grid/ — new feature folder for grid system
- Assets/_Project/Events/Channels/ — new event SO assets (OnTreeFelled, etc.)
- Cinemachine virtual camera in test scene — extend for grid camera follow
- UI Toolkit for gold counter HUD

</code_context>

<deferred>
## Deferred Ideas

- Special tree traits (Thornbush deals damage back, Crystal Tree drops bonus loot, Ironwood has armor) — future milestone
- Biome-themed tree tiers that change as the run progresses — future milestone
- Health potions and temporary buff pickups — future phase
- Tiered chests (wood/silver/gold) with increasing rewards — future phase
- Chest open animation + gold coin particle burst + floating text — future polish phase
- Run-ending conditions (HP, timer, boss) — Phase 3 or M2
- Decorative non-interactive props (rocks, bushes, stumps) — future biome work

</deferred>

---

*Phase: 02-grid-avatar-and-the-world*
*Context gathered: 2026-03-09*
