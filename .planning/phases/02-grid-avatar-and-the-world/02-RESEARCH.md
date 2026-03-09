# Phase 2: Grid, Avatar, and the World - Research

**Researched:** 2026-03-09
**Domain:** Unity 6 procedural grid generation, object pooling, character movement/animation, ScriptableObject data architecture
**Confidence:** HIGH

## Summary

Phase 2 introduces the first runtime gameplay: a procedural 5-column forest grid, an auto-marching hero that zig-zags through it attacking trees and collecting loot, and a gold economy UI. The existing Phase 1 codebase provides strong foundations -- CardData SO pattern, GameEvent/GameEvent<T> channels, IntEvent/VoidEvent concrete types, and assembly definitions for Grid (WildcardForest.Grid already exists with references to Core + Events).

The primary technical challenges are: (1) infinite row-by-row grid generation with object pooling to avoid GC spikes, (2) a state-machine-driven hero that walks, attacks, and collects in sequence, and (3) wiring all systems together through SO event channels to keep coupling low. All of these are well-understood Unity patterns with no exotic dependencies required.

**Primary recommendation:** Build a pure-data GridModel (row/cell state) decoupled from MonoBehaviour views. The GridManager spawns/recycles view GameObjects via ObjectPool<T>. A HeroController state machine drives movement and combat. All inter-system communication uses existing GameEvent SO channels.

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions
- Discrete tile grid, 5 columns wide
- Every cell is filled -- no empty cells. Each cell contains either a tree or a loot pickup
- Rows generate ahead (above) and recycle behind (below) via ObjectPool<T>
- Full screen of rows visible ahead of the hero at all times
- Subtle ground variation (grass/dirt tiles, slight color variation) -- no visible grid lines
- Bottom-to-top progression: hero starts at the bottom row and advances upward
- 3 tree types for M1: Sapling (low HP, low gold), Oak (medium HP, medium gold), Ancient (high HP, high gold)
- HP + gold scaling only for M1 -- special traits and biomes deferred to later
- Weighted random distribution: Saplings most common, Oaks less frequent, Ancient trees rare
- TreeData ScriptableObjects: one SO per tree type with HP, goldValue, spawnWeight, prefab reference -- matches CardData pattern
- Tree felling feedback: HP bar above tree while attacked, tree shakes on hit, falls over with particles when felled, gold number pops up
- Row-by-row step movement: hero clears all cells in a row before advancing to the next
- Zig-zag traversal pattern: left-to-right on row 1, right-to-left on row 2, alternating
- Hero walks to each cell in order, attacks the tree (or collects loot), then steps to the next
- Smooth walk animation between cells (~0.2-0.3s transition)
- Full animator state machine: Idle, Walk, Attack -- using Synty Adventure Pack animations
- Attack animation plays when hitting a tree (swing), damage applied on hit frame
- Nearest-first auto-attack (single target per swing)
- Constant attack speed regardless of tree type -- tougher trees just take more hits
- Configurable base damage stat (starts at 1, can be buffed by cards in Phase 3)
- Angled top-down perspective (~45-60 degrees) -- shows depth of low-poly models
- Camera centered on the 5-column grid width, scrolls vertically only as hero advances rows
- No horizontal camera tracking during zig-zag -- hero moves within the fixed frame
- Cinemachine (already set up from Phase 1)
- Gold chests only for M1 -- health potions and buffs deferred
- ~1 chest per 2-3 rows, replaces a tree slot in any column (no positional bias)
- Auto-collect on arrival: hero walks to chest cell, chest disappears, gold added to counter
- Minimal feedback for chests: chest disappears, gold counter updates -- no particles or popup for M1
- Random gold amount within configurable range (e.g. 5-15) per chest
- LootData ScriptableObjects: gold range, spawn weight, prefab reference -- matches TreeData/CardData pattern
- Simple persistent gold counter in screen corner (UI Toolkit)
- Infinite run for M1 -- no death, no timer, no end condition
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

### Deferred Ideas (OUT OF SCOPE)
- Special tree traits (Thornbush deals damage back, Crystal Tree drops bonus loot, Ironwood has armor) -- future milestone
- Biome-themed tree tiers that change as the run progresses -- future milestone
- Health potions and temporary buff pickups -- future phase
- Tiered chests (wood/silver/gold) with increasing rewards -- future phase
- Chest open animation + gold coin particle burst + floating text -- future polish phase
- Run-ending conditions (HP, timer, boss) -- Phase 3 or M2
- Decorative non-interactive props (rocks, bushes, stumps) -- future biome work
</user_constraints>

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|-----------------|
| LOOP-01 | Procedural forest grid generated row-by-row with 3-4 tree types varying in HP and gold value | GridModel + GridManager with ObjectPool<T>, TreeData SOs for 3 types, weighted random spawning |
| LOOP-02 | Avatar auto-marches through the forest row by row without player movement input | HeroController state machine with Walk/Attack/Collect states, zig-zag traversal logic |
| LOOP-03 | Avatar auto-attacks trees in range, felling them for gold | Attack state with damage-on-hit-frame, TreeCell HP tracking, OnTreeFelled event + gold award |
| LOOP-04 | Loot items appear in the forest grid (treasure chests, power-ups) | LootData SO, chest spawning in grid generation (replaces tree slot), auto-collect on arrival |
| ECON-01 | Gold earned from felling trees, amount varies by tree type | GoldManager tracking total, TreeData.goldValue per type, IntEvent for OnGoldChanged, UI counter |
</phase_requirements>

## Standard Stack

### Core (already in project)
| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| Unity 6 | 6000.3.10f1 | Game engine | Project engine |
| URP | 17.3.0 | Render pipeline | Project renderer |
| Cinemachine | 3.1.6 | Camera management | Already installed, handles follow camera smoothly |
| Input System | 1.18.0 | Input handling | Project standard (no legacy Input) |
| UI Toolkit | Built-in (UIElements module) | Gold counter HUD | Project decision -- no uGUI |
| Test Framework | 1.6.0 | NUnit tests | Project standard |

### Supporting (Unity built-in, no install needed)
| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| UnityEngine.Pool.ObjectPool<T> | Built-in | Object pooling for grid rows/cells | Grid row recycling, tree/chest prefab reuse |
| UnityEngine.Animator | Built-in | Hero animation state machine | Walk, Attack, Idle states |
| UnityEngine.ParticleSystem | Built-in | Tree fell particles, gold popup | Tree felling feedback |
| DOTween | N/A -- NOT USED | Tweening | Use AnimationCurve + coroutines instead to avoid external dependency |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| ObjectPool<T> | Custom pool | ObjectPool<T> is Unity's built-in since 2021.1 -- no reason to hand-roll |
| Coroutines for movement | DOTween | DOTween adds external dependency; coroutines + AnimationCurve sufficient for simple lerps |
| Animator for hero | Simple script-driven animation | Animator is correct for 3+ states with transitions; Synty pack includes animation clips designed for Animator |

## Architecture Patterns

### Recommended Project Structure
```
Assets/_Project/
  Grid/
    Data/
      TreeData.cs              # SO: HP, goldValue, spawnWeight, prefab
      LootData.cs              # SO: goldRange, spawnWeight, prefab
      TreeType.cs              # Enum: Sapling, Oak, Ancient
      CellContent.cs           # Enum: Tree, Loot
      CellData.cs              # Struct: what a cell contains (type, data ref)
      GridConfig.cs            # SO: columnCount, cellSize, rowsAhead, rowsBehind, lootFrequency
    Model/
      GridModel.cs             # Pure data: tracks rows, cells, generation state
    View/
      GridManager.cs           # MonoBehaviour: spawns/recycles view GOs, owns ObjectPools
      CellView.cs              # MonoBehaviour: on each cell GO, displays tree/chest
      TreeView.cs              # MonoBehaviour: tree-specific visuals (HP bar, shake, fell)
      LootView.cs              # MonoBehaviour: chest-specific visuals (collect anim)
      GroundTile.cs            # MonoBehaviour: ground visual variation
    WildcardForest.Grid.asmdef # Already exists with Core + Events refs
  Hero/
    HeroController.cs          # MonoBehaviour: state machine (Idle, Walk, Attack, Collect)
    HeroConfig.cs              # SO: baseDamage, walkSpeed, attackSpeed
    HeroCombat.cs              # Component: handles damage dealing, attack timing
    WildcardForest.Hero.asmdef # New assembly, refs: Core, Events, Grid
  Economy/
    GoldManager.cs             # MonoBehaviour: tracks gold total, raises OnGoldChanged
    WildcardForest.Economy.asmdef  # New assembly, refs: Core, Events
  Events/
    Channels/
      TreeFelledEvent.cs       # Concrete GameEvent<TreeFelledData> -- carries tree type + gold
      LootCollectedEvent.cs    # Concrete GameEvent<int> for gold amount (or reuse IntEvent)
  UI/
    GoldCounterUI.cs           # MonoBehaviour: UI Toolkit gold display
    GoldCounter.uxml           # UI layout
    GoldCounter.uss            # UI styles
```

### Pattern 1: Model-View Split for Grid
**What:** Pure data GridModel holds row/cell state. GridManager (MonoBehaviour) reads model state and manages GameObjects via ObjectPool. Model has no Unity dependencies (testable in EditMode).
**When to use:** Any system where state and presentation should be decoupled.
**Example:**
```csharp
// GridModel.cs -- pure C#, lives in WildcardForest.Grid
public class GridModel
{
    private readonly int _columnCount;
    private readonly List<CellData[]> _rows = new();
    private int _nextRowIndex;

    public GridModel(int columnCount) => _columnCount = columnCount;

    public CellData[] GenerateRow(System.Func<int, CellData> cellFactory)
    {
        var row = new CellData[_columnCount];
        for (int col = 0; col < _columnCount; col++)
            row[col] = cellFactory(col);
        _rows.Add(row);
        return row;
    }

    public void RecycleOldestRow() { if (_rows.Count > 0) _rows.RemoveAt(0); }
    public int RowCount => _rows.Count;
    public CellData GetCell(int row, int col) => _rows[row][col];
}
```

### Pattern 2: Weighted Random Selection for Tree/Loot Distribution
**What:** Use cumulative weight selection from TreeData/LootData spawnWeight values. GridConfig holds loot frequency (e.g., 0.06 = ~1 chest per 2-3 rows across 5 columns).
**When to use:** Any weighted random spawn system.
**Example:**
```csharp
// WeightedRandom utility -- pure C#, can live in WildcardForest.Core
public static T Select<T>(T[] items, System.Func<T, float> weightSelector)
{
    float totalWeight = 0f;
    foreach (var item in items) totalWeight += weightSelector(item);

    float roll = UnityEngine.Random.Range(0f, totalWeight);
    float cumulative = 0f;
    foreach (var item in items)
    {
        cumulative += weightSelector(item);
        if (roll < cumulative) return item;
    }
    return items[items.Length - 1]; // fallback
}
```

### Pattern 3: Hero State Machine via Enum + Switch
**What:** Simple state machine using enum states and switch in Update. No need for a full state pattern for 3-4 states.
**When to use:** Character controllers with few, well-defined states.
**Example:**
```csharp
public enum HeroState { Idle, Walking, Attacking, Collecting }

// In HeroController.Update():
switch (_state)
{
    case HeroState.Walking:
        // Lerp toward target cell position
        // When arrived, transition to Attacking or Collecting based on cell content
        break;
    case HeroState.Attacking:
        // Wait for attack animation, apply damage on hit frame
        // When tree felled, transition to Walking (next cell)
        break;
    case HeroState.Collecting:
        // Auto-collect loot, transition to Walking (next cell)
        break;
}
```

### Pattern 4: ObjectPool<T> for Row Recycling
**What:** Unity's built-in ObjectPool<T> manages tree, chest, and ground tile GameObjects. When a row scrolls off-screen behind the hero, its cell views are released back to the pool.
**When to use:** Any spawning/despawning of repeated prefabs.
**Example:**
```csharp
using UnityEngine.Pool;

// In GridManager
private ObjectPool<GameObject> _treePool;

void Awake()
{
    _treePool = new ObjectPool<GameObject>(
        createFunc: () => Instantiate(_treePrefab),
        actionOnGet: obj => obj.SetActive(true),
        actionOnRelease: obj => obj.SetActive(false),
        actionOnDestroy: obj => Destroy(obj),
        collectionCheck: false,
        defaultCapacity: 25,  // 5 cols * ~5 visible rows
        maxSize: 50
    );
}
```

### Pattern 5: Cinemachine 3.x Follow Camera
**What:** CinemachineCamera (note: NOT CinemachineVirtualCamera, which was CM2) with CinemachineFollow component tracking the hero's Y position. Lock X to grid center.
**When to use:** Camera that follows a target smoothly.
**Key notes for Cinemachine 3.1.6:**
- Class is `CinemachineCamera` (not `CinemachineVirtualCamera`)
- Body components are now `CinemachineFollow`, `CinemachineOrbitalFollow`, etc.
- Use `CinemachineFollow` with damping on Y axis, lock X to grid center
- Follow offset configured to give the angled top-down look

### Anti-Patterns to Avoid
- **Spawning/Destroying per frame:** Never Instantiate/Destroy cell views each row -- always pool
- **Tight coupling between grid and hero:** Hero should query grid for "next cell" data, not hold direct references to cell GameObjects
- **Putting game logic in View scripts:** TreeView should only handle visuals (shake, HP bar). HP tracking and damage logic belong in the model or a separate combat component
- **Using Transform.Find or GameObject.Find:** Wire references via SerializeField or SO event channels
- **Skipping animation events:** Damage should apply on attack animation hit frame via Animation Event, not at the start of the attack state

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Object pooling | Custom pool with List<T> | UnityEngine.Pool.ObjectPool<T> | Built-in, handles create/get/release/destroy lifecycle, thread-safe option available |
| Camera following | Manual Transform.position lerp | Cinemachine 3.x CinemachineCamera + CinemachineFollow | Handles damping, dead zones, smooth transitions; already in project |
| Animation state machine | Manual clip crossfading | Animator Controller with states + transitions | Synty clips designed for Animator; handles blending, transition conditions natively |
| Weighted random selection | Nested if/else probability | Utility function with cumulative weights | Reusable, testable, handles any number of items |
| UI layout | Manual screen-space positioning | UI Toolkit UXML + USS | Project standard, handles scaling/anchoring |

**Key insight:** Phase 2 has zero exotic requirements. Every system (pooling, animation, camera, UI) has a direct Unity built-in solution. The complexity is in wiring them together correctly, not in any individual system.

## Common Pitfalls

### Pitfall 1: Object Pool Not Resetting State
**What goes wrong:** A recycled tree GameObject retains HP from its previous life, or a chest stays in "collected" visual state.
**Why it happens:** ObjectPool reuses objects but doesn't reset component state automatically.
**How to avoid:** The `actionOnGet` callback must fully reset all state: HP to max, visuals to initial, enable renderers, reset animator.
**Warning signs:** Trees dying in one hit, chests invisible after recycling.

### Pitfall 2: Grid Generation Off-By-One
**What goes wrong:** Hero walks into cells that haven't been generated yet, or rows recycle one row too early causing pop-in.
**Why it happens:** The buffer distance (rows ahead of hero) is calculated incorrectly or not updated when the hero advances.
**How to avoid:** Generate rows when hero enters a row (trigger zone or row index check), not on a timer. Keep a constant buffer of N rows ahead. Test with fast walk speed.
**Warning signs:** Empty space visible above the last generated row.

### Pitfall 3: Zig-Zag Traversal Index Errors
**What goes wrong:** Hero skips cells, visits the same cell twice, or walks off the grid edge.
**Why it happens:** Column iteration direction (left-to-right vs right-to-left) not properly alternating with row parity.
**How to avoid:** Use `row % 2 == 0 ? col : (columnCount - 1 - col)` to determine actual column index. Unit test the traversal sequence for the first 10 rows.
**Warning signs:** Hero visually teleporting or pausing at grid edges.

### Pitfall 4: Animation Event Timing
**What goes wrong:** Damage applies before or after the visible swing, breaking feedback clarity.
**Why it happens:** Animation Events are frame-dependent and can be missed if animation speed changes or frames are skipped.
**How to avoid:** Use Animation Events on the attack clip's impact frame. If the Synty clip doesn't have events, add them manually in the Animation window. As a fallback, use a coroutine with a normalized time check.
**Warning signs:** Trees losing HP before the swing visually connects.

### Pitfall 5: Cinemachine 3.x API Changes
**What goes wrong:** Code references `CinemachineVirtualCamera` or `CinemachineTransposer` which don't exist in Cinemachine 3.x.
**Why it happens:** Most Unity tutorials and Stack Overflow answers reference Cinemachine 2.x API.
**How to avoid:** Use `CinemachineCamera` (the CM3 class). Body behaviors are `CinemachineFollow`, `CinemachineOrbitalFollow`, etc. Add components via the CinemachineCamera inspector, not via `AddCinemachineComponent<T>()`.
**Warning signs:** Compile errors referencing `Cinemachine.CinemachineVirtualCamera`.

### Pitfall 6: UI Toolkit Event Binding Timing
**What goes wrong:** Gold counter doesn't update because the visual element query returns null.
**Why it happens:** UI Toolkit elements aren't ready until after `CreateGUI()` or the first layout pass.
**How to avoid:** Query elements in `OnEnable` after setting `visualTreeAsset` on the UIDocument, or use `RegisterCallback<GeometryChangedEvent>` for deferred setup.
**Warning signs:** NullReferenceException on Label.text assignment.

## Code Examples

### TreeData ScriptableObject (mirroring CardData pattern)
```csharp
// Source: Phase 1 CardData pattern
using UnityEngine;

namespace WildcardForest.Grid
{
    [CreateAssetMenu(fileName = "NewTree", menuName = "Wildcard Forest/Tree Data")]
    public class TreeData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _treeName;
        [SerializeField] private TreeType _treeType;

        [Header("Stats")]
        [SerializeField] private int _maxHp = 3;
        [SerializeField] private int _goldValue = 1;

        [Header("Spawning")]
        [Tooltip("Higher weight = more common")]
        [SerializeField] private float _spawnWeight = 1f;

        [Header("Visuals")]
        [SerializeField] private GameObject _prefab;

        public string TreeName => _treeName;
        public TreeType TreeType => _treeType;
        public int MaxHp => _maxHp;
        public int GoldValue => _goldValue;
        public float SpawnWeight => _spawnWeight;
        public GameObject Prefab => _prefab;
    }
}
```

### LootData ScriptableObject
```csharp
using UnityEngine;

namespace WildcardForest.Grid
{
    [CreateAssetMenu(fileName = "NewLoot", menuName = "Wildcard Forest/Loot Data")]
    public class LootData : ScriptableObject
    {
        [SerializeField] private string _lootName;
        [SerializeField] private int _goldMin = 5;
        [SerializeField] private int _goldMax = 15;
        [SerializeField] private float _spawnWeight = 1f;
        [SerializeField] private GameObject _prefab;

        public string LootName => _lootName;
        public int GoldMin => _goldMin;
        public int GoldMax => _goldMax;
        public float SpawnWeight => _spawnWeight;
        public GameObject Prefab => _prefab;

        public int RollGold() => Random.Range(_goldMin, _goldMax + 1);
    }
}
```

### Event Channel for Tree Felled (carrying data payload)
```csharp
// New concrete event type for tree felling
using UnityEngine;

namespace WildcardForest.Events
{
    // Data struct for tree felled event
    [System.Serializable]
    public struct TreeFelledData
    {
        public int GoldValue;
        public Vector3 Position;
    }

    [CreateAssetMenu(fileName = "NewTreeFelledEvent",
        menuName = "Wildcard Forest/Events/Tree Felled Event")]
    public class TreeFelledEvent : GameEvent<TreeFelledData> { }
}
```

### Gold Counter UI (UI Toolkit)
```csharp
using UnityEngine;
using UnityEngine.UIElements;
using WildcardForest.Events;

namespace WildcardForest.UI
{
    public class GoldCounterUI : MonoBehaviour
    {
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private IntEvent _onGoldChanged;

        private Label _goldLabel;

        void OnEnable()
        {
            var root = _uiDocument.rootVisualElement;
            _goldLabel = root.Q<Label>("gold-value");
            _onGoldChanged.AddListener(UpdateGold);
        }

        void OnDisable()
        {
            _onGoldChanged.RemoveListener(UpdateGold);
        }

        private void UpdateGold(int newTotal)
        {
            _goldLabel.text = newTotal.ToString();
        }
    }
}
```

## State of the Art

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| CinemachineVirtualCamera (CM2) | CinemachineCamera (CM3) | Cinemachine 3.0 (2023) | Different class names, component-based body/aim instead of pipeline stages |
| Custom object pools | UnityEngine.Pool.ObjectPool<T> | Unity 2021.1 | Built-in, no custom code needed |
| uGUI Canvas | UI Toolkit | Unity 2022+ stable | Project decision: USS/UXML, no Canvas components |
| Animator.SetBool/SetTrigger strings | Animator.StringToHash cached IDs | Long-standing best practice | Avoids string hashing per frame |

**Deprecated/outdated:**
- `CinemachineVirtualCamera`: Replaced by `CinemachineCamera` in CM3. Do not use.
- `CinemachineTransposer`/`CinemachineComposer`: Replaced by `CinemachineFollow`/`CinemachineRotationComposer` in CM3.
- `FindObjectOfType` in production code: Blocker per phase-criteria.md.

## Open Questions

1. **Synty Asset Integration**
   - What we know: POLYGON Nature and Adventure packs are specified for models
   - What's unclear: Exact prefab names and hierarchy within Synty packs, whether animation clips have Animation Events pre-configured
   - Recommendation: First task should locate Synty prefabs and document paths; add Animation Events manually if needed

2. **Cell World-Space Size (Claude's Discretion)**
   - What we know: Must accommodate Synty low-poly tree models comfortably in a 5-column grid visible on screen
   - Recommendation: Start at 2.0 x 2.0 world units per cell. Synty low-poly trees are typically ~1-1.5 units wide. Adjust after visual test. Store in GridConfig SO for easy tuning.

3. **ObjectPool Sizing (Claude's Discretion)**
   - What we know: 5 columns, need ~8-10 visible rows + 2-3 buffer rows
   - Recommendation: Pool default capacity of 25 per prefab type (5 cols * 5 rows), max 50. Recycle rows when hero is 3+ rows past them. Generate rows when hero is within 2 rows of the frontier.

4. **Ground Tile Variation (Claude's Discretion)**
   - Recommendation: Create 3-4 ground tile material variants (grass shades, dirt patches) using the same mesh. Assign randomly per cell during generation. Simple material swap, no shader complexity needed for M1.

## Validation Architecture

### Test Framework
| Property | Value |
|----------|-------|
| Framework | NUnit 3 via Unity Test Framework 1.6.0 |
| Config file | `Assets/_Project/Tests/EditMode/WildcardForest.Tests.EditMode.asmdef` (exists) |
| Quick run command | Unity CLI: `-runTests -testPlatform EditMode -testFilter WildcardForest.Tests.EditMode` |
| Full suite command | Unity CLI: `-runTests -testPlatform EditMode` |

### Phase Requirements to Test Map
| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|-------------|
| LOOP-01 | GridModel generates rows with correct column count and weighted tree type distribution | unit | `-testFilter GridModelTests` | No -- Wave 0 |
| LOOP-01 | TreeData SO has correct default values and immutable properties | unit | `-testFilter TreeDataTests` | No -- Wave 0 |
| LOOP-01 | WeightedRandom produces distribution matching weights over many rolls | unit | `-testFilter WeightedRandomTests` | No -- Wave 0 |
| LOOP-02 | HeroController zig-zag traversal visits all cells in correct order | unit | `-testFilter HeroTraversalTests` | No -- Wave 0 |
| LOOP-02 | HeroController state transitions (Idle->Walk->Attack->Walk) follow correct sequence | unit | `-testFilter HeroStateTests` | No -- Wave 0 |
| LOOP-03 | Tree HP reduces by baseDamage per attack, fells at 0 HP | unit | `-testFilter TreeCombatTests` | No -- Wave 0 |
| LOOP-03 | TreeFelledEvent raised with correct gold value when tree HP reaches 0 | integration | `-testFilter TreeFelledEventTests` | No -- Wave 0 |
| LOOP-04 | LootData RollGold returns value within min/max range | unit | `-testFilter LootDataTests` | No -- Wave 0 |
| LOOP-04 | Grid generation places loot at configured frequency | unit | `-testFilter GridLootSpawnTests` | No -- Wave 0 |
| ECON-01 | GoldManager accumulates gold from tree fells and loot collection | unit | `-testFilter GoldManagerTests` | No -- Wave 0 |
| ECON-01 | OnGoldChanged IntEvent fires with correct total after each gold change | integration | `-testFilter GoldEventTests` | No -- Wave 0 |

### Sampling Rate
- **Per task commit:** Unity CLI EditMode test run for changed assemblies
- **Per wave merge:** Full EditMode test suite
- **Phase gate:** Full suite green before `/gsd:verify-work`

### Wave 0 Gaps
- [ ] `Assets/_Project/Tests/EditMode/GridModelTests.cs` -- covers LOOP-01 grid generation
- [ ] `Assets/_Project/Tests/EditMode/TreeDataTests.cs` -- covers LOOP-01 tree data
- [ ] `Assets/_Project/Tests/EditMode/WeightedRandomTests.cs` -- covers LOOP-01 distribution
- [ ] `Assets/_Project/Tests/EditMode/HeroTraversalTests.cs` -- covers LOOP-02 zig-zag
- [ ] `Assets/_Project/Tests/EditMode/HeroStateTests.cs` -- covers LOOP-02 state machine
- [ ] `Assets/_Project/Tests/EditMode/TreeCombatTests.cs` -- covers LOOP-03 combat
- [ ] `Assets/_Project/Tests/EditMode/LootDataTests.cs` -- covers LOOP-04 loot
- [ ] `Assets/_Project/Tests/EditMode/GoldManagerTests.cs` -- covers ECON-01 economy
- [ ] `WildcardForest.Tests.EditMode.asmdef` needs `WildcardForest.Grid` added to references
- [ ] Will need `WildcardForest.Hero` and `WildcardForest.Economy` added to test asmdef references when those assemblies are created

## Sources

### Primary (HIGH confidence)
- Project codebase: CardData.cs, GameEvent.cs, GameEvent<T>.cs, IntEvent.cs, VoidEvent.cs -- established SO and event patterns
- Project manifest.json: Cinemachine 3.1.6, Input System 1.18.0, Test Framework 1.6.0 confirmed
- WildcardForest.Grid.asmdef: Already exists with Core + Events references
- Phase 1 test pattern: CardDataTests.cs -- NUnit 3, CreateInstance + reflection verification
- SKILL.md: Assembly boundaries, test conventions, anti-pattern scan rules

### Secondary (MEDIUM confidence)
- Unity ObjectPool<T> API: Built-in since Unity 2021.1, well-documented in Unity manual
- Cinemachine 3.x: CinemachineCamera replaces CinemachineVirtualCamera; component-based pipeline

### Tertiary (LOW confidence)
- Synty asset specifics: Exact prefab paths and animation clip names need verification when assets are in project

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH -- all libraries already installed and verified in manifest.json
- Architecture: HIGH -- patterns directly extend Phase 1 established conventions (SO data, event channels, asmdef boundaries)
- Pitfalls: HIGH -- common Unity patterns with well-known failure modes
- Synty integration: MEDIUM -- asset pack specifics need runtime verification

**Research date:** 2026-03-09
**Valid until:** 2026-04-09 (stable domain, no fast-moving dependencies)
