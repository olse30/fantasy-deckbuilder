---
phase: 2
slug: grid-avatar-and-the-world
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-03-09
---

# Phase 2 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | NUnit 3 via Unity Test Framework 1.6.0 |
| **Config file** | `Assets/_Project/Tests/EditMode/WildcardForest.Tests.EditMode.asmdef` (exists from Phase 1) |
| **Quick run command** | `"$UNITY_PATH" -batchmode -nographics -projectPath "Wildcard Forest" -runTests -testPlatform EditMode -testFilter WildcardForest.Tests.EditMode -logFile /tmp/unity-test.log -quit` |
| **Full suite command** | `"$UNITY_PATH" -batchmode -nographics -projectPath "Wildcard Forest" -runTests -testPlatform EditMode -logFile /tmp/unity-test.log -quit` |
| **Estimated runtime** | ~15 seconds |

---

## Sampling Rate

- **After every task commit:** Run quick command (changed assembly filter)
- **After every plan wave:** Run full suite command
- **Before `/gsd:verify-work`:** Full suite must be green
- **Max feedback latency:** 15 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|-----------|-------------------|-------------|--------|
| 02-01-T1 | 01 | 1 | LOOP-01, LOOP-04 | compile | compile check | N/A | ⬜ pending |
| 02-01-T2 | 01 | 1 | LOOP-01, LOOP-04 | unit | `-testFilter GridModelTests,TreeDataTests,WeightedRandomTests,LootDataTests` | ❌ W0 | ⬜ pending |
| 02-02-T1 | 02 | 2 | LOOP-02, LOOP-03 | compile | compile check | N/A | ⬜ pending |
| 02-02-T2 | 02 | 2 | LOOP-02, LOOP-03, ECON-01 | unit | `-testFilter HeroTraversalTests,HeroStateTests,TreeCombatTests,GoldManagerTests` | ❌ W0 | ⬜ pending |
| 02-03-T1 | 03 | 3 | LOOP-01, LOOP-02, LOOP-03, LOOP-04, ECON-01 | compile | compile check | N/A | ⬜ pending |
| 02-03-T2 | 03 | 3 | LOOP-01, LOOP-02 | compile | compile check | N/A | ⬜ pending |
| 02-03-T3 | 03 | 3 | ALL | manual | human-verify checkpoint | N/A | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Assets/_Project/Tests/EditMode/GridModelTests.cs` — stubs for LOOP-01 grid generation
- [ ] `Assets/_Project/Tests/EditMode/TreeDataTests.cs` — stubs for LOOP-01 tree data
- [ ] `Assets/_Project/Tests/EditMode/WeightedRandomTests.cs` — stubs for LOOP-01 distribution
- [ ] `Assets/_Project/Tests/EditMode/HeroTraversalTests.cs` — stubs for LOOP-02 zig-zag
- [ ] `Assets/_Project/Tests/EditMode/HeroStateTests.cs` — stubs for LOOP-02 state machine
- [ ] `Assets/_Project/Tests/EditMode/TreeCombatTests.cs` — stubs for LOOP-03 combat
- [ ] `Assets/_Project/Tests/EditMode/LootDataTests.cs` — stubs for LOOP-04 loot
- [ ] `Assets/_Project/Tests/EditMode/GoldManagerTests.cs` — stubs for ECON-01 economy
- [ ] `WildcardForest.Tests.EditMode.asmdef` needs `WildcardForest.Grid`, `WildcardForest.Hero`, `WildcardForest.Economy` added to references

*Existing infrastructure covers test framework — only test files and asmdef references needed.*

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Tree felling visual feedback (shake, fall, particles) | LOOP-03 | Visual effect quality is subjective | Play scene, attack tree, verify shake on hit + fall animation + particle burst on fell |
| Camera follows hero smoothly with correct angle | LOOP-02 | Subjective visual quality | Play scene, observe camera tracks hero Y movement without horizontal jitter |
| Ground tile variation looks natural | LOOP-01 | Visual variety is subjective | Play scene, inspect ground — no visible grid lines, subtle color variation |
| Object pooling has zero visible pop-in | LOOP-01 | Visual artifact detection | Play scene for 30+ rows, watch edges — no sudden appearance/disappearance |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 15s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
