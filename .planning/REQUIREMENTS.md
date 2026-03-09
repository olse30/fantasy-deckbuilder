# Requirements: Wildcard Forest

**Defined:** 2026-03-08
**Core Value:** The moment-to-moment tension of managing a real-time hand of cards -- deciding what to play, what to discard, and when to buy -- while the hero marches relentlessly forward through the forest.

## v1 Requirements

Requirements for initial release. Each maps to roadmap phases.

### Core Loop

- [x] **LOOP-01**: Procedural forest grid generated row-by-row with 3-4 tree types varying in HP and gold value
- [x] **LOOP-02**: Avatar auto-marches through the forest row by row without player movement input
- [x] **LOOP-03**: Avatar auto-attacks trees in range, felling them for gold
- [x] **LOOP-04**: Loot items appear in the forest grid (treasure chests, power-ups)

### Card System

- [x] **CARD-01**: Card data model supporting attack, buff, debuff, and AoE card types
- [ ] **CARD-02**: Timer-based card draw adds a card to hand every X seconds
- [ ] **CARD-03**: Hand limit of 3-5 cards enforced at all times
- [ ] **CARD-04**: Overflow burn penalty -- cards are lost if drawn when hand is full
- [ ] **CARD-05**: Player can play cards from hand targeting trees/area on the grid
- [ ] **CARD-06**: Player can manually discard cards from hand
- [ ] **CARD-07**: 15-20 distinct cards with unique effects across all card types
- [ ] **CARD-08**: Clear card text and iconography readable at a glance during real-time play

### Economy

- [x] **ECON-01**: Gold earned from felling trees, amount varies by tree type
- [ ] **ECON-02**: Card shop accessible at any time during the run without leaving the action
- [ ] **ECON-03**: Cards in shop have gold costs, buying adds card to player's deck
- [ ] **ECON-04**: Shop refreshes with new card offerings periodically or on demand

### Feedback

- [ ] **FEED-01**: Visual effects on card play (particles, screen shake per card type)
- [ ] **FEED-02**: Audio feedback on card play and tree felling
- [ ] **FEED-03**: Score display always visible with real-time feedback on point gains

### Tooling & Process

- [x] **TOOL-01**: Update unity-developer SKILL.md and rules for this game's namespace and conventions
- [x] **TOOL-02**: Integrate external skill patterns (TDD Guide, Build Error Resolver, object pooling, state machines)
- [x] **TOOL-03**: EditMode and PlayMode tests for every phase
- [x] **TOOL-04**: Living documentation maintained throughout development

## v2 Requirements

Deferred to future release. Tracked but not in current roadmap.

### Combat Depth

- **CMBT-01**: Status effects -- burn (DoT + spread), poison (DoT + debuff), freeze (defense disabled)
- **CMBT-02**: Status effect interactions (freeze + burn = steam explosion AoE)
- **CMBT-03**: Attribute leveling (Strength, Speed, Dexterity) during runs

### Scoring

- **SCOR-01**: Combo/spree scoring with multipliers for rapid kills and AoE clears
- **SCOR-02**: Local highscore board with top 10-20 scores and run metadata
- **SCOR-03**: Run end screen with score breakdown, cards played, comparison to best

### UX

- **UX-01**: Pause functionality with time-scale toggle
- **UX-02**: Tutorial/onboarding for first-run guided experience
- **UX-03**: Deck view UI to inspect current deck composition

### Content

- **CONT-01**: Enemy creatures beyond trees in the forest grid
- **CONT-02**: Environmental hazards (rivers, rocks, clearings)
- **CONT-03**: Additional card variety (30-40 total)
- **CONT-04**: Daily/weekly challenge seeds for leaderboard variety

## Out of Scope

Explicitly excluded. Documented to prevent scope creep.

| Feature | Reason |
|---------|--------|
| Meta-progression / permanent unlocks | Pure arcade identity -- if in-run gameplay isn't fun without meta-progression, meta-progression won't fix it |
| Player-controlled movement | Destroys on-rails tension -- card play IS the sole agency |
| Multiplayer / PvP | Massive scope increase, balance rework needed for competitive play |
| Story mode / narrative | Conflicts with arcade pacing -- score IS the story |
| Hard deck size cap | Natural dilution penalty handles this -- bigger deck = worse draws |
| Card upgrades / crafting | Slows arcade pacing -- use card tiers in shop instead |
| Difficulty selection | Fragments leaderboard -- single well-tuned difficulty |
| Undo / rewind | Breaks real-time pressure -- misplay cost IS the game |
| Online leaderboards | Validate score-chasing loop locally first |
| Mobile port | Desktop/PC first |

## Traceability

Which phases cover which requirements. Updated during roadmap creation.

### Milestone 1 (Current)

| Requirement | Phase | Status |
|-------------|-------|--------|
| LOOP-01 | Phase 2 | Complete |
| LOOP-02 | Phase 2 | Complete |
| LOOP-03 | Phase 2 | Complete |
| LOOP-04 | Phase 2 | Complete |
| CARD-01 | Phase 1 | Complete |
| CARD-02 | Phase 3 | Pending |
| CARD-03 | Phase 3 | Pending |
| CARD-04 | Phase 3 | Pending |
| CARD-05 | Phase 3 | Pending |
| CARD-06 | Phase 3 | Pending |
| CARD-08 | Phase 3 | Pending |
| ECON-01 | Phase 2 | Complete |
| TOOL-01 | Phase 1 | Complete |
| TOOL-02 | Phase 1 | Complete |
| TOOL-03 | Phase 1 | Complete |
| TOOL-04 | Phase 1 | Complete |

**Coverage (M1):**
- v1 requirements in M1: 16 total
- Mapped to phases: 16
- Unmapped: 0

### Deferred to Milestone 2

| Requirement | Description |
|-------------|-------------|
| CARD-07 | 15-20 distinct cards with unique effects across all card types |
| ECON-02 | Card shop accessible at any time during the run without leaving the action |
| ECON-03 | Cards in shop have gold costs, buying adds card to player's deck |
| ECON-04 | Shop refreshes with new card offerings periodically or on demand |
| FEED-01 | Visual effects on card play (particles, screen shake per card type) |
| FEED-02 | Audio feedback on card play and tree felling |
| FEED-03 | Score display always visible with real-time feedback on point gains |

---
*Requirements defined: 2026-03-08*
*Last updated: 2026-03-08 after roadmap revision (Milestone 1 scoping)*
