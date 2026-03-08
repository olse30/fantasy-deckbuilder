# Phase 1: Foundation and Data Architecture - Research

**Researched:** 2026-03-08
**Domain:** Unity 6 project scaffolding, ScriptableObject data architecture, event channels, assembly definitions, testing infrastructure
**Confidence:** HIGH

## Summary

Phase 1 establishes the entire project foundation for Wildcard Forest -- a fresh Unity 6 URP project that currently has zero game code. The work breaks into five distinct areas: (1) folder structure with feature-based assembly definitions, (2) CardData ScriptableObject with runtime CardInstance wrapper, (3) ScriptableObject-based event channel infrastructure, (4) EditMode test infrastructure, and (5) updating existing agent skills/rules from "Axe & Aether" to "WildcardForest" namespace and conventions.

The project already has Unity 6 with URP 17.3.0, Cinemachine 3.1.6, Input System 1.18.0, and Test Framework 1.6.0 installed. No additional packages are needed. The architecture uses MonoBehaviour + ScriptableObject patterns (no ECS/DOTS) with UI Toolkit for UI.

**Primary recommendation:** Establish the `Assets/_Project/` folder hierarchy with assembly definitions first, then build CardData/CardInstance and event channels in parallel, wire up EditMode tests against both, and update skill documentation last.

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions
- Enum-based CardType (Attack, Buff, Debuff, AoE) -- simple, filterable
- Data-driven effect fields on CardData itself (damage, duration, radius, targetCount, buffMultiplier) -- no per-card code, all editor-tunable
- Explicit TargetType enum (SingleTree, Area, Self, AllInRange) decoupled from CardType
- All visual/UI metadata on CardData (cardName, description, icon, cardArt, tintColor) -- one asset per card
- Lightweight CardInstance runtime wrapper: read-only reference to CardData + unique ID, no mutable state for M1
- Gold cost only -- no play cost / mana system
- Separate DeckDefinition ScriptableObject holds card lists (starter deck, future challenge decks)
- CardRarity enum (Common, Uncommon, Rare) included now for future shop/loot weighting
- ScriptableObject event channels -- drag-and-drop, zero coupling, inspector-visible
- Generic typed channels: GameEvent (void) and GameEvent<T> (typed payload) base classes
- One channel per distinct event (OnTreeFelled, OnCardPlayed, etc.) -- granular
- Both MonoBehaviour GameEventListener (inspector wiring + UnityEvent) AND code API (AddListener/RemoveListener)
- Auto-clear listeners on scene load + OnDisable unregister (belt + suspenders)
- Built-in debug toggle per channel (bool on SO, logs every Raise when enabled)
- Phase 1 creates infrastructure + 1-2 test channels only
- Feature-based folder layout under Assets/_Project/ (Cards/, Grid/, Events/, Core/, UI/)
- Per-feature assembly definitions: WildcardForest.Core, WildcardForest.Events, WildcardForest.Cards, WildcardForest.Grid
- Root namespace: WildcardForest (WildcardForest.Cards, WildcardForest.Events, etc.)
- Tests in separate Assets/_Project/Tests/EditMode/ and Tests/PlayMode/ with own .asmdef files
- Standard C# naming: PascalCase public, _camelCase private fields, camelCase locals
- SerializeField + read-only properties pattern (prevents accidental mutation from code)
- Default Unity inspector with Header/Tooltip attributes -- no custom editors for M1
- Use Unity's built-in UnityEngine.Pool.ObjectPool<T> -- no custom pool class (Phase 1 documents convention only)
- No ECS/DOTS

### Claude's Discretion
- Exact CardData field types and ranges (int vs float for damage, etc.)
- GameEvent<T> generic implementation details
- Assembly dependency graph fine-tuning
- Test scene setup and demo event channel design
- Header/Tooltip attribute text on CardData fields

### Deferred Ideas (OUT OF SCOPE)
- ECS/DOTS evaluation -- revisit if object counts grow significantly in v2
</user_constraints>

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|-----------------|
| CARD-01 | Card data model supporting attack, buff, debuff, and AoE card types | CardData SO with enums + effect fields; CardInstance runtime wrapper; DeckDefinition SO. Architecture patterns section covers full implementation. |
| TOOL-01 | Update unity-developer SKILL.md and rules for this game's namespace and conventions | Existing skill files reference "Axe & Aether" / "AxeAndAether" namespace. Need systematic rename to "WildcardForest". All 5 rule files + SKILL.md affected. |
| TOOL-02 | Integrate external skill patterns (TDD Guide, Build Error Resolver, object pooling, state machines) | Document pooling convention (UnityEngine.Pool.ObjectPool<T>), state machine pattern, TDD workflow in SKILL.md. No code implementation needed for Phase 1. |
| TOOL-03 | EditMode and PlayMode tests for every phase | Test Framework 1.6.0 already installed. Need .asmdef for Tests/EditMode with refs to game assemblies + NUnit + TestRunner. Phase-criteria.md defines test categories. |
| TOOL-04 | Living documentation maintained throughout development | SKILL.md update, code architecture reference doc, inline XML docs on public APIs. |
</phase_requirements>

## Standard Stack

### Core (Already Installed)
| Package | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| com.unity.render-pipelines.universal | 17.3.0 | URP rendering | Unity 6 standard render pipeline |
| com.unity.cinemachine | 3.1.6 | Camera system | Top-down camera with CinemachineCamera component |
| com.unity.inputsystem | 1.18.0 | Input handling | New Input System (legacy Input forbidden per PROJECT.md) |
| com.unity.test-framework | 1.6.0 | Testing | NUnit 3 EditMode/PlayMode tests |
| com.unity.ui.test-framework | 6.3.0 | UI testing | UI Toolkit test support |

### Supporting (No Additional Installs Needed)
| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| UnityEngine.Pool | Built-in | Object pooling | Phase 2+ implementation; Phase 1 documents convention only |
| NUnit 3 | Bundled with Test Framework | Test assertions | All EditMode tests |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| SO event channels | C# events / UniRx | SO channels are inspector-visible and drag-and-drop; C# events are code-only; UniRx is overkill for this scope |
| Feature-based asmdef | Single Assembly-CSharp | Asmdefs enforce dependency direction and speed up incremental compilation |
| CardInstance wrapper class | Runtime SO cloning | Plain C# class is lighter, no Unity overhead, clearer separation |

**Installation:**
```bash
# No additional packages needed -- all required packages are already in manifest.json
```

## Architecture Patterns

### Recommended Project Structure
```
Assets/_Project/
├── Cards/
│   ├── WildcardForest.Cards.asmdef
│   ├── Data/
│   │   ├── CardData.cs              # ScriptableObject definition
│   │   ├── CardType.cs              # Enum: Attack, Buff, Debuff, AoE
│   │   ├── TargetType.cs            # Enum: SingleTree, Area, Self, AllInRange
│   │   ├── CardRarity.cs            # Enum: Common, Uncommon, Rare
│   │   ├── CardInstance.cs           # Runtime wrapper (read-only ref + ID)
│   │   └── DeckDefinition.cs        # SO holding List<CardData>
│   └── Assets/                       # Created CardData .asset files
├── Events/
│   ├── WildcardForest.Events.asmdef
│   ├── GameEvent.cs                  # Void event channel SO
│   ├── GameEventT.cs                 # Generic typed event channel SO
│   ├── GameEventListener.cs          # MonoBehaviour listener (void)
│   ├── GameEventListenerT.cs         # MonoBehaviour listener (typed)
│   ├── Channels/                     # Concrete channel subclasses
│   │   ├── IntEvent.cs
│   │   └── VoidEvent.cs
│   └── Assets/                       # Created event channel .asset files
├── Core/
│   ├── WildcardForest.Core.asmdef
│   └── (empty for Phase 1 -- future pure C# logic)
├── Grid/
│   ├── WildcardForest.Grid.asmdef
│   └── (empty for Phase 1 -- Phase 2 content)
├── UI/
│   └── (empty for Phase 1 -- UI Toolkit UXML/USS in future)
├── Scenes/
│   └── TestScene.unity               # Top-down camera + event channel demo
└── Tests/
    ├── EditMode/
    │   ├── WildcardForest.Tests.EditMode.asmdef
    │   ├── CardDataTests.cs
    │   ├── CardInstanceTests.cs
    │   ├── DeckDefinitionTests.cs
    │   └── GameEventTests.cs
    └── PlayMode/
        └── WildcardForest.Tests.PlayMode.asmdef
```

### Assembly Dependency Graph
```
WildcardForest.Core          (no dependencies -- pure C#)
    ↑
WildcardForest.Events        (depends on: Core)
    ↑
WildcardForest.Cards         (depends on: Core, Events)
    ↑
WildcardForest.Grid          (depends on: Core, Events)

WildcardForest.Tests.EditMode (depends on: Core, Events, Cards, Grid + TestRunner + NUnit)
WildcardForest.Tests.PlayMode (depends on: Core, Events, Cards, Grid + TestRunner + NUnit)
```

### Pattern 1: CardData ScriptableObject
**What:** Immutable card template stored as a Unity asset
**When to use:** Defining any card type in the editor

```csharp
// Source: Unity official ScriptableObject docs + CONTEXT.md locked decisions
using UnityEngine;

namespace WildcardForest.Cards
{
    public enum CardType { Attack, Buff, Debuff, AoE }
    public enum TargetType { SingleTree, Area, Self, AllInRange }
    public enum CardRarity { Common, Uncommon, Rare }

    [CreateAssetMenu(fileName = "NewCard", menuName = "Wildcard Forest/Card Data")]
    public class CardData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Display name shown on the card")]
        [SerializeField] private string _cardName;
        [Tooltip("Card description text")]
        [SerializeField, TextArea] private string _description;

        [Header("Classification")]
        [SerializeField] private CardType _cardType;
        [SerializeField] private TargetType _targetType;
        [SerializeField] private CardRarity _rarity;

        [Header("Economy")]
        [Tooltip("Gold cost to purchase from shop")]
        [SerializeField] private int _goldCost;

        [Header("Effects")]
        [Tooltip("Damage dealt (Attack/AoE)")]
        [SerializeField] private int _damage;
        [Tooltip("Effect duration in seconds (Buff/Debuff)")]
        [SerializeField] private float _duration;
        [Tooltip("Area of effect radius (AoE/Area targeting)")]
        [SerializeField] private float _radius;
        [Tooltip("Number of targets affected")]
        [SerializeField] private int _targetCount = 1;
        [Tooltip("Multiplier applied to buffed stat")]
        [SerializeField] private float _buffMultiplier = 1f;

        [Header("Visuals")]
        [SerializeField] private Sprite _icon;
        [SerializeField] private Sprite _cardArt;
        [SerializeField] private Color _tintColor = Color.white;

        // Read-only properties -- prevent mutation from code
        public string CardName => _cardName;
        public string Description => _description;
        public CardType CardType => _cardType;
        public TargetType TargetType => _targetType;
        public CardRarity Rarity => _rarity;
        public int GoldCost => _goldCost;
        public int Damage => _damage;
        public float Duration => _duration;
        public float Radius => _radius;
        public int TargetCount => _targetCount;
        public float BuffMultiplier => _buffMultiplier;
        public Sprite Icon => _icon;
        public Sprite CardArt => _cardArt;
        public Color TintColor => _tintColor;
    }
}
```

### Pattern 2: CardInstance Runtime Wrapper
**What:** Lightweight runtime wrapper preventing SO mutation
**When to use:** Any time a card exists in a deck, hand, or is being played

```csharp
namespace WildcardForest.Cards
{
    /// <summary>
    /// Runtime wrapper around CardData. Holds a read-only reference to the
    /// source asset plus a unique instance ID. No mutable state for M1.
    /// </summary>
    public class CardInstance
    {
        private static int _nextId;

        public int InstanceId { get; }
        public CardData Data { get; }

        public CardInstance(CardData data)
        {
            Data = data;
            InstanceId = _nextId++;
        }
    }
}
```

### Pattern 3: ScriptableObject Event Channel (Void)
**What:** Decoupled event broadcast via SO assets
**When to use:** Any system-to-system communication

```csharp
// Source: Unity official "ScriptableObjects as event channels" guide
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildcardForest.Events
{
    public class GameEvent : ScriptableObject
    {
        [Tooltip("Enable to log every Raise call to the console")]
        [SerializeField] private bool _debugLog;

        private readonly List<Action> _listeners = new();

        public void Raise()
        {
            if (_debugLog)
                UnityEngine.Debug.Log($"[Event] {name} raised ({_listeners.Count} listeners)");

            for (int i = _listeners.Count - 1; i >= 0; i--)
                _listeners[i]?.Invoke();
        }

        public void AddListener(Action listener) => _listeners.Add(listener);
        public void RemoveListener(Action listener) => _listeners.Remove(listener);

        /// <summary>Called on scene load or domain reload -- prevents stale refs</summary>
        public void ClearListeners() => _listeners.Clear();
    }
}
```

### Pattern 4: ScriptableObject Event Channel (Generic Typed)
**What:** Typed payload event channels
**When to use:** Events that carry data (int, CardData, etc.)

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildcardForest.Events
{
    public class GameEvent<T> : ScriptableObject
    {
        [Tooltip("Enable to log every Raise call to the console")]
        [SerializeField] private bool _debugLog;

        private readonly List<Action<T>> _listeners = new();

        public void Raise(T value)
        {
            if (_debugLog)
                UnityEngine.Debug.Log($"[Event] {name} raised with {value} ({_listeners.Count} listeners)");

            for (int i = _listeners.Count - 1; i >= 0; i--)
                _listeners[i]?.Invoke(value);
        }

        public void AddListener(Action<T> listener) => _listeners.Add(listener);
        public void RemoveListener(Action<T> listener) => _listeners.Remove(listener);
        public void ClearListeners() => _listeners.Clear();
    }

    // Concrete types for inspector visibility (Unity cannot serialize open generics)
    [CreateAssetMenu(fileName = "NewIntEvent", menuName = "Wildcard Forest/Events/Int Event")]
    public class IntEvent : GameEvent<int> { }

    [CreateAssetMenu(fileName = "NewVoidEvent", menuName = "Wildcard Forest/Events/Void Event")]
    public class VoidEvent : GameEvent { }  // non-generic, inherits directly
}
```

### Pattern 5: GameEventListener MonoBehaviour
**What:** Inspector-wirable event subscription component
**When to use:** When a GameObject needs to respond to an event via inspector wiring

```csharp
using UnityEngine;
using UnityEngine.Events;

namespace WildcardForest.Events
{
    public class GameEventListener : MonoBehaviour
    {
        [SerializeField] private GameEvent _event;
        [SerializeField] private UnityEvent _response;

        private void OnEnable() => _event.AddListener(OnEventRaised);
        private void OnDisable() => _event.RemoveListener(OnEventRaised);

        private void OnEventRaised() => _response.Invoke();
    }
}
```

### Pattern 6: Cinemachine 3 Top-Down Camera
**What:** Top-down camera using Cinemachine 3.1.6 (CinemachineCamera, not legacy CinemachineVirtualCamera)
**When to use:** Phase 1 scene setup

```
Setup steps:
1. Main Camera must have CinemachineBrain component (auto-added with Cinemachine package)
2. Create empty GameObject "TopDownCamera" with CinemachineCamera component
3. Create empty GameObject "WorldUpOverride" -- rotate it so its local Y points in the
   desired camera-forward direction (e.g., rotate X = 90 for straight-down view)
4. On CinemachineBrain, set World Up Override to the WorldUpOverride GameObject
5. Position CinemachineCamera above the scene looking down
6. Set Follow target if tracking is needed (not required for Phase 1 empty scene)
```

**Key Cinemachine 3 change:** `CinemachineVirtualCamera` is replaced by `CinemachineCamera`. The old API does not exist in Cinemachine 3.x.

### Anti-Patterns to Avoid
- **Using `new` for ScriptableObjects:** Always use `ScriptableObject.CreateInstance<T>()` at runtime or `CreateAssetMenu` for editor assets. Using `new` bypasses Unity's serialization system.
- **Mutating CardData fields at runtime:** Never modify SO asset fields. CardInstance exists to prevent this. SO mutations persist to disk in the editor.
- **Cyclic assembly references:** If WildcardForest.Cards references WildcardForest.Events, then Events CANNOT reference Cards. Plan dependency direction carefully.
- **Using `FindObjectOfType` in production code:** Per skill rules, use composition root references instead.
- **Using legacy `UnityEngine.Input`:** Only New Input System (per PROJECT.md constraint).

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Object pooling | Custom pool class | `UnityEngine.Pool.ObjectPool<T>` | Built-in, handles grow/shrink, thread-safe options |
| Event system | Singleton event bus | ScriptableObject event channels | Inspector-visible, zero coupling, no singleton issues |
| Camera follow | Custom camera scripts | Cinemachine 3 CinemachineCamera | Handles dampening, dead zones, world-up override |
| Test framework | Custom test runners | Unity Test Framework + NUnit 3 | Integrated with editor, CI-compatible, standard assertions |
| Unique IDs | GUID generation | Auto-incrementing int on CardInstance | Simple, deterministic, sufficient for M1 scope |

**Key insight:** Unity 6 has matured solutions for all infrastructure problems in this phase. Every "build custom X" instinct should be checked against built-in Unity packages first.

## Common Pitfalls

### Pitfall 1: Open Generic SOs Not Serializable
**What goes wrong:** Creating `GameEvent<T>` and expecting Unity to serialize it as an asset field
**Why it happens:** Unity's serialization system cannot handle open generic types
**How to avoid:** Always create concrete subclasses (`IntEvent : GameEvent<int>`) with `[CreateAssetMenu]` attributes
**Warning signs:** Inspector shows "None" and won't accept asset drag-and-drop

### Pitfall 2: SO Mutation Persists in Editor
**What goes wrong:** Modifying a CardData field at runtime during Play Mode -- the change persists after exiting Play Mode
**Why it happens:** ScriptableObjects are assets, not scene objects. Changes to asset fields write to disk.
**How to avoid:** Never write to CardData fields at runtime. Use CardInstance wrapper for any mutable state.
**Warning signs:** Card stats change between play sessions unexpectedly

### Pitfall 3: Stale Event Listeners After Scene Reload
**What goes wrong:** Events fire to destroyed objects after scene transitions, causing MissingReferenceException
**Why it happens:** SO event channels survive scene loads (they're assets). MonoBehaviour listeners do not.
**How to avoid:** Unregister in OnDisable (handled by GameEventListener pattern). Call ClearListeners on scene load as belt-and-suspenders.
**Warning signs:** NullReferenceException or MissingReferenceException when events fire

### Pitfall 4: Assembly Dependency Cycles
**What goes wrong:** Compilation fails with "circular dependency" error
**Why it happens:** Feature A references Feature B and vice versa through asmdef references
**How to avoid:** Plan dependency graph upfront. Use Events assembly as the shared communication layer.
**Warning signs:** Compiler error mentioning circular assembly reference

### Pitfall 5: Missing .meta Files in Commits
**What goes wrong:** Unity regenerates different GUIDs for assets, breaking all serialized references
**Why it happens:** .meta files not staged alongside .cs files
**How to avoid:** Always `git add Script.cs Script.cs.meta` together. Pre-commit hook validates this.
**Warning signs:** Broken inspector references after pulling changes

### Pitfall 6: Cinemachine 3 API vs Cinemachine 2
**What goes wrong:** Code references `CinemachineVirtualCamera` which doesn't exist in Cinemachine 3
**Why it happens:** Most tutorials reference Cinemachine 2 API
**How to avoid:** Use `CinemachineCamera` component (not `CinemachineVirtualCamera`). Project has Cinemachine 3.1.6.
**Warning signs:** Compilation error about missing type `CinemachineVirtualCamera`

### Pitfall 7: Test Assembly Missing References
**What goes wrong:** Tests can't access game code -- compiler errors about missing types
**Why it happens:** Test .asmdef doesn't reference the game assemblies being tested
**How to avoid:** Test .asmdef must list references to all game assemblies it tests PLUS `UnityEngine.TestRunner` and `UnityEditor.TestRunner`
**Warning signs:** "The type or namespace could not be found" in test files

## Code Examples

### EditMode Test for CardData
```csharp
// Source: Unity Test Framework docs + phase-criteria.md test conventions
using NUnit.Framework;
using UnityEngine;
using WildcardForest.Cards;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class CardDataTests
    {
        private CardData _card;

        [SetUp]
        public void SetUp()
        {
            _card = ScriptableObject.CreateInstance<CardData>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_card);
        }

        [Test]
        public void CreateInstance_DefaultValues_HasExpectedDefaults()
        {
            // Verify default field values are sensible
            Assert.AreEqual(0, _card.Damage, "Default damage should be 0");
            Assert.AreEqual(1, _card.TargetCount, "Default target count should be 1");
            Assert.AreEqual(1f, _card.BuffMultiplier, 0.001f, "Default buff multiplier should be 1.0");
        }
    }
}
```

### EditMode Test for Event Channel
```csharp
using NUnit.Framework;
using UnityEngine;
using WildcardForest.Events;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class GameEventTests
    {
        private GameEvent _event;

        [SetUp]
        public void SetUp()
        {
            _event = ScriptableObject.CreateInstance<GameEvent>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_event);
        }

        [Test]
        public void Raise_WithListener_InvokesListener()
        {
            bool wasCalled = false;
            _event.AddListener(() => wasCalled = true);

            _event.Raise();

            Assert.IsTrue(wasCalled, "Listener should be invoked when event is raised");
        }

        [Test]
        public void RemoveListener_AfterRaise_DoesNotInvoke()
        {
            int callCount = 0;
            System.Action listener = () => callCount++;
            _event.AddListener(listener);
            _event.RemoveListener(listener);

            _event.Raise();

            Assert.AreEqual(0, callCount, "Removed listener should not be invoked");
        }

        [Test]
        public void ClearListeners_RemovesAll_NoInvocations()
        {
            int callCount = 0;
            _event.AddListener(() => callCount++);
            _event.AddListener(() => callCount++);
            _event.ClearListeners();

            _event.Raise();

            Assert.AreEqual(0, callCount, "No listeners should remain after ClearListeners");
        }
    }
}
```

### EditMode Test .asmdef Configuration
```json
{
    "name": "WildcardForest.Tests.EditMode",
    "rootNamespace": "WildcardForest.Tests.EditMode",
    "references": [
        "WildcardForest.Core",
        "WildcardForest.Events",
        "WildcardForest.Cards",
        "UnityEngine.TestRunner",
        "UnityEditor.TestRunner"
    ],
    "includePlatforms": [
        "Editor"
    ],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": true,
    "precompiledReferences": [
        "nunit.framework.dll"
    ],
    "autoReferenced": false,
    "defineConstraints": [
        "UNITY_INCLUDE_TESTS"
    ],
    "versionDefines": [],
    "noEngineReferences": false
}
```

## State of the Art

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| CinemachineVirtualCamera | CinemachineCamera | Cinemachine 3.0 (Unity 6) | Component name and API completely different |
| Custom object pools | UnityEngine.Pool.ObjectPool<T> | Unity 2021.1+ | Built-in, no need for custom implementations |
| uGUI (Canvas) | UI Toolkit (UXML/USS) | Unity 6 preference | Project decision: UI Toolkit for all UI |
| Legacy Input (Input.GetKey) | Input System package | Unity 2020+ | Old API forbidden per PROJECT.md |
| Singleton event buses | ScriptableObject event channels | Pattern matured ~2019 | Inspector-visible, testable, no global state |

**Deprecated/outdated:**
- `CinemachineVirtualCamera`: Replaced by `CinemachineCamera` in Cinemachine 3.x
- `UnityEngine.Input`: Replaced by Input System package. Must not appear in code.
- `FindObjectOfType` in production code: Use composition root pattern instead

## SKILL.md Migration Scope

The existing `.agents/skills/unity-developer/` files reference the prior project "Axe & Aether" with namespace `AxeAndAether`. All need updating:

| File | Changes Required |
|------|-----------------|
| `SKILL.md` | Project name, assembly names (Core, Runtime -> Core, Events, Cards, Grid), namespace, shadow warnings |
| `rules/compilation-gate.md` | Namespace shadow table (AxeAndAether -> WildcardForest), assembly names |
| `rules/cli-compilation-gate.md` | Project path ("Axe & Aether" -> "Wildcard Forest"), namespace references, executeMethod paths |
| `rules/mcp-availability-gate.md` | Project path in version detection command |
| `rules/phase-criteria.md` | Minimal changes -- mostly generic, but verify any project-specific references |
| `rules/architecture-target.md` | Verify doc paths are still valid |

**Key convention changes for WildcardForest:**
- Assembly boundaries: `WildcardForest.Core` (pure C#) vs feature assemblies (Cards, Events, Grid)
- No `RunDirector` composition root yet -- Phase 1 has no runtime MonoBehaviour wiring
- Namespace shadows: Start fresh -- no known shadows until code is written. Remove AxeAndAether shadow warnings.

## Validation Architecture

### Test Framework
| Property | Value |
|----------|-------|
| Framework | Unity Test Framework 1.6.0 (NUnit 3) |
| Config file | None -- Wave 0 creates test .asmdef files |
| Quick run command | `run_tests(mode="EditMode", test_names=["WildcardForest.Tests.EditMode"])` (MCP) or `-runTests -testPlatform EditMode` (CLI) |
| Full suite command | `run_tests(mode="EditMode")` (MCP) or full CLI batch |

### Phase Requirements to Test Map
| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|-------------|
| CARD-01 | CardData SO creation with all field types | unit | `run_tests(mode="EditMode", test_names=["CardDataTests"])` | No -- Wave 0 |
| CARD-01 | CardInstance wraps CardData read-only with unique ID | unit | `run_tests(mode="EditMode", test_names=["CardInstanceTests"])` | No -- Wave 0 |
| CARD-01 | DeckDefinition holds list of CardData refs | unit | `run_tests(mode="EditMode", test_names=["DeckDefinitionTests"])` | No -- Wave 0 |
| TOOL-03 | Event channel raise/listen/remove/clear lifecycle | unit | `run_tests(mode="EditMode", test_names=["GameEventTests"])` | No -- Wave 0 |
| TOOL-03 | Typed event channel raise with payload | unit | `run_tests(mode="EditMode", test_names=["GameEventTests"])` | No -- Wave 0 |

### Sampling Rate
- **Per task commit:** `run_tests(mode="EditMode")` (quick -- few tests in Phase 1)
- **Per wave merge:** Full EditMode suite
- **Phase gate:** Full suite green before `/gsd:verify-work`

### Wave 0 Gaps
- [ ] `Assets/_Project/Tests/EditMode/WildcardForest.Tests.EditMode.asmdef` -- test assembly definition
- [ ] `Assets/_Project/Tests/PlayMode/WildcardForest.Tests.PlayMode.asmdef` -- PlayMode assembly definition
- [ ] `Assets/_Project/Tests/EditMode/CardDataTests.cs` -- covers CARD-01 (SO creation, defaults)
- [ ] `Assets/_Project/Tests/EditMode/CardInstanceTests.cs` -- covers CARD-01 (wrapper, unique IDs)
- [ ] `Assets/_Project/Tests/EditMode/DeckDefinitionTests.cs` -- covers CARD-01 (card list management)
- [ ] `Assets/_Project/Tests/EditMode/GameEventTests.cs` -- covers TOOL-03 (event lifecycle)

## Open Questions

1. **CardData field types: int vs float for damage**
   - What we know: Damage is whole numbers in most deckbuilders. Duration and radius are naturally float.
   - What's unclear: Whether damage should be float for future percentage-based scaling
   - Recommendation: Use `int` for damage, targetCount, goldCost. Use `float` for duration, radius, buffMultiplier. This matches genre conventions and can be cast later if needed.

2. **Auto-clear listeners timing**
   - What we know: OnDisable handles per-object cleanup. Scene load needs belt-and-suspenders clear.
   - What's unclear: Whether to use `SceneManager.sceneLoaded` callback or `RuntimeInitializeOnLoadMethod`
   - Recommendation: Use `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` for domain reload safety, plus OnDisable for individual listener cleanup.

3. **DeckDefinition: List vs Array for card references**
   - What we know: Lists are more flexible for editor workflows (add/remove in inspector)
   - What's unclear: Whether ordering matters for deck definitions
   - Recommendation: Use `List<CardData>` for editor flexibility. Runtime deck shuffle happens in Phase 3.

## Sources

### Primary (HIGH confidence)
- [Unity official ScriptableObject event channels guide](https://unity.com/how-to/scriptableobjects-event-channels-game-code) - Event channel pattern, code examples
- [Cinemachine 3.1 top-down camera docs](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineTopDown.html) - World Up Override pattern
- [CinemachineCamera 3.1.6 component docs](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineCamera.html) - Current API
- [Unity 6 assembly definition manual](https://docs.unity3d.com/6000.3/Documentation/Manual/cus-asmdef.html) - Asmdef configuration
- [Unity Test Framework EditMode/PlayMode docs](https://docs.unity3d.com/6000.4/Documentation/Manual/test-framework/edit-mode-vs-play-mode-tests.html) - Test infrastructure setup
- Project manifest.json - Verified installed package versions

### Secondary (MEDIUM confidence)
- [Unity open-project-1 event system wiki](https://github.com/UnityTechnologies/open-project-1/wiki/Event-system) - Reference implementation from Unity team
- [Unity Discussions: Generic SO Events](https://discussions.unity.com/t/generic-scriptable-object-events/850160) - Serialization limitations of open generics

### Tertiary (LOW confidence)
- None -- all critical findings verified with official sources

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH - Verified from project's own manifest.json, all packages confirmed installed
- Architecture: HIGH - Patterns from official Unity guides, locked by user decisions in CONTEXT.md
- Pitfalls: HIGH - Well-documented Unity serialization behaviors and Cinemachine 3 migration issues
- Skill migration: HIGH - Direct file inspection of existing rules reveals exact changes needed

**Research date:** 2026-03-08
**Valid until:** 2026-04-08 (stable patterns, no fast-moving dependencies)
