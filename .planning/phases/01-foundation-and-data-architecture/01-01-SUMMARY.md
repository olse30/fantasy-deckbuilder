---
phase: 01-foundation-and-data-architecture
plan: 01
subsystem: core
tags: [unity, scriptableobject, event-channels, assembly-definitions, card-data]

# Dependency graph
requires: []
provides:
  - "WildcardForest.Core, Events, Cards, Grid assembly definitions with acyclic dependency graph"
  - "CardData ScriptableObject with all card fields (identity, classification, economy, effects, visuals)"
  - "CardInstance runtime wrapper with auto-incrementing unique ID"
  - "DeckDefinition ScriptableObject holding List<CardData>"
  - "GameEvent void channel with raise/listen/remove/clear API and debug toggle"
  - "GameEvent<T> generic typed channel for payload events"
  - "GameEventListener and GameEventListener<T> MonoBehaviour components"
  - "IntEvent and VoidEvent concrete channel types"
affects: [01-02, 01-03, 02-world-and-grid, 03-cards-and-combat]

# Tech tracking
tech-stack:
  added: []
  patterns: [scriptableobject-data-model, so-event-channels, serialize-field-readonly-property, feature-based-asmdef]

key-files:
  created:
    - "Wildcard Forest/Assets/_Project/Core/WildcardForest.Core.asmdef"
    - "Wildcard Forest/Assets/_Project/Events/WildcardForest.Events.asmdef"
    - "Wildcard Forest/Assets/_Project/Cards/WildcardForest.Cards.asmdef"
    - "Wildcard Forest/Assets/_Project/Grid/WildcardForest.Grid.asmdef"
    - "Wildcard Forest/Assets/_Project/Cards/Data/CardData.cs"
    - "Wildcard Forest/Assets/_Project/Cards/Data/CardInstance.cs"
    - "Wildcard Forest/Assets/_Project/Cards/Data/DeckDefinition.cs"
    - "Wildcard Forest/Assets/_Project/Events/GameEvent.cs"
    - "Wildcard Forest/Assets/_Project/Events/GameEventT.cs"
    - "Wildcard Forest/Assets/_Project/Events/GameEventListener.cs"
    - "Wildcard Forest/Assets/_Project/Events/GameEventListenerT.cs"
    - "Wildcard Forest/Assets/_Project/Events/Channels/IntEvent.cs"
    - "Wildcard Forest/Assets/_Project/Events/Channels/VoidEvent.cs"
  modified: []

key-decisions:
  - "VoidEvent placed in Channels/ as separate file (cleaner than embedding in GameEvent.cs)"
  - "IntEventListener concrete class placed in GameEventListenerT.cs alongside generic base"

patterns-established:
  - "SerializeField + read-only property pattern for all SO data fields"
  - "ScriptableObject event channels with debug toggle and reverse-iteration Raise"
  - "GameEventListener OnEnable/OnDisable subscription lifecycle"
  - "Feature-based assembly definitions: Core (no deps) <- Events <- Cards/Grid"
  - "One enum per file in namespace WildcardForest.Cards"

requirements-completed: [CARD-01, TOOL-03]

# Metrics
duration: 3min
completed: 2026-03-08
---

# Phase 1 Plan 1: Project Structure and Data Model Summary

**Assembly definitions with acyclic dependency graph, CardData ScriptableObject system with 3 enums and runtime wrapper, and ScriptableObject event channel infrastructure with void/typed channels and MonoBehaviour listeners**

## Performance

- **Duration:** 3 min
- **Started:** 2026-03-08T22:18:22Z
- **Completed:** 2026-03-08T22:21:23Z
- **Tasks:** 2
- **Files modified:** 22

## Accomplishments
- Created feature-based project folder structure under Assets/_Project/ with 4 assembly definitions enforcing acyclic dependency graph
- Built complete card data model: 3 enums (CardType, TargetType, CardRarity), CardData SO with CreateAssetMenu, CardInstance runtime wrapper with auto-incrementing ID, DeckDefinition SO
- Implemented ScriptableObject event channel infrastructure: GameEvent (void), GameEvent<T> (generic), GameEventListener and GameEventListener<T> MonoBehaviours, IntEvent and VoidEvent concrete channels

## Task Commits

Each task was committed atomically:

1. **Task 1: Create project folder structure and assembly definitions** - `d70ed7c` (feat)
2. **Task 2: Create card data model and event channel infrastructure** - `d0b10c7` (feat)

## Files Created/Modified
- `Wildcard Forest/Assets/_Project/Core/WildcardForest.Core.asmdef` - Root assembly, no dependencies
- `Wildcard Forest/Assets/_Project/Events/WildcardForest.Events.asmdef` - Event system assembly, depends on Core
- `Wildcard Forest/Assets/_Project/Cards/WildcardForest.Cards.asmdef` - Card system assembly, depends on Core + Events
- `Wildcard Forest/Assets/_Project/Grid/WildcardForest.Grid.asmdef` - Grid system assembly, depends on Core + Events
- `Wildcard Forest/Assets/_Project/Cards/Data/CardType.cs` - Attack, Buff, Debuff, AoE enum
- `Wildcard Forest/Assets/_Project/Cards/Data/TargetType.cs` - SingleTree, Area, Self, AllInRange enum
- `Wildcard Forest/Assets/_Project/Cards/Data/CardRarity.cs` - Common, Uncommon, Rare enum
- `Wildcard Forest/Assets/_Project/Cards/Data/CardData.cs` - Card template ScriptableObject with all fields
- `Wildcard Forest/Assets/_Project/Cards/Data/CardInstance.cs` - Runtime wrapper with unique auto-incrementing ID
- `Wildcard Forest/Assets/_Project/Cards/Data/DeckDefinition.cs` - Deck SO holding List<CardData>
- `Wildcard Forest/Assets/_Project/Events/GameEvent.cs` - Void event channel SO base
- `Wildcard Forest/Assets/_Project/Events/GameEventT.cs` - Generic typed event channel SO base
- `Wildcard Forest/Assets/_Project/Events/GameEventListener.cs` - Void event MonoBehaviour listener
- `Wildcard Forest/Assets/_Project/Events/GameEventListenerT.cs` - Generic typed listener + IntEventListener
- `Wildcard Forest/Assets/_Project/Events/Channels/IntEvent.cs` - Concrete int event channel
- `Wildcard Forest/Assets/_Project/Events/Channels/VoidEvent.cs` - Concrete void event channel

## Decisions Made
- VoidEvent placed as a separate file in Channels/ directory rather than embedded in GameEvent.cs for cleaner organization
- IntEventListener concrete class co-located with GameEventListener<T> in GameEventListenerT.cs since it is a direct subclass

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
- Unity is running with the project open, so .meta files will be generated on next domain reload. These were not committed with the source files but will appear when Unity auto-imports the new assets. The next plan execution should stage any pending .meta files.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- Assembly definitions and folder structure ready for all subsequent plans
- Card data model ready for EditMode tests (Plan 01-02)
- Event channel infrastructure ready for EditMode tests (Plan 01-02)
- All C# code uses XML doc comments on public members per TOOL-04

## Self-Check: PASSED

All 16 created files verified on disk. Both task commits (d70ed7c, d0b10c7) verified in git log.

---
*Phase: 01-foundation-and-data-architecture*
*Completed: 2026-03-08*
