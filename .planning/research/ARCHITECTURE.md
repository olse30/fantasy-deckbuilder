# Architecture Research

**Domain:** Real-time deckbuilder / auto-battler (Unity 6, C#)
**Researched:** 2026-03-08
**Confidence:** HIGH

## Standard Architecture

### System Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                      PRESENTATION LAYER                             │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │ Card UI  │  │ HUD/Score│  │ Shop UI  │  │  VFX     │            │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘            │
│       │              │             │              │                  │
├───────┴──────────────┴─────────────┴──────────────┴──────────────────┤
│                      GAME STATE LAYER                                │
│  ┌──────────────────────────────────────────────────────────────┐    │
│  │                    RunController (FSM)                        │    │
│  │   PreRun → Running → Paused → RunOver                        │    │
│  └───────┬──────────┬───────────┬───────────┬───────────────────┘    │
│          │          │           │           │                        │
├──────────┴──────────┴───────────┴───────────┴────────────────────────┤
│                      SYSTEMS LAYER                                   │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │  Deck    │  │  Grid    │  │  Combat  │  │  Score   │            │
│  │  System  │  │  System  │  │  System  │  │  System  │            │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘            │
│       │              │             │              │                  │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │  Shop    │  │  Avatar  │  │  Status  │  │ Leveling │            │
│  │  System  │  │  System  │  │  Effect  │  │  System  │            │
│  │          │  │          │  │  System  │  │          │            │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘            │
│       │              │             │              │                  │
├───────┴──────────────┴─────────────┴──────────────┴──────────────────┤
│                      DATA LAYER (ScriptableObjects)                  │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │ CardData │  │ GridConf │  │StatusDef │  │BalanceDB │            │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘            │
└─────────────────────────────────────────────────────────────────────┘
```

### Component Responsibilities

| Component | Responsibility | Typical Implementation |
|-----------|----------------|------------------------|
| **RunController** | Top-level game state FSM (PreRun, Running, Paused, RunOver). Orchestrates system startup/teardown per run. | Singleton MonoBehaviour with state enum. All systems register with it. |
| **DeckSystem** | Owns deck, hand, and discard pile. Handles timer-based draws, hand limit, overflow burn, card play resolution. | Pure C# class (no MonoBehaviour) for testability. Raises events on draw/play/burn. |
| **GridSystem** | Procedural forest generation, row-by-row content placement, tile data. Generates rows ahead of avatar. | MonoBehaviour that manages a scrolling window of GridRow objects. Uses pooling. |
| **AvatarSystem** | On-rails movement, auto-attack targeting, attribute stats (STR/SPD/DEX), leveling. | MonoBehaviour on the avatar GameObject. Reads grid position from GridSystem. |
| **CombatSystem** | Resolves card effects against targets, calculates damage with attributes, triggers status effects. | Pure C# resolver. Takes card + target + avatar stats, returns outcome. |
| **StatusEffectSystem** | Manages active status effects on entities (burn/poison/freeze), ticks durations, handles interactions. | StatusEffectManager component on each entity. StatusEffectDefinition as ScriptableObject. |
| **ShopSystem** | Available card pool, pricing, purchase validation (gold check), adding cards to deck. | Pure C# class. References CardDatabase ScriptableObject for available cards. |
| **ScoreSystem** | Tracks points, combo multipliers, spree bonuses, run totals, persists highscores. | Pure C# class + PlayerPrefs or JSON for highscore persistence. |
| **Card UI** | Visual card rendering, hand layout, drag/play interaction, card animations. | MonoBehaviour on card prefab instances. Reads from CardData SO. |
| **HUD** | Score display, timer, hand count, gold, attribute panel. | Canvas UI that subscribes to system events. |
| **Shop UI** | Card purchase interface overlaid during gameplay (no screen transition). | Canvas panel that reads ShopSystem state. |
| **VFX Controller** | Particle effects, screen shake, status effect visuals. | Object pool of effect prefabs triggered by combat/status events. |

## Recommended Project Structure

```
Assets/
├── _Project/
│   ├── Scripts/
│   │   ├── Core/                # Framework: events, object pooling, FSM base
│   │   │   ├── Events/          # ScriptableObject event channels
│   │   │   ├── Pooling/         # Generic object pool
│   │   │   └── StateMachine/    # Generic FSM implementation
│   │   ├── Data/                # ScriptableObject definitions
│   │   │   ├── Cards/           # CardData, CardEffect definitions
│   │   │   ├── StatusEffects/   # StatusEffectDefinition
│   │   │   ├── Grid/            # GridConfiguration, TileType
│   │   │   └── Balance/         # Tuning parameters (draw timer, hand limit, costs)
│   │   ├── Systems/             # Game logic (minimal Unity dependency)
│   │   │   ├── Deck/            # DeckSystem, HandManager
│   │   │   ├── Grid/            # GridGenerator, GridSystem
│   │   │   ├── Combat/          # CombatResolver, DamageCalculator
│   │   │   ├── StatusEffects/   # StatusEffectManager, effect tick logic
│   │   │   ├── Shop/            # ShopSystem, CardPool
│   │   │   ├── Avatar/          # AvatarController, AttributeSystem
│   │   │   ├── Score/           # ScoreTracker, ComboManager
│   │   │   └── Run/             # RunController (FSM), RunConfig
│   │   └── UI/                  # MonoBehaviour UI controllers
│   │       ├── Cards/           # CardView, HandLayout, CardAnimator
│   │       ├── HUD/             # ScoreDisplay, TimerDisplay, GoldDisplay
│   │       └── Shop/            # ShopPanel, CardSlot
│   ├── Prefabs/
│   │   ├── Cards/               # Card prefab with CardView component
│   │   ├── Grid/                # Tree, loot, tile prefabs
│   │   ├── Avatar/              # Hero prefab
│   │   ├── VFX/                 # Effect prefabs (burn, poison, freeze, hit)
│   │   └── UI/                  # UI element prefabs
│   ├── ScriptableObjects/       # Asset instances (the actual SO files)
│   │   ├── Cards/               # Individual CardData assets
│   │   ├── Events/              # Event channel assets
│   │   ├── StatusEffects/       # Effect definition assets
│   │   └── Config/              # Balance tuning assets
│   ├── Scenes/
│   │   ├── Boot.unity           # Initialization, loads into Game
│   │   └── Game.unity           # Single gameplay scene
│   ├── Art/
│   │   ├── Models/              # Low-poly 3D models
│   │   ├── Materials/           # URP materials
│   │   ├── Textures/            # Texture atlases
│   │   └── Animations/          # Avatar, tree, card animations
│   └── Audio/
│       ├── SFX/
│       └── Music/
├── Tests/
│   ├── EditMode/                # Unit tests for pure C# systems
│   │   ├── DeckSystemTests.cs
│   │   ├── CombatResolverTests.cs
│   │   ├── StatusEffectTests.cs
│   │   ├── ScoreSystemTests.cs
│   │   └── ShopSystemTests.cs
│   └── PlayMode/                # Integration tests requiring Unity runtime
│       ├── GridGenerationTests.cs
│       ├── AvatarMovementTests.cs
│       └── CardPlayIntegrationTests.cs
└── Plugins/                     # Third-party packages
```

### Structure Rationale

- **_Project/ prefix:** Keeps project assets sorted above Unity's default folders in the Project window.
- **Scripts/Data/ vs ScriptableObjects/:** Scripts/Data holds the C# class definitions (the code). ScriptableObjects/ holds the actual asset instances created in the editor. This separation keeps code browsable while asset instances are editable by designers.
- **Scripts/Systems/ as pure C#:** Systems that do not need MonoBehaviour (Deck, Combat, Shop, Score) are plain C# classes. This makes them unit-testable in EditMode without spinning up GameObjects. They receive dependencies via constructor injection or method parameters.
- **Scripts/Core/:** Shared infrastructure (event system, pooling, FSM base class) that multiple systems depend on. Built first, changes rarely.
- **Tests/ at root level:** Standard Unity Test Framework convention. EditMode tests cover pure logic; PlayMode tests cover Unity-integrated behavior.

## Architectural Patterns

### Pattern 1: ScriptableObject Data + Event Channels

**What:** All game data (cards, status effects, balance tuning) lives in ScriptableObjects. Systems communicate through ScriptableObject-based event channels rather than direct references.

**When to use:** Everywhere. This is the backbone pattern for decoupling.

**Trade-offs:** Slightly more boilerplate than direct references, but dramatically improves testability, designer workflow, and system independence.

**Example:**
```csharp
// Data definition - lives in Scripts/Data/Cards/
[CreateAssetMenu(fileName = "NewCard", menuName = "Game/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName;
    public string description;
    public Sprite artwork;
    public int goldCost;
    public CardTargetType targetType;
    public List<CardEffect> effects;  // Composable effects
}

[System.Serializable]
public class CardEffect
{
    public CardEffectType effectType;  // Damage, Heal, ApplyStatus, Buff
    public float value;
    public StatusEffectDefinition statusEffect;  // null if not status
    public TargetScope scope;  // Single, Row, AoE
}

// Event channel - lives in Scripts/Core/Events/
[CreateAssetMenu(menuName = "Game/Events/Void Event")]
public class GameEvent : ScriptableObject
{
    private readonly List<IGameEventListener> listeners = new();

    public void Raise()
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
            listeners[i].OnEventRaised();
    }

    public void RegisterListener(IGameEventListener listener) => listeners.Add(listener);
    public void UnregisterListener(IGameEventListener listener) => listeners.Remove(listener);
}
```

### Pattern 2: Pure C# Systems with Interface Boundaries

**What:** Core game logic lives in plain C# classes that depend on interfaces, not MonoBehaviours. MonoBehaviours act as thin wrappers that bridge Unity lifecycle with system logic.

**When to use:** For any system that can be tested without Unity runtime (Deck, Combat, Shop, Score, StatusEffects).

**Trade-offs:** Requires a bridge layer (MonoBehaviour wrappers), but enables fast EditMode unit tests and makes logic portable.

**Example:**
```csharp
// Pure C# - fully testable without Unity runtime
public class DeckSystem
{
    private readonly List<CardData> drawPile;
    private readonly List<CardData> hand;
    private readonly List<CardData> discardPile;
    private readonly int handLimit;

    public event Action<CardData> OnCardDrawn;
    public event Action<CardData> OnCardBurned;  // overflow
    public event Action<CardData> OnCardPlayed;

    public DeckSystem(List<CardData> startingDeck, int handLimit)
    {
        this.handLimit = handLimit;
        drawPile = new List<CardData>(startingDeck);
        hand = new List<CardData>();
        discardPile = new List<CardData>();
        Shuffle(drawPile);
    }

    public bool TryDrawCard()
    {
        if (drawPile.Count == 0) ReshuffleDiscard();
        if (drawPile.Count == 0) return false;

        var card = drawPile[0];
        drawPile.RemoveAt(0);

        if (hand.Count >= handLimit)
        {
            OnCardBurned?.Invoke(card);  // Overflow penalty
            return false;
        }

        hand.Add(card);
        OnCardDrawn?.Invoke(card);
        return true;
    }
}

// Thin MonoBehaviour bridge
public class DeckSystemBridge : MonoBehaviour
{
    [SerializeField] private GameEvent onCardDrawn;
    [SerializeField] private GameEvent onCardBurned;

    private DeckSystem deckSystem;

    public void Initialize(List<CardData> startingDeck, int handLimit)
    {
        deckSystem = new DeckSystem(startingDeck, handLimit);
        deckSystem.OnCardDrawn += _ => onCardDrawn.Raise();
        deckSystem.OnCardBurned += _ => onCardBurned.Raise();
    }
}
```

### Pattern 3: Timer-Driven Draw with Real-Time Loop

**What:** Unlike turn-based deckbuilders, this game's draw mechanic is driven by a countdown timer. The DeckSystem exposes a `Tick(float deltaTime)` method called each frame. When the timer elapses, it draws a card automatically.

**When to use:** Core to this game's identity. The timer creates the real-time pressure.

**Trade-offs:** Requires careful tuning (draw interval as ScriptableObject config). Too fast overwhelms players; too slow feels idle.

**Example:**
```csharp
public class DrawTimer
{
    private float drawInterval;
    private float elapsed;
    private readonly DeckSystem deck;

    public DrawTimer(DeckSystem deck, float drawInterval)
    {
        this.deck = deck;
        this.drawInterval = drawInterval;
    }

    public void Tick(float deltaTime)
    {
        elapsed += deltaTime;
        if (elapsed >= drawInterval)
        {
            elapsed -= drawInterval;
            deck.TryDrawCard();
        }
    }
}
```

### Pattern 4: Composable Card Effects via Strategy Pattern

**What:** Rather than one class per card type, cards hold a list of `CardEffect` data entries. A `CombatResolver` iterates effects and delegates to effect handlers (damage handler, status handler, buff handler). New card types require new effect entries, not new classes.

**When to use:** For all card effect resolution.

**Trade-offs:** More flexible than inheritance but effect interactions can get complex. Keep effect handlers small and focused.

**Example:**
```csharp
public class CombatResolver
{
    private readonly Dictionary<CardEffectType, IEffectHandler> handlers;

    public CombatResolver()
    {
        handlers = new Dictionary<CardEffectType, IEffectHandler>
        {
            { CardEffectType.Damage, new DamageHandler() },
            { CardEffectType.ApplyStatus, new StatusHandler() },
            { CardEffectType.Buff, new BuffHandler() },
        };
    }

    public CombatResult Resolve(CardData card, AvatarStats avatar, List<GridEntity> targets)
    {
        var result = new CombatResult();
        foreach (var effect in card.effects)
        {
            var scopedTargets = TargetResolver.Resolve(effect.scope, targets);
            handlers[effect.effectType].Apply(effect, avatar, scopedTargets, result);
        }
        return result;
    }
}
```

### Pattern 5: Scrolling Grid Window with Object Pooling

**What:** The grid does not exist as a complete map. The GridSystem maintains a window of N visible rows. As the avatar advances, rows behind are recycled (returned to pool) and new rows are generated ahead. This keeps memory bounded and supports infinite runs.

**When to use:** Essential for the on-rails auto-march design.

**Trade-offs:** Cannot "look back" at cleared rows (which is fine for this game's design). Pool sizing needs tuning.

**Example:**
```csharp
public class GridSystem
{
    private readonly Queue<GridRow> activeRows;
    private readonly ObjectPool<GridRow> rowPool;
    private readonly GridGenerator generator;
    private int nextRowIndex;
    private readonly int visibleRowCount;

    public void AdvanceRow()
    {
        // Recycle the oldest row
        if (activeRows.Count >= visibleRowCount)
        {
            var oldRow = activeRows.Dequeue();
            rowPool.Return(oldRow);
        }

        // Generate and activate next row
        var newRow = rowPool.Get();
        generator.PopulateRow(newRow, nextRowIndex);
        activeRows.Enqueue(newRow);
        nextRowIndex++;
    }
}
```

## Data Flow

### Core Game Loop (per frame)

```
Time.deltaTime
    |
    v
RunController.Update()
    |
    ├─> DrawTimer.Tick(dt)
    |       |
    |       └─> DeckSystem.TryDrawCard()
    |               |
    |               ├─> [hand full] ──> OnCardBurned event ──> UI flash + score penalty
    |               └─> [hand ok]  ──> OnCardDrawn event  ──> CardUI spawns card view
    |
    ├─> AvatarSystem.Tick(dt)
    |       |
    |       ├─> Move forward (speed * dt)
    |       ├─> Reach new row? ──> GridSystem.AdvanceRow()
    |       └─> Adjacent tree? ──> Auto-attack ──> CombatSystem.ResolveAutoAttack()
    |               |
    |               ├─> Tree destroyed ──> OnTreeFelled event
    |               |       ├─> ScoreSystem.AddPoints(treeValue)
    |               |       ├─> Gold += tree.goldValue
    |               |       └─> VFX + SFX
    |               └─> Tree survives ──> damage applied, continue
    |
    └─> StatusEffectSystem.Tick(dt)
            |
            └─> For each active effect:
                    ├─> Apply tick damage (burn DoT, poison DoT)
                    ├─> Decrement duration
                    ├─> Expired? ──> Remove + OnEffectExpired event
                    └─> Burn spread check ──> adjacent entities
```

### Card Play Flow (player-initiated)

```
Player drags card onto target
    |
    v
CardUI.OnCardPlayed(cardData, targetPosition)
    |
    v
CombatResolver.Resolve(cardData, avatarStats, targets)
    |
    ├─> For each CardEffect:
    |       ├─> DamageHandler ──> apply damage to targets
    |       ├─> StatusHandler ──> StatusEffectSystem.ApplyEffect(target, definition)
    |       └─> BuffHandler   ──> AvatarSystem.ApplyBuff(buff)
    |
    v
DeckSystem.PlayCard(cardData)
    |
    ├─> Remove from hand
    ├─> Add to discard pile
    └─> OnCardPlayed event
            ├─> CardUI removes card view
            ├─> ScoreSystem.AddPoints(cardPlayBonus)
            └─> VFX + SFX for card effect
```

### Shop Purchase Flow

```
Player opens shop overlay (no pause -- game continues)
    |
    v
ShopUI displays available cards from ShopSystem.GetAvailableCards()
    |
    v
Player selects card to buy
    |
    v
ShopSystem.TryPurchase(cardData)
    |
    ├─> Gold check: enough?
    |       ├─> NO  ──> OnPurchaseFailed event ──> UI shake
    |       └─> YES ──> Gold -= card.goldCost
    |                       |
    |                       v
    |               DeckSystem.AddToDrawPile(cardData)
    |                       |
    |                       └─> OnCardPurchased event
    |                               ├─> ShopUI refresh
    |                               ├─> HUD gold update
    |                               └─> VFX + SFX
```

### Key Data Flows

1. **Gold economy:** Trees drop gold (GridSystem -> AvatarSystem auto-attack -> gold variable). Gold spent in shop (ShopSystem -> gold variable). Gold displayed in HUD (gold variable -> HUD via event or shared FloatVariable SO).
2. **Score accumulation:** Multiple sources feed ScoreSystem -- tree felling, card plays, combo multipliers, spree bonuses. ScoreSystem raises events that HUD subscribes to. Run end triggers highscore comparison + persistence.
3. **Status effect propagation:** CombatResolver creates effects -> StatusEffectSystem manages lifecycle -> tick damage feeds back through CombatResolver -> VFX subscribes to status events for visual feedback.
4. **Deck cycling:** Draw pile -> hand (timer) -> discard (on play) -> shuffle back to draw pile (when draw pile empty). Shop adds cards to draw pile directly.

## Scaling Considerations

This is a single-player game without server concerns. "Scaling" means content and complexity scaling.

| Scale | Architecture Adjustments |
|-------|--------------------------|
| MVP (10 cards, 3 effects) | All systems work. Simple grid with trees only. Minimal VFX. |
| Mid (30 cards, 6 effects) | Card effect composition becomes critical. Need CardDatabase SO to manage catalog. Balance tuning SOs essential. |
| Full (50+ cards, 10+ effects) | Effect interactions need explicit rules (burn + freeze = cancel). Card synergy system may emerge. Grid needs variety (obstacles, enemies, events). |

### Performance Priorities

1. **Object pooling for grid tiles and VFX:** The grid constantly creates/destroys rows. Without pooling, GC spikes cause frame drops. Pool trees, loot objects, VFX particles, and card views.
2. **Card UI layout:** With timer-based draws and a hand limit of 3-5, card UI updates are infrequent. Not a bottleneck, but smooth animations matter for feel.
3. **Status effect tick batching:** If many entities have effects, iterating every frame per entity could matter. Batch tick processing. For this game's scale (forest tiles, not hundreds of enemies), unlikely to be a real problem.

## Anti-Patterns

### Anti-Pattern 1: God Manager

**What people do:** Put all game logic in a single GameManager MonoBehaviour -- deck logic, grid generation, combat resolution, scoring, UI updates, all in one file.
**Why it's wrong:** Becomes untestable, unmaintainable, and impossible to work on incrementally. A 2000-line GameManager is a common Unity project killer.
**Do this instead:** RunController only manages state transitions and orchestrates system startup/teardown. Each system owns its domain. Systems communicate via events, not by calling into the manager.

### Anti-Pattern 2: Smart Cards (Card Knows Game State)

**What people do:** Give card MonoBehaviours references to the game state so cards can execute their own effects by reaching into other systems.
**Why it's wrong:** Cards become tightly coupled to every system they affect. Adding a new card type requires modifying card base class. Testing requires full game state.
**Do this instead:** Cards are data (CardData ScriptableObject). The CombatResolver reads card data and delegates to effect handlers. Cards never reference game state.

### Anti-Pattern 3: Regenerating the Entire Grid

**What people do:** Generate the complete grid map upfront or destroy/recreate entire grid sections.
**Why it's wrong:** Wastes memory for an on-rails game where the player never backtracks. Causes GC spikes on generation.
**Do this instead:** Scrolling window with object pooling (Pattern 5). Generate rows ahead, recycle rows behind.

### Anti-Pattern 4: Inheritance-Based Card Types

**What people do:** Create a class hierarchy: `Card -> AttackCard -> FireAttackCard -> AoEFireAttackCard`.
**Why it's wrong:** Combinatorial explosion. A card that does damage AND applies burn AND buffs the avatar requires a new class. Impossible to maintain.
**Do this instead:** Composition via CardEffect lists (Pattern 4). A fire AoE card is a CardData with `[DamageEffect(scope: AoE), StatusEffect(burn)]`. No new classes needed.

### Anti-Pattern 5: UI Driving Game Logic

**What people do:** Put game rules in UI button click handlers ("if gold >= cost, subtract gold, add card to deck" inside a UI script).
**Why it's wrong:** Logic becomes untestable, duplicated, and fragile. UI changes break game rules.
**Do this instead:** UI calls system methods (`ShopSystem.TryPurchase(card)`). Systems validate and execute. UI reacts to result events.

## Internal Boundaries

| Boundary | Communication | Notes |
|----------|---------------|-------|
| DeckSystem <-> Card UI | C# events (OnCardDrawn, OnCardPlayed, OnCardBurned) | UI subscribes to deck events. UI calls DeckSystem.PlayCard() on drag-drop. |
| CombatResolver <-> StatusEffectSystem | Direct method call (CombatResolver calls StatusEffectSystem.ApplyEffect) | Combat is the only creator of status effects. One-way dependency. |
| AvatarSystem <-> GridSystem | AvatarSystem reads current grid position. GridSystem.AdvanceRow() triggered by avatar movement. | Avatar depends on grid, not vice versa. |
| ShopSystem <-> DeckSystem | ShopSystem calls DeckSystem.AddToDrawPile() on purchase. | Shop depends on deck, not vice versa. |
| All Systems <-> HUD | ScriptableObject event channels only. No direct references. | HUD subscribes to events. Fully decoupled. Can be swapped/disabled without affecting logic. |
| RunController <-> All Systems | RunController calls Initialize()/Cleanup() on systems during state transitions. | One-way orchestration. Systems do not call RunController. |

## Build Order (Dependencies)

Systems should be built in this order based on dependency chains:

```
Phase 1: Core Framework + Data Layer
    ├── Event system (ScriptableObject channels)
    ├── Object pooling infrastructure
    ├── CardData / StatusEffectDefinition ScriptableObjects
    └── Balance configuration ScriptableObjects

Phase 2: Grid + Avatar (the "world")
    ├── GridSystem (procedural row generation + pooling)
    ├── AvatarSystem (on-rails movement + auto-attack)
    └── Basic 3D scene (camera, lighting, placeholder art)

Phase 3: Deck + Combat (the "game")
    ├── DeckSystem (draw pile, hand, discard, timer draws)
    ├── CombatResolver (effect resolution)
    ├── Card UI (hand display, drag-to-play)
    └── HUD (score, gold, hand count)

Phase 4: Economy + Status Effects
    ├── ShopSystem (buy cards, gold economy)
    ├── StatusEffectSystem (burn, poison, freeze)
    ├── Shop UI
    └── ScoreSystem (combos, sprees, highscore persistence)

Phase 5: Run Management + Polish
    ├── RunController FSM (full lifecycle)
    ├── Leveling system (STR/SPD/DEX per run)
    ├── VFX + SFX integration
    └── Difficulty scaling / balance tuning
```

**Ordering rationale:**
- Core framework must exist before any system (events, pooling are universal dependencies).
- Grid + Avatar before Deck because you need a world to play cards into. Also validates the on-rails concept early.
- Deck + Combat is the core gameplay loop. Must work before economy layers.
- Shop and status effects layer on top of working combat. They add depth but are not required for the basic loop.
- Run management wraps everything. Polish comes last because it touches all systems.

## Sources

- [Unity Card Game Architecture Ideas -- David Rector](https://blog.rectorsquid.com/unity-card-game-architecture-ideas/) -- centralized game manager, cards as data not behavior
- [Unity: Architect Game Code with ScriptableObjects](https://unity.com/how-to/architect-game-code-scriptable-objects) -- event channels, data containers, decoupling patterns
- [Status Effect System Framework -- Stray Pixels](https://straypixels.net/statuseffects-framework/) -- SO-based status effect definitions, potency + duration model
- [Unity Forum: Card Game ScriptableObjects](https://discussions.unity.com/t/card-game-scriptable-objects/837435) -- community patterns for card data modeling
- [Unity Forum: Robust Status Effect System](https://discussions.unity.com/t/creating-a-robust-status-effect-system-like-in-rpg-games/941438) -- effect interactions (burn cancels freeze)
- [Unity Procedural Tilemap Patterns](https://unity.com/blog/engine-platform/procedural-patterns-you-can-use-with-tilemaps-part-1) -- generation algorithms applicable to grid system
- [Status Effect Stacking Algorithm -- Game Developer](https://www.gamedeveloper.com/design/a-status-effect-stacking-algorithm) -- potency/duration stacking model

---
*Architecture research for: Fantasy Hero Deckbuilder (real-time deckbuilder / auto-battler)*
*Researched: 2026-03-08*
