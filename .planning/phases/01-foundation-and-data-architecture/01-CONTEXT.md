# Phase 1: Foundation and Data Architecture - Context

**Gathered:** 2026-03-08
**Status:** Ready for planning

<domain>
## Phase Boundary

Project scaffolding, card data model, event channels, testing and documentation infrastructure. Everything subsequent phases build on. Object pooling is convention-only in Phase 1 (implementation deferred to Phase 2).

</domain>

<decisions>
## Implementation Decisions

### Card data model
- Enum-based CardType (Attack, Buff, Debuff, AoE) -- simple, filterable
- Data-driven effect fields on CardData itself (damage, duration, radius, targetCount, buffMultiplier) -- no per-card code, all editor-tunable
- Explicit TargetType enum (SingleTree, Area, Self, AllInRange) decoupled from CardType -- an Attack can target area, a Buff can target self or area
- All visual/UI metadata on CardData (cardName, description, icon, cardArt, tintColor) -- one asset per card
- Lightweight CardInstance runtime wrapper: read-only reference to CardData + unique ID, no mutable state for M1
- Gold cost only -- no play cost / mana system. Playing cards from hand is free; cost is hand slot opportunity
- Separate DeckDefinition ScriptableObject holds card lists (starter deck, future challenge decks)
- CardRarity enum (Common, Uncommon, Rare) included now for future shop/loot weighting

### Event channel design
- ScriptableObject event channels -- drag-and-drop, zero coupling, inspector-visible
- Generic typed channels: GameEvent (void) and GameEvent<T> (typed payload) base classes
- One channel per distinct event (OnTreeFelled, OnCardPlayed, etc.) -- granular, systems subscribe only to what they need
- Both MonoBehaviour GameEventListener (inspector wiring + UnityEvent) AND code API (AddListener/RemoveListener)
- Auto-clear listeners on scene load + OnDisable unregister (belt + suspenders)
- Built-in debug toggle per channel (bool on SO, logs every Raise when enabled)
- Phase 1 creates infrastructure + 1-2 test channels only; Phase 2/3 create their own event assets as needed
- No event history/replay for M1 -- debug toggle is sufficient

### Project structure
- Feature-based folder layout under Assets/_Project/ (Cards/, Grid/, Events/, Core/, UI/)
- Per-feature assembly definitions: WildcardForest.Core, WildcardForest.Events, WildcardForest.Cards, WildcardForest.Grid
- Root namespace: WildcardForest (WildcardForest.Cards, WildcardForest.Events, etc.)
- Tests in separate Assets/_Project/Tests/EditMode/ and Tests/PlayMode/ with own .asmdef files
- Standard C# naming: PascalCase public, _camelCase private fields, camelCase locals
- SerializeField + read-only properties pattern (prevents accidental mutation from code)
- Default Unity inspector with Header/Tooltip attributes -- no custom editors for M1

### Object pooling
- Use Unity's built-in UnityEngine.Pool.ObjectPool<T> -- no custom pool class
- Phase 1 documents convention only; Phase 2 implements actual pools
- Pool targets: trees/grid obstacles, card UI elements, VFX/particles (grid rows managed differently)
- No ECS/DOTS -- object counts are small, inspector-driven workflow with SOs/MonoBehaviours is the right fit

### Claude's Discretion
- Exact CardData field types and ranges (int vs float for damage, etc.)
- GameEvent<T> generic implementation details
- Assembly dependency graph fine-tuning
- Test scene setup and demo event channel design
- Header/Tooltip attribute text on CardData fields

</decisions>

<specifics>
## Specific Ideas

- CardData preview style inspired by Slay the Spire card data -- all info on one asset, readable at a glance
- Event channels should feel like wiring in the inspector -- drag an event SO asset, wire a response
- User explicitly rejected ECS/DOTS in favor of MonoBehaviour + SO architecture for M1

</specifics>

<code_context>
## Existing Code Insights

### Reusable Assets
- None -- fresh Unity 6 URP template project with no game code

### Established Patterns
- None yet -- Phase 1 establishes all patterns

### Integration Points
- Unity 6 URP project at "Wildcard Forest/" with Cinemachine, Input System packages pre-installed
- Existing InputSystem_Actions.inputactions asset (from URP template)
- UI Toolkit decided (per PROJECT.md key decisions) -- UI/ folder will use UXML/USS

</code_context>

<deferred>
## Deferred Ideas

- ECS/DOTS evaluation -- revisit if object counts grow significantly in v2 (enemies, massive particle counts)

</deferred>

---

*Phase: 01-foundation-and-data-architecture*
*Context gathered: 2026-03-08*
