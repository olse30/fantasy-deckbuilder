# Pitfalls Research

**Domain:** Real-time fantasy deckbuilder (Unity 6 / URP, low-poly 3D)
**Researched:** 2026-03-08
**Confidence:** HIGH (combination of Unity-specific documentation, deckbuilder design literature, and community post-mortems)

## Critical Pitfalls

### Pitfall 1: ScriptableObject Runtime Mutation

**What goes wrong:**
Card definitions stored in ScriptableObjects get modified at runtime (e.g., a buff temporarily increases a card's damage value). In the Unity Editor, these mutations persist across play sessions -- your "base" card data silently corrupts. In builds, mutations persist for the lifetime of the application, meaning the second run in a session uses polluted card data. For a score-chasing arcade game with fresh runs, this is a game-breaking data integrity bug.

**Why it happens:**
ScriptableObjects are shared assets, not instanced data. Every reference to a CardData SO points to the same object in memory. Developers intuitively treat them like "templates" but then mutate fields directly during gameplay (adding status effect modifiers, adjusting damage for buffs, etc.). Unity's Editor makes this worse by saving SO mutations to disk.

**How to avoid:**
Enforce a strict separation: ScriptableObjects are immutable definitions (card name, base damage, cost, art reference). At runtime, create a `CardInstance` plain C# class that copies relevant values from the SO and holds all mutable state (current damage after buffs, remaining duration, status effects). Never write back to the SO. Enforce this with a code review rule: no SO field should have a public setter.

**Warning signs:**
- Card stats feel "wrong" after restarting a run without restarting the game
- Unit tests pass individually but fail when run in sequence
- Designer complaints that "card values keep changing in the Inspector"

**Phase to address:**
Phase 1 (Core data architecture). The card data model must be designed correctly from the start. Retrofitting immutability onto a system that mutates SOs requires touching every card interaction.

---

### Pitfall 2: Status Effect Stacking Chaos

**What goes wrong:**
Burning, poisoning, and freezing effects interact in undefined ways when multiple instances stack. Two burn effects on the same tree: do they stack damage? Refresh duration? Run independently? What happens when a poisoned tree also gets frozen (poison says "debuff," freeze says "defense disabled")? Without explicit stacking rules, behavior is unpredictable, untestable, and produces degenerate scoring (infinite DoT stacking = infinite points).

**Why it happens:**
Developers implement the first status effect cleanly, then bolt on the second and third without designing the interaction matrix. Each effect works in isolation during testing. Stacking and interaction bugs only surface during real gameplay when cards are played rapidly in real-time -- exactly the scenario that is hardest to test manually.

**How to avoid:**
Before writing any status effect code, define a stacking policy enum: `None` (new application replaces old), `Duration` (extend duration, keep potency), `Intensity` (increase potency, keep duration), `Independent` (both tick separately). Each StatusEffectDefinition SO declares its stacking policy. Build an interaction matrix (burn+freeze = what?) as a data table, not hardcoded if/else chains. Write automated tests for every cell in the matrix.

**Warning signs:**
- "It works with one card but breaks with two"
- Score variance is enormous between runs (sign of degenerate stacking)
- Status effect timers desync or effects never expire
- Bug reports that describe the same scenario producing different outcomes

**Phase to address:**
Phase 2 or 3 (Status effect system). Must be designed and tested before any card that applies status effects ships. The interaction matrix should exist as a design document before code is written.

---

### Pitfall 3: Real-Time Card Draw Timer Drift and Frame-Rate Coupling

**What goes wrong:**
The card draw timer (draw a card every X seconds) drifts based on frame rate, causing inconsistent pacing. At 60fps the draw timer feels right; at 30fps (during a large AoE with many particle effects) the timer stretches and the player starves for cards during the most exciting moments. Alternatively, using `WaitForSeconds` in a coroutine that does not account for overshoot means draws slowly drift, accumulating seconds of error over a run.

**Why it happens:**
Naive timer implementations use `Time.deltaTime` accumulation in `Update()` without handling remainder, or use coroutines with `WaitForSeconds` which are frame-aligned and can drift. Additionally, developers often pause the draw timer during certain UI states (shop open, deck view) but forget to properly resume it, creating inconsistent pacing.

**How to avoid:**
Use a clock-based approach: store `nextDrawTime = Time.time + interval`. Each frame, check `if (Time.time >= nextDrawTime)`. On draw, set `nextDrawTime += interval` (not `= Time.time + interval`, which loses the remainder). This is frame-rate independent and self-correcting. For pause handling, track `pausedTimeRemaining` on pause and restore on unpause. Write a test that simulates variable deltaTime and verifies draw count matches expected count over a fixed duration.

**Warning signs:**
- Card draw feels "sluggish" during heavy VFX moments
- Players report inconsistent hand replenishment
- Draw count per run varies despite identical run duration
- Timer tests pass in Editor (high fps) but feel off in builds

**Phase to address:**
Phase 2 (Card system / hand management). The timer is the heartbeat of the game -- every other system's pacing depends on it.

---

### Pitfall 4: Procedural Grid Without Object Pooling

**What goes wrong:**
Each row of the forest grid spawns new tree GameObjects as the avatar advances, and old rows destroy their trees. With Instantiate/Destroy per tree, garbage collection spikes cause frame hitches exactly when the avatar enters a new row -- the most visually active moment. At 60fps target on mid-range hardware, even 20-30 trees per row can cause noticeable GC stutters.

**Why it happens:**
Instantiate/Destroy is the path of least resistance. It works fine during early development with small grids. The problem compounds as tree variety increases (each variant is a different prefab), VFX are added (particle systems per tree), and the grid density increases during balancing.

**How to avoid:**
Implement object pooling from day one. Unity 6 includes `UnityEngine.Pool.ObjectPool<T>` built-in -- use it rather than rolling a custom solution. Pool trees by variant type. Pre-warm pools during a loading screen or the first few rows. Pool particle effect instances separately. Profile with the Unity Profiler early: set a GC allocation budget per frame (e.g., zero allocations during steady-state gameplay).

**Warning signs:**
- GC.Alloc spikes in the Profiler aligned with row transitions
- Frame time spikes every N seconds (matching row advancement interval)
- Increasing stutters as you add tree variants or VFX
- Memory usage grows linearly over a run instead of plateauing

**Phase to address:**
Phase 1 (Grid/forest generation). Pooling must be the foundation of the grid system, not a later optimization. Retrofitting pooling changes every spawn/despawn call site.

---

### Pitfall 5: Deck Dilution Making Runs Feel Samey

**What goes wrong:**
With an uncapped deck and a card shop available at all times, players buy every affordable card. The deck bloats with mediocre cards, the probability of drawing any specific powerful card drops to near zero, and every run converges to the same "play whatever you draw" non-strategy. The core tension of deckbuilding -- choosing which cards to add -- evaporates. Scoring becomes random rather than skill-based.

**Why it happens:**
Deckbuilder design requires that adding a card to your deck has a real cost beyond gold: it dilutes your draw probability. If gold is plentiful (trees give gold, trees are everywhere), and there is no deck size cap or card removal mechanism, the rational strategy is always "buy everything." This eliminates meaningful player choice.

**How to avoid:**
Design at least two of these three pressure valves from the start: (1) deck size cap forcing players to choose which cards to keep, (2) a card removal/replace mechanism (spend gold to trash a card), (3) escalating card costs so later cards require meaningful gold investment. The PROJECT.md notes deck size is TBD -- this must be resolved through playtesting early, not deferred to polish. Build a headless simulation that runs thousands of decks with different size caps and measures score variance. Low variance = insufficient strategy depth.

**Warning signs:**
- Playtesters report "it doesn't matter which cards I buy"
- Win rate / score distribution is very narrow (everyone scores similarly)
- Players never skip buying a card
- No "build identity" emerges (no "I went burn build" vs "I went freeze build")

**Phase to address:**
Phase 3 (Card shop / economy). But the data model must support deck manipulation (add, remove, replace) from Phase 2. Balancing is ongoing but the mechanisms must exist early.

---

### Pitfall 6: Card UI Rebuilding Every Frame

**What goes wrong:**
The hand UI (3-5 cards fanning out, hovering, animating in/out) triggers Canvas rebuilds every frame. Unity's UI system rebuilds the entire Canvas batch when any element in it changes -- so one card animating its hover state forces a rebuild that includes the score display, the timer bar, the shop button, and everything else on the same Canvas. At 60fps, this becomes the single largest CPU cost.

**Why it happens:**
Developers put all UI on one Canvas for simplicity. Card animations (hover scale, fan positioning, glow effects) update RectTransform properties every frame, which marks the Canvas dirty. Each dirty Canvas triggers a full vertex rebuild and re-batch of all elements on that Canvas.

**How to avoid:**
Separate Canvases by update frequency: (1) a static Canvas for score, timer background, shop button; (2) a dynamic Canvas for the card hand that updates when cards are drawn/played/hovered; (3) an overlay Canvas for tooltips and popups. Within the card hand Canvas, minimize property changes -- use shader parameters (material property blocks) for glow/highlight instead of RectTransform scale changes. Consider world-space card rendering for the 3D top-down view rather than screen-space overlay.

**Warning signs:**
- UI.Canvas.BuildBatch or Canvas.SendWillRenderCanvases appears high in the Profiler
- Frame rate drops when hovering over cards or when hand is full
- Adding more UI elements (deck count, buff indicators) causes unexplained slowdown

**Phase to address:**
Phase 2-3 (Hand management UI). Canvas architecture must be planned before building the hand UI. Migrating UI between Canvases later requires re-anchoring and re-testing all layouts.

---

### Pitfall 7: Scoring System Without Replay Value

**What goes wrong:**
The scoring formula is opaque or unidimensional (just "points per tree"). Players cannot tell why one run scored higher than another. There is no incentive to try different strategies because the scoring does not reward variety. The highscore becomes a function of run duration, not skill, and the arcade loop dies.

**Why it happens:**
Scoring is treated as a simple counter rather than a game design system. Points-per-tree is implemented first and never revisited. Bonus multipliers (killing sprees, AoE clears) are added as afterthoughts without being surfaced to the player in real-time. Players cannot optimize what they cannot see.

**How to avoid:**
Design the scoring system as a first-class feature with real-time feedback. Show combo counters, multiplier states, and score breakdown during play (not just end-of-run). Make scoring reward different strategies: speed bonuses for fast clears, efficiency bonuses for minimal card usage, style bonuses for status effect combos. Display a run summary with category breakdowns so players can identify what to improve. The scoring system is effectively the "progression" in an arcade game with no meta-progression -- it must carry the replay loop alone.

**Warning signs:**
- Playtesters do one run and stop
- End-of-run score feels arbitrary ("why did I get 4,200?")
- No discussion of strategy among testers (sign that strategy does not matter)
- Score distribution is narrow or linearly correlated with run time

**Phase to address:**
Phase 3-4 (Scoring and polish). But the scoring data model (event types, multiplier tracking) must be designed in Phase 2 alongside the card system so all card plays emit score-relevant events.

---

## Technical Debt Patterns

Shortcuts that seem reasonable but create long-term problems.

| Shortcut | Immediate Benefit | Long-term Cost | When Acceptable |
|----------|-------------------|----------------|-----------------|
| Hardcoded card effects in MonoBehaviours | Fast to prototype one card | Every new card requires new code; impossible to data-drive or balance | Never -- use a CardEffect strategy pattern from day one |
| Single Canvas for all UI | Simpler hierarchy | Canvas rebuild cost scales with total UI element count | First 2 weeks of prototyping only |
| String-based card/effect lookup | Easy to reference by name | Typo-driven bugs, no compile-time safety, refactoring breaks silently | Never -- use enum identifiers or SO references |
| Coroutine-based game state machine | Quick to implement state transitions | Coroutine lifecycle bugs (destroyed objects, orphaned coroutines), untestable | Prototype only -- migrate to explicit state machine |
| No event bus for card plays | Direct method calls are simpler | Score system, VFX system, audio system, and analytics all need to know about card plays; direct coupling becomes spaghetti | Never -- publish card-play events from the start |

## Integration Gotchas

Common mistakes when connecting Unity systems for this game.

| Integration | Common Mistake | Correct Approach |
|-------------|----------------|------------------|
| New Input System + Card UI | Using legacy Input.GetMouseButtonDown for card clicks | Use InputAction assets with pointer/click actions; support both mouse and gamepad from the start |
| URP + Card VFX | Using Built-in RP particle shaders that render black in URP | Verify all materials use URP-compatible shaders; test VFX in URP from first implementation |
| ScriptableObjects + Addressables | Loading card SOs synchronously causing frame hitches during shop display | Use AsyncOperationHandle for card SO loading; pre-load the card catalog during run initialization |
| Object Pool + Particle Systems | Pooled trees retain particle state from previous use (lingering burn VFX on a "fresh" tree) | Call ParticleSystem.Clear() and stop all emissions on pool return; reset all visual state explicitly |

## Performance Traps

Patterns that work at small scale but fail as grid density or card count grows.

| Trap | Symptoms | Prevention | When It Breaks |
|------|----------|------------|----------------|
| Instantiate/Destroy trees per row | GC spikes, frame hitches at row transitions | Object pooling with pre-warming | 15+ trees per row, or 3+ tree variants |
| Per-tree collider for card targeting | Physics overhead during AoE targeting (OverlapSphere on dense grid) | Use grid-coordinate math for targeting, not physics queries | 50+ trees visible simultaneously |
| Unoptimized DoT tick (per-frame per-tree check) | CPU spike when many trees are burning | Batch DoT processing: maintain a list of burning trees, process in one loop per tick interval (not per frame) | 10+ trees with active status effects |
| Full deck shuffle on every draw | Noticeable hitch with large decks | Fisher-Yates shuffle once on deck creation; draw from top; reshuffle only when deck is exhausted | 40+ cards in deck |
| Individual draw calls per tree variant | GPU-bound despite simple geometry | Use GPU instancing (enabled by default in URP for compatible shaders) and ensure tree meshes share materials | 100+ trees visible |

## UX Pitfalls

Common user experience mistakes in real-time card games.

| Pitfall | User Impact | Better Approach |
|---------|-------------|-----------------|
| Cards unreadable at hand scale | Players cannot parse card effects quickly enough for real-time play | Design cards for thumbnail readability: large icons, color-coded borders by type, minimal text; show details only on hover/hold |
| No visual feedback for card draw timer | Players surprised by new cards appearing; miss the tension of "next draw coming" | Show a visible timer bar or pulsing indicator; audio cue 1 second before draw |
| Overflow penalty without warning | Hand fills up and cards burn with no player awareness | Flash the hand UI, play warning sound at hand-limit minus 1; show incoming card preview |
| Shop interrupts gameplay flow | Opening the shop pauses the action and breaks real-time feel | In-line shop (PROJECT.md specifies "buy cards anytime without leaving action") -- implement as a side panel or overlay, not a full-screen modal |
| Status effects invisible on trees | Players cannot tell which trees are burning vs poisoned vs frozen | Distinct per-effect VFX on affected trees (fire particles, green clouds, ice crystals); color-coded health bar segments |
| Score changes not surfaced | Players get points but do not feel the reward | Floating damage/score numbers, screen shake on big combos, multiplier popup |

## "Looks Done But Isn't" Checklist

Things that appear complete but are missing critical pieces.

- [ ] **Card system:** Often missing card-removal from deck -- verify players can remove/replace cards, not just add
- [ ] **Status effects:** Often missing expiration cleanup -- verify effects properly remove themselves and restore modified stats
- [ ] **Object pooling:** Often missing reset logic -- verify pooled objects have ALL state reset (transform, material, particle systems, status effects, health)
- [ ] **Procedural grid:** Often missing edge-case rows -- verify first row and last row generate correctly (boundary conditions)
- [ ] **Hand overflow:** Often missing the "what happens to the burned card" logic -- verify burned cards go to discard (not deleted from deck permanently)
- [ ] **Timer system:** Often missing pause/resume behavior -- verify draw timer pauses during shop, respects Time.timeScale changes
- [ ] **Scoring:** Often missing end-of-run summary -- verify breakdown by category (trees, combos, status effects) is tracked and displayed
- [ ] **Card shop:** Often missing "can't afford" state -- verify cards are visually distinguishable as affordable vs unaffordable
- [ ] **Save system:** Often missing highscore persistence -- verify scores survive application restart (PlayerPrefs or file-based)

## Recovery Strategies

When pitfalls occur despite prevention, how to recover.

| Pitfall | Recovery Cost | Recovery Steps |
|---------|---------------|----------------|
| ScriptableObject mutation | MEDIUM | Create CardInstance wrapper class; find-and-replace all direct SO field writes; add runtime assertions that SO fields match original values |
| Status effect stacking bugs | HIGH | Define stacking policy enum; refactor all effects to use it; rebuild interaction matrix; rewrite and expand test suite |
| Timer drift | LOW | Replace timer implementation with clock-based approach; single-file change if timer is properly encapsulated |
| No object pooling | HIGH | Introduce pool manager; change every Instantiate to pool.Get and every Destroy to pool.Release; audit all reset logic; profile to verify |
| Deck dilution (design) | MEDIUM | Add deck cap or card removal -- mechanical change is small, but balance implications require extensive playtesting |
| Canvas rebuild perf | MEDIUM | Split into multiple Canvases; re-parent UI elements; re-test all layouts and animations; may break anchoring |
| Flat scoring | LOW | Add multiplier/combo system on top of existing point accumulation; requires event tracking but does not change core systems |

## Pitfall-to-Phase Mapping

How roadmap phases should address these pitfalls.

| Pitfall | Prevention Phase | Verification |
|---------|------------------|--------------|
| ScriptableObject mutation | Phase 1 (Data architecture) | Unit test: modify CardInstance, assert SO unchanged; code review rule: no SO public setters |
| Object pooling absence | Phase 1 (Grid/forest) | Profiler check: zero GC allocations during row transitions; pool stats logged |
| Timer drift | Phase 2 (Card draw system) | Automated test: simulate 1000 draws at variable deltaTime, verify count matches expected |
| Card UI Canvas perf | Phase 2-3 (Hand UI) | Profiler check: Canvas.BuildBatch under 0.5ms with full hand |
| Status effect stacking | Phase 2-3 (Status effects) | Interaction matrix fully tested: every combination of (effect A + effect B) has a passing test |
| Deck dilution | Phase 3 (Shop/economy) | Playtest metric: at least 30% of shop offerings are skipped by testers; score variance is meaningful |
| Scoring replay value | Phase 3-4 (Scoring) | Playtest metric: testers voluntarily do 3+ runs; post-run survey identifies different strategies attempted |

## Sources

- [ScriptableObject runtime persistence issue -- Unity Discussions](https://discussions.unity.com/t/scriptableobject-changes-during-runtime-are-permanent-is-there-a-way-to-fix-this/769446)
- [Status Effect Stacking Algorithm -- Game Developer](https://www.gamedeveloper.com/design/a-status-effect-stacking-algorithm)
- [Status Effects Framework -- Stray Pixels](https://straypixels.net/statuseffects-framework/)
- [Unity UI Optimization Tips -- Unity Official](https://unity.com/how-to/unity-ui-optimization-tips)
- [Object Pooling Best Practices -- Wayline](https://www.wayline.io/blog/optimize-unity-game-performance-with-object-pooling-best-practices-benefits-and-techniques)
- [Slay the Spire 2 card cutting process -- PC Gamer](https://www.pcgamer.com/games/card-games/its-kind-of-like-youre-a-butcher-hundreds-of-slay-the-spire-2-card-ideas-were-cut-during-development-in-an-incredibly-destructive-process/)
- [Designing for Deck-Building in Video Games -- Game Developer](https://www.gamedeveloper.com/design/designing-for-deck-building-in-video-games)
- [Automate Playtesting with Virtual Players -- Unity Blog](https://blog.unity.com/games/automate-your-playtesting-create-virtual-players-for-game-simulation)
- [How Slay the Spire Devs Use Data to Balance -- Game Developer](https://www.gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)
- [Coroutines vs Time.deltaTime Timer -- Unity Discussions](https://discussions.unity.com/t/coroutines-vs-time-deltatime-timer/466933)
- [Card Game Architecture Ideas -- David Rector](https://blog.rectorsquid.com/unity-card-game-architecture-ideas/)
- [10 Common Unity Development Mistakes 2026 -- Inventive Studio](https://www.inventivestudio.co.uk/top-10-most-common-unity-development-mistakes-to-avoid-in-2026/)

---
*Pitfalls research for: Fantasy Hero Deckbuilder (real-time card game, Unity 6 / URP)*
*Researched: 2026-03-08*
