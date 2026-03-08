# Phase Criteria — Unity-Specific Success Requirements

**Applies to:** gsd-roadmapper, gsd-planner, gsd-verifier
**When:** Creating roadmaps, planning phases, verifying phase completion

## Mandatory Compilation & Play Mode Criteria

Every phase MUST include these as success criteria. They are hard gates — no phase passes verification without them.

```
- "Unity project compiles with zero errors and zero warnings from phase code"
- "Entering Play Mode produces zero errors and zero warnings in the console"
```

The **roadmapper** must embed these in every phase's success criteria. The **verifier** must check them before marking a phase as passed.

## Mandatory Plan Acceptance Criteria

Every phase plan that creates or modifies Unity artifacts MUST include ALL of these in its acceptance criteria. The verifier MUST check each one.

### Scene Wiring Criteria

```
- "All new MonoBehaviours are present as components on GameObjects in the active scene"
- "All new ScriptableObject configs have default assets created with sensible values"
- "All [SerializeField] references on RunDirector and other composition roots are wired (not null)"
- "Verified via manage_gameobject / get_component before commit"
```

### Testing Criteria

```
- "Smoke tests verify all new config assets and composition-root references"
- "Behavioral unit tests verify all new/modified Core-assembly code paths"
- "Feature integration tests verify end-to-end behavior for each user-visible feature"
- "Regression tests written for any bug fixes"
- "All tests pass via run_tests(mode='EditMode')"
```

## Test Category Requirements

The verifier must confirm the correct test categories were written for the type of change.

### Category Matrix

| Change Type | Smoke (cat 1) | Behavioral (cat 2) | Integration (cat 3) | Regression (cat 4) |
|-------------|:---:|:---:|:---:|:---:|
| New pure-C# logic (Core assembly) | REQUIRED | REQUIRED | REQUIRED | - |
| New ScriptableObject configs | REQUIRED | - | REQUIRED | - |
| New MonoBehaviour wiring | REQUIRED | - | REQUIRED | - |
| New features (any complexity) | REQUIRED | REQUIRED | REQUIRED | - |
| Bug fixes | - | if untested | if untested | REQUIRED |
| Trivial changes (rename, cosmetic) | optional | - | - | - |

### Critical Lesson (Phase 9)

**Smoke tests are NECESSARY but NOT SUFFICIENT.** Phase 9 had 215 passing smoke tests yet boss HP multiplier, boss name, and phase events all failed at runtime because a struct array write-back happened AFTER the event fired, causing stale reads.

A feature without behavioral tests is NOT complete.

## Test Conventions (for planner task specificity)

Plans that include testing tasks must reference these patterns:

- **Framework:** NUnit 3, EditMode only
- **Location:** co-located `Tests/` subdirectory with dedicated `.asmdef`
- **Naming:** `[ClassName]Tests.cs`, methods: `[Action]_[Condition]_[ExpectedResult]()`
- **Setup:** factory methods (`Make*`, `Create*`), `[SetUp]` for shared state
- **Assertions:** `Assert.AreEqual(expected, actual, tolerance, message)` with descriptive messages
- **Spec refs:** comment `// section-X.Y` or `// Acceptance criterion #N` when applicable

## What Behavioral Tests Must Cover

Don't test that data exists. Test the ACTUAL code path:

| Good (tests behavior) | Bad (tests existence) |
|---|---|
| "after TryKill with type override, GetCellByIndex returns the new TypeId" | "GridStateModel is not null" |
| "after ApplyHpMultiplier(index, 15), cell.MaxHp == base * 15" | "HP multiplier field exists" |
| "TreeFelled handler receives data consistent with post-respawn state" | "TreeFelled event is subscribed" |

### Value-Type Trap

When using value types (structs like `CardData`), tests must verify that event handlers reading from the model see the UPDATED state, not a stale copy from before write-back.

## Verifier Anti-Pattern Scan Extensions

In addition to standard stub detection, the verifier should scan for:

| Pattern | Grep | Severity |
|---------|------|----------|
| Legacy input | `UnityEngine.Input\.` | Blocker |
| FindObjectOfType in production | `FindObjectOfType` (outside Tests/) | Blocker |
| Unqualified Math | `(?<!System\.)Math\.(Max\|Min\|Abs)` in Core namespace | Blocker |
| Missing label class | `new Label\(` without `.AddToClassList("label")` | Warning |
| Bare Debug.Log in Player namespace | `(?<!UnityEngine\.)Debug\.Log` in Player/ | Blocker |
