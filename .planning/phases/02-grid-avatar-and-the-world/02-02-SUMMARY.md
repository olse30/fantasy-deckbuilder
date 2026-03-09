---
phase: 02-grid-avatar-and-the-world
plan: 02
subsystem: hero
tags: [state-machine, combat, gold-economy, scriptableobject, editmode-tests, monobehaviour]

# Dependency graph
requires:
  - phase: 02-grid-avatar-and-the-world
    plan: 01
    provides: "TreeData/LootData SOs, CellData struct, GridModel, TreeFelledEvent channel"
  - phase: 01-foundation-and-data-architecture
    provides: "GameEvent<T> channels, IntEvent, test infrastructure"
provides:
  - "HeroController state machine (Idle/Walking/Attacking/Collecting)"
  - "HeroCombat damage dealing with TreeFelledEvent firing"
  - "HeroConfig ScriptableObject for hero tuning"
  - "GoldManager with event-driven economy (OnGoldChanged)"
  - "29 EditMode tests for traversal, state, combat, and gold"
affects: [02-03-scene-assembly, 03-card-play]

# Tech tracking
tech-stack:
  added: []
  patterns: [state-machine-monobehaviour, event-driven-economy, serialized-field-injection]

key-files:
  created:
    - "Wildcard Forest/Assets/_Project/Hero/WildcardForest.Hero.asmdef"
    - "Wildcard Forest/Assets/_Project/Hero/HeroState.cs"
    - "Wildcard Forest/Assets/_Project/Hero/HeroConfig.cs"
    - "Wildcard Forest/Assets/_Project/Hero/HeroController.cs"
    - "Wildcard Forest/Assets/_Project/Hero/HeroCombat.cs"
    - "Wildcard Forest/Assets/_Project/Economy/WildcardForest.Economy.asmdef"
    - "Wildcard Forest/Assets/_Project/Economy/GoldManager.cs"
    - "Wildcard Forest/Assets/_Project/Tests/EditMode/HeroTraversalTests.cs"
    - "Wildcard Forest/Assets/_Project/Tests/EditMode/HeroStateTests.cs"
    - "Wildcard Forest/Assets/_Project/Tests/EditMode/TreeCombatTests.cs"
    - "Wildcard Forest/Assets/_Project/Tests/EditMode/GoldManagerTests.cs"
  modified:
    - "Wildcard Forest/Assets/_Project/Tests/EditMode/WildcardForest.Tests.EditMode.asmdef"

key-decisions:
  - "HeroCombat exposes SetConfig/SetTreeFelledEvent for test injection without reflection"
  - "GoldManager uses SetOnGoldChangedEvent/SetTreeFelledEvent for test injection"
  - "HeroController uses callback delegate for grid data lookup (SetGridCallback) to avoid tight coupling"

patterns-established:
  - "Test injection pattern: public Set* methods for SerializeField dependencies in tests"
  - "State machine pattern: enum-based switch in Update() with SetState helper for change events"
  - "Event-driven economy: GoldManager listens to TreeFelledEvent, raises OnGoldChanged IntEvent"

requirements-completed: [LOOP-02, LOOP-03, ECON-01]

# Metrics
duration: 10min
completed: 2026-03-09
---

# Phase 2 Plan 02: Hero and Economy Summary

**Hero state machine with walk/attack/collect loop, HeroCombat tree-felling with TreeFelledEvent, GoldManager event-driven economy, and 29 EditMode tests**

## Performance

- **Duration:** 10 min
- **Started:** 2026-03-09T12:12:38Z
- **Completed:** 2026-03-09T12:22:12Z
- **Tasks:** 2
- **Files modified:** 23

## Accomplishments
- Created Hero assembly with state machine (HeroController), combat system (HeroCombat), config SO (HeroConfig), and state enum (HeroState)
- Created Economy assembly with GoldManager that listens to TreeFelledEvent and raises OnGoldChanged
- Created 4 test files with 29 test methods covering traversal, state, combat, and gold accumulation
- All 93 EditMode tests pass (29 new + 64 existing from Phase 1 and Plan 01)

## Task Commits

Each task was committed atomically:

1. **Task 1: Create Hero assembly, HeroState enum, HeroConfig SO, HeroController state machine, and HeroCombat component** - `cc51c64` (feat)
2. **Task 2: Create GoldManager, update test asmdef, and write EditMode tests** - `d72a149` (feat)

## Files Created/Modified
- `Hero/WildcardForest.Hero.asmdef` - Assembly definition with Core, Events, Grid references
- `Hero/HeroState.cs` - Idle, Walking, Attacking, Collecting enum
- `Hero/HeroConfig.cs` - ScriptableObject with baseDamage, walkSpeed, attackInterval
- `Hero/HeroController.cs` - State machine with zig-zag traversal and auto-march loop
- `Hero/HeroCombat.cs` - Damage dealing, tree HP tracking, TreeFelledEvent firing
- `Economy/WildcardForest.Economy.asmdef` - Assembly definition with Core, Events references
- `Economy/GoldManager.cs` - Gold tracking, TreeFelledEvent listener, OnGoldChanged event
- `Tests/EditMode/HeroTraversalTests.cs` - 7 tests for zig-zag traversal order
- `Tests/EditMode/HeroStateTests.cs` - 5 tests for enum completeness
- `Tests/EditMode/TreeCombatTests.cs` - 10 tests for damage, felling, event firing
- `Tests/EditMode/GoldManagerTests.cs` - 7 tests for gold accumulation and events
- `Tests/EditMode/WildcardForest.Tests.EditMode.asmdef` - Added Hero and Economy references

## Decisions Made
- HeroCombat and GoldManager expose public Set* methods for SerializeField injection in tests, avoiding reflection-based setup
- HeroController uses a Func delegate callback (SetGridCallback) for grid data access rather than direct GridModel reference, enabling loose coupling
- HeroController uses Vector3.MoveTowards instead of Lerp for consistent walk speed regardless of distance

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
- Unity Editor was initially running (blocking batch mode), but closed during execution allowing CLI batch compilation and test runs to succeed

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- Hero and Economy assemblies complete, ready for Plan 03 scene assembly and wiring
- HeroController.StartMarching() ready to be called by scene orchestrator
- HeroCombat fires TreeFelledEvent that GoldManager listens to -- wiring via SO asset references in Plan 03
- All 93 EditMode tests passing provides regression safety for scene assembly work

## Self-Check: PASSED

- All 11 source/test files verified on disk
- Both task commits (cc51c64, d72a149) verified in git log
- Zero compilation errors confirmed via Unity batch mode
- All 93 EditMode tests pass (0 failures)

---
*Phase: 02-grid-avatar-and-the-world*
*Completed: 2026-03-09*
