---
phase: 1
slug: foundation-and-data-architecture
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-03-08
---

# Phase 1 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | Unity Test Framework 1.6.0 (NUnit 3) |
| **Config file** | None — Wave 0 creates test .asmdef files |
| **Quick run command** | `run_tests(mode="EditMode", test_names=["WildcardForest.Tests.EditMode"])` |
| **Full suite command** | `run_tests(mode="EditMode")` |
| **Estimated runtime** | ~5 seconds |

---

## Sampling Rate

- **After every task commit:** Run `run_tests(mode="EditMode")`
- **After every plan wave:** Run `run_tests(mode="EditMode")` (full suite)
- **Before `/gsd:verify-work`:** Full suite must be green
- **Max feedback latency:** 5 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|-----------|-------------------|-------------|--------|
| 01-01-01 | 01 | 0 | TOOL-01 | setup | N/A (test infra setup) | ❌ W0 | ⬜ pending |
| 01-01-02 | 01 | 1 | CARD-01 | unit | `run_tests(mode="EditMode", test_names=["CardDataTests"])` | ❌ W0 | ⬜ pending |
| 01-01-03 | 01 | 1 | CARD-01 | unit | `run_tests(mode="EditMode", test_names=["CardInstanceTests"])` | ❌ W0 | ⬜ pending |
| 01-01-04 | 01 | 1 | CARD-01 | unit | `run_tests(mode="EditMode", test_names=["DeckDefinitionTests"])` | ❌ W0 | ⬜ pending |
| 01-01-05 | 01 | 1 | TOOL-03 | unit | `run_tests(mode="EditMode", test_names=["GameEventTests"])` | ❌ W0 | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Assets/_Project/Tests/EditMode/WildcardForest.Tests.EditMode.asmdef` — test assembly definition
- [ ] `Assets/_Project/Tests/PlayMode/WildcardForest.Tests.PlayMode.asmdef` — PlayMode assembly definition
- [ ] `Assets/_Project/Tests/EditMode/CardDataTests.cs` — covers CARD-01 (SO creation, defaults)
- [ ] `Assets/_Project/Tests/EditMode/CardInstanceTests.cs` — covers CARD-01 (wrapper, unique IDs)
- [ ] `Assets/_Project/Tests/EditMode/DeckDefinitionTests.cs` — covers CARD-01 (card list management)
- [ ] `Assets/_Project/Tests/EditMode/GameEventTests.cs` — covers TOOL-03 (event lifecycle)

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Unity project opens and compiles | TOOL-01 | Editor state | Open project in Unity 6, verify no console errors |
| URP renders empty scene | TOOL-01 | Visual check | Enter Play mode, verify scene renders with URP pipeline |
| Top-down Cinemachine camera | TOOL-01 | Visual check | Enter Play mode, verify camera is top-down oriented |
| SO event fires in test scene | TOOL-03 | Runtime behavior | Create event asset, add listener MonoBehaviour, trigger in Play mode |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 5s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
