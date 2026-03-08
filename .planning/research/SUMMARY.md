# Project Research Summary

**Project:** Fantasy Hero Deckbuilder
**Domain:** Real-time arcade deckbuilder (Unity 6, low-poly 3D, single-player)
**Researched:** 2026-03-08
**Confidence:** HIGH

## Executive Summary

Fantasy Hero Deckbuilder is a real-time deckbuilder where a hero auto-marches through a procedural forest grid, felling trees for gold while the player manages a timer-driven card hand of attacks, buffs, and debuffs to maximize score. The game sits at the intersection of deckbuilder roguelikes (Slay the Spire) and auto-battler pacing (Ratropolis), with a unique twist: zero player movement, zero meta-progression, and an always-available card shop. Experts build this type of game in Unity using a ScriptableObject-driven data architecture with event channels for decoupling, pure C# systems for testability, and a composable card effect system via the Strategy pattern. The real-time card draw timer -- not turns -- is the central clock, and the overflow-burn mechanic is the core tension generator.

The recommended approach is a layered build: core framework and data model first (ScriptableObjects, event channels, object pooling), then the "world" layer (grid generation, avatar march), then the "game" layer (deck system, combat resolver, card UI), then economy and depth layers (shop, status effects, scoring), and finally run management and polish. This ordering respects dependency chains -- you cannot play cards without a world to play them into, and you cannot buy cards without a working gold economy. The architecture emphasizes pure C# systems behind interface boundaries so that deck logic, combat resolution, shop pricing, and scoring are all unit-testable in EditMode without spinning up GameObjects.

The top risks are: (1) ScriptableObject runtime mutation silently corrupting card data between runs -- mitigated by enforcing immutable SOs with runtime CardInstance wrappers from day one; (2) status effect stacking chaos producing degenerate scoring -- mitigated by defining a stacking policy enum and interaction matrix before writing effect code; (3) deck dilution killing strategic depth -- mitigated by designing deck-size pressure valves (cap, removal, escalating costs) during the shop/economy phase and validating through automated simulation; and (4) the scoring system failing to carry the entire replay loop in the absence of meta-progression -- mitigated by designing scoring as a first-class system with real-time combo feedback, not a simple counter.

## Key Findings

### Recommended Stack

Unity 6.3 LTS with URP is the correct engine choice -- it is the current LTS, Built-in RP is officially deprecated starting 6.5, and URP handles low-poly 3D with minimal configuration. The stack avoids ECS/DOTS (overkill for this scale), legacy APIs, and asset store card game frameworks (too opinionated for a real-time non-turn-based design).

**Core technologies:**
- **Unity 6.3 LTS + URP 17.x:** Game engine and rendering -- latest LTS, supported through Dec 2027
- **ScriptableObjects (data + events + variables):** Card definitions, status effects, balance config, and decoupled event channels -- Unity's official recommendation for data-driven architecture
- **uGUI + DOTween:** Card hand UI with animated draws, fan layout, drag-to-play -- uGUI chosen over UI Toolkit for animation maturity; DOTween for zero-alloc tweening
- **UniTask 2.5.x:** Timer-based card draws, async game flow, cancellation -- superior to Unity Awaitable for production use (WhenAll, PlayerLoopTiming)
- **Cinemachine 3:** Top-down camera with smooth follow and screen shake
- **VFX Graph + Shader Graph:** GPU particle effects for abilities and flat-shaded low-poly look
- **Addressables:** Async asset loading for card pool and VFX -- start from day one, retrofitting is painful
- **UnityEngine.Pool:** Built-in object pooling for grid tiles, VFX instances, card UI elements
- **Unity Test Framework + NSubstitute:** EditMode unit tests for pure C# systems, PlayMode for integration

### Expected Features

**Must have (table stakes):**
- Procedural forest grid with 3-4 tree types
- Auto-marching avatar with tree felling and gold drops
- Timer-based card draw with hand limit and overflow burn
- 15-20 distinct cards across attack/buff/debuff/AoE
- Always-available seamless card shop with gold economy
- 3 status effects (burn, poison, freeze) with at least 1 interaction
- Base scoring + combo multiplier system
- Local highscore board with run stats and end-of-run breakdown
- Visual and audio feedback on all card plays and tree felling
- Pause functionality
- Tutorial/onboarding (build last)

**Should have (differentiators):**
- On-rails auto-march as sole constraint (card play IS player agency) -- this is the game's identity
- Timer-based draw with overflow burn -- the central tension mechanic, unique in genre
- Always-available seamless shop -- no screen transition, reinforces arcade flow
- Pure arcade with zero meta-progression -- polarizing but distinctive bet
- Combo/spree scoring -- rewards aggressive play, creates flow state
- Status effect interactions (burn+freeze=steam explosion) -- emergent strategy depth
- Attribute leveling (STR/SPD/DEX) during runs -- secondary progression arc

**Defer (v2+):**
- Online leaderboards, ghost replays (need server infrastructure)
- Cosmetic unlocks (need retention data first)
- Additional biomes beyond forest (each needs unique art/effects)
- Modding support, Steam Workshop (need community first)

### Architecture Approach

The architecture is a three-layer design: a ScriptableObject data layer (card definitions, status effects, balance config), a systems layer of pure C# classes (DeckSystem, CombatResolver, ShopSystem, ScoreSystem, StatusEffectSystem) that communicate through event channels, and a presentation layer of MonoBehaviour UI controllers that subscribe to system events. The RunController FSM orchestrates the game lifecycle (PreRun, Running, Paused, RunOver). Pure C# systems are wrapped by thin MonoBehaviour bridges to connect Unity lifecycle with testable logic.

**Major components:**
1. **RunController** -- Top-level FSM managing run lifecycle and system orchestration
2. **DeckSystem** -- Deck, hand, discard pile, timer-based draws, overflow burn (pure C#)
3. **GridSystem** -- Scrolling window of procedural forest rows with object pooling
4. **AvatarSystem** -- On-rails movement, auto-attack, attribute stats
5. **CombatResolver** -- Composable card effect resolution via Strategy pattern (pure C#)
6. **StatusEffectSystem** -- Effect lifecycle, tick processing, stacking rules, interactions
7. **ShopSystem** -- Card pool, pricing, purchase validation, deck insertion (pure C#)
8. **ScoreSystem** -- Points, combos, sprees, multipliers, highscore persistence (pure C#)

### Critical Pitfalls

1. **ScriptableObject runtime mutation** -- Never write to SO fields at runtime. Create CardInstance wrappers that copy values. Enforce no public setters on SO fields. Address in Phase 1.
2. **Status effect stacking chaos** -- Define stacking policy enum (None/Duration/Intensity/Independent) and build interaction matrix as data table before writing code. Test every combination. Address in Phase 3.
3. **Timer drift and frame-rate coupling** -- Use clock-based approach (nextDrawTime += interval, not = Time.time + interval). Handle pause/resume explicitly. Address in Phase 2.
4. **No object pooling on grid** -- Use UnityEngine.Pool from day one. Pre-warm pools. Zero GC allocations during steady-state gameplay. Address in Phase 1.
5. **Deck dilution killing strategy** -- Design pressure valves (cap, removal, escalating costs) during shop phase. Validate with automated simulation measuring score variance. Address in Phase 3.
6. **Canvas rebuild overhead** -- Separate UI into static, dynamic, and overlay Canvases. Use shader parameters for card highlights instead of RectTransform changes. Address in Phase 2-3.
7. **Flat scoring failing to sustain replay** -- Design scoring as first-class system with real-time combo feedback, category breakdowns, and visible multipliers. The scoring system IS the progression in a no-meta-progression game. Address in Phase 3.

## Implications for Roadmap

Based on combined research, the architecture's dependency chains, and pitfall prevention timing, I recommend 5 phases:

### Phase 1: Core Framework and Data Layer
**Rationale:** Every system depends on the event channel infrastructure, object pooling, and data definitions. The ScriptableObject immutability pattern must be established before any card data is created. Object pooling must be the foundation of the grid, not a retrofit.
**Delivers:** ScriptableObject event channels, object pool infrastructure, CardData/StatusEffectDefinition/BalanceConfig SO definitions, CardInstance runtime wrapper pattern, project structure, base scene setup (URP, camera, lighting).
**Addresses:** Core data architecture, project scaffolding
**Avoids:** ScriptableObject mutation pitfall, pooling absence pitfall

### Phase 2: Grid, Avatar, and the World
**Rationale:** You need a world before you can play cards into it. The grid system with its scrolling window and pooling validates the on-rails concept -- the game's core identity. Avatar auto-march and auto-attack establish the baseline game loop (march, hit trees, earn gold) that all card systems layer onto.
**Delivers:** Procedural row-by-row grid generation, tree types (3-4 variants), avatar auto-march and auto-attack, gold drops, basic 3D scene with Cinemachine top-down camera, placeholder low-poly art.
**Addresses:** Procedural map generation, auto-march, tree felling, basic enemy/obstacle variety
**Avoids:** Grid regeneration anti-pattern, pooling pitfall (verified here)

### Phase 3: Deck System, Combat, and Card UI
**Rationale:** The deck system and combat resolver are the core gameplay. Timer-based card draw is the game's heartbeat -- every other system's pacing depends on it. Card UI with hand management, drag-to-play, and animated draws establishes the player experience. This phase produces the first playable loop: march through forest, draw cards, play cards on trees.
**Delivers:** DeckSystem (draw, hand, discard, shuffle, timer draws, overflow burn), CombatResolver with composable card effects, 10-15 starter cards, Card UI (hand layout, draw animation, drag-to-play), HUD (score, gold, timer, hand count), pause functionality.
**Addresses:** Card draw system, hand management, card variety, visual feedback on play, pause
**Avoids:** Timer drift pitfall, Canvas rebuild pitfall, inheritance-based card anti-pattern

### Phase 4: Shop, Status Effects, and Scoring
**Rationale:** These systems layer depth onto the working core loop. The shop requires a functioning gold economy (established in Phase 2) and deck system (Phase 3). Status effects require both the card system to trigger them and entities to receive them. Scoring must be designed as a first-class system with combos and multipliers, not bolted on as a counter.
**Delivers:** ShopSystem with always-available UI, 5-10 additional purchasable cards (20-25 total), status effects (burn/poison/freeze) with stacking policies and at least 1 interaction, combo/spree scoring with real-time feedback, local highscore persistence with run stats, run end screen with score breakdown.
**Addresses:** Card shop, status effects, scoring, highscore tracking, run end screen, deck dilution balancing
**Avoids:** Status effect stacking chaos, deck dilution pitfall, flat scoring pitfall

### Phase 5: Run Management, Polish, and Onboarding
**Rationale:** Run lifecycle management wraps all systems. Attribute leveling adds a secondary progression arc. VFX/SFX polish touches every system and should come last so systems are stable. Tutorial requires all core systems to be complete.
**Delivers:** RunController FSM (full lifecycle: menu, run start, running, pause, run over, restart), attribute leveling (STR/SPD/DEX), VFX integration (VFX Graph for abilities, Shader Graph for card effects), SFX and music, difficulty scaling/balance tuning, tutorial/onboarding, final card count (25-30).
**Addresses:** Attribute leveling, tutorial, visual/audio polish, difficulty balance
**Avoids:** Coroutine-based state machine anti-pattern

### Phase Ordering Rationale

- **Dependency chain:** Framework -> World -> Game -> Economy/Depth -> Polish. Each phase builds on the previous; no phase requires forward references.
- **Architecture grouping:** Pure C# systems (DeckSystem, CombatResolver, ShopSystem, ScoreSystem) are built in Phases 3-4 where they can be unit tested immediately. MonoBehaviour integration (Grid, Avatar, Card UI) is in Phases 2-3.
- **Pitfall prevention:** The two most expensive pitfalls to recover from (SO mutation: HIGH recovery cost, pooling absence: HIGH recovery cost) are addressed in Phase 1. Timer drift (LOW recovery cost) is addressed in Phase 3 where it belongs.
- **Playable milestones:** Phase 2 produces a watchable prototype (hero marches, hits trees). Phase 3 produces a playable core loop. Phase 4 produces a complete game loop. Phase 5 produces a shippable game.
- **Risk front-loading:** The on-rails concept (Phase 2) and timer-based card draw (Phase 3) are the two biggest design bets. They are validated in the first half of development.

### Research Flags

Phases likely needing deeper research during planning:
- **Phase 3 (Deck + Combat):** The timer-based draw with overflow burn is unusual in deckbuilders. Tuning the draw interval is THE critical balance knob. Needs prototyping and playtesting research.
- **Phase 4 (Status Effects):** Status effect interactions (burn+freeze, poison+burn) require an interaction matrix designed upfront. Sparse documentation on real-time status effect systems specifically -- most references are turn-based.
- **Phase 4 (Scoring):** Scoring must single-handedly carry the replay loop without meta-progression. Needs research into arcade scoring psychology and combo system design.

Phases with standard patterns (skip research-phase):
- **Phase 1 (Core Framework):** ScriptableObject event channels and object pooling are extremely well-documented Unity patterns with official sample projects.
- **Phase 2 (Grid + Avatar):** Row-based procedural generation with pooling is a standard Unity pattern. Cinemachine top-down camera has official documentation.
- **Phase 5 (Polish):** VFX Graph, Shader Graph, and DOTween are mature tools with extensive tutorials. Tutorial/onboarding patterns are well-established.

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | HIGH | All technologies are official Unity packages or well-maintained community standards (DOTween, UniTask). Version compatibility verified against Unity 6.3 LTS. |
| Features | MEDIUM-HIGH | Table stakes validated against genre competitors (Slay the Spire, Ratropolis). Differentiators are design bets that need playtesting. The "no meta-progression" bet is the highest-risk design decision. |
| Architecture | HIGH | ScriptableObject + event channel pattern is Unity's officially recommended architecture with published e-books and sample projects. Pure C# systems with interface boundaries is an established testability pattern. |
| Pitfalls | HIGH | All pitfalls sourced from Unity documentation, community post-mortems, and deckbuilder design literature. ScriptableObject mutation and object pooling pitfalls are well-documented recurring issues. |

**Overall confidence:** HIGH

### Gaps to Address

- **Deck size cap vs unlimited:** PROJECT.md marks this as TBD. Research strongly recommends building pressure valves (cap, removal, escalating costs) and validating through simulation. Must be resolved during Phase 4 planning with playtest data.
- **Draw timer interval tuning:** No reference data for real-time deckbuilder draw intervals. Ratropolis uses cooldown-based cards (different mechanic). This value must be discovered through prototyping in Phase 3. Build it as a ScriptableObject config for rapid iteration.
- **Scoring formula design:** The specific combo multiplier values, spree thresholds, and category weights are undetermined. Scoring must carry the entire replay motivation. Needs dedicated design iteration in Phase 4.
- **Card balance:** 20-30 cards need individual balance tuning. Automated simulation (headless runs with different deck compositions) should be built in Phase 4 to accelerate balance iteration.
- **Shop UX in real-time:** Always-available shop without pausing is a UX challenge with no strong precedent. Sidebar vs overlay vs card-wheel needs prototyping in Phase 4.

## Sources

### Primary (HIGH confidence)
- Unity 6 Releases and Support documentation -- version, LTS dates, render pipeline strategy
- Unity ScriptableObject Architecture e-book (Unity 6 edition) -- data architecture patterns
- PaddleGameSO sample project -- SO event channel reference implementation
- Unity UI Optimization Tips -- Canvas rebuild costs, separation strategies
- Unity Object Pooling tutorial -- UnityEngine.Pool API
- Unity Test Framework documentation -- EditMode/PlayMode testing
- Addressables best practices -- asset management strategy
- Cinemachine 3 Top-Down documentation -- camera setup
- DOTween official site -- version compatibility
- UniTask GitHub -- async patterns, Awaitable comparison

### Secondary (MEDIUM confidence)
- Slay the Spire design analysis -- deckbuilder mechanics, deck dilution as natural balancing
- Ratropolis gameplay analysis -- real-time deckbuilder pacing reference
- Status Effect Stacking Algorithm (Game Developer) -- potency/duration model
- David Rector card game architecture blog -- centralized patterns, cards as data
- Stray Pixels status effect framework -- SO-based definitions
- Arcade scoring design principles (itch.io) -- replay motivation through scoring
- UI Toolkit vs UGUI 2025 comparison -- UI system selection rationale

### Tertiary (LOW confidence)
- Draw timer interval values -- no authoritative source, must be discovered through prototyping
- Real-time shop UX patterns -- sparse documentation, hybrid of mobile auto-battler and deckbuilder UI conventions
- No-meta-progression retention -- counter-trend design choice, limited data on pure arcade deckbuilders

---
*Research completed: 2026-03-08*
*Ready for roadmap: yes*
