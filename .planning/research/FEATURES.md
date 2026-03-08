# Feature Research

**Domain:** Real-time deckbuilder / arcade auto-march score-chaser
**Researched:** 2026-03-08
**Confidence:** MEDIUM-HIGH

## Feature Landscape

### Table Stakes (Users Expect These)

Features users assume exist. Missing these = product feels incomplete or broken.

| Feature | Why Expected | Complexity | Notes |
|---------|--------------|------------|-------|
| Procedural map generation | Every roguelike run must feel different; without it runs feel identical and replayability dies immediately | MEDIUM | Grid-based forest is simpler than full dungeon generation. Row-by-row generation fits the on-rails march. Use a hybrid approach: handcrafted tile patterns arranged procedurally (Binding of Isaac style) |
| Card draw system with visible hand | The literal core of a deckbuilder -- players need to see, evaluate, and play cards from a hand | LOW | Timer-based draw (every X seconds) replaces turn-based draw. Hand of 3-5 cards as specified in PROJECT.md |
| Card shop / acquisition during run | Building a deck over the course of a run is the defining deckbuilder verb. Without mid-run acquisition the "builder" part is missing | MEDIUM | Always-available shop (no separate screen) is already a design decision. Need card pool variety and pricing balance |
| Card variety with distinct effects | Players expect meaningfully different cards, not just "deal N damage" at different values. Attacks, buffs, debuffs, AoE are minimum categories | HIGH | 20-30 distinct cards minimum for launch. Each card needs unique visual feedback. Status effects (burn, poison, freeze) add combinatorial depth |
| Score display and feedback | Arcade games live and die by score visibility. Players need constant, prominent score with clear feedback on what earns points | LOW | Floating damage numbers, score popups for combos, running total always visible. Immediate feedback is non-negotiable for arcade feel |
| Highscore persistence | The entire motivation loop for a pure arcade game. If scores disappear, there is no reason to replay | LOW | Local leaderboard at minimum. Top 10-20 scores with run metadata (cards used, time survived, trees felled) |
| Run end screen with stats | Players need a post-run breakdown to understand performance and motivate "one more run." Without it, runs feel disposable | LOW | Score breakdown, cards played, trees felled, peak combo, comparison to personal best |
| Visual/audio feedback on card play | Every card play must feel impactful. Ratropolis, Slay the Spire, and every successful deckbuilder invests heavily in card-play feel | MEDIUM | Screen shake, particle effects, sound design per card type. "Juice" is table stakes in 2026 -- flat card play feels broken |
| Pause functionality | Real-time games must be pausable. Players will rage-quit if they cannot pause mid-run | LOW | Simple time-scale toggle. Do NOT allow card play while paused (preserves real-time pressure) |
| Clear card text and iconography | Players must instantly understand what a card does at a glance, especially in real-time where reading time is limited | MEDIUM | Consistent icon language for damage types, status effects, durations. Larger text than turn-based games because reading time is shorter |
| Enemy/obstacle variety | Marching through identical trees gets boring fast. Need variety in what the avatar encounters | MEDIUM | Different tree types (health, gold value, resistances), obstacles, enemy creatures. Visual distinctiveness matters |
| Tutorial or onboarding | Real-time deckbuilding is an unusual genre mashup. Players need to learn the flow without a manual | MEDIUM | First-run guided experience showing: auto-march, card draw timing, hand overflow, shop access. Can be skippable |

### Differentiators (Competitive Advantage)

Features that set this game apart from the 850+ roguelike deckbuilders on Steam.

| Feature | Value Proposition | Complexity | Notes |
|---------|-------------------|------------|-------|
| On-rails auto-march (no player movement) | Unique constraint: player agency comes ENTIRELY from card play. Most deckbuilders give players movement/positioning control. Removing it focuses all decision-making on the hand. This is the game's identity | LOW | Already a core design decision. The march is the clock -- it creates urgency without an explicit timer. Lean into it |
| Timer-based card draw with overflow penalty | Unlike turn-based (draw 5, play, discard) or mana-gated systems, cards arrive on a real-time clock and BURN if hand is full. Creates constant pressure to play or discard. Ratropolis uses cooldown-based cards but not overflow burn | MEDIUM | The overflow mechanic is the central tension generator. Tuning the draw rate vs hand size is THE critical balance knob. Too fast = overwhelming. Too slow = boring. Must be tunable per-run or per-difficulty |
| Always-available seamless shop | Most deckbuilders gate shopping to specific nodes/rooms/events. Buying cards mid-combat without leaving the action is unusual and reinforces the arcade flow | MEDIUM | UI challenge: shop must be accessible without obscuring the action. Consider a card-wheel or sidebar. Gold economy must make buying feel like a meaningful trade-off, not automatic |
| Pure arcade with zero meta-progression | Counter-trend: almost every modern roguelike has permanent unlocks. Going pure arcade (every run starts identical) is a deliberate bet that the in-run deckbuilding is deep enough to sustain replayability on its own. Polarizing but distinctive | LOW (to implement) | The risk is retention -- meta-progression is an extrinsic motivation crutch. Mitigation: make in-run variety so high that runs feel genuinely different. Highscore chasing must be compelling |
| Tree-felling as core economy | Trees are not just obstacles but the economy engine. Chopping = gold = cards = power. The forest IS the resource. Most deckbuilders separate economy from the environment | LOW | Trees as loot pinatas is intuitive and satisfying. Different tree types can vary gold yield, drop rate, resistance. Visually satisfying destruction feedback |
| Combo/spree scoring system | Bonus points for rapid kills, AoE clears, status effect chains. Rewards aggressive card play and creates "flow state" moments. Score multipliers that decay create urgency beyond the march | MEDIUM | Needs careful design: combos must be achievable but not trivial. Visual combo counter with escalating feedback (bigger numbers, more particles, screen effects). Leaderboard differentiation comes from combo mastery |
| Status effect interactions | Burn spreads to adjacent trees, poison stacks with debuffs, freeze disables defense. Status effects that interact with each other and the grid create emergent strategy | HIGH | This is where depth lives. Simple individual effects, complex interactions. Example: freeze a tree, then burn it = steam explosion AoE. Design 3-4 core statuses with 2-3 interactions each |
| Attribute leveling during run | Strength/Speed/Dexterity that level up mid-run based on actions. Creates a secondary progression arc within each run beyond just deck composition | MEDIUM | Risk of complexity creep. Keep attribute effects simple and visible. Strength = damage, Speed = march/draw rate, Dexterity = card accuracy/crit. Level-up should feel punchy |

### Anti-Features (Commonly Requested, Often Problematic)

Features that seem good but would undermine this game's design or add complexity without proportional value.

| Feature | Why Requested | Why Problematic | Alternative |
|---------|---------------|-----------------|-------------|
| Meta-progression / permanent unlocks | "Players need something to grind for between runs" | Undermines the pure arcade identity. Creates power creep that invalidates early scores. Splits focus between in-run and between-run design. Most importantly: if the in-run gameplay is not fun without meta-progression, meta-progression will not fix it | Make in-run variety so high that replaying is intrinsically motivated. Seed-based runs for shareable challenges. Cosmetic-only unlocks if retention data demands something |
| Player-controlled movement | "Let me dodge or choose paths" | Destroys the core tension of the on-rails design. Adds an entire movement/collision system. Dilutes card play as the sole agency. Changes the game from "manage your hand under pressure" to "move and play cards" | The march IS the constraint that makes card play interesting. If players want movement, this is the wrong game for them |
| Multiplayer / PvP | "Let me compete directly" | Massive scope increase (networking, matchmaking, balance for 2+ players). The real-time card play balance would need complete rework for competitive play | Asynchronous competition via shared leaderboards. Ghost replays of top scores. Daily/weekly challenge seeds |
| Story mode / narrative | "Give me a reason to care" | Narrative requires writing, dialogue systems, branching, and pacing that conflicts with arcade flow. Story pacing and arcade pacing are fundamentally at odds | Environmental storytelling through the forest itself: biome changes, visual progression, implied world. The score IS the story |
| Deck size limits (hard cap) | "Force tough choices about which cards to keep" | A hard cap adds a card removal/swap UI, decision paralysis, and potentially frustrating moments when a good card appears but deck is full. For an arcade game this friction slows the flow | Natural dilution penalty: bigger deck = less chance of drawing your best cards. Players self-regulate deck size because dilution hurts. This is the Slay the Spire approach and it works |
| Card upgrades / crafting | "Let me improve individual cards mid-run" | Adds a whole crafting UI and economy layer. Slows arcade pacing. Creates optimal-path problems where players feel forced to upgrade before playing | Card tiers in the shop instead: basic, improved, and powerful versions are separate purchasable cards. Same depth, simpler UX |
| Difficulty selection at start | "Let me choose easy/medium/hard" | Fragments the leaderboard. Easy mode scores vs hard mode scores are not comparable, killing the competitive arcade spirit | Single difficulty, well-tuned. If data shows the game is too hard, tune the baseline. Consider a "daily challenge" mode with modified rules for variety |
| Inventory / equipment system | "Let my hero equip gear" | Adds equipment UI, stat management, and another layer of optimization on top of cards. Competes with the card system for player attention | Cards ARE the equipment. A "passive buff" card type serves the same purpose as equipment without a separate system |
| Undo / rewind | "Let me take back a misplay" | Fundamentally breaks real-time pressure. The cost of misplaying a card IS the game. Removing consequences removes tension | Clear card previews (show effect area before confirming). Short confirmation window. But once played, played |
| Card removal from deck | "Let me trim bad cards from my deck" | Adds complexity to the shop/UI. In a real-time game, stopping to evaluate which card to remove breaks flow | Natural dilution handles this. Alternatively: a single "burn a card" action that discards a random card from deck (fast, no decision paralysis, keeps arcade pace) |

## Feature Dependencies

```
[Procedural Map Generation]
    +--requires--> [Grid System / Forest Layout]
    +--requires--> [Tree Types and Variety]

[Card Play System]
    +--requires--> [Card Data Model (effects, costs, types)]
    +--requires--> [Hand Management (draw, hold, overflow)]
    +--requires--> [Timer-Based Card Draw]

[Card Shop]
    +--requires--> [Card Data Model]
    +--requires--> [Gold Economy (tree felling = gold)]
    +--requires--> [UI: Shop Panel]

[Status Effects]
    +--requires--> [Card Play System]
    +--requires--> [Entity Health/State System]
    +--enhances--> [Combo Scoring]

[Combo/Spree Scoring]
    +--requires--> [Score System (base)]
    +--requires--> [Card Play System]
    +--enhances--> [Highscore Tracking]

[Visual Feedback / Juice]
    +--requires--> [Card Play System]
    +--enhances--> [Every visible system]

[Attribute Leveling]
    +--requires--> [Avatar System]
    +--enhances--> [Card Play System] (Strength affects damage, Speed affects draw rate)

[Highscore Tracking]
    +--requires--> [Score System]
    +--requires--> [Run End Screen]
    +--requires--> [Local Persistence]

[Tutorial / Onboarding]
    +--requires--> [All core systems complete]
    +--conflicts--> [Early development phases] (build last)
```

### Dependency Notes

- **Card Shop requires Gold Economy:** Shop is meaningless without gold from tree felling. Economy must work first.
- **Status Effects require Card Play + Entity System:** Cannot implement burn/poison/freeze without both the card system to trigger them and the entity system to receive them.
- **Combo Scoring enhances Highscore Tracking:** Combos are the primary score differentiator between skilled and casual play. Without combos, scores plateau and leaderboards stagnate.
- **Tutorial conflicts with early development:** Build it last. Systems will change during development and rebuilding tutorials is wasted effort.
- **Visual Feedback enhances everything:** Juice should be layered on incrementally, not saved for the end. Build the feedback hooks early so every system can be juiced as it is built.

## MVP Definition

### Launch With (v1)

Minimum viable product -- what is needed to validate the core loop.

- [ ] Grid-based procedural forest with 3-4 tree types -- validates environment variety
- [ ] Auto-marching avatar with tree felling and gold drops -- validates the on-rails concept
- [ ] Timer-based card draw with hand limit and overflow burn -- validates the core tension mechanic
- [ ] 15-20 distinct cards across attack/buff/debuff/AoE categories -- validates deck variety
- [ ] Always-available card shop with gold economy -- validates the seamless shopping flow
- [ ] 3 status effects (burn, poison, freeze) with at least 1 interaction -- validates emergent strategy
- [ ] Base scoring + combo multiplier system -- validates score-chasing motivation
- [ ] Local highscore board with run stats -- validates the "one more run" loop
- [ ] Run end screen with score breakdown -- validates post-run reflection
- [ ] Visual and audio feedback on card play and tree felling -- validates game feel
- [ ] Pause functionality -- non-negotiable for real-time games

### Add After Validation (v1.x)

Features to add once the core loop is proven fun.

- [ ] Attribute leveling (Str/Spd/Dex) during runs -- add when base card play is balanced and needs another progression layer
- [ ] Additional status effect interactions (freeze+burn=steam explosion, poison+burn=toxic cloud) -- add when players demonstrate mastery of base 3 effects
- [ ] More card variety (30-40 total) -- add when playtest data shows deck staleness
- [ ] Enemy creatures beyond trees -- add when tree variety alone feels insufficient
- [ ] Seed-based daily/weekly challenges -- add when leaderboard engagement plateaus
- [ ] Environmental hazards (rivers, rocks, clearings) in the forest grid -- add when map generation feels samey
- [ ] Advanced combo system with named combos and achievements -- add when score differentiation needs more depth

### Future Consideration (v2+)

Features to defer until product-market fit is established.

- [ ] Online leaderboards -- defer until local play validates the score-chasing loop. Online adds server infrastructure, anti-cheat, and maintenance burden
- [ ] Ghost replays of top runs -- defer until online leaderboards exist. Cool feature but depends on networking
- [ ] Cosmetic unlocks (avatar skins, card backs, VFX themes) -- defer until retention data shows players want long-term progression markers. Cosmetic-only preserves pure arcade integrity
- [ ] Modding support / custom card definitions -- defer until community forms. Only worthwhile with an engaged player base
- [ ] Steam Workshop integration -- defer until modding support exists
- [ ] Additional biomes beyond forest (desert, tundra, swamp) -- defer until base forest is polished. Each biome needs unique trees, effects, and visual identity

## Feature Prioritization Matrix

| Feature | User Value | Implementation Cost | Priority |
|---------|------------|---------------------|----------|
| Auto-march + tree felling | HIGH | LOW | P1 |
| Card draw with overflow | HIGH | MEDIUM | P1 |
| Card data model + 15-20 cards | HIGH | MEDIUM | P1 |
| Procedural forest grid | HIGH | MEDIUM | P1 |
| Card shop (seamless) | HIGH | MEDIUM | P1 |
| Score system + combos | HIGH | MEDIUM | P1 |
| Status effects (3 base) | HIGH | MEDIUM | P1 |
| Visual/audio feedback (juice) | HIGH | MEDIUM | P1 |
| Highscore board (local) | MEDIUM | LOW | P1 |
| Run end screen | MEDIUM | LOW | P1 |
| Pause | MEDIUM | LOW | P1 |
| Tutorial/onboarding | MEDIUM | MEDIUM | P1 (but build last) |
| Attribute leveling | MEDIUM | MEDIUM | P2 |
| Status effect interactions | MEDIUM | HIGH | P2 |
| Enemy creatures | MEDIUM | HIGH | P2 |
| More cards (30-40) | MEDIUM | MEDIUM | P2 |
| Daily challenge seeds | MEDIUM | LOW | P2 |
| Environmental hazards | LOW | MEDIUM | P2 |
| Online leaderboards | MEDIUM | HIGH | P3 |
| Ghost replays | LOW | HIGH | P3 |
| Cosmetic unlocks | LOW | MEDIUM | P3 |
| Additional biomes | LOW | HIGH | P3 |

**Priority key:**
- P1: Must have for launch -- the game is not shippable without these
- P2: Should have, add post-launch when core loop is validated
- P3: Nice to have, future consideration based on player demand

## Competitor Feature Analysis

| Feature | Slay the Spire | Ratropolis | This Game |
|---------|----------------|------------|-----------|
| Timing | Turn-based (think as long as you want) | Real-time (time always ticking) | Real-time (timer-based card draw) |
| Movement | Player chooses path on map | Static (tower defense) | Auto-march on rails (unique) |
| Card acquisition | Post-combat rewards, shops at nodes | In-game shop with cooldowns | Always-available seamless shop |
| Hand pressure | Draw 5 per turn, discard at end | Cooldown-based, no overflow | Timer draw + overflow burn (unique) |
| Economy source | Combat gold, events | Tax/economy cards | Tree felling (environment IS economy) |
| Meta-progression | Character unlocks, ascension levels | Card/leader unlocks | None (pure arcade -- unique in genre) |
| Core loop | Fight -> reward -> path choice -> fight | Survive waves -> expand -> defend | March -> fell trees -> buy cards -> score |
| Scoring | Win/lose (no score chase) | Survive to wave X | Highscore with combos (arcade-first) |
| Status effects | Vulnerable, Weak, many more | Unit buffs/debuffs | Burn/Poison/Freeze with grid interactions |
| Relics/passives | Relics (major power modifiers) | Advisors with talents | Attribute leveling (Str/Spd/Dex) |

## Sources

- [Slay the Spire Wiki - Gameplay](https://slay-the-spire.fandom.com/wiki/Gameplay) -- Turn-based deckbuilder mechanics reference
- [Ratropolis on Steam](https://store.steampowered.com/app/1108370/Ratropolis/) -- Real-time deckbuilder reference
- [Ratropolis Review - PC Gamer](https://www.pcgamer.com/ratropolis-is-a-real-time-deckbuilder-with-a-strategy-twist-and-adorable-art/) -- Real-time deckbuilder gameplay analysis
- [Echoes of Spellcraft - Games Press](https://www.gamespress.com/Real-Time-Roguelike-Deckbuilder-Echoes-of-Spellcraft-Launches-on-Steam) -- Real-time roguelike deckbuilder reference
- [What Makes a Great Scoring System - itch.io](https://itch.io/blog/810141/what-makes-a-great-scoring-system-lessons-from-the-arcade) -- Arcade scoring design principles
- [Anatomy of Arcade High Score Tables](https://arcadeblogger.com/2021/01/31/anatomy-of-arcade-high-score-tables/) -- Leaderboard design
- [Deckbuilder UI Design Best Practices](https://www.gunslingersrevenge.com/posts/development/deckbuilder-ui-design-best-practices.html) -- Card game UI/UX
- [Juice in Game Design - Blood Moon Interactive](https://www.bloodmooninteractive.com/articles/juice.html) -- Game feel and visual feedback
- [Tackling Deckbuilding Design - Game Developer](https://www.gamedeveloper.com/design/tackling-deckbuilding-design-in-abrakam-s-roguebook) -- Deckbuilder design principles
- [Roguelike Deck-Building Game - Wikipedia](https://en.wikipedia.org/wiki/Roguelike_deck-building_game) -- Genre overview and 850+ games on Steam statistic
- [Procedural Generation in Games](https://generalistprogrammer.com/procedural-generation-games) -- PCG techniques for roguelikes

---
*Feature research for: Fantasy Hero Deckbuilder (real-time arcade deckbuilder)*
*Researched: 2026-03-08*
